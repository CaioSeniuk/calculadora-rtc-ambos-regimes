using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using static CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional.OperacaoNaoAssistida;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte de SimplesNacionalNaoAssistidoControllerTest.java: regime, validações da operação e contrato.
public partial class SimplesNacionalNaoAssistidoControllerTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private readonly ClienteSimples _cliente = new(api.CreateClient());

    private static Dictionary<string, object?> ItemNfse07() =>
        Item(("cAtivSN", "07"), ("tribISSQN", "1"), ("tpRetISSQN", "1"));

    private static Dictionary<string, object?> Comercio() => ItemCrt(1, "01", "000001", "1000.00");

    private Task<RespostaNaoAssistida> NfsePadrao(string cAtivSN, params (string, object?)[] camposIss) =>
        _cliente.Enviar(Nfse("3", "1", "1", Linha(), Item([("cAtivSN", cAtivSN), .. camposIss])));

    [Theory]
    [InlineData("1", null, "SN_PLENO")]
    [InlineData("2", null, "SN_SUBLIMITE")]
    [InlineData("1", "1", "SOMENTE_RECEITA")]
    [InlineData("2", "1", "SOMENTE_RECEITA")]
    [InlineData("3", "2", "PENDENTE")]
    public async Task Tabela32_combinacoesQueLevamAUmRegime(string crt, string? tpRegime, string regime)
    {
        var resposta = await _cliente.Enviar(Crt("55", crt, tpRegime, Linha(), Comercio()));

        Assert.Equal(regime, resposta.Raiz.GetProperty("oper").Texto("regimeApuracao"));
        Assert.Equal(crt, resposta.Raiz.GetProperty("oper").Texto("CRT"));
    }

    [Theory]
    [InlineData("1", "2", "VSN-018")]
    [InlineData("2", "2", "VSN-018")]
    [InlineData("3", null, "VSN-019")]
    [InlineData("3", "1", "VSN-018")]
    [InlineData("4", null, "VSN-019")]
    [InlineData("4", "1", "VSN-018")]
    [InlineData("4", "2", "VSN-018")]
    [InlineData(null, null, "VSN-016")]
    [InlineData("5", null, "VSN-016")]
    [InlineData("1", "3", "VSN-017")]
    public async Task Tabela32_erros(string? crt, string? tpRegime, string codigo)
    {
        var resposta = await _cliente.Enviar(
            Crt("55", crt, tpRegime, Linha(), Comercio()), HttpStatusCode.UnprocessableEntity);

        Assert.Equal([codigo], resposta.CodigosErro);
    }

    [Fact]
    public async Task Tabela32_crt4_mensagemNoVocabularioRecebido()
    {
        var resposta = await _cliente.Enviar(
            Crt("55", "4", null, Linha(), Comercio()), HttpStatusCode.UnprocessableEntity);

        Assert.Equal("#/CRT", resposta.Erro().Texto("pointer"));
        Assert.Contains("MEI (CRT=4)", resposta.Erro().Texto("detail"));
    }

    [Theory]
    [InlineData("3", "1", "SN_PLENO")]
    [InlineData("3", "2", "SN_SUBLIMITE")]
    [InlineData("3", "3", "SOMENTE_RECEITA")]
    [InlineData("4", "1", "PENDENTE")]
    [InlineData("4", "2", "PENDENTE_SUBLIMITE")]
    [InlineData("4", "3", "SOMENTE_RECEITA")]
    public async Task Tabela33_combinacoesQueLevamAUmRegime(string opSimpNac, string regAp, string regime)
    {
        var oper = (await _cliente.Enviar(Nfse(opSimpNac, regAp, "1", Linha(), ItemNfse07()))).Raiz.GetProperty("oper");

        Assert.Equal((regime, opSimpNac, regAp, "1"), (oper.Texto("regimeApuracao"), oper.Texto("opSimpNac"),
            oper.Texto("regApIBSCBSSN"), oper.Texto("regApTribSN")));
    }

    [Theory]
    [InlineData("1", null, null, "VSN-019")]
    [InlineData("2", null, null, "VSN-019")]
    [InlineData("1", "1", null, "VSN-031")]
    [InlineData("2", "2", null, "VSN-031")]
    [InlineData("1", "3", null, "VSN-031")]
    [InlineData("3", null, "1", "VSN-031")]
    [InlineData("4", null, "1", "VSN-031")]
    [InlineData("3", "4", "1", "VSN-031")]
    [InlineData("3", "1", null, "VSN-032")]
    [InlineData("4", "1", null, "VSN-032")]
    [InlineData("1", null, "1", "VSN-032")]
    [InlineData("3", "1", "4", "VSN-032")]
    [InlineData(null, "1", "1", "VSN-030")]
    [InlineData("5", "1", "1", "VSN-030")]
    public async Task Tabela33_erros(string? opSimpNac, string? regAp, string? regApTrib, string codigo)
    {
        var resposta = await _cliente.Enviar(
            Nfse(opSimpNac, regAp, regApTrib, Linha(), ItemNfse07()), HttpStatusCode.UnprocessableEntity);

        Assert.Equal([codigo], resposta.CodigosErro);
    }

    [Fact]
    public async Task Vsn033_campoDeRegimeDoOutroVocabulario()
    {
        var nfseComCrt = Nfse("3", "1", "1", Linha(), Item(("cAtivSN", "07")));
        nfseComCrt["CRT"] = "1";
        var nfeComOpSimpNac = Crt("55", "1", null, Linha(), Comercio());
        nfeComOpSimpNac["opSimpNac"] = "3";
        nfeComOpSimpNac["regApTribSN"] = "1";

        var nfse = await _cliente.Enviar(nfseComCrt, HttpStatusCode.UnprocessableEntity);
        var nfe = await _cliente.Enviar(nfeComOpSimpNac, HttpStatusCode.UnprocessableEntity);

        Assert.Equal(["VSN-033"], nfse.CodigosErro);
        Assert.Equal("#/CRT", nfse.Erro().Texto("pointer"));
        Assert.Equal(["VSN-033", "VSN-033"], nfe.CodigosErro);
    }

    [Fact]
    public async Task SomenteReceita_nfe_naoCalcula_semAliquotasEfetivas_nemCAtivSN()
    {
        var resposta = await _cliente.Enviar(Crt("55", "1", "1", null,
            ItemCrt(1, null, "000001", "1000.00"), ItemCrt(2, "01", "410001", "500.00")));

        Assert.Equal("SOMENTE_RECEITA", resposta.Raiz.GetProperty("oper").Texto("regimeApuracao"));
        Assert.False(resposta.Raiz.Tem("resolucaoAliquotas"));
        Assert.Equal("NAO_CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal(("1000.00", "1"), (resposta.Trib().Texto("vRBSNitem"), resposta.Trib().Texto("tpRBSN")));
        Assert.False(resposta.Trib().Tem("vBC"));
        Assert.Equal("0.00", resposta.Trib(1).Texto("vRBSNitem"));
        Assert.Equal("1000.00", resposta.Raiz.GetProperty("total").Texto("vRBSNtot"));
        Assert.False(resposta.Raiz.GetProperty("total").Tem("vCBSSNtot"));
    }

    [Fact]
    public async Task SomenteReceita_nfse_semCamposDoIss_eCClassTribObrigatorio()
    {
        var resposta = await _cliente.Enviar(Nfse("4", "3", "1", null, Item(("cAtivSN", "07"))));
        var semCClassTrib = await _cliente.Enviar(
            Nfse("3", "3", "1", null, Mapa(("numero", 1), ("baseCalculo", "10.00"))));

        Assert.Equal("NAO_CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal("INCONSISTENCIA_ENTRADA", semCClassTrib.Objeto().Texto("estadoItem"));
        Assert.Equal("VSN-020", semCClassTrib.ErroDoItem().Texto("code"));
    }

    [Fact]
    public async Task Vsn039_aliquotasEfetivasAusente()
    {
        var resposta = await _cliente.Enviar(
            Nfse("3", "1", "1", null, ItemNfse07()), HttpStatusCode.UnprocessableEntity);

        Assert.Equal(["VSN-039"], resposta.CodigosErro);
        Assert.Equal("#/aliquotasEfetivas", resposta.Erro().Texto("pointer"));
    }

    [Fact]
    public async Task Vsn034_nfseComMaisDeUmItem()
    {
        var operacao = Nfse("3", "1", "1", Linha(), Item(("cAtivSN", "07")));
        operacao["itens"] = new[] { Item(("cAtivSN", "07")), Item(("numero", 2), ("cAtivSN", "07")) };

        var resposta = await _cliente.Enviar(operacao, HttpStatusCode.UnprocessableEntity);

        Assert.Equal(["VSN-034"], resposta.CodigosErro);
    }

    [Fact]
    public async Task ItemNuloNaLista_viraErroDoItem()
    {
        var operacao = Crt("55", "1", null, Linha());
        operacao["itens"] = new object?[] { null };

        var resposta = await _cliente.Enviar(operacao);

        Assert.Equal("INCONSISTENCIA_ENTRADA", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal("1", resposta.Objeto().Texto("nObj"));
    }

    [Fact]
    public async Task Saida_cabecalhoDoNaoAssistido_eCAtivSNNormalizado()
    {
        var resposta = await NfsePadrao("7", ("tribISSQN", "1"), ("tpRetISSQN", "1"));

        Assert.Equal("true", resposta.Bloco.GetProperty("fatorR").GetRawText());
        Assert.Equal("false", resposta.Bloco.GetProperty("indSublimite").GetRawText());
        Assert.False(resposta.Bloco.Tem("niContribuinte"));
        Assert.False(resposta.Bloco.Tem("nsu"));
        Assert.Equal("07", resposta.Resolucao().Texto("cAtivSN"));
        Assert.Equal("CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal(["oper", "resolucaoAliquotas", "objetos", "total"],
            resposta.Raiz.EnumerateObject().Select(campo => campo.Name));
    }

    [Fact]
    public async Task ItemNaoImplementado_listadoNaResolucao()
    {
        var resposta = await _cliente.Enviar(Crt("55", "1", null, Linha(), ItemCrt(1, "01", "620001", "100.00")));

        Assert.Equal("NAO_IMPLEMENTADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal("ITEM_NAO_IMPLEMENTADO", resposta.Resolucao().Texto("motivo"));
    }

    [Fact]
    public async Task CAtivSNDesconhecido_naoCalculado()
    {
        var resposta = await _cliente.Enviar(Crt("55", "1", null, Linha(), ItemCrt(1, "77", "000001", "100.00")));

        Assert.Equal("NAO_CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal("ATIVIDADE_DESCONHECIDA", resposta.Resolucao().Texto("motivo"));
        Assert.Equal(JsonValueKind.Null, resposta.Resolucao().GetProperty("regraAliquota").ValueKind);
    }

    [Fact]
    public async Task OpenApi_documentaONaoAssistido_eMarcaOClassicoComoObsoleto()
    {
        var client = api.WithWebHostBuilder(host => host.UseEnvironment("Development")).CreateClient();
        var documento = JsonDocument.Parse(await client.GetStringAsync("/openapi/v1.json")).RootElement;
        var caminhos = documento.GetProperty("paths");
        const string Classico = "/calculadora/observabilidade/simples-nacional";

        var naoAssistido = caminhos.GetProperty(Classico + "/nao-assistido").GetProperty("post");
        var classico = caminhos.GetProperty(Classico).GetProperty("post");

        Assert.False(naoAssistido.TryGetProperty("deprecated", out var obsoleto) && obsoleto.GetBoolean());
        Assert.True(classico.GetProperty("deprecated").GetBoolean());
        Assert.Contains("nao-assistido", classico.Texto("description"));
        var esquemas = documento.GetProperty("components").GetProperty("schemas").EnumerateObject()
            .Select(esquema => esquema.Name).ToList();
        Assert.Contains("AliquotasEfetivasInput", esquemas);
        var item = documento.GetProperty("components").GetProperty("schemas")
            .GetProperty("ItemSimplesUnificadoInput").GetProperty("properties");
        Assert.False(item.TryGetProperty("NCM", out _) || item.TryGetProperty("NBS", out _));
        Assert.Contains(esquemas, nome => nome.Contains("ResolucaoAliquotasNaoAssistido"));
    }

    [Fact]
    public async Task CatalogoDeErros_incluiOsCodigosNovos()
    {
        for (var numero = 30; numero <= 40; numero++)
        {
            var codigo = $"VSN-0{numero}";
            var corpo = (await _cliente.Obter($"/erros?codigo={codigo}")).Status(HttpStatusCode.OK).Raiz;

            Assert.Equal(codigo, corpo.Texto("codigo"));
            Assert.NotEqual("", corpo.Texto("titulo"));
        }
    }
}
