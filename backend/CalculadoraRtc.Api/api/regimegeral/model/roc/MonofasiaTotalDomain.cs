using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida os totais da tributação monofásica do ROC, separados entre incidência padrão, sujeita à retenção e retida anteriormente.</summary>
public record MonofasiaTotalDomain
{
    /// <summary>Total do IBS monofásico</summary>
    [JsonPropertyName("vIBSMono")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMono { get; init; } = BigDecimal.Zero;

    /// <summary>Total da CBS monofásica</summary>
    [JsonPropertyName("vCBSMono")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMono { get; init; } = BigDecimal.Zero;

    /// <summary>Total do IBS monofásico sujeito a retenção</summary>
    [JsonPropertyName("vIBSMonoReten")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMonoReten { get; init; } = BigDecimal.Zero;

    /// <summary>Total da CBS monofásica sujeita a retenção</summary>
    [JsonPropertyName("vCBSMonoReten")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMonoReten { get; init; } = BigDecimal.Zero;

    /// <summary>Total do IBS monofásico retido anteriormente</summary>
    [JsonPropertyName("vIBSMonoRet")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMonoRet { get; init; } = BigDecimal.Zero;

    /// <summary>Total da CBS monofásica retida anteriormente</summary>
    [JsonPropertyName("vCBSMonoRet")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMonoRet { get; init; } = BigDecimal.Zero;

    /// <summary>Soma dos itens; sem o grupo em nenhum item, tudo zero. Exemplo: <c>MonofasiaTotalDomain.Create(objetos)</c>.</summary>
    public static MonofasiaTotalDomain Create(IReadOnlyList<ObjetoDomain> objetos) => new()
    {
        VIBSMono = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoPadrao?.VIBSMono),
        VCBSMono = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoPadrao?.VCBSMono),
        VIBSMonoReten = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoReten?.VIBSMonoReten),
        VCBSMonoReten = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoReten?.VCBSMonoReten),
        VIBSMonoRet = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoRet?.VIBSMonoRet),
        VCBSMonoRet = objetos.Somar(objeto => objeto.TribCalc?.IBSCBS?.GIBSCBSMono?.GMonoRet?.VCBSMonoRet),
    };
}
