namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoRotasTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    [Fact]
    public void DeveDocumentarAsMesmasRotasDoJava() =>
        Assert.Equal(Rotas(contrato.Java), Rotas(contrato.Port));

    private static IEnumerable<string> Rotas(System.Text.Json.Nodes.JsonObject documento) =>
        ContratoOpenApi.Operacoes(documento).Select(operacao => operacao.Rota).Order(StringComparer.Ordinal);
}
