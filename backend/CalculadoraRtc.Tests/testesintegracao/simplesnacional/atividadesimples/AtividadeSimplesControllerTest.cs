using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional.AtividadeSimples;

// Porte de AtividadeSimplesControllerTest.java.
public class AtividadeSimplesControllerTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private const string Endpoint = "/api/calculadora/simples-nacional/atividades";
    private const string Data = "data=2027-01-01";

    private readonly HttpClient _cliente = api.CreateClient();

    private async Task<JsonElement> Obter(string caminho, HttpStatusCode status = HttpStatusCode.OK)
    {
        var resposta = await _cliente.GetAsync(Endpoint + caminho);
        Assert.Equal(status, resposta.StatusCode);
        return JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement.Clone();
    }

    private static string Texto(JsonElement atividade, string campo) => atividade.GetProperty(campo).GetRawText();

    // "indice.campo=json", ex.: 8.anexosFaltantes=["III"]
    private static void Conferir(JsonElement atividades, params string[] esperados) =>
        Assert.All(esperados, esperado =>
        {
            var partes = esperado.Split(['.', '='], 3);
            var atividade = atividades[int.Parse(partes[0])];
            Assert.Equal($"{partes[1]}={partes[2]}", $"{partes[1]}={Texto(atividade, partes[1])}");
        });

    [Theory]
    [InlineData("?")]
    [InlineData("/09?")]
    public async Task RespostaDeSucesso_temOsHeadersDeVersao(string caminho)
    {
        var resposta = await _cliente.GetAsync($"{Endpoint}{caminho}{Data}");

        Assert.True(resposta.Headers.Contains("X-CALC-APP-VERSION"));
        Assert.True(resposta.Headers.Contains("X-CALC-DB-VERSION"));
    }

    [Fact]
    public async Task DeveListarAsQuinzeAtividadesSemFiltro()
    {
        var atividades = await Obter($"?{Data}");

        Assert.Equal(15, atividades.GetArrayLength());
        Conferir(atividades,
            "0.codigo=\"01\"", "0.ordem=1", "0.anexoSemFatorR=\"I\"", "0.anexoComFatorR=null",
            "0.sujeitaFatorR=false", "0.rotuloAnexo=\"I\"", "0.rotuloCurtoAnexo=\"I\"", "0.disponivel=true",
            "0.anexosFaltantes=[]", "0.modoFatorR=\"NAO_APLICAVEL\"",
            "1.rotuloAnexo=\"I, menos ICMS\"", "1.rotuloCurtoAnexo=\"I\"",
            "8.codigo=\"09\"", "8.disponivel=true", "8.anexosFaltantes=[]", "8.modoFatorR=\"OPCIONAL\"",
            "13.codigo=\"14\"", "13.ordem=14",
            "14.codigo=\"90\"", "14.anexoSemFatorR=null", "14.anexoComFatorR=null", "14.sujeitaFatorR=false",
            "14.disponivel=true", "14.anexosFaltantes=[]", "14.modoFatorR=\"NAO_APLICAVEL\"");
    }

    [Fact]
    public async Task FiltroDeAnexosIeV() => Conferir(await Obter($"?{Data}&anexos=I,V"),
        "1.codigo=\"02\"", "1.disponivel=true", "1.anexosFaltantes=[]", "1.modoFatorR=\"NAO_APLICAVEL\"",
        "8.disponivel=true", "8.anexosFaltantes=[\"III\"]", "8.modoFatorR=\"INDISPONIVEL\"",
        "4.codigo=\"05\"", "4.disponivel=false", "4.anexosFaltantes=[\"III\"]", "4.modoFatorR=\"NAO_APLICAVEL\"");

    [Fact]
    public async Task AceitaParametroAnexosRepetido() => Conferir(await Obter($"?{Data}&anexos=III&anexos=V"),
        "8.disponivel=true", "8.anexosFaltantes=[]", "8.modoFatorR=\"OPCIONAL\"");

    [Fact]
    public async Task SoOAnexoIII_fatorRObrigatorio() => Conferir(await Obter($"?{Data}&anexos=III"),
        "8.disponivel=true", "8.anexosFaltantes=[\"V\"]", "8.modoFatorR=\"OBRIGATORIO\"");

    [Fact]
    public async Task AnexosVazioEhNenhumConfigurado() => Conferir(await Obter($"?{Data}&anexos="),
        "8.disponivel=false", "8.anexosFaltantes=[\"III\",\"V\"]", "8.modoFatorR=\"INDISPONIVEL\"",
        "14.disponivel=true", "14.anexosFaltantes=[]", "14.modoFatorR=\"NAO_APLICAVEL\"");

    [Fact]
    public async Task SemTpDoc_devolveOsDocumentosSemAdmissivelNoDocumento()
    {
        var atividades = await Obter($"?{Data}");

        Conferir(atividades,
            "0.tpDocsAdmissiveis=[\"55\",\"65\"]", "0.disponivel=true",
            "4.tpDocsAdmissiveis=[\"57\",\"63\",\"67\",\"93\"]", "5.tpDocsAdmissiveis=[\"62\"]",
            "8.tpDocsAdmissiveis=[\"91\"]",
            "14.tpDocsAdmissiveis=[\"55\",\"57\",\"62\",\"63\",\"65\",\"67\",\"91\",\"93\"]");
        Assert.All(atividades.EnumerateArray(), atividade =>
        {
            Assert.False(atividade.TryGetProperty("admissivelNoDocumento", out _));
            Assert.False(atividade.TryGetProperty("compativelComClassTrib", out _));
        });
    }

    [Fact]
    public async Task TpDoc55_admissibilidadeConformeAWhitelist() => Conferir(await Obter($"?{Data}&tpDoc=55"),
        "0.admissivelNoDocumento=true", "0.disponivel=true",
        "4.admissivelNoDocumento=false", "4.disponivel=false", "4.anexosFaltantes=[]",
        "8.admissivelNoDocumento=false", "8.disponivel=false",
        "12.codigo=\"13\"", "12.admissivelNoDocumento=false", "12.disponivel=false",
        "14.admissivelNoDocumento=true", "14.disponivel=true");

    [Fact]
    public async Task TpDoc91_vinculadasANfeNfceFicamInadmissiveis() => Conferir(await Obter($"?{Data}&tpDoc=91"),
        "0.admissivelNoDocumento=false", "0.disponivel=false", "0.anexosFaltantes=[]",
        "0.modoFatorR=\"NAO_APLICAVEL\"", "3.admissivelNoDocumento=false", "3.disponivel=false",
        "4.admissivelNoDocumento=false", "6.admissivelNoDocumento=true", "6.disponivel=true",
        "11.admissivelNoDocumento=true", "12.admissivelNoDocumento=true",
        "14.admissivelNoDocumento=true", "14.disponivel=true", "14.modoFatorR=\"NAO_APLICAVEL\"");

    [Fact]
    public async Task TpDocNaoHabilitadoParaOCalculo_nenhumaAtividadeAdmissivel()
    {
        var atividades = await Obter($"?{Data}&tpDoc=97");

        Assert.Equal(15, atividades.GetArrayLength());
        Assert.All(atividades.EnumerateArray(), atividade =>
        {
            Assert.Equal("false", Texto(atividade, "admissivelNoDocumento"));
            Assert.Equal("false", Texto(atividade, "disponivel"));
        });
    }

    [Fact]
    public async Task DocumentoEAnexos_marcaOsDoisMotivos() => Conferir(await Obter($"?{Data}&anexos=II&tpDoc=91"),
        "0.admissivelNoDocumento=false", "0.anexosFaltantes=[\"I\"]", "0.disponivel=false",
        "12.admissivelNoDocumento=true");

    [Fact]
    public async Task BuscaPorCodigo_recebeOMesmoTratamentoDeTpDoc()
    {
        var em91 = await Obter($"/01?{Data}&tpDoc=91");
        var em55 = await Obter($"/01?{Data}&tpDoc=55");
        var semTpDoc = await Obter($"/05?{Data}");

        Assert.Equal("false", Texto(em91, "admissivelNoDocumento"));
        Assert.Equal("false", Texto(em91, "disponivel"));
        Assert.Equal("[\"55\",\"65\"]", Texto(em91, "tpDocsAdmissiveis"));
        Assert.Equal("true", Texto(em55, "admissivelNoDocumento"));
        Assert.Equal("true", Texto(em55, "disponivel"));
        Assert.False(semTpDoc.TryGetProperty("admissivelNoDocumento", out _));
        await Obter($"/01?{Data}&tpDoc=99", HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CClassTribQueDeclaraReceita_marcaSomenteONaoTributavel() => Conferir(
        await Obter($"?{Data}&cClassTrib=000001"),
        "0.compativelComClassTrib=true", "0.disponivel=true", "4.compativelComClassTrib=true",
        "14.compativelComClassTrib=false", "14.disponivel=false", "14.anexosFaltantes=[]");

    [Theory]
    [InlineData("410001")]
    [InlineData("010001")]
    public async Task CClassTribDeTpRBSN0e9_naoMarcaAtividadeAlguma(string cClassTrib)
    {
        var atividades = await Obter($"?{Data}&cClassTrib={cClassTrib}");

        Assert.Equal(15, atividades.GetArrayLength());
        Assert.All(atividades.EnumerateArray(), atividade =>
        {
            Assert.Equal("true", Texto(atividade, "compativelComClassTrib"));
            Assert.Equal("true", Texto(atividade, "disponivel"));
        });
    }

    [Fact]
    public async Task MotivosDeDocumentoEDeClassificacaoCombinados() => Conferir(
        await Obter($"?{Data}&tpDoc=97&cClassTrib=000001"),
        "14.admissivelNoDocumento=false", "14.compativelComClassTrib=false", "14.disponivel=false",
        "0.admissivelNoDocumento=false", "0.compativelComClassTrib=true", "0.disponivel=false");

    [Fact]
    public async Task CClassTribColidindoComImpostoSeletivo_resolvidoPelaLinhaDaCbs() => Conferir(
        await Obter("?data=2027-03-15&cClassTrib=000001"),
        "14.compativelComClassTrib=false", "14.disponivel=false");

    [Fact]
    public async Task BuscaPorCodigo_recebeOMesmoTratamentoDeCClassTrib()
    {
        var naoTributavel = await Obter($"/90?{Data}&cClassTrib=000001");
        var comum = await Obter($"/01?{Data}&cClassTrib=000001");

        Assert.Equal("false", Texto(naoTributavel, "compativelComClassTrib"));
        Assert.Equal("false", Texto(naoTributavel, "disponivel"));
        Assert.Equal("true", Texto(comum, "compativelComClassTrib"));
        Assert.Equal("true", Texto(comum, "disponivel"));
    }

    [Fact]
    public async Task DataAnteriorATodaVigencia_listaVazia() =>
        Assert.Equal(0, (await Obter("?data=2025-12-31")).GetArrayLength());

    [Theory]
    [InlineData($"?{Data}&tpDoc=abc", "abc")]
    [InlineData($"?{Data}&tpDoc=99", "99")]
    [InlineData($"?{Data}&cClassTrib=999999", "999999")]
    [InlineData("?data=2025-12-31&cClassTrib=000001", "000001")]
    [InlineData($"?{Data}&anexos=I,X", "'X'")]
    [InlineData($"?{Data}&anexos=i", "'i'")]
    public async Task ParametroRecusado_400SemTimestamp(string consulta, string trecho)
    {
        var problema = await Obter(consulta, HttpStatusCode.BadRequest);

        Assert.Equal("about:blank", problema.GetProperty("type").GetString());
        Assert.Equal("Bad Request", problema.GetProperty("title").GetString());
        Assert.Equal(400, problema.GetProperty("status").GetInt32());
        Assert.Contains(trecho, problema.GetProperty("detail").GetString());
        Assert.False(problema.TryGetProperty("timestamp", out _));
    }

    [Theory]
    [InlineData("", "parametro-obrigatorio-ausente", "O parâmetro obrigatório 'data' (LocalDate) não foi informado.")]
    [InlineData("/09", "parametro-obrigatorio-ausente", "O parâmetro obrigatório 'data' (LocalDate) não foi informado.")]
    [InlineData("?data=01/01/2027", "tipo-argumento-invalido", "Parâmetro inválido [data: 01/01/2027] ")]
    public async Task DataAusenteOuMalFormada_400(string consulta, string tipo, string detalhe)
    {
        var problema = await Obter(consulta, HttpStatusCode.BadRequest);
        var erro = problema.GetProperty("errors")[0];

        Assert.EndsWith("/errors/" + tipo, problema.GetProperty("type").GetString());
        Assert.Equal(detalhe, problema.GetProperty("detail").GetString());
        Assert.Equal("#/data", erro.GetProperty("pointer").GetString());
        Assert.Equal(detalhe.Trim(), erro.GetProperty("detail").GetString());
        Assert.True(problema.TryGetProperty("timestamp", out _));
    }

    [Fact]
    public async Task Atividade9SujeitaAFatorR()
    {
        var atividade = await Obter($"/09?{Data}");

        Conferir(JsonSerializer.SerializeToElement(new[] { atividade }),
            "0.codigo=\"09\"", "0.ordem=9", "0.anexoSemFatorR=\"V\"", "0.anexoComFatorR=\"III\"",
            "0.sujeitaFatorR=true", "0.rotuloAnexo=\"III ou V\"", "0.rotuloCurtoAnexo=\"III ou V\"",
            "0.disponivel=true", "0.anexosFaltantes=[]", "0.modoFatorR=\"OPCIONAL\"");
    }

    [Fact]
    public async Task LinhaDoCodigo90SemAnexos()
    {
        var atividade = await Obter($"/90?{Data}");

        Assert.Equal("Operações não Tributáveis", atividade.GetProperty("descricao").GetString());
        Assert.Equal("Não tributável", atividade.GetProperty("rotuloAnexo").GetString());
        Conferir(JsonSerializer.SerializeToElement(new[] { atividade }),
            "0.ordem=15", "0.anexoSemFatorR=null", "0.anexoComFatorR=null", "0.sujeitaFatorR=false",
            "0.disponivel=true", "0.anexosFaltantes=[]", "0.modoFatorR=\"NAO_APLICAVEL\"");
    }

    [Fact]
    public async Task CodigoInexistente_404SemCorpo()
    {
        var resposta = await _cliente.GetAsync($"{Endpoint}/99?{Data}");

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("", await resposta.Content.ReadAsStringAsync());
    }

    // Trava de coerência: a admissibilidade da listagem tem que bater com o que o cálculo faz.
    // cClassTrib 410999 (tpRBSN=0) dispensa alíquotas, e o estado passa a depender só do cAtivSN.
    [Theory]
    [InlineData("55")]
    [InlineData("57")]
    [InlineData("62")]
    [InlineData("63")]
    [InlineData("65")]
    [InlineData("67")]
    [InlineData("91")]
    [InlineData("93")]
    public async Task AdmissibilidadeCoerenteComOCalculoParaTodaACargaAtual(string tpDoc)
    {
        var atividades = (await Obter($"?{Data}&tpDoc={tpDoc}")).EnumerateArray().ToList();
        Assert.Equal(15, atividades.Count);
        var itens = atividades.Select((atividade, i) => new
        {
            numero = i + 1,
            cAtivSN = atividade.GetProperty("codigo").GetString(),
            cClassTrib = "410999",
            baseCalculo = "100.00",
            valorImpostoSeletivo = "0.00",
        });
        var operacao = new
        {
            id = "507f1f77bcf86cd799439011",
            versao = "2.0.0",
            data = "2027-01-01",
            tpDoc,
            CRT = "1",
            itens,
        };

        var resposta = await _cliente.PostAsJsonAsync(
            "/api/calculadora/observabilidade/simples-nacional", operacao,
            new JsonSerializerOptions { PropertyNamingPolicy = null });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var objetos = JsonDocument.Parse(await resposta.Content.ReadAsStringAsync()).RootElement.GetProperty("objetos");
        Assert.Equal(
            atividades.Select(a => a.GetProperty("admissivelNoDocumento").GetBoolean() ? "CALCULADO" : "NAO_CALCULADO"),
            objetos.EnumerateArray().Select(objeto => objeto.GetProperty("estadoItem").GetString()));
    }
}
