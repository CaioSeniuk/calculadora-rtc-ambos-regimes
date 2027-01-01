using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a apuração do IBS de competência municipal no item, com alíquota, diferimento, devolução, redução, valor devido e memória de cálculo.</summary>
public record IBSMunDomain
{
    /// <summary>Alíquota do IBS de competência do Município</summary>
    [JsonPropertyName("pIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Grupo de Informações do Diferimento</summary>
    [JsonPropertyName("gDif")]
    public DiferimentoDomain? GDif { get; init; }

    /// <summary>Grupo de Informações da devolução de tributos</summary>
    [JsonPropertyName("gDevTrib")]
    public DevolucaoTributosDomain? GDevTrib { get; init; }

    /// <summary>Grupo de Informações da redução da alíquota</summary>
    [JsonPropertyName("gRed")]
    public ReducaoAliquotaDomain? GRed { get; init; }

    /// <summary>Valor do IBS de competência do Município</summary>
    [JsonPropertyName("vIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMun { get; init; } = BigDecimal.Zero;
}
