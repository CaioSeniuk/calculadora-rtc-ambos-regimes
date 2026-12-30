using System.Text.Json;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Serializer;

public sealed class BigDecimalTextoIntegralSerializer : JsonConverter<BigDecimal>
{
    public override BigDecimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException("BigDecimalTextoIntegralSerializer só serializa.");

    public override void Write(Utf8JsonWriter writer, BigDecimal value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
