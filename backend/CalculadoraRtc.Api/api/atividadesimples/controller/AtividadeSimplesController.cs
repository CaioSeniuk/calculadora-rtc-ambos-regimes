using System.Globalization;
using CalculadoraRtc.Api.AtividadeSimples.Dto;
using CalculadoraRtc.Api.AtividadeSimples.Service;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.AtividadeSimples.Controller;

// Os parâmetros chegam como texto: o binder aceitaria 01/01/2027 e confundiria anexos= com ausente.
[ApiController]
[Route("calculadora/simples-nacional/atividades")]
public class AtividadeSimplesController(AtividadeSimplesService service) : ControllerBase
{
    [HttpGet]
    public List<AtividadeSimplesDomain> ListarAtividades(string? data, string? tpDoc, string? cClassTrib)
    {
        var dataReferencia = LerData(data);
        return service.Listar(new FiltroAtividades(dataReferencia, LerAnexos(), tpDoc, cClassTrib));
    }

    [HttpGet("{codigo}")]
    public ActionResult<AtividadeSimplesDomain> BuscarAtividade(
        string codigo, string? data, string? tpDoc, string? cClassTrib)
    {
        var filtro = new FiltroAtividades(LerData(data), TpDoc: tpDoc, CClassTrib: cClassTrib);
        var atividade = service.BuscarPorCodigo(codigo, filtro);
        return atividade is null ? NotFound() : atividade;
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
