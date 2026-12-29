using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.WebUtilities;

namespace CalculadoraRtc.Api.Shared.ExceptionHandler;

/// <summary>Corpos RFC 9457 iguais aos do ApiExceptionHandler do Java.</summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    private const string TipoDeConteudo = "application/problem+json";

    // O texto do parser expõe nomes de classes internas, então a resposta leva uma mensagem fixa.
    private const string DetalheIncompreensivel = "Estrutura e/ou dados informados em formato não reconhecido.";

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        var problema = exception switch
        {
            ErrosCalculoException erros => ErrosDeCalculo(context, erros),
            ResponseStatusException status => RequisicaoRecusada(context, status),
            ParametroAusenteException ausente => ErroDeParametro(context, ausente.Nome, ausente.Message,
                "Parâmetro obrigatório ausente", "parametro-obrigatorio-ausente"),
            ParametroInvalidoException invalido => ErroDeParametro(context, invalido.Nome, invalido.Message,
                "Tipo de argumento inválido", "tipo-argumento-invalido"),
            _ => ErroDeSistema(context, exception),
        };
        context.Response.StatusCode = problema.Status!.Value;
        await context.Response.WriteAsJsonAsync(problema, options: null, TipoDeConteudo, cancellationToken);
        return true;
    }

    /// <summary>
    /// Resposta 400 para corpo ilegível. Exemplo: <c>options.InvalidModelStateResponseFactory = MensagemIncompreensivel</c>.
    /// </summary>
    public static IActionResult MensagemIncompreensivel(ActionContext context)
    {
        RegistrarCamposIlegiveis(context);
        var problema = Problema(context.HttpContext, StatusCodes.Status400BadRequest,
            "Mensagem incompreensível", DetalheIncompreensivel, Tipo(context.HttpContext, "mensagem-incompreensivel"));
        return new ObjectResult(problema) { StatusCode = problema.Status, ContentTypes = { TipoDeConteudo } };
    }

    // Só os caminhos dos campos: as mensagens dos conversores repetem o valor enviado pelo cliente.
    private static void RegistrarCamposIlegiveis(ActionContext context)
    {
        var campos = context.ModelState.Where(item => item.Value!.Errors.Count > 0).Select(item => item.Key);
        context.HttpContext.RequestServices.GetRequiredService<ILogger<ApiExceptionHandler>>().LogWarning(
            "Corpo ilegível em {Caminho}; campos: {Campos}",
            context.HttpContext.Request.PathBase.Add(context.HttpContext.Request.Path).Value,
            string.Join(", ", campos));
    }

    /// <summary>
    /// Corpo do 404 de rota inexistente e do 405, que no Java é o padrão do Spring.
    /// Exemplo: <c>app.UseStatusCodePages(ApiExceptionHandler.RotaRecusada)</c>.
    /// </summary>
    public static Task RotaRecusada(StatusCodeContext context)
    {
        var requisicao = context.HttpContext.Request;
        var status = context.HttpContext.Response.StatusCode;
        // 404 devolvido por uma action continua sem corpo; fora de /api não há contrato do Java.
        var deAction = context.HttpContext.GetEndpoint()?.Metadata.GetMetadata<ControllerActionDescriptor>();
        if (deAction is not null || !requisicao.Path.StartsWithSegments("/api", out var resto)) return Task.CompletedTask;

        var detalhe = status switch
        {
            StatusCodes.Status404NotFound => $"No static resource {resto.Value!.TrimStart('/')}.",
            StatusCodes.Status405MethodNotAllowed => $"Method '{requisicao.Method}' is not supported.",
            _ => null,
        };
        if (detalhe is null) return Task.CompletedTask;

        var problema = PadraoDoSpring(context.HttpContext, status, detalhe);
        return context.HttpContext.Response.WriteAsJsonAsync(problema, options: null, TipoDeConteudo);
    }

    private static ProblemDetails PadraoDoSpring(HttpContext context, int status, string detalhe) => new()
    {
        Type = "about:blank",
        Title = ReasonPhrases.GetReasonPhrase(status),
        Status = status,
        Detail = detalhe,
        Instance = context.Request.PathBase.Add(context.Request.Path).Value,
    };

    private static ProblemDetails ErrosDeCalculo(HttpContext context, ErrosCalculoException excecao)
    {
        var problema = Problema(context, StatusCodes.Status422UnprocessableEntity,
            "Erros no processamento do cálculo do Simples Nacional",
            $"O cálculo contém {excecao.Erros.Count} erro(s).", "about:blank");
        problema.Extensions["errors"] = excecao.Erros;
        return problema;
    }

    private static ProblemDetails RequisicaoRecusada(HttpContext context, ResponseStatusException excecao) =>
        PadraoDoSpring(context, StatusCodes.Status400BadRequest, excecao.Message);

    private static ProblemDetails ErroDeParametro(
        HttpContext context, string nome, string detalhe, string titulo, string caminho)
    {
        var problema = Problema(context, StatusCodes.Status400BadRequest, titulo, detalhe, Tipo(context, caminho));
        problema.Extensions["errors"] = new[] { new ErroDetalhe(null, titulo, null, $"#/{nome}", detalhe.Trim()) };
        return problema;
    }

    private ProblemDetails ErroDeSistema(HttpContext context, Exception excecao)
    {
        // Exceção tratada por IExceptionHandler não é logada pelo middleware.
        logger.LogError(excecao, "Erro interno em {Caminho}", context.Request.Path.Value);
        return Problema(context, StatusCodes.Status500InternalServerError,
            "Erro de sistema não previsto", excecao.Message, Tipo(context, "erro-de-sistema-nao-previsto"));
    }

    // Como no Java: esquema e host, sem porta nem context path.
    private static string Tipo(HttpContext context, string caminho) =>
        $"{context.Request.Scheme}://{context.Request.Host.Host}/errors/{caminho}";

    private static ProblemDetails Problema(HttpContext context, int status, string titulo, string? detalhe, string tipo)
    {
        var problema = new ProblemDetails
        {
            Type = tipo,
            Title = titulo,
            Status = status,
            Detail = detalhe,
            Instance = context.Request.PathBase.Add(context.Request.Path).Value,
        };
        problema.Extensions["timestamp"] = DateTime.UtcNow;
        return problema;
    }
}
