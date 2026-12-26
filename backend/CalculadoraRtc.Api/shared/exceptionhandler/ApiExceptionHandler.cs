using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.Shared.ExceptionHandler;

/// <summary>Corpos RFC 9457 iguais aos do ApiExceptionHandler do Java.</summary>
public class ApiExceptionHandler(ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    private const string TipoDeConteudo = "application/problem+json";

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
        // Chave "" ou "$..." é erro de leitura do JSON; as demais são consequência dele.
        var mensagem = context.ModelState
            .OrderByDescending(item => item.Key.Length == 0 || item.Key.StartsWith('$'))
            .SelectMany(item => item.Value!.Errors)
            .Select(erro => erro.ErrorMessage)
            .FirstOrDefault();
        var problema = Problema(context.HttpContext, StatusCodes.Status400BadRequest,
            "Mensagem incompreensível", mensagem, Tipo(context.HttpContext, "mensagem-incompreensivel"));
        return new ObjectResult(problema) { StatusCode = problema.Status, ContentTypes = { TipoDeConteudo } };
    }

    private static ProblemDetails ErrosDeCalculo(HttpContext context, ErrosCalculoException excecao)
    {
        var problema = Problema(context, StatusCodes.Status422UnprocessableEntity,
            "Erros no processamento do cálculo do Simples Nacional",
            $"O cálculo contém {excecao.Erros.Count} erro(s).", "about:blank");
        problema.Extensions["errors"] = excecao.Erros;
        return problema;
    }

    private static ProblemDetails RequisicaoRecusada(HttpContext context, ResponseStatusException excecao) => new()
    {
        Type = "about:blank",
        Title = "Bad Request",
        Status = StatusCodes.Status400BadRequest,
        Detail = excecao.Message,
        Instance = context.Request.PathBase.Add(context.Request.Path).Value,
    };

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
