using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Detalha a tributação regular do item, com códigos tributários, alíquotas efetivas e valores de IBS da UF, IBS do município e CBS.</summary>
public record TributacaoRegularDomain
{
    /// <summary>Código de Situação Tributária do IBS e CBS</summary>
    [JsonPropertyName("CSTReg")]
    [JsonConverter(typeof(StringTCSTSerializer))]
    public string? CSTReg { get; init; }

    /// <summary>Código de Classificação Tributária do IBS e CBS</summary>
    [JsonPropertyName("cClassTribReg")]
    [JsonConverter(typeof(StringTcClassTribSerializer))]
    public string? CClassTribReg { get; init; }

    /// <summary>Valor da alíquota do IBS da UF</summary>
    [JsonPropertyName("pAliqEfetRegIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqEfetRegIBSUF { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo do IBS da UF</summary>
    [JsonPropertyName("vTribRegIBSUF")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribRegIBSUF { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da alíquota do IBS do Município</summary>
    [JsonPropertyName("pAliqEfetRegIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqEfetRegIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo do IBS do Município</summary>
    [JsonPropertyName("vTribRegIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribRegIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da alíquota da CBS</summary>
    [JsonPropertyName("pAliqEfetRegCBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PAliqEfetRegCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do Tributo da CBS</summary>
    [JsonPropertyName("vTribRegCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTribRegCBS { get; init; } = BigDecimal.Zero;
}
