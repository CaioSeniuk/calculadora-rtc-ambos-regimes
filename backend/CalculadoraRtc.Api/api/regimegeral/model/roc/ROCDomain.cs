using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o resultado do cálculo. Reúne os dados da operação, os objetos calculados e os totais consolidados retornados pelo processamento.</summary>
public record ROCDomain
{
    [JsonPropertyName("oper")]
    public OperacaoConsumoDomain? Oper { get; init; }

    [JsonPropertyName("objetos")]
    public IReadOnlyList<ObjetoDomain>? Objetos { get; init; }

    [JsonPropertyName("total")]
    public ValoresTotaisDomain? Total { get; init; }
}
