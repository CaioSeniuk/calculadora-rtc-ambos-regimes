using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o valor de devolução de tributos vinculado à apuração do item.</summary>
public record DevolucaoTributosDomain
{
    /// <summary>Percentual do tributo devolvido</summary>
    [JsonPropertyName("pDevTrib")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PDevTrib { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do tributo devolvido</summary>
    [JsonPropertyName("vDevTrib")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDevTrib { get; init; } = BigDecimal.Zero;
}
