using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Reúne a apuração monofásica do item, incluindo cenários padrão, sujeitos à retenção, retidos anteriormente, diferimento e totais monofásicos de IBS/CBS.</summary>
public record MonofasiaDomain
{
    /// <summary>Grupo de informações da Tributação Monofásica Padrão</summary>
    [JsonPropertyName("gMonoPadrao")]
    public MonofasiaPadraoDomain? GMonoPadrao { get; init; }

    /// <summary>Grupo de informações da Tributação Monofásica Sujeita à Retenção</summary>
    [JsonPropertyName("gMonoReten")]
    public MonofasiaRetencaoDomain? GMonoReten { get; init; }

    /// <summary>Grupo de informações da Tributação Monofásica Retida Anteriormente</summary>
    [JsonPropertyName("gMonoRet")]
    public MonofasiaRetidoAnteriormenteDomain? GMonoRet { get; init; }

    /// <summary>Grupo de informações do Diferimento da Tributação Monofásica</summary>
    [JsonPropertyName("gMonoDif")]
    public MonofasiaDiferimentoDomain? GMonoDif { get; init; }

    /// <summary>Total de IBS monofásico</summary>
    [JsonPropertyName("vTotIBSMonoItem")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTotIBSMonoItem { get; init; } = BigDecimal.Zero;

    /// <summary>Total de CBS monofásica</summary>
    [JsonPropertyName("vTotCBSMonoItem")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VTotCBSMonoItem { get; init; } = BigDecimal.Zero;
}
