using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa os valores de crédito presumido e de crédito presumido em condição suspensiva para IBS ou CBS.</summary>
public record IBSCBSCreditoPresumidoDomain
{
    /// <summary>Percentual do Crédito Presumido</summary>
    [JsonPropertyName("pCredPres")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PCredPres { get; init; }

    /// <summary>Valor do Crédito Presumido</summary>
    [JsonPropertyName("vCredPres")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPres { get; init; }

    /// <summary>Valor do Crédito Presumido em condição suspensiva</summary>
    [JsonPropertyName("vCredPresCondSus")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPresCondSus { get; init; }
}
