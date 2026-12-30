using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os valores de estorno de crédito de IBS e CBS apurados no item ou no total do ROC.</summary>
public record EstornoCreditoDomain
{
    /// <summary>Valor do IBS a ser estornado</summary>
    [JsonPropertyName("vIBSEstCred")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSEstCred { get; init; }

    /// <summary>Valor da CBS a ser estornada</summary>
    [JsonPropertyName("vCBSEstCred")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSEstCred { get; init; }

    /// <summary>Nulo quando nenhum item tem estorno. Exemplo: <c>EstornoCreditoDomain.Create(objetos)</c>.</summary>
    public static EstornoCreditoDomain? Create(IReadOnlyList<ObjetoDomain> objetos) =>
        objetos.All(objeto => objeto.TribCalc?.IBSCBS?.GEstornoCred is null)
            ? null
            : new()
            {
                VIBSEstCred = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GEstornoCred?.VIBSEstCred),
                VCBSEstCred = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GEstornoCred?.VCBSEstCred),
            };
}
