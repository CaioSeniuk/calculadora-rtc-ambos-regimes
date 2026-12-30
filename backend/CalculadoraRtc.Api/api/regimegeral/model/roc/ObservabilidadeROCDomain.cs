using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a visão de observabilidade do ROC. Reúne os dados da operação, os itens com estado de processamento e erros detalhados, além dos totais calculados para diagnóstico.</summary>
public record ObservabilidadeROCDomain
{
    [JsonPropertyName("oper")]
    public OperacaoConsumoDomain? Oper { get; init; }

    [JsonPropertyName("objetos")]
    public IReadOnlyList<ObservabilidadeItemDomain>? Objetos { get; init; }

    [JsonPropertyName("total")]
    public ValoresTotaisDomain? Total { get; init; }
}
