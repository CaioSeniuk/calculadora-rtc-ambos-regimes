using System.Globalization;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;
using CalculadoraRtc.Api.Versao.Service;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Controller;

// Os parâmetros chegam como texto: o binder aceitaria 01/01/2027 e confundiria anexos= com ausente.
[ApiController]
[Tags("Atividades do Simples Nacional")]
[ProducesErrorResponseType(typeof(void))]
[Route("calculadora/simples-nacional/atividades")]
public class AtividadeSimplesController(AtividadeSimplesService service, VersaoAplicacaoService versao) : ControllerBase
{
    [HttpGet]
    [EndpointName("listarAtividades")]
    [EndpointSummary("Listar atividades do Simples Nacional")]
    [EndpointDescription(DescricoesAtividadeSimples.Listar)]
    [ProducesResponseType<List<AtividadeSimplesDomain>>(StatusCodes.Status200OK, "application/json",
        Description = DescricoesAtividadeSimples.ListaVigente)]
    [RespostaDeErro(StatusCodes.Status400BadRequest, DescricoesAtividadeSimples.ConsultaDaListaInvalida)]
    [ListaNaConsulta("anexos", DescricoesAtividadeSimples.Anexos, Exemplo = "I,II")]
    public List<AtividadeSimplesDomain> ListarAtividades(
        [ParametroDoContrato(DescricoesAtividadeSimples.Data, Obrigatorio = true, Formato = "date", Exemplo = "2026-01-01")]
        string? data,
        [ParametroDoContrato(DescricoesAtividadeSimples.TpDocDaLista, Exemplo = 55)]
        string? tpDoc,
        [ParametroDoContrato(DescricoesAtividadeSimples.CClassTribDaLista, Exemplo = "000001")]
        string? cClassTrib)
    {
        var dataReferencia = LerData(data);
        var atividades = service.Listar(new FiltroAtividades(dataReferencia, LerAnexos(), tpDoc, cClassTrib));
        versao.AdicionarHeaders(Response.Headers);
        return atividades;
    }

    [HttpGet("{codigo}")]
    [EndpointName("buscarAtividade")]
    [EndpointSummary("Consultar atividade do Simples Nacional por código")]
    [EndpointDescription(DescricoesAtividadeSimples.Buscar)]
    [ProducesResponseType<AtividadeSimplesDomain>(StatusCodes.Status200OK, "application/json",
        Description = DescricoesAtividadeSimples.Encontrada)]
    [RespostaDeErro(StatusCodes.Status400BadRequest, DescricoesAtividadeSimples.ConsultaInvalida)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Description = DescricoesAtividadeSimples.NaoEncontrada)]
    public ActionResult<AtividadeSimplesDomain> BuscarAtividade(
        [ParametroDoContrato(DescricoesAtividadeSimples.Codigo, Exemplo = "09")]
        string codigo,
        [ParametroDoContrato(DescricoesAtividadeSimples.Data, Obrigatorio = true, Formato = "date", Exemplo = "2026-01-01")]
        string? data,
        [ParametroDoContrato(DescricoesAtividadeSimples.TpDoc, Exemplo = 55)]
        string? tpDoc,
        [ParametroDoContrato(DescricoesAtividadeSimples.CClassTrib, Exemplo = "000001")]
        string? cClassTrib)
    {
        var filtro = new FiltroAtividades(LerData(data), TpDoc: tpDoc, CClassTrib: cClassTrib);
        var atividade = service.BuscarPorCodigo(codigo, filtro);
        if (atividade is null)
            return NotFound();
        versao.AdicionarHeaders(Response.Headers);
        return atividade;
    }

    private static DateOnly LerData(string? data)
    {
        if (string.IsNullOrEmpty(data))
            throw new ParametroAusenteException("data", "LocalDate");
        return DateOnly.TryParseExact(data, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var lida)
            ? lida
            : throw new ParametroInvalidoException("data", data);
    }

    private HashSet<string>? LerAnexos()
    {
        var valores = Request.Query["anexos"];
        if (valores.Count == 0)
            return null;
        var anexos = valores
            .SelectMany(valor => (valor ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries))
            .ToHashSet();
        var invalido = anexos.FirstOrDefault(anexo => !DerivacaoAnexosSimples.AnexosValidos.Contains(anexo));
        return invalido is null
            ? anexos
            : throw new ResponseStatusException(
                $"Anexo inválido: '{invalido}'. Valores aceitos: " +
                $"{string.Join(", ", DerivacaoAnexosSimples.AnexosValidos)}.");
    }
}
