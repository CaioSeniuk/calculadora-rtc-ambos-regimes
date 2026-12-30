using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a apuração do Imposto Seletivo do item, com classificação tributária, base de cálculo, alíquotas, quantidade tributável, valor devido e memória de cálculo.</summary>
public record ImpostoSeletivoDomain
{
    /// <summary>Código de Situação Tributária do Imposto Seletivo</summary>
    [JsonPropertyName("CSTIS")]
    [JsonConverter(typeof(StringTCSTSerializer))]
    public string? CSTIS { get; init; }

    /// <summary>Código de Classificação Tributária do Imposto Seletivo</summary>
    [JsonPropertyName("cClassTribIS")]
    [JsonConverter(typeof(StringTcClassTribSerializer))]
    public string? CClassTribIS { get; init; }

    /// <summary>Valor da Base de Cálculo do Imposto Seletivo</summary>
    [JsonPropertyName("vBCIS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBCIS { get; init; }

    /// <summary>Alíquota do Imposto Seletivo</summary>
    [JsonPropertyName("pIS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PIS { get; init; }

    /// <summary>Alíquota específica por unidade de medida apropriada - Depreciado (a ser removido na próxima versão), utilizar adRemIS</summary>
    [JsonPropertyName("pISEspec")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PISEspec { get; init; }

    /// <summary>Alíquota específica por unidade de medida apropriada</summary>
    [JsonPropertyName("adRemIS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemIS { get; init; }

    /// <summary>Unidade de Medida Tributável</summary>
    [JsonPropertyName("uTrib")]
    [JsonConverter(typeof(StringUTribSerializer))]
    public string? UTrib { get; init; }

    /// <summary>Quantidade Tributável</summary>
    [JsonPropertyName("qTrib")]
    [JsonConverter(typeof(BigDecimalTDec1104OpRTCSerializer))]
    public BigDecimal? QTrib { get; init; }

    /// <summary>Valor do Imposto Seletivo</summary>
    [JsonPropertyName("vIS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIS { get; init; }

    /// <summary>Memória de Cálculo</summary>
    [JsonPropertyName("memoriaCalculo")]
    public string? MemoriaCalculo { get; init; }
}
