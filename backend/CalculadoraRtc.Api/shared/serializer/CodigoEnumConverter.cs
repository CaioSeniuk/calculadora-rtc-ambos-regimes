using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.Shared.Serializer;

/// <summary>Enum que trafega pelo código numérico. Exemplo: <c>[JsonConverter(typeof(CodigoEnumConverter&lt;TipoEnteGovernamental&gt;))]</c>.</summary>
public sealed class CodigoEnumConverter<T> : JsonConverter<T> where T : struct, Enum
{
    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var codigo = 0;
        var lido = reader.TokenType == JsonTokenType.Number
            ? reader.TryGetInt32(out codigo)
            : reader.TokenType == JsonTokenType.String && int.TryParse(
                reader.GetString(), NumberStyles.None, CultureInfo.InvariantCulture, out codigo);
        var valor = (T)Enum.ToObject(typeof(T), codigo);
        return lido && Enum.IsDefined(valor)
            ? valor
            : throw new JsonException($"Código inválido para {typeof(T).Name}; esperado um dos códigos do leiaute.");
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteNumberValue(Convert.ToInt32(value, CultureInfo.InvariantCulture));
}
