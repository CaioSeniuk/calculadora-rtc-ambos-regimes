using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Agrupa os tributos calculados para um item do ROC, contemplando Imposto Seletivo e o conjunto IBS/CBS.</summary>
public record TributosDomain
{
    /// <summary>Informações do Imposto Seletivo</summary>
    [JsonPropertyName("IS")]
    public ImpostoSeletivoDomain? IS { get; init; }

    /// <summary>Informações do Imposto de Bens e Serviços - IBS e da Contribuição de Bens e Serviços - CBS</summary>
    [JsonPropertyName("IBSCBS")]
    public IBSCBSDomain? IBSCBS { get; init; }
}
