using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os totais de IBS do ROC, com desdobramento entre UF e município e somatório dos créditos presumidos.</summary>
public record IBSTotalDomain
{
    /// <summary>Grupo total do IBS da UF</summary>
    [JsonPropertyName("gIBSUF")]
    public IBSUFTotalDomain? GIBSUF { get; init; }

    /// <summary>Grupo total do IBS do Município</summary>
    [JsonPropertyName("gIBSMun")]
    public IBSMunTotalDomain? GIBSMun { get; init; }

    /// <summary>Valor total do IBS</summary>
    [JsonPropertyName("vIBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBS { get; init; }

    /// <summary>Valor total do crédito presumido</summary>
    [JsonPropertyName("vCredPres")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPres { get; init; }

    /// <summary>Valor total do crédito presumido em condição suspensiva</summary>
    [JsonPropertyName("vCredPresCondSus")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCredPresCondSus { get; init; }

    /// <summary>Soma dos itens; sem o grupo em nenhum item, tudo zero. Exemplo: <c>IBSTotalDomain.Create(objetos)</c>.</summary>
    public static IBSTotalDomain Create(IReadOnlyList<ObjetoDomain> objetos) => new()
    {
        GIBSUF = IBSUFTotalDomain.Create(objetos),
        GIBSMun = IBSMunTotalDomain.Create(objetos),
        VIBS = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.VIBS),
        VCredPres = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GCredPresOper?.GIBSCredPres?.VCredPres),
        VCredPresCondSus = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GCredPresOper?.GIBSCredPres?.VCredPresCondSus),
    };
}
