using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

// IS repassado da entrada, sem recálculo.</summary>
public record ImpostoSeletivoSimplesDomain(
    BigDecimal Valor)
{
    /// <summary>Valor do Imposto Seletivo</summary>
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal Valor { get; init; } = Valor;
}
