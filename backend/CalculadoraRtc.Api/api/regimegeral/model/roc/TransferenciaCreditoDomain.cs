using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa os valores de transferência de crédito de IBS e CBS gerados na operação.</summary>
public record TransferenciaCreditoDomain
{
    /// <summary>Valor do IBS a ser transferido</summary>
    [JsonPropertyName("vIBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da CBS a ser transferida</summary>
    [JsonPropertyName("vCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBS { get; init; } = BigDecimal.Zero;
}
