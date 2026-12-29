using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

// Tributos de um item (Evento de Tributação do Simples Nacional, NT 2026.005). Campo nulo é
// suprimido: IBS no CRT=2; no NAO_CALCULADO só há vRBSNitem e tpRBSN.
public record TributosSimplesDomain
{
    /// <summary>Receita bruta do Simples Nacional do item (NT 2026.005): a baseCalculo, ou zero quando tpRBSN=0. O valorImpostoSeletivo NÃO compõe a receita bruta (parametrização por vigência, atualmente desligada em todas as vigências — divergência deliberada com a fórmula do campo P26 da NT)</summary>
    [JsonPropertyName("vRBSNitem")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public required BigDecimal VRBSNitem { get; init; }

    /// <summary>Tipo de Receita Bruta do Simples Nacional, resolvido do cClassTrib (NT 2026.005): 0, 1, 2, 3, 4, 5 ou 9</summary>
    [JsonPropertyName("tpRBSN")]
    public required int TpRBSN { get; init; }

    /// <summary>Descrição do Tipo de Receita Bruta do Simples Nacional (texto oficial do leiaute do evento da NT 2026.005; ex.: "Receita bruta - interna"), vinda da tabela de tipos de receita bruta vigente na data do fato gerador</summary>
    [JsonPropertyName("tpRBSNDescricao")]
    public required string TpRBSNDescricao { get; init; }

    /// <summary>Base de cálculo de IBS/CBS do item: vRBSNitem × fator do tipo de receita bruta, resolvido pela vigência da data do fato gerador (tpRBSN 1 e 4: fator 1,0; tpRBSN 5: 0,5; tpRBSN 0, 2, 3 e 9: 0 — retorna 0.00). Suprimido para item NAO_CALCULADO: o cálculo não ocorreu e emitir uma base de cálculo sugeriria o contrário (o contrato do NAO_CALCULADO — apenas vRBSNitem, tpRBSN e tpRBSNDescricao — permanece intacto); o item também não contribui para o vBC do total</summary>
    [JsonPropertyName("vBC")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBC { get; init; }

    /// <summary>Alíquota efetiva de IBS do Simples Nacional efetivamente aplicada, em pontos percentuais (pós-transformação de compra governamental). Suprimida para CRT=2</summary>
    [JsonPropertyName("pIBSSN")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PIBSSN { get; init; }

    /// <summary>Valor devido de IBS do Simples Nacional. Suprimido para CRT=2</summary>
    [JsonPropertyName("vIBSSN")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSSN { get; init; }

    /// <summary>Valor de IBS pendente/suspenso (exportação indireta ou CRT=3 + tpRegimeIBSCBS=2). Suprimido para CRT=2</summary>
    [JsonPropertyName("vIBSPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSPendSusp { get; init; }

    /// <summary>Alíquota efetiva de CBS do Simples Nacional efetivamente aplicada, em pontos percentuais (pós-transformação de compra governamental)</summary>
    [JsonPropertyName("pCBSSN")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PCBSSN { get; init; }

    /// <summary>Valor devido de CBS do Simples Nacional</summary>
    [JsonPropertyName("vCBSSN")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSSN { get; init; }

    /// <summary>Valor de CBS pendente/suspenso (exportação indireta ou CRT=3 + tpRegimeIBSCBS=2)</summary>
    [JsonPropertyName("vCBSPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSPendSusp { get; init; }

    /// <summary>Imposto Seletivo (repasse do valor recebido, sem recálculo)</summary>
    [JsonPropertyName("IS")]
    public ImpostoSeletivoSimplesDomain? IS { get; init; }

    /// <summary>Total do item: vIBSSN + vCBSSN + IS.valor (somente os valores devidos; os pendentes/suspensos ficam fora)</summary>
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? TotalItem { get; init; }

    /// <summary>Memória de cálculo da CBS e do IBS. Suprimida para item NAO_CALCULADO</summary>
    public MemoriaCalculoSimplesDomain? MemoriaCalculo { get; init; }
}
