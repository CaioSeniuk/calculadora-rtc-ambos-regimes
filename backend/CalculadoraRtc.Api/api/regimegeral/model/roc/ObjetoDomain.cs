using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa um objeto/item do resultado do cálculo, identificado por número sequencial e pela estrutura completa de tributos apurados para o item.</summary>
public record ObjetoDomain
{
    [JsonPropertyName("nObj")]
    public int? NObj { get; init; }

    [JsonPropertyName("tribCalc")]
    public TributosDomain? TribCalc { get; init; }

    /// <summary>Indica se o cálculo foi simulado (true), com base em alíquotas informadas pelo usuário, ou não (false)</summary>
    [JsonPropertyName("calculoSimulado")]
    public bool CalculoSimulado { get; init; }
}
