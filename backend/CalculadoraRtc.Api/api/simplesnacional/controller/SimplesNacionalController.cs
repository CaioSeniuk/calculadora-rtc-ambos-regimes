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
    VersaoAplicacaoService versaoAplicacaoService) : ControllerBase
{
    [HttpPost]
    [Consumes("application/json")]
    public ActionResult<ObservabilidadeSimplesDomain> Calcular(OperacaoSimplesInput operacao)
    {
        // Como o HttpUtils do Java: os links de erro levam só esquema e host.
        var resultado = observabilidadeService.ProcessarOperacao(operacao, $"{Request.Scheme}://{Request.Host.Host}");
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return resultado;
    }

    [HttpGet("erros")]
    public ActionResult<ErroDescricaoSimples> BuscarErro(string? codigo)
    {
        // "codigo=" vazio está presente (404 no Java), mas chega aqui como nulo.
        if (!Request.Query.ContainsKey("codigo"))
            throw new ParametroAusenteException("codigo", "String");
        var erro = erroService.BuscarPorCodigo(codigo ?? "");
        return erro is null ? NotFound() : erro;
    }
}
