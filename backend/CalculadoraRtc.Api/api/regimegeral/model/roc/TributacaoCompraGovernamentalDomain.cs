using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Detalha a composição do IBS e da CBS em compras governamentais, incluindo alíquotas, valores por ente e regras de cálculo dos valores efetivos.</summary>
public record TributacaoCompraGovernamentalDomain
{
    /// <summary>Alíquota do IBS de competência do Estado</summary>
    [JsonPropertyName("pAliqIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqIBSUF { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo do IBS da UF calculado</summary>
    [JsonPropertyName("vTribIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribIBSUF { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota do IBS de competência do Município</summary>
    [JsonPropertyName("pAliqIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo do IBS do Município calculado</summary>
    [JsonPropertyName("vTribIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota da CBS</summary>
    [JsonPropertyName("pAliqCBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo da CBS calculado</summary>
    [JsonPropertyName("vTribCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribCBS { get; init; } = BigDecimal.Zero;

    private static readonly DateOnly InicioDaTransferencia = new(2027, 1, 1);

    /// <summary>
    /// Alíquotas concentradas no ente comprador, a partir de 2027.
    /// Exemplo: <c>grupo.ObterValoresEfetivos(ente, transferenciaCbs, data, vBC)</c>.
    /// </summary>
    public TributacaoCompraGovernamentalDomain? ObterValoresEfetivos(
        TipoEnteGovernamental? tpEnteGov, BigDecimal pTransferenciaCBS, DateOnly dataFatoGerador, BigDecimal? vBC)
    {
        if (tpEnteGov is null) return null;
        if (dataFatoGerador < InicioDaTransferencia) return this;

        var cbs = PAliqCBS ?? BigDecimal.Zero;
        var soma = cbs + (PAliqIBSUF ?? BigDecimal.Zero) + (PAliqIBSMun ?? BigDecimal.Zero);
        var ente = tpEnteGov.Value.EnteEquivalente();
        if (ente == TipoEnteGovernamental.UNIAO) return ComAliquotas(soma, BigDecimal.Zero, BigDecimal.Zero, vBC);

        var cbsFinal = ArredondamentoUtils.ArredondarAliquotaPublicada(cbs - cbs * pTransferenciaCBS.MovePointLeft(2))!.Value;
        var recebedor = soma - cbsFinal;
        return ente == TipoEnteGovernamental.ESTADO
            ? ComAliquotas(cbsFinal, recebedor, BigDecimal.Zero, vBC)
            : ComAliquotas(cbsFinal, BigDecimal.Zero, recebedor, vBC);
    }

    private static TributacaoCompraGovernamentalDomain ComAliquotas(
        BigDecimal cbs, BigDecimal ibsUF, BigDecimal ibsMun, BigDecimal? vBC) => new()
        {
            PAliqCBS = cbs,
            VTribCBS = ValorPelaAliquota(vBC, cbs),
            PAliqIBSUF = ibsUF,
            VTribIBSUF = ValorPelaAliquota(vBC, ibsUF),
            PAliqIBSMun = ibsMun,
            VTribIBSMun = ValorPelaAliquota(vBC, ibsMun),
        };

    private static BigDecimal? ValorPelaAliquota(BigDecimal? vBC, BigDecimal aliquota) =>
        ArredondamentoUtils.ArredondarValorFiscal(vBC * aliquota.MovePointLeft(2));
}
