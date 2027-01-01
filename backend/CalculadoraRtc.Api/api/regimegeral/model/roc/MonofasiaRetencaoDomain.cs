using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa a tributação monofásica sujeita à retenção, com base em quantidade, alíquotas ad rem retidas e valores correspondentes de IBS e CBS.</summary>
public record MonofasiaRetencaoDomain
{
    /// <summary>Quantidade tributada sujeita à retenção na monofasia</summary>
    [JsonPropertyName("qBCMonoReten")]
    [JsonConverter(typeof(BigDecimalTDec1104OpRTCSerializer))]
    public BigDecimal? QBCMonoReten { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem do IBS sujeito a retenção</summary>
    [JsonPropertyName("adRemIBSReten")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemIBSReten { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do IBS monofásico sujeito a retenção</summary>
    [JsonPropertyName("vIBSMonoReten")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMonoReten { get; init; } = BigDecimal.Zero;

    /// <summary>Alíquota ad rem da CBS sujeita a retenção</summary>
    [JsonPropertyName("adRemCBSReten")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? AdRemCBSReten { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da CBS monofásica sujeita a retenção</summary>
    [JsonPropertyName("vCBSMonoReten")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMonoReten { get; init; } = BigDecimal.Zero;

    // Como no Java: o município é ignorado e, sem o IBS estadual, não há grupo nem com CBS.
    /// <summary>Grupo do item. Exemplo: <c>MonofasiaRetencaoDomain.Create(cbs, ibsEstadual)</c>.</summary>
    public static MonofasiaRetencaoDomain? Create(CbsIbsOutput? cbs, CbsIbsOutput? ibsEstadual)
    {
        if (ibsEstadual?.GrupoMonofasia?.TributoSujeitoRetencao is not { } ibs) return null;

        var grupo = new MonofasiaRetencaoDomain
        {
            QBCMonoReten = ibs.Quantidade,
            AdRemIBSReten = ibs.AliquotaAdRem,
            VIBSMonoReten = ibs.Valor,
        };
        return cbs?.GrupoMonofasia?.TributoSujeitoRetencao is not { } daCbs ? grupo : grupo with
        {
            AdRemCBSReten = daCbs.AliquotaAdRem,
            VCBSMonoReten = daCbs.Valor,
        };
    }
}
