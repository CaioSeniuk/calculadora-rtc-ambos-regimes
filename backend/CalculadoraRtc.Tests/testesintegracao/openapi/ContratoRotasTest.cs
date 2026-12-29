using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoRotasTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    // Não portada de propósito: ver docs/diferencas-para-a-receita.md.
    private const string RotaNaoPortada = "GET /versao/status";

    [Fact]
    public void DeveDocumentarAsMesmasRotasDoJava()
    {
        var esperadas = Rotas(contrato.Java).Where(rota => rota != RotaNaoPortada);

        Assert.Equal(esperadas, Rotas(contrato.Port));
    }

    private static IEnumerable<string> Rotas(JsonObject documento) => documento["paths"]!.AsObject()
        .SelectMany(caminho => caminho.Value!.AsObject()
            .Select(operacao => $"{operacao.Key.ToUpperInvariant()} {caminho.Key}"))
        .Order(StringComparer.Ordinal);
}
