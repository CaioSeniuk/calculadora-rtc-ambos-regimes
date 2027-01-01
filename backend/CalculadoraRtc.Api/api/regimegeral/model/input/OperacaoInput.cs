using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Entrada principal dos endpoints de cálculo de operações. Reúne a identificação do ROC, o fato gerador, a localização da operação, os dados de compra governamental e a lista de itens a processar.</summary>
public record OperacaoInput
{
    /// <summary>Identificador do ROC</summary>
    /// <example>"6194602ea71cbf9431c236de4409d920"</example>
    [JsonPropertyName("id")]
    [Required]
    public string? Id { get; init; }

    /// <summary>Versão do ROC</summary>
    /// <example>"0.0.1"</example>
    [JsonPropertyName("versao")]
    [Required]
    public string? Versao { get; init; }

    /// <summary>Data e hora do fato gerador no formato UTC</summary>
    /// <example>"2026-01-01T09:50:05-03:00"</example>
    [JsonPropertyName("dhFatoGerador")]
    public DateTimeOffset? DhFatoGerador { get; init; }

    /// <summary>ATENÇÃOESTE CAMPO SERÁ REMOVIDO EM FUTURO PRÓXIMOInformar dhFatoGeradorData e hora de emissão do documento no formato UTC</summary>
    /// <example>"2026-01-01T09:50:05-03:00"</example>
    [JsonPropertyName("dataHoraEmissao")]
    public DateTimeOffset? DataHoraEmissao { get; init; }

    /// <summary>Código do Município (tabela IBGE)</summary>
    /// <example>"4314902"</example>
    [JsonPropertyName("municipio")]
    [Required]
    [Range(0d, 9999999d)]
    public long? Municipio { get; init; }

    /// <summary>Sigla da UF</summary>
    /// <example>"RS"</example>
    [JsonPropertyName("uf")]
    [StringLength(2, MinimumLength = 2)]
    public string? Uf { get; init; }

    /// <summary>Tipo do documento fiscal eletrônico que origina a operação (código numérico do modelo, ex.: 55 = NF-e, 65 = NFC-e). Opcional: quando informado, o tipo deve existir e estar vigente na data do fato gerador, a classificação tributária dos itens deve possuir vínculo com o tipo de documento e a exigência de NCM/NBS passa a ser dirigida pela nomenclatura aplicável ao documento</summary>
    /// <example>"55"</example>
    [JsonPropertyName("tpDoc")]
    [Range(1, 999)]
    public int? TpDoc { get; init; }

    /// <summary>Grupo de Compra Governamental</summary>
    [JsonPropertyName("gCompraGov")]
    public CompraGovernamentalInput? GCompraGov { get; init; }

    /// <summary>Itens da Operação</summary>
    [JsonPropertyName("itens")]
    [Required]
    [MinLength(1)]
    public IReadOnlyList<ItemOperacaoInput>? Itens { get; init; }

    [JsonIgnore]
    public TipoEnteGovernamental? TpEnteGov => GCompraGov?.TpEnteGov;

    // Data local do próprio offset informado, como o toLocalDate() do Java.
    [JsonIgnore]
    public DateOnly FatoGeradorAplicavel => DateOnly.FromDateTime(
        (DhFatoGerador ?? DataHoraEmissao ?? throw new DataFatoGeradorNaoInformadaException()).DateTime);
}
