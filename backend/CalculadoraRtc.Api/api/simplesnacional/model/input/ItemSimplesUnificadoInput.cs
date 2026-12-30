using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record ItemSimplesUnificadoInput
{
    /// <summary>Número do item na operação (obrigatório, VSN-010)</summary>
    /// <example>1</example>
    public int? Numero { get; init; }

    /// <summary>Código oficial de Atividade do Simples Nacional (na DPS da NFS-e o campo se chama cAtvSN). Um único dígito é completado com zero à esquerda ("7" ⇒ "07"). Ausente, desconhecido, fora de vigência ou não admitido no tpDoc: o item não é calculado (estado NAO_CALCULADO), sem erro. Não exigido no regime SOMENTE_RECEITA</summary>
    /// <example>"12"</example>
    [JsonPropertyName("cAtivSN")]
    public string? CAtivSN { get; init; }

    /// <summary>Código de Classificação Tributária do IBS e da CBS (6 dígitos). Obrigatório: resolve internamente o Tipo de Receita Bruta do Simples Nacional (tpRBSN)</summary>
    /// <example>"000001"</example>
    [JsonPropertyName("cClassTrib")]
    public string? CClassTrib { get; init; }

    /// <summary>Código da Nomenclatura Brasileira de Serviços. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NCM</summary>
    /// <example>"114051200"</example>
    public string? Nbs { get; init; }

    /// <summary>Código da Nomenclatura Brasileira de Serviços. A obrigatoriedade e a validação dependem da classificação tributária e do tipo de documento; não pode ser informado junto com NCM</summary>
    /// <example>"114051200"</example>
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

    /// <summary>Base de cálculo do item, formato 13v2. Nos documentos com CRT: vProd + vFrete + vSeg + vOutro - vDesc, sem o vIS. Na NFS-e: o vReceitaBrutaSN (vServ - descIncond - vCalcAjusteBCIBSCBS - vCalcAjusteBCISSQN no profissional parceiro), calculado por quem chama</summary>
    /// <example>"10000.00"</example>
    public string? BaseCalculo { get; init; }

    /// <summary>Valor do Imposto Seletivo já calculado (vIS), formato 13v2. Documentos com CRT: obrigatório ("0.00" quando não há IS), repassado na saída. NFS-e: ausente ou zero (a NFS-e não tem IS; outro valor ⇒ VSN-035)</summary>
    /// <example>"0.00"</example>
    public string? ValorImpostoSeletivo { get; init; }

    /// <summary>NFS-e: tributação do ISSQN — 1 operação tributável; 2 imunidade; 3 exportação de serviço; 4 não incidência. Obrigatório nas atividades com ISS no Simples (07, 09, 10, 12, 13 e 14) quando o regime calcula tributos (VSN-036). Valores 2, 3 e 4 levam ao par sem redistribuição do ISS</summary>
    /// <example>"1"</example>
    public string? TribISSQN { get; init; }

    /// <summary>NFS-e: retenção do ISSQN — 1 não retido; 2 retido pelo tomador; 3 retido pelo intermediário. Obrigatório com tribISSQN = 1 nas mesmas atividades (VSN-037); com tribISSQN 2, 3 ou 4 é desconsiderado, com aviso (E0580). Retenção (2 ou 3) leva ao par sem redistribuição (Cosit 298/2019)</summary>
    /// <example>"1"</example>
    public string? TpRetISSQN { get; init; }

    /// <summary>NFS-e: tipo de benefício municipal do ISS — 1 isenção; 2 redução da base em %; 3 redução da base em R$; 4 alíquota diferenciada. Opcional: ausente = sem benefício municipal. Fora do domínio ⇒ VSN-038. Só vale nas atividades 12 e 13 (E0536); nas demais é desconsiderado, com aviso. Isenção (1) leva ao par sem redistribuição</summary>
    /// <example>"1"</example>
    public string? TpBM { get; init; }
}
