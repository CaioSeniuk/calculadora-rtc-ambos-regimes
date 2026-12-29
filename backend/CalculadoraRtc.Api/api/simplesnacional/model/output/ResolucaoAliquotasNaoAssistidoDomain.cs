using CalculadoraRtc.Api.Config;
using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>Resolução das alíquotas do cálculo não assistido: a linha recebida em aliquotasEfetivas</summary>
public record ResolucaoAliquotasNaoAssistidoDomain : ResolucaoAliquotasDomain
{
    /// <summary>fatorR recebido em aliquotasEfetivas (true = fator r igual ou superior a 28%); null quando não informado</summary>
    /// <example>false</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool? FatorR { get; init; }

    /// <summary>impedimentoSublimite recebido em aliquotasEfetivas (padrão false)</summary>
    /// <example>false</example>
    public bool IndSublimite { get; init; }

    /// <summary>Resolução das alíquotas de cada item, na ordem dos itens de entrada</summary>
    public IReadOnlyList<ResolucaoAliquotaItemDomain> Itens { get; init => field = [.. value ?? []]; } = [];

    /// <summary>Avisos da operação, que não bloqueiam o cálculo. Lista vazia quando não há</summary>
    [ExemploDeItem("regApIBSCBSSN 2 (excesso de sublimite) com regApTribSN 1: incoerente — quem excede o sublimite tem o ISS fora do Simples Nacional")]
    public IReadOnlyList<string> Avisos { get; init => field = [.. value ?? []]; } = [];
}
