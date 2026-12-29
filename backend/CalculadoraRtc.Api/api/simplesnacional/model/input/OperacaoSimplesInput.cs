using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record OperacaoSimplesInput
{
    /// <summary>Identificador da operação</summary>
    /// <example>"507f1f77bcf86cd799439011"</example>
    public string? Id { get; init; }

    /// <summary>Versão do endpoint</summary>
    /// <example>"2.0.0"</example>
    public string? Versao { get; init; }

    /// <summary>Data do fato gerador da operação (YYYY-MM-DD). Todos os lookups de vigência usam esta data</summary>
    /// <example>"2027-03-15"</example>
    public string? Data { get; init; }

    /// <summary>Tipo de documento fiscal eletrônico da operação (NT 2026.005). Os tipos suportados pelo cálculo são parametrizados em banco, pela vigência da data do fato gerador (na carga atual: 55 - NF-e e 65 - NFC-e)</summary>
    /// <example>"55"</example>
    public string? TpDoc { get; init; }

    /// <summary>Código de Regime Tributário do emitente: 1 (Simples Nacional), 2 (Simples Nacional - excesso de sublimite de receita bruta), 3 (Regime Normal) ou 4 (MEI). CRT=4 e CRT=3 sem tpRegimeIBSCBS=2 estão fora do escopo do cálculo (NT 2026.005)</summary>
    /// <example>"1"</example>
    [JsonPropertyName("CRT")]
    public string? CRT { get; init; }

    /// <summary>Tipo de regime de apuração do IBS/CBS (NT 2026.005): 1 (regime regular - fora do escopo deste endpoint) ou 2 (apuração por fora, admitida apenas com CRT=3). Regras de coerência C21a-10/20/30 da NT</summary>
    /// <example>"2"</example>
    public string? TpRegimeIBSCBS { get; init; }

    /// <summary>Tipo de ente governamental adquirente (compra governamental, NT 2026.005, seção 5.3.3; tag gCompraGov/tpEnteGov da identificação da nota — grupo B/ide): 1 (União), 2 (Estado), 3 (Distrito Federal) ou 4 (Município). Vale para a operação inteira; quando informado, aplica a todos os itens o deslocamento de alíquotas CBS-IBS dos arts. 372 e 473 da LC 214/2025</summary>
    /// <example>"2"</example>
    public string? TpEnteGov { get; init; }

    /// <summary>Itens da operação</summary>
    public List<ItemSimplesInput>? Itens { get; init; }
}
