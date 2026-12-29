using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ContratoParametrosTest(ContratoOpenApi contrato) : IClassFixture<ContratoOpenApi>
{
    [Fact]
    public void DeveDeclararOsMesmosParametrosDoJava() =>
        Assert.Equal(Parametros(contrato.Java), Parametros(contrato.Port));

    private static IEnumerable<string> Parametros(JsonObject documento) => ContratoOpenApi.Operacoes(documento)
        .SelectMany(operacao => (operacao.Corpo["parameters"]?.AsArray() ?? [])
            .Select(parametro => $"{operacao.Rota} {Resumo(parametro!.AsObject())}"))
        .Order(StringComparer.Ordinal);

    // "required": false e a ausência dele dizem o mesmo.
    private static string Resumo(JsonObject parametro)
    {
        var obrigatorio = parametro["required"]?.GetValue<bool>() ?? false;
        return $"{parametro["name"]} in={parametro["in"]} required={obrigatorio} " +
            $"schema={ContratoOpenApi.Canonico(parametro["schema"])} " +
            $"example={ContratoOpenApi.Canonico(parametro["example"])} {parametro["description"]}";
    }
}
