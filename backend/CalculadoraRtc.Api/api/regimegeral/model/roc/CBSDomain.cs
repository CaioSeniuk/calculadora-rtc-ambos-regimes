using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a apuração de CBS do item, incluindo alíquota, diferimento, devolução de tributos, redução de alíquota, valor devido e memória de cálculo.</summary>
public record CBSDomain
{
    /// <summary>Alíquota da CBS</summary>
    [JsonPropertyName("pCBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Grupo de Informações do Diferimento</summary>
    [JsonPropertyName("gDif")]
    public DiferimentoDomain? GDif { get; init; }

    /// <summary>Grupo de Informações da devolução de tributos</summary>
    [JsonPropertyName("gDevTrib")]
    public DevolucaoTributosDomain? GDevTrib { get; init; }

    /// <summary>Grupo de Informações da redução da alíquota</summary>
    [JsonPropertyName("gRed")]
    public ReducaoAliquotaDomain? GRed { get; init; }

    /// <summary>Valor da CBS</summary>
    [JsonPropertyName("vCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBS { get; init; } = BigDecimal.Zero;
}
