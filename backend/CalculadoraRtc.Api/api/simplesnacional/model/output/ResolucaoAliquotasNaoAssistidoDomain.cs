using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ResolucaoAliquotasNaoAssistidoDomain : ResolucaoAliquotasDomain
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool? FatorR { get; init; }

    public bool IndSublimite { get; init; }

    public IReadOnlyList<ResolucaoAliquotaItemDomain> Itens { get; init => field = [.. value ?? []]; } = [];

    public IReadOnlyList<string> Avisos { get; init => field = [.. value ?? []]; } = [];
}
