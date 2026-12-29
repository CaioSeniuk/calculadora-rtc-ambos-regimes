using System.Net;
using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

/// <summary>
/// 404 de rota inexistente e 405, com o corpo padrão do Spring que o Java devolve (deduzido do
/// fonte a926d5a e do Spring Framework 7, não observado em execução).
/// </summary>
public class ContratoRotaRecusadaTest(ApiComBanco factory) : IClassFixture<ApiComBanco>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task RotaInexistente_404ComProblemJson()
    {
        var resposta = await _client.GetAsync("/api/nao/existe");

        await Conferir(resposta, HttpStatusCode.NotFound, """
            {"type":"about:blank","title":"Not Found","status":404,
             "detail":"No static resource nao/existe.","instance":"/api/nao/existe"}
            """);
    }

    [Fact]
    public async Task MetodoNaoSuportado_405ComProblemJsonEAllow()
    {
        const string caminho = "/api/calculadora/observabilidade/simples-nacional/nao-assistido";

        var resposta = await _client.GetAsync(caminho);

        Assert.Equal(["POST"], resposta.Content.Headers.Allow);
        await Conferir(resposta, HttpStatusCode.MethodNotAllowed, $$"""
            {"type":"about:blank","title":"Method Not Allowed","status":405,
             "detail":"Method 'GET' is not supported.","instance":"{{caminho}}"}
            """);
    }

    [Theory]
    [InlineData("/api/calculadora/simples-nacional/atividades/00?data=2027-01-01")]
    [InlineData("/api/calculadora/observabilidade/simples-nacional/erros?codigo=NAO-EXISTE")]
    [InlineData("/nao-existe")] // fora do context path quem responde no Java é o Tomcat
    public async Task Demais404_continuamSemProblemJson(string caminho)
    {
        var resposta = await _client.GetAsync(caminho);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Empty(await resposta.Content.ReadAsStringAsync());
    }

    private static async Task Conferir(HttpResponseMessage resposta, HttpStatusCode status, string esperado)
    {
        Assert.Equal(status, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
        var corpo = await resposta.Content.ReadAsStringAsync();
        Assert.Equal(JsonNode.Parse(esperado)!.ToJsonString(), JsonNode.Parse(corpo)!.ToJsonString());
    }
}
