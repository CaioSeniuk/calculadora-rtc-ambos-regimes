using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoCamposTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    // Não portado de propósito: ver docs/diferencas-para-a-receita.md.
    private const string SchemaNaoPortado = "VersaoOfflineDomain";

    // Só descrição e exemplo: a forma do tipo tem teste próprio.
    [Theory]
    [InlineData("description")]
    [InlineData("example")]
    public void DeveDocumentarCadaCampoComoOJava(string anotacao)
    {
        Assert.Equal(PorCampo(contrato.Java, anotacao), PorCampo(contrato.Port, anotacao));
    }

    [Fact]
    public void DeveDescreverCadaSchemaComoOJava()
    {
        Assert.Equal(PorSchema(contrato.Java), PorSchema(contrato.Port));
    }

    private IEnumerable<string> PorCampo(JsonObject documento, string anotacao) =>
        Schemas(documento).SelectMany(schema => (schema.Value["properties"]?.AsObject() ?? [])
            .Where(campo => campo.Value![anotacao] is not null)
            .Select(campo => $"{schema.Key}.{campo.Key} = {campo.Value![anotacao]!.ToJsonString()}"))
        .Order(StringComparer.Ordinal);

    private IEnumerable<string> PorSchema(JsonObject documento) => Schemas(documento)
        .Where(schema => schema.Value["description"] is not null)
        .Select(schema => $"{schema.Key} = {schema.Value["description"]}")
        .Order(StringComparer.Ordinal);

    // Só os schemas do Java; o ProblemDetail não tem descrições nem exemplos a comparar.
    private IEnumerable<(string Key, JsonNode Value)> Schemas(JsonObject documento)
    {
        var schemas = documento["components"]!["schemas"]!.AsObject();
        foreach (var nome in contrato.Java["components"]!["schemas"]!.AsObject().Select(s => s.Key))
        {
            if (nome == SchemaNaoPortado || nome == "ProblemDetail") continue;
            yield return (nome, schemas[nome]!);
        }
    }
}
