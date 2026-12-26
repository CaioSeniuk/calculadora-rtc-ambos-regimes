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
        Assert.Equal("string", schemas.GetProperty("BigDecimal").GetProperty("type").GetString());
    }
}
