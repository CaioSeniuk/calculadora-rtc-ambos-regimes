using System.Net;
using System.Text.Json;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte de ValidacaoNomenclaturaSimplesTest.java, nas duas rotas e sobre o banco real.
public class ValidacaoNomenclaturaSimplesTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private readonly ClienteSimples _cliente = new(api.CreateClient());

    private static string Item(string codigo, string? nomenclatura) => $$"""
        {"numero":1,"cAtivSN":"01","cClassTrib":"{{codigo}}","baseCalculo":"500.00",
         "valorImpostoSeletivo":"0.00","pIBSSN":"1.25","pCBSSN":"2.75"{{(nomenclatura is null ? "" : "," + nomenclatura)}}
        }
        """;

    private const string SegundoItem = """
        {"numero":2,"cAtivSN":"01","cClassTrib":"000001","baseCalculo":"1000.00",
         "valorImpostoSeletivo":"0.00","pIBSSN":"1.25","pCBSSN":"2.75"}
        """;

    private static async Task<JsonElement> Ok(Task<RespostaJson> resposta) =>
        (await resposta).Status(HttpStatusCode.OK).Raiz;

    private Task<JsonElement> NaoAssistido(string primeiroItem) => Ok(_cliente.CalcularNaoAssistido($$"""
        {"id":"nomenclatura","versao":"3.0.0","data":"2027-03-15","tpDoc":"55","CRT":"1",
         "aliquotasEfetivas":{"fatorR":true,"impedimentoSublimite":false,
         "anexoI":{"pCBSSN":"1.1612","pIBSSN":"0.0129"} },"itens":[{{primeiroItem}},{{SegundoItem}}]}
        """));

    private Task<JsonElement> Classico(string primeiroItem) => Ok(_cliente.Calcular($$"""
        {"id":"nomenclatura","versao":"2.0.0","data":"2027-03-15","tpDoc":"55","CRT":"1",
         "itens":[{{primeiroItem}},{{SegundoItem}}]}
        """));

    private Task<JsonElement> Unico(string tpDoc, string primeiroItem) => Ok(_cliente.Calcular($$"""
        {"id":"nomenclatura","versao":"2.0.0","data":"2027-03-15","tpDoc":"{{tpDoc}}","CRT":"1",
         "itens":[{{primeiroItem}}]}
        """));

    private static JsonElement Primeiro(JsonElement corpo) => corpo.GetProperty("objetos")[0];

    private static string Estado(JsonElement corpo) => Primeiro(corpo).Texto("estadoItem");

    private static JsonElement Erro(JsonElement corpo) => Primeiro(corpo).GetProperty("erros")[0];

    private static string Erros(JsonElement corpo) =>
        Primeiro(corpo).TryGetProperty("erros", out var erros) ? erros.GetRawText() : "";

    private static string Total(JsonElement corpo, string campo) => corpo.GetProperty("total").Texto(campo);

    private static void FalhaDeItem(JsonElement corpo, string codigo, string ponteiro)
    {
        Assert.Equal("INCONSISTENCIA_ENTRADA", Estado(corpo));
        Assert.Equal((codigo, ponteiro), (Erro(corpo).Texto("code"), Erro(corpo).Texto("pointer")));
        Assert.Equal("CALCULADO", corpo.GetProperty("objetos")[1].Texto("estadoItem"));
        Assert.Equal(("1000.00", "1000.00"), (Total(corpo, "vRBSNtot"), Total(corpo, "vBC")));
    }

    [Fact]
    public async Task AusenciaObrigatoriaNcmNoNaoAssistido() =>
        FalhaDeItem(await NaoAssistido(Item("200003", null)), "VSN-042", "#/itens/0/ncm");

    [Fact]
    public async Task NcmInexistenteNoBancoRealNoNaoAssistido()
    {
        var corpo = await NaoAssistido(Item("200003", "\"ncm\":\"99999999\""));

        FalhaDeItem(corpo, "VSN-049", "#/itens/0/ncm");
        Assert.Contains("99999999", Erro(corpo).Texto("detail"));
    }

    [Theory]
    [InlineData("ncm", "1234567")]
    [InlineData("ncm", "123456789")]
    [InlineData("ncm", "1234ABCD")]
    [InlineData("ncm", "1234-678")]
    [InlineData("ncm", "1234 678")]
    [InlineData("ncm", "        ")]
    [InlineData("ncm", "１２３４５６７８")]
    [InlineData("nbs", "12345678")]
    [InlineData("nbs", "12345678x")]
    [InlineData("nbs", "12345 789")]
    [InlineData("nbs", "1234-6789")]
    [InlineData("nbs", "         ")]
    [InlineData("nbs", "１２３４５６７８９")]
    public async Task FormatoEstruturalEValidadoAntesDaExistenciaEImpedeCalculo(string campo, string valor) =>
        FalhaDeItem(await Classico(Item("000001", $"\"{campo}\":\"{valor}\"")), "VSN-051", $"#/itens/0/{campo}");

    [Fact]
    public async Task SemNomenclaturaCalcula() =>
        Assert.Equal("CALCULADO", Estado(await Classico(Item("000001", null))));

    [Fact]
    public async Task NomenclaturasSimultaneasNoClassico() => FalhaDeItem(
        await Classico(Item("200003", "\"ncm\":\"10062010\",\"nbs\":\"114051000\"")), "VSN-041", "#/itens/0/ncm");

    [Fact]
    public async Task NcmVigenteEAplicavelNoBancoRealCalculaNosDoisEndpoints()
    {
        var novo = await NaoAssistido(Item("200003", "\"ncm\":\"10062010\""));
        var classico = await Classico(Item("200003", "\"ncm\":\"10062010\""));

        foreach (var corpo in new[] { novo, classico })
        {
            Assert.Equal("CALCULADO", Estado(corpo));
            Assert.Equal("", Erros(corpo));
            Assert.Equal("1500.00", Total(corpo, "vRBSNtot"));
        }
        Assert.Equal("1500.00", Total(novo, "vBC"));
        Assert.False(classico.Tem("errors"));
    }

    [Fact]
    public async Task AliasMaiusculoNcmContinuaAceitoPorCompatibilidade()
    {
        var corpo = await Classico(Item("200003", "\"NCM\":\"10062010\""));

        Assert.Equal(("CALCULADO", ""), (Estado(corpo), Erros(corpo)));
    }

    [Theory]
    [InlineData("55")]
    [InlineData("65")]
    public async Task NcmZeroExatoEhEquivalenteAAusenciaQuandoPermitido(string tpDoc)
    {
        var ausente = await Unico(tpDoc, Item("200003", null));

        Assert.Equal("VSN-042", Erro(ausente).Texto("code"));
        Assert.Equal(Erros(ausente), Erros(await Unico(tpDoc, Item("200003", "\"ncm\":\"00\""))));
        Assert.Equal(Erros(ausente), Erros(await Unico(tpDoc, Item("200003", "\"ncm\":\"00000000\""))));
    }

    [Fact]
    public async Task NcmZeroNoNaoAssistidoEhEquivalenteAAusencia()
    {
        var ausente = await NaoAssistido(Item("000001", null));
        var zerado = await NaoAssistido(Item("000001", "\"ncm\":\"00000000\""));

        Assert.Equal("CALCULADO", Estado(ausente));
        Assert.Equal(Primeiro(ausente).GetRawText(), Primeiro(zerado).GetRawText());
        Assert.Equal(ausente.GetProperty("total").GetRawText(), zerado.GetProperty("total").GetRawText());
    }

    [Theory]
    [InlineData("55")]
    [InlineData("65")]
    public async Task NcmZeroEhNormalizadoAntesDaValidacaoDeNomenclaturaSimultanea(string tpDoc)
    {
        var nbsSozinho = await Unico(tpDoc, Item("200003", "\"nbs\":\"122012000\""));
        var comNcmZero = await Unico(tpDoc, Item("200003", "\"ncm\":\"00\",\"nbs\":\"122012000\""));

        Assert.Equal(Estado(nbsSozinho), Estado(comNcmZero));
        Assert.Equal(Erros(nbsSozinho), Erros(comNcmZero));
        Assert.DoesNotContain("VSN-041", Erros(comNcmZero));
    }

    [Fact]
    public async Task NcmZeroNaoEhAceitoPorDocumentoSemPermissao()
    {
        var corpo = await Unico("57", Item("200003", "\"ncm\":\"00\""));

        Assert.Equal(("INCONSISTENCIA_ENTRADA", "VSN-051"), (Estado(corpo), Erro(corpo).Texto("code")));
    }

    [Theory]
    [InlineData("000000000")]
    [InlineData(" 00 ")]
    public async Task ValoresNaoExatosNaoSaoNormalizados(string ncm)
    {
        var corpo = await Unico("55", Item("200003", $"\"ncm\":\"{ncm}\""));

        Assert.Equal("INCONSISTENCIA_ENTRADA", Estado(corpo));
        Assert.NotEqual("VSN-042", Erro(corpo).Texto("code"));
    }

    [Fact]
    public async Task NbsInformadoEmNfeEhIncompativelComDocumentoEApontaNbs() =>
        FalhaDeItem(await Classico(Item("000001", "\"nbs\":\"122012000\"")), "VSN-045", "#/itens/0/nbs");

    private static string ItemNfse(string cClassTrib, string nomenclatura) => $$"""
        {"numero":1,"cAtivSN":"07","cClassTrib":"{{cClassTrib}}","baseCalculo":"500.00",
         "valorImpostoSeletivo":"0.00","pIBSSN":"1.25","pCBSSN":"2.75",
         {{nomenclatura}},"tribISSQN":"1","tpRetISSQN":"1"}
        """;

    [Fact]
    public async Task NcmInformadoEmNfseEhIncompativelComDocumentoEApontaNcm()
    {
        var corpo = await Unico("91", ItemNfse("000001", "\"ncm\":\"10062010\""));

        Assert.Equal("INCONSISTENCIA_ENTRADA", Estado(corpo));
        Assert.Equal(("VSN-045", "#/itens/0/ncm"), (Erro(corpo).Texto("code"), Erro(corpo).Texto("pointer")));
    }

    [Fact]
    public async Task BaseNegativaENomenclaturasSimultaneas_apontamBaseAntesDoErroEstrutural()
    {
        var corpo = await Unico("55", """
            {"numero":1,"cAtivSN":"01","cClassTrib":"200003","baseCalculo":"-1.00",
             "valorImpostoSeletivo":"0.00","pIBSSN":"1.25","pCBSSN":"2.75","ncm":"10062010","nbs":"122012000"}
            """);
        var erros = Primeiro(corpo).GetProperty("erros");

        Assert.Equal("INCONSISTENCIA_ENTRADA", Estado(corpo));
        Assert.Equal(("VSN-002", "#/itens/0/baseCalculo"), (erros[0].Texto("code"), erros[0].Texto("pointer")));
        Assert.Equal(("VSN-041", "#/itens/0/ncm"), (erros[1].Texto("code"), erros[1].Texto("pointer")));
    }

    [Fact]
    public async Task NbsVigenteEAplicavelEmNfseCalculaNoBancoReal()
    {
        var corpo = await Unico("91", ItemNfse("200028", "\"nbs\":\"122012000\""));

        Assert.Equal(("CALCULADO", ""), (Estado(corpo), Erros(corpo)));
        Assert.Equal("500.00", Total(corpo, "vRBSNtot"));
    }

    [Fact]
    public async Task AliasMaiusculoNbsEmNfseProduzMesmoResultadoQueNomeCanonico()
    {
        var minusculo = await Unico("91", ItemNfse("200028", "\"nbs\":\"122012000\""));
        var maiusculo = await Unico("91", ItemNfse("200028", "\"NBS\":\"122012000\""));

        Assert.Equal("CALCULADO", Estado(minusculo));
        Assert.Equal(Primeiro(minusculo).GetRawText(), Primeiro(maiusculo).GetRawText());
        Assert.Equal(minusculo.GetProperty("total").GetRawText(), maiusculo.GetProperty("total").GetRawText());
    }
}
