using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>
/// Tributos de um item (Evento de Tributação do Simples Nacional, NT 2026.005). Campo nulo é
/// suprimido: IBS no CRT=2; no NAO_CALCULADO só há vRBSNitem e tpRBSN.
/// </summary>
public record TributosSimplesDomain
{
    [JsonPropertyName("vRBSNitem")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public required BigDecimal VRBSNitem { get; init; }

    [JsonPropertyName("tpRBSN")]
    public required int TpRBSN { get; init; }

    [JsonPropertyName("tpRBSNDescricao")]
    public required string TpRBSNDescricao { get; init; }

    [JsonPropertyName("vBC")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBC { get; init; }

    [JsonPropertyName("pIBSSN")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PIBSSN { get; init; }

    [JsonPropertyName("vIBSSN")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSSN { get; init; }

    [JsonPropertyName("vIBSPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSPendSusp { get; init; }

    [JsonPropertyName("pCBSSN")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PCBSSN { get; init; }

    [JsonPropertyName("vCBSSN")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSSN { get; init; }

    [JsonPropertyName("vCBSPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSPendSusp { get; init; }

    [JsonPropertyName("IS")]
    public ImpostoSeletivoSimplesDomain? IS { get; init; }

    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? TotalItem { get; init; }

    public MemoriaCalculoSimplesDomain? MemoriaCalculo { get; init; }
}
