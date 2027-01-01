using System.Net;
using System.Text;
using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ExemplosDeRequisicaoTest(ContratoOpenApi contrato, ApiComBanco api)
    : IClassFixture<ContratoOpenApi>, IClassFixture<ApiComBanco>
{
    // O erro de item vem com HTTP 200: olhar só o status deixou passar um exemplo com VSN-050.
    [Fact]
    public async Task TodoExemploDoDocumentoDeveCalcularSemErro()
    {
        using var cliente = api.CreateClient();
        var exemplos = Exemplos(contrato.Port).ToList();

        Assert.NotEmpty(exemplos);
        foreach (var (caminho, nome, corpo) in exemplos)
        {
            using var conteudo = new StringContent(corpo.ToJsonString(), Encoding.UTF8, "application/json");
            using var resposta = await cliente.PostAsync($"/api{caminho}", conteudo);
            var texto = await resposta.Content.ReadAsStringAsync();

            Assert.True(resposta.StatusCode == HttpStatusCode.OK, $"{nome}: esperado 200, veio {texto}");
            var erros = Erros(JsonNode.Parse(texto)).ToList();
            Assert.True(erros.Count == 0, $"{nome}: esperado nenhum erro, veio {string.Join(", ", erros)}");
        }
    }

    private static IEnumerable<(string Caminho, string Nome, JsonNode Corpo)> Exemplos(JsonObject documento) =>
        from caminho in documento["paths"]!.AsObject()
        from operacao in caminho.Value!.AsObject()
        from exemplo in operacao.Value!["requestBody"]?["content"]?["application/json"]?["examples"]?.AsObject() ?? []
        select (caminho.Key, exemplo.Key, exemplo.Value!["value"]!);

    private static IEnumerable<string> Erros(JsonNode? no) => no switch
    {
        JsonObject objeto => objeto.SelectMany(campo => campo is { Key: "erros", Value: JsonArray erros }
            ? erros.Select(erro => erro!.ToJsonString())
            : Erros(campo.Value)),
        JsonArray lista => lista.SelectMany(Erros),
        _ => [],
    };
}
