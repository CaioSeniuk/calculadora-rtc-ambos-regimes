using System.Net;
using System.Text;
using System.Text.Json;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Domain.Service.Exceptions;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao;

public record SondaInput(string? Nome, DateTimeOffset? DhEmi, DateOnly? Data, EstadoItemSimplesEnum? Estado);

// Exercita o encanamento HTTP sem depender dos controllers de produção.
[ApiController]
[Route("sonda")]
public class SondaController : ControllerBase
{
    [HttpPost]
    public SondaInput Ecoar(SondaInput input) => input;

    [HttpGet("422")]
    public void ErrosDeCalculo() =>
        throw new ErrosCalculoException([new ErroDetalhe(null, "Título", "VSN-024", null, "Detalhe")]);

    [HttpGet("500")]
    public void ErroInesperado() => throw new InvalidOperationException("falhou");
}

public class ApiHttpTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private readonly HttpClient _client = api.CreateClient();

    private async Task<(HttpResponseMessage Resposta, JsonElement Corpo)> Enviar(string json)
    {
        var resposta = await _client.PostAsync("/api/sonda", new StringContent(json, Encoding.UTF8, "application/json"));
        return (resposta, await Ler(resposta));
    }

    private static async Task<JsonElement> Ler(HttpResponseMessage resposta) =>
        JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement;

    [Theory]
    [InlineData("2027-03-15T10:00:00-03:00")]
    [InlineData("2027-03-15T10:00:00Z")]
    public async Task Json_ignoraCampoDesconhecidoECaixaErrada_eOmiteNulos(string data)
    {
        var (resposta, corpo) = await Enviar($$"""{"dhEmi":"{{data}}","NOME":"x","outro":1}""");

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        Assert.Equal($$"""{"dhEmi":"{{data}}"}""", corpo.GetRawText());
    }

    [Fact]
    public async Task Enum_entraESaiPeloNome()
    {
        var (_, corpo) = await Enviar("""{"estado":"NAO_CALCULADO"}""");

        Assert.Equal("""{"estado":"NAO_CALCULADO"}""", corpo.GetRawText());
    }

    [Theory]
    [InlineData("{")]
    [InlineData("")]
    [InlineData("""{"dhEmi":"2027-03-15T10:00:00"}""")]
    [InlineData("""{"dhEmi":"2027-03-15T10:00:00.123-03:00"}""")]
    [InlineData("""{"data":"15/03/2027"}""")]
    public async Task CorpoIlegivel_da400ComoNoJava(string json)
    {
        var (resposta, corpo) = await Enviar(json);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType!.MediaType);
        Assert.Equal("http://localhost/errors/mensagem-incompreensivel", corpo.GetProperty("type").GetString());
        Assert.Equal("Mensagem incompreensível", corpo.GetProperty("title").GetString());
        Assert.Equal("/api/sonda", corpo.GetProperty("instance").GetString());
        Assert.EndsWith("Z", corpo.GetProperty("timestamp").GetString());
        Assert.Equal("Estrutura e/ou dados informados em formato não reconhecido.",
            corpo.GetProperty("detail").GetString());
        Assert.False(corpo.TryGetProperty("traceId", out _));
        Assert.False(corpo.TryGetProperty("errors", out _));
    }

    [Fact]
    public async Task ErrosDeCalculo_da422ComErrorsSemCamposNulos()
    {
        var resposta = await _client.GetAsync("/api/sonda/422");
        var corpo = await Ler(resposta);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, resposta.StatusCode);
        Assert.Equal("about:blank", corpo.GetProperty("type").GetString());
        Assert.Equal("O cálculo contém 1 erro(s).", corpo.GetProperty("detail").GetString());
        Assert.Equal("""[{"title":"Título","code":"VSN-024","detail":"Detalhe"}]""",
            JsonSerializer.Serialize(corpo.GetProperty("errors"), new JsonSerializerOptions
            {
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            }));
    }

    [Fact]
    public async Task ExcecaoNaoPrevista_da500()
    {
        var resposta = await _client.GetAsync("/api/sonda/500");
        var corpo = await Ler(resposta);

        Assert.Equal(HttpStatusCode.InternalServerError, resposta.StatusCode);
        Assert.Equal("Erro de sistema não previsto", corpo.GetProperty("title").GetString());
        Assert.Equal("falhou", corpo.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task SemOPrefixoApi_da404() =>
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/sonda/422")).StatusCode);

    [Theory]
    [InlineData("NCM", "NBS")]
    [InlineData("NBS", "NCM")]
    public void CadaServicoDeAnexo_usaOSeuRepositorio(string nome, string outro)
    {
        var linha = api.Banco.Consultar(
            $"SELECT a.{nome}A_CLTR_ID || '|' || a.{nome}A_INICIO_VIGENCIA FROM {nome}_APLICAVEL a " +
            $"WHERE NOT EXISTS (SELECT 1 FROM {outro}_APLICAVEL o WHERE o.{outro}A_CLTR_ID = a.{nome}A_CLTR_ID) LIMIT 1")[0]
            .Split('|');
        AplicavelService service = nome == "NCM"
            ? api.Services.GetRequiredService<NcmAplicavelService>()
            : api.Services.GetRequiredService<NbsAplicavelService>();

        var erro = Record.Exception(() => service.Criticar("000000000", long.Parse(linha[0]), "200044",
            DateOnly.ParseExact(linha[1], "yyyy-MM-dd"), "CBS e IBS"));

        Assert.IsAssignableFrom<ValidacaoException>(erro);
    }

    [Fact]
    public void ValidacaoNomenclatura_resolvePelaInjecao() =>
        Assert.NotNull(api.Services.GetRequiredService<ValidacaoNomenclaturaService>());

    [Fact]
    public void SemBanco_aApiNaoSobeECitaGerarBanco()
    {
        using var semBanco = new WebApplicationFactory<Program>().WithWebHostBuilder(
            host => host.UseSetting(InjecaoDependencias.ChaveArquivoBanco, "nao-existe.db"));

        var erro = Assert.ThrowsAny<Exception>(() => semBanco.CreateClient());

        Assert.Contains("gerar-banco", erro.ToString());
    }
}
