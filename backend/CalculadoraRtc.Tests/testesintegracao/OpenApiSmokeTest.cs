using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CalculadoraRtc.Tests.TestesIntegracao;

// Sem equivalente no Java: só prova que a API sobe e que o ambiente de integração funciona.
public class OpenApiSmokeTest(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task OpenApiDocumentIsServed()
    {
        // O documento OpenAPI só é publicado em Development.
        var client = factory.WithWebHostBuilder(host => host.UseEnvironment("Development")).CreateClient();

        var response = await client.GetAsync("/openapi/v1.json");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
