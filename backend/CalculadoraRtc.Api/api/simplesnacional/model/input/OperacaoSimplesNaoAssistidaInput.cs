using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record OperacaoSimplesNaoAssistidaInput
{
    /// <summary>Identificador da operação</summary>
    /// <example>"op-1"</example>
    public string? Id { get; init; }

    /// <summary>Versão do payload</summary>
    /// <example>"3.0.0"</example>
    public string? Versao { get; init; }

    /// <summary>Data do fato gerador (YYYY-MM-DD). Rege todas as vigências</summary>
    /// <example>"2027-03-15"</example>
    public string? Data { get; init; }

    /// <summary>Tipo de documento fiscal: 55, 65, 57, 67, 63, 93 ou 62 (documentos com CRT) ou 91 (NFS-e). Habilitação, vocabulário do regime, precisão da alíquota, máximo de itens e Imposto Seletivo parametrizados em banco por documento</summary>
    /// <example>"91"</example>
    public string? TpDoc { get; init; }

    /// <summary>Documentos com CRT: obrigatório, 1 (Simples), 2 (excesso de sublimite), 3 (regime normal) ou 4 (MEI). Proibido na NFS-e</summary>
    /// <example>"1"</example>
    [JsonPropertyName("CRT")]
    public string? CRT { get; init; }

    /// <summary>Documentos com CRT: opcional, 1 (optou pelo regime regular do IBS e da CBS: SOMENTE_RECEITA com CRT 1 ou 2) ou 2 (opção pelo Simples pendente: PENDENTE com CRT 3). Proibido na NFS-e</summary>
    /// <example>"2"</example>
    public string? TpRegimeIBSCBS { get; init; }

    /// <summary>NFS-e: obrigatório, 1 (não optante), 2 (MEI), 3 (ME/EPP) ou 4 (opção pendente). Proibido nos documentos com CRT</summary>
    /// <example>"3"</example>
    public string? OpSimpNac { get; init; }

    /// <summary>NFS-e: 1 (IBS e CBS pelo Simples), 2 (CBS pelo Simples e IBS pelo regime regular) ou 3 (os dois pelo regime regular). Obrigatório com opSimpNac 3 ou 4; proibido com 1 ou 2 (VSN-031)</summary>
    /// <example>"1"</example>
    public string? RegApIBSCBSSN { get; init; }

    /// <summary>NFS-e: 1 (tributos federais e ISS pelo Simples), 2 (federais pelo Simples e ISS fora dele) ou 3 (federais e ISS fora). Obrigatório com opSimpNac 3 ou 4; proibido com 1 ou 2 (VSN-032). Não muda o regime do IBS e da CBS: só entra na escolha do par de alíquotas</summary>
    /// <example>"1"</example>
    public string? RegApTribSN { get; init; }

    /// <summary>Tipo de ente governamental adquirente (compra governamental): 1 (União), 2 (Estado), 3 (Distrito Federal) ou 4 (Município). Vale para a operação inteira</summary>
    /// <example>"2"</example>
    public string? TpEnteGov { get; init; }

    /// <summary>Linha de alíquotas efetivas do contribuinte no período (pontos percentuais, texto). Obrigatória, exceto no regime SOMENTE_RECEITA (VSN-039)</summary>
    public AliquotasEfetivasInput? AliquotasEfetivas { get; init; }

    /// <summary>Itens da operação: 1 ou mais; na NFS-e, exatamente 1 (VSN-034)</summary>
    public List<ItemSimplesUnificadoInput>? Itens { get; init; }
}
