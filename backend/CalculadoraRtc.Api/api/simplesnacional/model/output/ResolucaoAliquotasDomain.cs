using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>Resolução das alíquotas efetivas por item</summary>
// Sem o JsonDerivedType a serialização pela interface só escreveria Itens e Avisos.
[JsonDerivedType(typeof(ResolucaoAliquotasNaoAssistidoDomain))]
public interface ResolucaoAliquotasDomain
{
    IReadOnlyList<ResolucaoAliquotaItemDomain> Itens { get; }

    IReadOnlyList<string> Avisos { get; }
}
