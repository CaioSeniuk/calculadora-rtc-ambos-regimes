using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o bloco de valores totais do ROC, centralizando os tributos consolidados a partir dos objetos calculados.</summary>
public record ValoresTotaisDomain
{
    [JsonPropertyName("tribCalc")]
    public TributosTotaisDomain? TribCalc { get; init; }

    /// <summary>Totais da operação. Exemplo: <c>ValoresTotaisDomain.Create(objetos)</c>.</summary>
    public static ValoresTotaisDomain Create(IReadOnlyList<ObjetoDomain> objetos) =>
        new() { TribCalc = TributosTotaisDomain.Create(objetos) };
}
