using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

// Descrições e exemplos ficam fora: aqui se compara só a forma dos schemas.
public class ContratoSchemasTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    // Não portado, como a rota que o usa; o ProblemDetail entra com as respostas de erro.
    private static readonly string[] ForaDaComparacao = ["VersaoOfflineDomain", "ProblemDetail"];

    [Fact]
    public void DeveTerOsMesmosSchemasDoJava() =>
        Assert.Equal(Nomes(contrato.Java), Nomes(contrato.Port));

    [Fact]
    public void DeveDeclararOsSchemasComoOJava() =>
        Assert.Equal(Formas(contrato.Java, Corrigir), Formas(contrato.Port, no => no));

    private static IEnumerable<string> Nomes(JsonObject documento) => Schemas(documento)
        .Select(schema => schema.Key)
        .Except(ForaDaComparacao)
        .Order(StringComparer.Ordinal);

    private static JsonObject Schemas(JsonObject documento) =>
        documento["components"]!["schemas"]!.AsObject();

    // Uma linha por propriedade, para a falha apontar o campo.
    private static List<string> Formas(JsonObject documento, Func<JsonNode, JsonNode> ajuste)
    {
        var linhas = new List<string>();
        foreach (var nome in Nomes(documento))
        {
            var schema = Schemas(documento)[nome]!.DeepClone().AsObject();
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
        var items = copia["items"]?.AsObject();
        items?.Remove("description");
        items?.Remove("example");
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
