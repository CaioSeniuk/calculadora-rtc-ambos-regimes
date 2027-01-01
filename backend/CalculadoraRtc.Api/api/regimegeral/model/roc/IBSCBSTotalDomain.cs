using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os totais de IBS e CBS do ROC. Agrega a base de cálculo total e os grupos totais de IBS, CBS, monofasia e estorno de crédito.</summary>
public record IBSCBSTotalDomain
{
    /// <summary>Valor total da BC do IBS e da CBS</summary>
    [JsonPropertyName("vBCIBSCBS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBCIBSCBS { get; init; }

    /// <summary>Grupo total do IBS</summary>
    [JsonPropertyName("gIBS")]
    public IBSTotalDomain? GIBS { get; init; }

    /// <summary>Grupo total da CBS</summary>
    [JsonPropertyName("gCBS")]
    public CBSTotalDomain? GCBS { get; init; }

    /// <summary>Grupo total da Monofasia</summary>
    [JsonPropertyName("gMono")]
    public MonofasiaTotalDomain? GMono { get; init; }

    /// <summary>Grupo total do Estorno de Crédito</summary>
    [JsonPropertyName("gEstornoCred")]
    public EstornoCreditoDomain? GEstornoCred { get; init; }

    /// <summary>Nulo quando a operação não tem itens. Exemplo: <c>IBSCBSTotalDomain.Create(objetos)</c>.</summary>
    public static IBSCBSTotalDomain? Create(IReadOnlyList<ObjetoDomain> objetos) => objetos.Count == 0 ? null : new()
    {
        VBCIBSCBS = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBS?.VBC),
        GIBS = IBSTotalDomain.Create(objetos),
        GCBS = CBSTotalDomain.Create(objetos),
        GMono = MonofasiaTotalDomain.Create(objetos),
        GEstornoCred = EstornoCreditoDomain.Create(objetos),
    };
}
