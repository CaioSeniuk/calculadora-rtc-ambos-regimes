using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os totais de CBS do ROC, somando diferimento, devolução de tributos, valor da contribuição e créditos presumidos.</summary>
public record CBSTotalDomain
{
    /// <summary>Valor total do diferimento</summary>
    [JsonPropertyName("vDif")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDif { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total de devolução de tributos</summary>
    [JsonPropertyName("vDevTrib")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDevTrib { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total da CBS</summary>
    [JsonPropertyName("vCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total do crédito presumido</summary>
    [JsonPropertyName("vCredPres")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPres { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total do crédito presumido em condição suspensiva</summary>
    [JsonPropertyName("vCredPresCondSus")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPresCondSus { get; init; } = BigDecimal.Zero;

    /// <summary>Soma dos itens; sem o grupo em nenhum item, tudo zero. Exemplo: <c>CBSTotalDomain.Create(objetos)</c>.</summary>
    public static CBSTotalDomain Create(IReadOnlyList<ObjetoDomain> objetos) => new()
    {
        VDif = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GCBS?.GDif?.VDif),
        VDevTrib = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GCBS?.GDevTrib?.VDevTrib),
        VCBS = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GCBS?.VCBS),
        VCredPres = objetos.Somar(objeto => CreditoPresumido(objeto)?.VCredPres),
        VCredPresCondSus = objetos.Somar(objeto => CreditoPresumido(objeto)?.VCredPresCondSus),
    };

    // No Java o crédito presumido só é lido dos itens que têm o grupo da CBS.
    private static IBSCBSCreditoPresumidoDomain? CreditoPresumido(ObjetoDomain objeto) =>
        objeto.TribCalc?.IBSCBS is { GIBSCBS.GCBS: not null } tributo ? tributo.GCredPresOper?.GCBSCredPres : null;
}
