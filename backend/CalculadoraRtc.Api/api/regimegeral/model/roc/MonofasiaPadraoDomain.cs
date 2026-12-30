using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a tributação monofásica padrão do item, com quantidade tributável, alíquotas ad rem e valores de IBS e CBS.</summary>
public record MonofasiaPadraoDomain
{
    /// <summary>Quantidade tributada na monofasia</summary>
    [JsonPropertyName("qBCMono")]
    [JsonConverter(typeof(BigDecimalTDec1104OpRTCSerializer))]
    public BigDecimal? QBCMono { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem do IBS</summary>
    [JsonPropertyName("adRemIBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemIBS { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem da CBS</summary>
    [JsonPropertyName("adRemCBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do IBS monofásico</summary>
    [JsonPropertyName("vIBSMono")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMono { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da CBS monofásica</summary>
    [JsonPropertyName("vCBSMono")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMono { get; init; } = BigDecimal.Zero;

    // Como no Java: o município é ignorado e, sem o IBS estadual, não há grupo nem com CBS.
    /// <summary>Grupo do item. Exemplo: <c>MonofasiaPadraoDomain.Create(cbs, ibsEstadual)</c>.</summary>
    public static MonofasiaPadraoDomain? Create(CbsIbsOutput? cbs, CbsIbsOutput? ibsEstadual)
    {
        if (ibsEstadual?.GrupoMonofasia?.TributoMonofasico is not { } ibs) return null;

        var grupo = new MonofasiaPadraoDomain
        {
            QBCMono = ibs.Quantidade,
            AdRemIBS = ibs.AliquotaAdRem,
            VIBSMono = ibs.Valor,
        };
        return cbs?.GrupoMonofasia?.TributoMonofasico is not { } daCbs ? grupo : grupo with
        {
            AdRemCBS = daCbs.AliquotaAdRem,
            VCBSMono = daCbs.Valor,
        };
    }
}
