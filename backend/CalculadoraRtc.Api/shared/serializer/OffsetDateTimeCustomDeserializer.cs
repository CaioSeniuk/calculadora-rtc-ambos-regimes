using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace CalculadoraRtc.Api.Shared.Serializer;

// O padrão do .NET aceita data sem offset (assumindo o fuso da máquina) e frações; o Java recusa.
public sealed partial class OffsetDateTimeCustomDeserializer : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var texto = reader.GetString() ?? "";
        if (Formato().IsMatch(texto) && DateTimeOffset.TryParse(texto, CultureInfo.InvariantCulture, out var data))
            return data;
        throw new JsonException(
            $"Data [{texto}] inválida. Formato esperado: 'yyyy-MM-dd'T'HH:mm:ssXXX'. " +
            "Exemplo de valor: '2026-01-05T13:45:00-03:00 ou 2026-05-22T10:57:23Z'");
    }

    public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value
            .ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture)
            .Replace("+00:00", "Z"));

    [GeneratedRegex(@"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}:\d{2}([+-]\d{2}:\d{2}|Z)\z")]
    private static partial Regex Formato();
}
