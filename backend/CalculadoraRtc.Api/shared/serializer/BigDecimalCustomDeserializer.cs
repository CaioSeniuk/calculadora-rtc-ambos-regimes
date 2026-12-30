using System.Buffers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.Shared.Serializer;

// Como o Jackson: aceita número ou texto, preserva todas as casas e lê texto vazio como nulo.
public sealed class BigDecimalCustomDeserializer : JsonConverter<BigDecimal?>
{
    public override BigDecimal? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var texto = reader.TokenType switch
        {
            JsonTokenType.Null => "",
            JsonTokenType.String => reader.GetString()!.Trim(),
            JsonTokenType.Number => Encoding.UTF8.GetString(
                reader.HasValueSequence ? reader.ValueSequence.ToArray() : reader.ValueSpan),
            _ => throw new JsonException($"Valor do tipo {reader.TokenType} inválido; esperado decimal."),
        };
        try
        {
            return texto.Length == 0 ? null : BigDecimal.Parse(texto);
        }
        catch (FormatException erro)
        {
            throw new JsonException("Decimal inválido; esperado um número como 200.00.", erro);
        }
    }

    public override void Write(Utf8JsonWriter writer, BigDecimal? value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value?.ToString());
}
