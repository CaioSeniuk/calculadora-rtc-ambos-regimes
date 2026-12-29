using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record ItemSimplesInput
{
    /// <summary>Número do item na operação</summary>
    /// <example>1</example>
    public int? Numero { get; init; }

    /// <summary>Código oficial de Atividade do Simples Nacional (2 caracteres, com zero à esquerda; NT 2026.005), validado contra o catálogo de atividades vigente na data. A restrição de documento é POR ATIVIDADE: a atividade só é admissível nos tpDoc com vínculo vigente na associativa de tipos de DFE; sem vínculo vigente, não é admissível em nenhum. Ausente, desconhecido, fora de vigência ou inadmissível para o tpDoc: o item não é calculado (estado NAO_CALCULADO), sem erro</summary>
    /// <example>"01"</example>
    [JsonPropertyName("cAtivSN")]
    public string? CAtivSN { get; init; }

    /// <summary>Código de Classificação Tributária do IBS e da CBS (6 dígitos). Obrigatório: resolve internamente o Tipo de Receita Bruta do Simples Nacional (tpRBSN, NT 2026.005)</summary>
    /// <example>"000001"</example>
    [JsonPropertyName("cClassTrib")]
    public string? CClassTrib { get; init; }

    /// <summary>Código da Nomenclatura Brasileira de Serviços. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NCM</summary>
    /// <example>"114051000"</example>
    public string? Nbs { get; init; }

    /// <summary>Código da Nomenclatura Brasileira de Serviços. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NCM</summary>
    /// <example>"114051000"</example>
    // Alias do Java (@JsonAlias): só de escrita.
    [JsonPropertyName("NBS")]
    public string? NbsMaiusculo { init => Nbs = value; }

    /// <summary>Código da Nomenclatura Comum do Mercosul. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NBS</summary>
    /// <example>"22030000"</example>
    public string? Ncm { get; init; }

    /// <summary>Código da Nomenclatura Comum do Mercosul. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NBS</summary>
    /// <example>"22030000"</example>
    [JsonPropertyName("NCM")]
    public string? NcmMaiusculo { init => Ncm = value; }

    /// <summary>Base de cálculo do item: vProd + vFrete + vSeg + vOutro - vDesc, SEM o valor do Imposto Seletivo (decimal como string). O nome é deliberado: o contrato separa semanticamente a base sem vIS (baseCalculo) do valorImpostoSeletivo, e essa separação sobrevive a qualquer mudança futura na composição legal da RBSNitem sem quebra de compatibilidade. Formato 13v2: até 13 dígitos inteiros e até 2 casas decimais, sem notação científica</summary>
    /// <example>"950.00"</example>
    public string? BaseCalculo { get; init; }

    /// <summary>Valor do Imposto Seletivo já calculado (vIS). "0.00" quando não há IS. NÃO compõe a receita bruta do item (vRBSNitem) — parametrização por vigência, atualmente desligada em todas as vigências; o valor é apenas repassado na saída e somado ao totalItem. Formato 13v2: até 13 dígitos inteiros e até 2 casas decimais</summary>
    /// <example>"50.00"</example>
    public string? ValorImpostoSeletivo { get; init; }

    /// <summary>Alíquota efetiva do Simples Nacional para o IBS, em pontos percentuais (NT 2026.005). Exigida apenas quando o cálculo a usa (cAtivSN válido, regime que calcula IBS e tpRBSN 1, 4 ou 5). Ignorada na saída para CRT=2. Até 3 dígitos inteiros e até 34 casas decimais, sem notação científica: o cálculo usa todas as casas informadas, e a saída apresenta a alíquota com 2 a 4 casas (tipo 3v2-4)</summary>
    /// <example>"1.25"</example>
    [JsonPropertyName("pIBSSN")]
    public string? PIBSSN { get; init; }

    /// <summary>Alíquota efetiva do Simples Nacional para a CBS, em pontos percentuais (NT 2026.005). Exigida apenas quando o cálculo a usa (cAtivSN válido e tpRBSN 1, 4 ou 5). Até 3 dígitos inteiros e até 34 casas decimais, sem notação científica: o cálculo usa todas as casas informadas, e a saída apresenta a alíquota com 2 a 4 casas (tipo 3v2-4)</summary>
    /// <example>"2.75"</example>
    [JsonPropertyName("pCBSSN")]
    public string? PCBSSN { get; init; }
}
