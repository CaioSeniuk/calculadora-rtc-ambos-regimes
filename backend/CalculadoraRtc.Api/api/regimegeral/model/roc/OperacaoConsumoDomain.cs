using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa os dados da operação de consumo que influenciam o ROC, atualmente com o grupo de compra governamental.</summary>
public record OperacaoConsumoDomain
{
    [JsonPropertyName("gCompraGov")]
    public CompraGovernamentalDomain? GCompraGov { get; init; }
}
