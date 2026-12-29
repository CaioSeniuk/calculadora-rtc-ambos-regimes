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
            .Where(campo => campo.Value![anotacao] is not null && !SemLugar(anotacao, schema.Key, campo.Key))
            .Select(campo => $"{schema.Key}.{campo.Key} = {campo.Value![anotacao]!.ToJsonString()}"))
        .Order(StringComparer.Ordinal);

    // Um campo que é $ref não tem onde guardar exemplo; ele volta a ser comparado assim que o
    // tipo (hoje os enums) for publicado dentro do próprio campo.
    private bool SemLugar(string anotacao, string schema, string campo) => anotacao == "example"
        && Schemas(contrato.Port).First(s => s.Key == schema).Value["properties"]![campo]!["$ref"] is not null;

    private IEnumerable<string> PorSchema(JsonObject documento) => Schemas(documento)
        .Where(schema => schema.Value["description"] is not null)
        .Select(schema => $"{schema.Key} = {schema.Value["description"]}")
        .Order(StringComparer.Ordinal);

    // Só os schemas do Java: enums, BigDecimal e ProblemDetail não entram nesta comparação.
    private IEnumerable<(string Key, JsonNode Value)> Schemas(JsonObject documento)
    {
        var port = contrato.Port["components"]!["schemas"]!.AsObject();
        var schemas = documento["components"]!["schemas"]!.AsObject();
        foreach (var nome in contrato.Java["components"]!["schemas"]!.AsObject().Select(s => s.Key))
        {
            if (nome == SchemaNaoPortado || nome == "ProblemDetail") continue;
            yield return (nome, schemas[nome] ?? port[NomeAntigo(nome)]!);
        }
    }

    // O nome deste schema é ajustado na etapa de respostas; até lá vale o do gerador.
    private static string NomeAntigo(string nome) => nome == "ResolucaoAliquotasNaoAssistido"
        ? "ResolucaoAliquotasDomainResolucaoAliquotasNaoAssistidoDomain"
        : nome;
}
