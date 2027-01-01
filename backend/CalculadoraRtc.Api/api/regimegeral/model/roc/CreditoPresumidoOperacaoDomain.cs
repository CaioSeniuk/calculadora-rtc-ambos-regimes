using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Detalha o crédito presumido gerado na operação, com base de cálculo, código de classificação e desdobramento entre IBS e CBS.</summary>
public record CreditoPresumidoOperacaoDomain
{
    /// <summary>Valor da Base de Cálculo do Crédito Presumido da Operação</summary>
    [JsonPropertyName("vBCCredPres")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBCCredPres { get; init; }

    /// <summary>Código de Classificação do Crédito Presumido</summary>
    [JsonPropertyName("cCredPres")]
    public int? CCredPres { get; init; }

    /// <summary>Grupo de Informações do Crédito Presumido referente ao IBS</summary>
    [JsonPropertyName("gIBSCredPres")]
    public IBSCBSCreditoPresumidoDomain? GIBSCredPres { get; init; }

    /// <summary>Grupo de Informações do Crédito Presumido referente a CBS</summary>
    [JsonPropertyName("gCBSCredPres")]
    public IBSCBSCreditoPresumidoDomain? GCBSCredPres { get; init; }
}
