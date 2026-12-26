using System.Net;
using System.Text.Json;
using static CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional.OperacaoNaoAssistida;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte de MotivoEstadoSimplesControllerTest.java.
public class MotivoEstadoSimplesControllerTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private const string DescricaoAusente = "O código de atividade do Simples Nacional (cAtivSN) não foi "
        + "informado; sem ele o IBS e a CBS do item não são calculados (NT 2026.005, §5.3.3).";
    private const string DescricaoDesconhecido = "O código de atividade '99' não existe ou não está vigente "
        + "na data do fato gerador; o IBS e a CBS do item não são calculados.";
    private const string DescricaoInadmissivel = "A atividade '07' não é admitida no tipo de documento NF-e "
        + "(tpDoc 55); o IBS e a CBS do item não são calculados.";

    private readonly ClienteSimples _cliente = new(api.CreateClient());

    private static Dictionary<string, object> Item(int numero, string? cAtivSN)
    {
        var item = new Dictionary<string, object>
        {
            ["numero"] = numero,
            ["cClassTrib"] = "000001",
            ["baseCalculo"] = "1000.00",
            ["valorImpostoSeletivo"] = "0.00",
            ["pIBSSN"] = "0.0129",
            ["pCBSSN"] = "1.1612",
        };
        if (cAtivSN is not null)
            item["cAtivSN"] = cAtivSN;
        return item;
    }

    private static string Operacao(string tpDoc, params Dictionary<string, object>[] itens) =>
        JsonSerializer.Serialize(new { id = "op-1", versao = "3.0.0", data = "2027-03-15", tpDoc, CRT = "1", itens });

    private static void NaoCalculado(JsonElement objeto, string codigo, string descricao)
    {
        Assert.Equal("NAO_CALCULADO", objeto.GetProperty("estadoItem").GetString());
        Assert.Equal(codigo, objeto.GetProperty("motivoEstado").GetProperty("codigo").GetString());
        Assert.Equal(descricao, objeto.GetProperty("motivoEstado").GetProperty("descricao").GetString());
        Assert.Equal(["nObj", "estadoItem", "motivoEstado", "tribCalc"],
            objeto.EnumerateObject().Select(campo => campo.Name));
        Assert.Equal("1000.00", objeto.GetProperty("tribCalc").GetProperty("vRBSNitem").GetString());
    }

    [Fact]
    public async Task Classico_motivoDoNaoCalculadoPorCAtivSN_eCalculadoSemMotivo()
    {
        var resposta = (await _cliente.Calcular(
                Operacao("55", Item(1, "01"), Item(2, null), Item(3, "99"), Item(4, "07"))))
            .Status(HttpStatusCode.OK);

        var objetos = resposta.Raiz.GetProperty("objetos");
        Assert.Equal("CALCULADO", objetos[0].GetProperty("estadoItem").GetString());
        Assert.False(objetos[0].TryGetProperty("motivoEstado", out _));
        NaoCalculado(objetos[1], "CATIVSN_AUSENTE", DescricaoAusente);
        NaoCalculado(objetos[2], "CATIVSN_DESCONHECIDO", DescricaoDesconhecido);
        NaoCalculado(objetos[3], "CATIVSN_INADMISSIVEL_NO_DOCUMENTO", DescricaoInadmissivel);
    }

    [Theory]
    [InlineData("77")]
    [InlineData("94")]
    [InlineData("95")]
    [InlineData("96")]
    public async Task TpDocSemTratamentoNaCalculadora_vsn015(string tpDoc)
    {
        var naoAssistido = await _cliente.Enviar(
            Crt(tpDoc, "1", null, Linha(), ItemCrt(1, "01", "000001", "1000.00")), HttpStatusCode.UnprocessableEntity);

        Assert.Equal(("VSN-015", "#/tpDoc"),
            (naoAssistido.Erro().Texto("code"), naoAssistido.Erro().Texto("pointer")));
        Assert.Equal($"Tipo de documento fiscal (tpDoc) de código {tpDoc} ainda não possui "
            + "tratamento implementado no cálculo do Simples Nacional.", naoAssistido.Erro().Texto("detail"));
        (await _cliente.Calcular(Operacao(tpDoc, Item(1, "01"))))
            .Status(HttpStatusCode.UnprocessableEntity)
            .Valor("errors[0].code", "VSN-015")
            .Valor("errors[0].detail", $"Tipo de documento fiscal (tpDoc) de código {tpDoc} ainda não possui "
                + "tratamento implementado no cálculo do Simples Nacional.");
    }

    private const string DescricaoSomenteReceita = "O optante apura o IBS e a CBS pelo regime regular, "
        + "fora do Simples Nacional; o item leva ao Simples apenas a receita bruta.";

    private async Task<RespostaNaoAssistida> NaoAssistido(string? tpRegime, params string?[] atividades) =>
        await _cliente.Enviar(Crt("55", "1", tpRegime, tpRegime is null ? Linha() : null,
            [.. atividades.Select((cAtivSN, i) => ItemCrt(i + 1, cAtivSN, "000001", "1000.00"))]));

    private static void CalculadoSemMotivo(JsonElement objeto)
    {
        Assert.Equal("CALCULADO", objeto.GetProperty("estadoItem").GetString());
        Assert.False(objeto.TryGetProperty("motivoEstado", out _));
    }

    [Fact]
    public async Task NaoAssistido_cAtivSNAusente()
    {
        var resposta = await NaoAssistido(null, "01", null);

        CalculadoSemMotivo(resposta.Objeto(0));
        NaoCalculado(resposta.Objeto(1), "CATIVSN_AUSENTE", DescricaoAusente);
    }

    [Fact]
    public async Task NaoAssistido_cAtivSNDesconhecido() => NaoCalculado(
        (await NaoAssistido(null, "99")).Objeto(), "CATIVSN_DESCONHECIDO", DescricaoDesconhecido);

    [Fact]
    public async Task NaoAssistido_atividadeAdmitidaSoEmOutroDocumento() => NaoCalculado(
        (await NaoAssistido(null, "07")).Objeto(), "CATIVSN_INADMISSIVEL_NO_DOCUMENTO", DescricaoInadmissivel);

    [Fact]
    public async Task NaoAssistido_regimeSomenteReceita_temPrecedenciaSobreOCAtivSN()
    {
        var resposta = await NaoAssistido("1", "01", null, "99");

        Assert.Equal("SOMENTE_RECEITA", resposta.Raiz.GetProperty("oper").Texto("regimeApuracao"));
        for (var i = 0; i < 3; i++)
            NaoCalculado(resposta.Objeto(i), "REGIME_SOMENTE_RECEITA", DescricaoSomenteReceita);
    }

    [Theory]
    [InlineData("55")]
    [InlineData("65")]
    [InlineData("91")]
    public async Task TpDocComTratamentoNaCalculadora_aceito(string tpDoc)
    {
        var operacao = tpDoc == "91"
            ? Nfse("3", "1", "1", Linha(), Mapa(("numero", 1), ("cAtivSN", "07"), ("cClassTrib", "000001"),
                ("baseCalculo", "1000.00"), ("tribISSQN", "1"), ("tpRetISSQN", "1")))
            : Crt(tpDoc, "1", null, Linha(), ItemCrt(1, "01", "000001", "1000.00"));

        CalculadoSemMotivo((await _cliente.Enviar(operacao)).Objeto());
    }
}
