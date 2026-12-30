using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o item de observabilidade do ROC, com número do objeto, estado do processamento, tributos calculados e erros detalhados.</summary>
public record ObservabilidadeItemDomain
{
    [JsonPropertyName("nObj")]
    public int? NObj { get; init; }

    [JsonPropertyName("estadoItem")]
    public EstadoItemEnum? EstadoItem { get; init; }

    [JsonPropertyName("tribCalc")]
    public TributosDomain? TribCalc { get; init; }

    [JsonPropertyName("erros")]
    public IReadOnlyList<ErroDetalhe>? Erros { get; init; }
}
