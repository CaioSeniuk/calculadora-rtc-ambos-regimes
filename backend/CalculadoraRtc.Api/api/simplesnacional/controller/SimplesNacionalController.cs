using System.ComponentModel;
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
[Tags("Observabilidade - Calculadora do Simples Nacional")]
[ProducesErrorResponseType(typeof(void))]
[Route("calculadora/observabilidade/simples-nacional")]
public class SimplesNacionalController(
    SimplesNacionalObservabilidadeService observabilidadeService,
    SimplesNacionalErroService erroService,
    VersaoAplicacaoService versaoAplicacaoService,
    CalculoSimplesUnificadoService unificadoService) : ControllerBase
{
    [HttpPost]
    [EndpointName("calcularTributosSimplesNacional")]
    [EndpointSummary("OBSOLETO — Cálculo do Simples Nacional com alíquotas por item (NT 2026.005)")]
    [EndpointDescription(DescricoesSimplesNacional.Calcular)]
    [Consumes("application/json")]
    [Obsolete("Use POST calculadora/observabilidade/simples-nacional/nao-assistido.")]
    [ProducesResponseType<ObservabilidadeSimplesDomain>(StatusCodes.Status200OK, "application/json",
        Description = RespostasDoSimples.Processado)]
    [RespostaDeErro(StatusCodes.Status400BadRequest, RespostasDoSimples.FormatoNaoReconhecido)]
    [RespostaDeErro(StatusCodes.Status422UnprocessableEntity, RespostasDoSimples.ValidacaoGlobal)]
    [RespostaDeErro(StatusCodes.Status500InternalServerError, RespostasDoSimples.ErroInterno)]
    public ActionResult<ObservabilidadeSimplesDomain> Calcular(
        [Description(RespostasDoSimples.Operacao)] OperacaoSimplesInput operacao)
    {
        var resultado = observabilidadeService.ProcessarOperacao(operacao, BaseUrl());
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return resultado;
    }

    [HttpPost("nao-assistido")]
    [EndpointName("calcularTributosSimplesNacionalNaoAssistido")]
    [EndpointSummary("Cálculo NÃO ASSISTIDO do Simples Nacional para todos os documentos fiscais")]
    [EndpointDescription(DescricoesSimplesNacional.CalcularNaoAssistido)]
    [Consumes("application/json")]
    [ProducesResponseType<ObservabilidadeSimplesDomain>(StatusCodes.Status200OK, "application/json",
        Description = RespostasDoSimples.Processado)]
    [RespostaDeErro(StatusCodes.Status400BadRequest, RespostasDoSimples.FormatoNaoReconhecido)]
    [RespostaDeErro(StatusCodes.Status422UnprocessableEntity, RespostasDoSimples.ValidacaoGlobalNaoAssistida)]
    [RespostaDeErro(StatusCodes.Status500InternalServerError, RespostasDoSimples.ErroInterno)]
    [ExemploDeCorpo("NFS-e — construção civil com isenção municipal", "Regra 7 (tpBM 1): par sem redistribuição; alíquota de 2 casas",
        ExemplosDoNaoAssistido.NotaDeServico)]
    [ExemploDeCorpo("NF-e — CRT 1", "Anexo I, par único",
        ExemplosDoNaoAssistido.NotaFiscal)]
    public ActionResult<ObservabilidadeSimplesDomain> CalcularNaoAssistido(
        [Description(RespostasDoSimples.OperacaoNaoAssistida)] OperacaoSimplesNaoAssistidaInput operacao)
    {
        var resultado = unificadoService.Processar(operacao, BaseUrl());
        versaoAplicacaoService.AdicionarHeaders(Response.Headers);
        return resultado;
    }

    // Como o HttpUtils do Java: os links de erro levam só esquema e host.
    private string BaseUrl() => $"{Request.Scheme}://{Request.Host.Host}";

    [HttpGet("erros")]
    [EndpointName("buscarErro")]
    [EndpointSummary("Consultar descrição de erro do Simples Nacional")]
    [EndpointDescription(DescricoesSimplesNacional.BuscarErro)]
    [ProducesResponseType<ErroDescricaoSimples>(StatusCodes.Status200OK, "application/json",
        Description = RespostasDoSimples.ErroEncontrado)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = RespostasDoSimples.ErroNaoEncontrado)]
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
