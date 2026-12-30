using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Agrupa a base de cálculo e a composição dos valores de IBS e CBS do item. Inclui o detalhamento por UF, município, CBS e grupos específicos de tributação regular ou compra governamental.</summary>
public record GrupoIBSCBSDomain
{
    /// <summary>Base de cálculo do IBS e CBS</summary>
    [JsonPropertyName("vBC")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBC { get; init; }

    /// <summary>Grupo de Informações do IBS para a UF</summary>
    [JsonPropertyName("gIBSUF")]
    public IBSUFDomain? GIBSUF { get; init; }

    /// <summary>Grupo de Informações do IBS para o município</summary>
    [JsonPropertyName("gIBSMun")]
    public IBSMunDomain? GIBSMun { get; init; }

    /// <summary>Valor do IBS</summary>
    [JsonPropertyName("vIBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBS { get; init; }

    /// <summary>Grupo de Informações da CBS</summary>
    [JsonPropertyName("gCBS")]
    public CBSDomain? GCBS { get; init; }

    /// <summary>Grupo de Informações da Tributação Regular</summary>
    [JsonPropertyName("gTribRegular")]
    public TributacaoRegularDomain? GTribRegular { get; init; }

    /// <summary>Grupo de informações da composição do valor do IBS e da CBS em compras governamentais</summary>
    [JsonPropertyName("gTribCompraGov")]
    public TributacaoCompraGovernamentalDomain? GTribCompraGov { get; init; }
}
