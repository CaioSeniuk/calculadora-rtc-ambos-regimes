using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a tributação monofásica já retida anteriormente, com base em quantidade, alíquotas ad rem e valores considerados de IBS e CBS.</summary>
public record MonofasiaRetidoAnteriormenteDomain
{
    /// <summary>Quantidade tributada retida anteriormente</summary>
    [JsonPropertyName("qBCMonoRet")]
    [JsonConverter(typeof(BigDecimalTDec1104OpRTCSerializer))]
    public BigDecimal? QBCMonoRet { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem do IBS retido anteriormente</summary>
    [JsonPropertyName("adRemIBSRet")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemIBSRet { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do IBS retido anteriormente</summary>
    [JsonPropertyName("vIBSMonoRet")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMonoRet { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem da CBS retida anteriormente</summary>
    [JsonPropertyName("adRemCBSRet")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemCBSRet { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da CBS retida anteriormente</summary>
    [JsonPropertyName("vCBSMonoRet")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMonoRet { get; init; } = BigDecimal.Zero;

    // Como no Java: o município é ignorado e, sem o IBS estadual, não há grupo nem com CBS.
    /// <summary>Grupo do item. Exemplo: <c>MonofasiaRetidoAnteriormenteDomain.Create(cbs, ibsEstadual)</c>.</summary>
    public static MonofasiaRetidoAnteriormenteDomain? Create(CbsIbsOutput? cbs, CbsIbsOutput? ibsEstadual)
    {
        if (ibsEstadual?.GrupoMonofasia?.TributoRetido is not { } ibs) return null;

        var grupo = new MonofasiaRetidoAnteriormenteDomain
        {
            QBCMonoRet = ibs.Quantidade,
            AdRemIBSRet = ibs.AliquotaAdRem,
            VIBSMonoRet = ibs.Valor,
        };
        return cbs?.GrupoMonofasia?.TributoRetido is not { } daCbs ? grupo : grupo with
        {
            AdRemCBSRet = daCbs.AliquotaAdRem,
            VCBSMonoRet = daCbs.Valor,
        };
    }
}
