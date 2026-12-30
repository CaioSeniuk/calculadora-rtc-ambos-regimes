using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a apuração do IBS de competência da UF no item, com alíquota, diferimento, devolução, redução, valor devido e memória de cálculo.</summary>
public record IBSUFDomain
{
    /// <summary>Alíquota do IBS de competência das UF</summary>
    [JsonPropertyName("pIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PIBSUF { get; init; } = BigDecimal.Zero;

    /// <summary>Grupo de Informações do Diferimento</summary>
    [JsonPropertyName("gDif")]
    public DiferimentoDomain? GDif { get; init; }

    /// <summary>Grupo de Informações da devolução de tributos</summary>
    [JsonPropertyName("gDevTrib")]
    public DevolucaoTributosDomain? GDevTrib { get; init; }

    /// <summary>Grupo de Informações da redução da alíquota</summary>
    [JsonPropertyName("gRed")]
    public ReducaoAliquotaDomain? GRed { get; init; }

    /// <summary>Valor do IBS de competência da UF</summary>
    [JsonPropertyName("vIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSUF { get; init; } = BigDecimal.Zero;
}
