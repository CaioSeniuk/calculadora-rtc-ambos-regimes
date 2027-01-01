using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Agrupa os totais de tributos do ROC, com consolidação do Imposto Seletivo e do conjunto IBS/CBS.</summary>
public record TributosTotaisDomain
{
    /// <summary>Grupo total do imposto seletivo</summary>
    [JsonPropertyName("ISTot")]
    public ImpostoSeletivoTotalDomain? ISTot { get; init; }

    /// <summary>Totais com IBS e CBS</summary>
    [JsonPropertyName("IBSCBSTot")]
    public IBSCBSTotalDomain? IBSCBSTot { get; init; }

    /// <summary>Totais por tributo. Exemplo: <c>TributosTotaisDomain.Create(objetos)</c>.</summary>
    public static TributosTotaisDomain Create(IReadOnlyList<ObjetoDomain> objetos) => new()
    {
        ISTot = ImpostoSeletivoTotalDomain.Create(objetos),
        IBSCBSTot = IBSCBSTotalDomain.Create(objetos),
    };
}
