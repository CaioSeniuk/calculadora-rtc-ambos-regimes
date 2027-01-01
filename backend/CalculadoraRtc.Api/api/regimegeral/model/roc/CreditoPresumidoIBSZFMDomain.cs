using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o crédito presumido de IBS aplicável a fornecimentos originados na Zona Franca de Manaus, com competência, tipo e valor apurado.</summary>
public record CreditoPresumidoIBSZFMDomain
{
    /// <summary>Ano e mês referência do período de apuração (AAAA-MM)</summary>
    [JsonPropertyName("competApur")]
    public string? CompetApur { get; init; }

    /// <summary>Tipo de classificação de acordo com o art. 450, § 1º, da LC 214/25 para o cálculo do crédito presumido na ZFM</summary>
    [JsonPropertyName("tpCredPresIBSZFM")]
    public int? TpCredPresIBSZFM { get; init; }

    /// <summary>Valor do crédito presumido calculado sobre o saldo devedor apurado</summary>
    [JsonPropertyName("vCredPresIBSZFM")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPresIBSZFM { get; init; } = BigDecimal.Zero;
}
