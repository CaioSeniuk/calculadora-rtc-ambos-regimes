using System.Text.Json;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.Shared.Serializer;

public sealed class BigDecimalTDec0302_04Serializer : JsonConverter<BigDecimal>
{
    public override BigDecimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        throw new NotSupportedException("BigDecimalTDec0302_04Serializer só serializa.");

    public override void Write(Utf8JsonWriter writer, BigDecimal value, JsonSerializerOptions options)
    {
        if (value.ValorSemEscala.Sign < 0)
            throw new ArgumentOutOfRangeException(
                nameof(value), value.ToString(), "Números negativos não são permitidos para TDec_0302_04");
        writer.WriteStringValue(ArredondamentoUtils.FormatarAliquota(value));
    }
}
