using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.Versao.Service;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.SimplesNacional.Controller;

[ApiController]
[Route("calculadora/observabilidade/simples-nacional")]
public class SimplesNacionalController(
    SimplesNacionalObservabilidadeService observabilidadeService,
    SimplesNacionalErroService erroService,
    VersaoAplicacaoService versaoAplicacaoService,
    CalculoSimplesUnificadoService unificadoService) : ControllerBase
{
    [HttpPost]
    [Consumes("application/json")]
    [Obsolete("Use POST calculadora/observabilidade/simples-nacional/nao-assistido.")]
    [EndpointDescription("Contrato 2.x, obsoleto: integrações novas devem usar /nao-assistido.")]
    public ActionResult<ObservabilidadeSimplesDomain> Calcular(OperacaoSimplesInput operacao)
    {
        var resultado = observabilidadeService.ProcessarOperacao(operacao, BaseUrl());
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return resultado;
    }

    [HttpPost("nao-assistido")]
    [Consumes("application/json")]
    public ActionResult<ObservabilidadeSimplesDomain> CalcularNaoAssistido(OperacaoSimplesNaoAssistidaInput operacao)
    {
        var resultado = unificadoService.Processar(operacao, BaseUrl());
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return resultado;
    }

    // Como o HttpUtils do Java: os links de erro levam só esquema e host.
    private string BaseUrl() => $"{Request.Scheme}://{Request.Host.Host}";

    [HttpGet("erros")]
    public ActionResult<ErroDescricaoSimples> BuscarErro(
        [ParametroDoContrato("Código do erro (ex: VSN-001)", Obrigatorio = true)] string? codigo)
    {
        // "codigo=" vazio está presente (404 no Java), mas chega aqui como nulo.
        if (!Request.Query.ContainsKey("codigo"))
            throw new ParametroAusenteException("codigo", "String");
        var erro = erroService.BuscarPorCodigo(codigo ?? "");
        return erro is null ? NotFound() : erro;
    }
}
