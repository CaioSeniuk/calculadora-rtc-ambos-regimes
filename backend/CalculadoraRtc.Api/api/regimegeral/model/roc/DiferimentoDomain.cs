using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o diferimento aplicado ao tributo, com percentual e valor diferido.</summary>
public record DiferimentoDomain
{
    /// <summary>Percentual do Diferimento</summary>
    [JsonPropertyName("pDif")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PDif { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Diferimento</summary>
    [JsonPropertyName("vDif")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDif { get; init; } = BigDecimal.Zero;
}
