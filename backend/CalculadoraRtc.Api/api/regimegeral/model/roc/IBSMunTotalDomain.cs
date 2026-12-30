using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os totais do IBS de competência municipal, somando diferimento, devolução de tributos e valor apurado.</summary>
public record IBSMunTotalDomain
{
    /// <summary>Valor total do diferimento</summary>
    [JsonPropertyName("vDif")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDif { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total de devolução de tributos</summary>
    [JsonPropertyName("vDevTrib")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VDevTrib { get; init; } = BigDecimal.Zero;

    /// <summary>Valor total do IBS do Município</summary>
    [JsonPropertyName("vIBSMun")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMun { get; init; } = BigDecimal.Zero;

    /// <summary>Soma dos itens; sem o grupo em nenhum item, tudo zero. Exemplo: <c>IBSMunTotalDomain.Create(objetos)</c>.</summary>
    public static IBSMunTotalDomain Create(IReadOnlyList<ObjetoDomain> objetos) => new()
    {
        VDif = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GIBSMun?.GDif?.VDif),
        VDevTrib = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GIBSMun?.GDevTrib?.VDevTrib),
        VIBSMun = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.GIBSMun?.VIBSMun),
    };
}
