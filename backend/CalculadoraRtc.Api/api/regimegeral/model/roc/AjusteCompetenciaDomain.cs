using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o ajuste por competência do ROC, com período de apuração e valores ajustados de IBS e CBS.</summary>
public record AjusteCompetenciaDomain
{
    /// <summary>Ano e mês referência do período de apuração (AAAA-MM)</summary>
    [JsonPropertyName("competApur")]
    public string? CompetApur { get; init; }

    /// <summary>Valor do IBS</summary>
    [JsonPropertyName("vIBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBS { get; init; }

    /// <summary>Valor da CBS</summary>
    [JsonPropertyName("vCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBS { get; init; }
}
