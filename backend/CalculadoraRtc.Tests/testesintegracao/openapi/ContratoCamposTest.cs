using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoCamposTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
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
        SchemasDoJava(documento).SelectMany(schema => (schema.Value["properties"]?.AsObject() ?? [])
            .Where(campo => campo.Value![anotacao] is not null)
            .Select(campo => $"{schema.Key}.{campo.Key} = {campo.Value![anotacao]!.ToJsonString()}"))
        .Order(StringComparer.Ordinal);

    private IEnumerable<string> PorSchema(JsonObject documento) => SchemasDoJava(documento)
        .Where(schema => schema.Value["description"] is not null)
        .Select(schema => $"{schema.Key} = {schema.Value["description"]}")
        .Order(StringComparer.Ordinal);

    // Só os schemas do Java. O ProblemDetail entra porque lá não tem descrição nem exemplo: um comentário XML
    // novo no port vazaria para o documento sem nenhum outro teste acusar.
    private IEnumerable<(string Key, JsonNode Value)> SchemasDoJava(JsonObject documento) =>
        ContratoOpenApi.Schemas(contrato.Java)
            .Select(schema => schema.Key)
            .Except([ContratoOpenApi.SchemaNaoPortado])
            .Select(nome => (nome, ContratoOpenApi.Schemas(documento)[nome]!));
}
