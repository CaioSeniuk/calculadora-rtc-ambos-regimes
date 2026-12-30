using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a redução de alíquota aplicada ao tributo, informando o percentual de redução e a alíquota efetiva resultante.</summary>
public record ReducaoAliquotaDomain
{
    /// <summary>Percentual da redução de alíquota do cClassTrib</summary>
    [JsonPropertyName("pRedAliq")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PRedAliq { get; init; }

    /// <summary>Alíquota Efetiva que será aplicada a Base de Cálculo</summary>
    [JsonPropertyName("pAliqEfet")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqEfet { get; init; }
}
