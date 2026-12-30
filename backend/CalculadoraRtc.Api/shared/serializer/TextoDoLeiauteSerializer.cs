using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.Shared.Serializer;

/// <summary>Texto de saída que só pode sair no formato do leiaute, como nos serializers do Java.</summary>
public abstract class TextoDoLeiauteSerializer(string esperado, Func<string, bool> noFormato) : JsonConverter<string>
{
    public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.GetString();

    public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
    {
        if (!noFormato(value)) throw new JsonException($"Valor '{value}' inválido; esperado {esperado}.");
        writer.WriteStringValue(value);
    }

    protected static bool SoDigitos(string texto, int tamanho) =>
        texto.Length == tamanho && texto.All(char.IsAsciiDigit);
}

public sealed class StringTCSTSerializer()
    : TextoDoLeiauteSerializer("CST com 3 dígitos", texto => SoDigitos(texto, 3));

public sealed class StringTcClassTribSerializer()
    : TextoDoLeiauteSerializer("cClassTrib com 6 dígitos", texto => SoDigitos(texto, 6));

public sealed class StringUTribSerializer()
    : TextoDoLeiauteSerializer("uTrib com 1 a 6 caracteres", texto => texto.Length is >= 1 and <= 6);
