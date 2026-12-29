using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

// Descrições e exemplos dos campos ficam no ContratoCamposTest; os dos itens de lista contam como forma.
public class ContratoSchemasTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    [Fact]
    public void DeveTerOsMesmosSchemasDoJava() =>
        Assert.Equal(Nomes(contrato.Java), Nomes(contrato.Port));

    [Fact]
    public void DeveDeclararOsSchemasComoOJava() =>
        Assert.Equal(Formas(ComErroComoTrafega(contrato.Java), Corrigir), Formas(contrato.Port, no => no));

    // O Java declara "properties", que não trafega: errors e timestamp saem na raiz do corpo.
    private static JsonObject ComErroComoTrafega(JsonObject java)
    {
        var copia = java.DeepClone().AsObject();
        var campos = ContratoOpenApi.Schemas(copia)["ProblemDetail"]!["properties"]!.AsObject();
        campos.Remove("properties");
        campos["errors"] = JsonNode.Parse("""{"type":"array","items":{"$ref":"#/components/schemas/ErroDetalhe"}}""");
        campos["timestamp"] = JsonNode.Parse("""{"type":"string","format":"date-time"}""");
        return copia;
    }

    private static IEnumerable<string> Nomes(JsonObject documento) => ContratoOpenApi.Schemas(documento)
        .Select(schema => schema.Key)
        .Except([ContratoOpenApi.SchemaNaoPortado])
        .Order(StringComparer.Ordinal);

    // Uma linha por propriedade, para a falha apontar o campo.
    private static List<string> Formas(JsonObject documento, Func<JsonNode, JsonNode> ajuste)
    {
        var linhas = new List<string>();
        foreach (var nome in Nomes(documento))
        {
            var schema = ContratoOpenApi.Schemas(documento)[nome]!.DeepClone().AsObject();
            var propriedades = schema["properties"]?.AsObject() ?? [];
            schema.Remove("properties");
            linhas.Add($"{nome} {Forma(schema, ajuste)}");
            linhas.AddRange(propriedades
                .OrderBy(par => par.Key, StringComparer.Ordinal)
                .Select(par => $"{nome}.{par.Key} {Forma(par.Value!, ajuste)}"));
        }
        return linhas;
    }

    private static string Forma(JsonNode schema, Func<JsonNode, JsonNode> ajuste)
    {
        var copia = schema.DeepClone().AsObject();
        copia.Remove("description");
        copia.Remove("example");
        return ContratoOpenApi.Canonico(ajuste(copia));
    }

    // Os erros do documento do Java que o port não copia: ver docs/diferencas-para-a-receita.md.
    private static JsonNode Corrigir(JsonNode no)
    {
        var schema = no.AsObject();
        if (schema["type"] is not JsonValue tipo)
            return schema;
        // Decimais trafegam como texto.
        if (tipo.GetValue<string>() == "number")
            schema["type"] = "string";
        // "type": "null" junto de "$ref" não aceita valor nenhum.
        if (tipo.GetValue<string>() != "null" || schema["$ref"] is not { } referencia)
            return schema;
        return new JsonObject
        {
            ["oneOf"] = new JsonArray(new JsonObject { ["type"] = "null" }, new JsonObject { ["$ref"] = referencia.DeepClone() }),
        };
    }
}
