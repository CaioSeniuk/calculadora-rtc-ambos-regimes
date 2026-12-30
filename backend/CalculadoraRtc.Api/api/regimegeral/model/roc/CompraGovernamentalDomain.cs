using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Descreve os parâmetros de compra governamental da operação, como ente público, redutor de alíquota e tipo de operação.</summary>
public record CompraGovernamentalDomain
{
    [JsonPropertyName("tpEnteGov")]
    [JsonConverter(typeof(CodigoEnumConverter<TipoEnteGovernamental>))]
    public TipoEnteGovernamental? TpEnteGov { get; init; }

    /// <summary>Percentual de redução de alíquota em compra governamental</summary>
    [JsonPropertyName("pRedutor")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PRedutor { get; init; } = BigDecimal.Zero;

    [JsonPropertyName("tpOperGov")]
    [JsonConverter(typeof(CodigoEnumConverter<TipoOperacaoGovernamental>))]
    public TipoOperacaoGovernamental? TpOperGov { get; init; }
}
