using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoRespostasTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    private const string Problema =
        """{"application/problem+json":{"schema":{"$ref":"#/components/schemas/ProblemDetail"}}}""";

    [Fact]
    public void DeveDocumentarAsRespostasDoContrato() =>
        Assert.Equal(Respostas(contrato.Java, Corrigir), Respostas(contrato.Port, (_, _, conteudo) => conteudo));

    [Fact]
    public void DeveDocumentarOsCorposDeRequisicaoDoJava() =>
        Assert.Equal(Requisicoes(contrato.Java), Requisicoes(contrato.Port));

    private static List<string> Respostas(JsonObject documento, Func<string, string, JsonNode?, JsonNode?> ajuste) =>
    [
        .. from operacao in ContratoOpenApi.Operacoes(documento)
           from resposta in operacao.Corpo["responses"]!.AsObject()
           let conteudo = ajuste(operacao.Rota, resposta.Key, resposta.Value!["content"])
           orderby operacao.Rota, resposta.Key
           select $"{operacao.Rota} {resposta.Key} {resposta.Value!["description"]} " +
               ContratoOpenApi.Canonico(conteudo),
    ];

    private static IEnumerable<string> Requisicoes(JsonObject documento) => ContratoOpenApi.Operacoes(documento)
        .Where(operacao => operacao.Corpo["requestBody"] is not null)
        .Select(operacao => $"{operacao.Rota} {ContratoOpenApi.Canonico(operacao.Corpo["requestBody"])}")
        .Order(StringComparer.Ordinal);

    // Os erros do documento do Java que o port não copia: ver docs/diferencas-para-a-receita.md.
    private static JsonNode? Corrigir(string rota, string status, JsonNode? conteudo) => status switch
    {
        "404" => null,
        "400" when rota.Contains("/atividades", StringComparison.Ordinal) => JsonNode.Parse(Problema),
        _ => conteudo,
    };
}
