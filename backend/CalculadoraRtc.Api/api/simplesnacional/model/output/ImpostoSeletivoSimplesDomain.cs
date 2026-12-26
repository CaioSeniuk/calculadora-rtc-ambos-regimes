using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>IS repassado da entrada, sem recálculo.</summary>
public record ImpostoSeletivoSimplesDomain(
    [property: JsonConverter(typeof(BigDecimalTDec1302Serializer))] BigDecimal Valor);
