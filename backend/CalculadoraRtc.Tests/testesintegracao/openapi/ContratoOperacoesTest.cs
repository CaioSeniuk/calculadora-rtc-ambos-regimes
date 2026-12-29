using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoOperacoesTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    // Não portada de propósito: ver docs/diferencas-para-a-receita.md.
    private const string CaminhoNaoPortado = "/versao/status";
    private const string TagNaoPortada = "Versão da aplicação offline";

    public static TheoryData<string> Campos => new("tags", "operationId", "summary", "description");

    [Theory]
    [MemberData(nameof(Campos))]
    public void DeveDocumentarCadaOperacaoComoOJava(string campo)
    {
        Assert.Equal(PorOperacao(contrato.Java, campo), PorOperacao(contrato.Port, campo));
    }

    [Fact]
    public void DeveUsarOTituloEAVersaoDoDocumentoDoJava()
    {
        Assert.Equal(contrato.Java["info"]!.ToJsonString(), contrato.Port["info"]!.ToJsonString());
    }

    [Fact]
    public void DeveDescreverAsTagsComoOJava()
    {
        var esperadas = Tags(contrato.Java).Where(tag => !tag.StartsWith(TagNaoPortada, StringComparison.Ordinal));

        Assert.Equal(esperadas, Tags(contrato.Port));
    }

    private static IEnumerable<string> Tags(JsonObject documento) => documento["tags"]!.AsArray()
        .Select(tag => $"{tag!["name"]}: {tag["description"]}")
        .Order(StringComparer.Ordinal);

    private static IEnumerable<string> PorOperacao(JsonObject documento, string campo) =>
        documento["paths"]!.AsObject()
            .Where(caminho => caminho.Key != CaminhoNaoPortado)
            .SelectMany(caminho => caminho.Value!.AsObject()
                .Select(operacao => $"{operacao.Key} {caminho.Key} = {operacao.Value![campo]?.ToJsonString()}"))
            .Order(StringComparer.Ordinal);
}
