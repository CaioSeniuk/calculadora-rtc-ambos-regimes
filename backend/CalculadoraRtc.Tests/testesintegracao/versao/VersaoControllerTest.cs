using System.Net;
using System.Net.Http.Json;
using CalculadoraRtc.Api.Versao.Dto;
using CalculadoraRtc.Api.Versao.Service;
using Microsoft.AspNetCore.Hosting;

namespace CalculadoraRtc.Tests.TestesIntegracao.Versao;

public class VersaoControllerTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private const string Endpoint = "/api/versao";

    private readonly HttpClient _client = api
        .WithWebHostBuilder(builder => builder.UseSetting(VersaoService.ChaveAmbiente, "testes"))
        .CreateClient();

    [Fact]
    public async Task DeveInformarAsVersoesDaInstalacao()
    {
        var resposta = await _client.GetAsync(Endpoint);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var versao = (await resposta.Content.ReadFromJsonAsync<VersaoDomain>())!;
        Assert.Equal("0.1.0", versao.VersaoApp);
        Assert.Equal([versao.VersaoApp], resposta.Headers.GetValues("X-CALC-APP-VERSION"));
        Assert.Equal([versao.VersaoDb], resposta.Headers.GetValues("X-CALC-DB-VERSION"));
        Assert.NotEmpty(versao.VersaoDb);
        Assert.NotEmpty(versao.DescricaoVersaoDb);
        Assert.Matches(@"^\d{4}-\d{2}-\d{2}$", versao.DataVersaoDb);
        Assert.Equal("calculadora-pro.db", versao.ArquivoDb);
        Assert.Equal("testes", versao.Ambiente);
    }

    [Fact]
    public async Task NaoDeveExporOComparadorDeStatusForaDoPerfilOffline() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"{Endpoint}/status")).StatusCode);
}
