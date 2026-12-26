using System.Net;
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
    }
}
