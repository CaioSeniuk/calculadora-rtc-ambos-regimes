using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace CalculadoraRtc.Tests.TestesIntegracao;

public class OpenApiSmokeTest(ApiComBanco factory) : IClassFixture<ApiComBanco>
{
    [Fact]
    public async Task OpenApiDocumentIsServed()
    {
        // O documento OpenAPI só é publicado em Development.
        var client = factory.WithWebHostBuilder(host => host.UseEnvironment("Development")).CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var schemas = JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement
            .GetProperty("components").GetProperty("schemas");
        var item = schemas.GetProperty("ItemSimplesInput").GetProperty("properties");
        Assert.Equal("string", item.GetProperty("baseCalculo").GetProperty("type").GetString());
        Assert.False(item.TryGetProperty("NCM", out _));
        Assert.False(item.TryGetProperty("NBS", out _));
        var total = schemas.GetProperty("TotalSimplesDomain").GetProperty("properties");
        Assert.Equal("string", total.GetProperty("vBC").GetProperty("type").GetString());
    }

    [Fact]
    public async Task ServidorMaisCaminhoDoDocumentoRespondem()
    {
        var client = factory.WithWebHostBuilder(host => host.UseEnvironment("Development")).CreateClient();
        var documento = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json")).RootElement;
        var servidor = documento.GetProperty("servers")[0].GetProperty("url").GetString()!.TrimEnd('/');
        const string caminho = "/calculadora/observabilidade/simples-nacional/erros";
        Assert.True(documento.GetProperty("paths").TryGetProperty(caminho, out _));

        var resposta = await client.GetAsync($"{servidor}{caminho}?codigo=VSN-001");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}
