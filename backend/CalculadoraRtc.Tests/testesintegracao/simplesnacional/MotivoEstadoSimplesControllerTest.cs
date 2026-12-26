using System.Net;
using System.Text.Json;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte dos casos clássicos de MotivoEstadoSimplesControllerTest.java; os do não assistido são da etapa 6.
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
        (await _cliente.Calcular(Operacao(tpDoc, Item(1, "01"))))
            .Status(HttpStatusCode.UnprocessableEntity)
            .Valor("errors[0].code", "VSN-015")
            .Valor("errors[0].detail", $"Tipo de documento fiscal (tpDoc) de código {tpDoc} ainda não possui "
                + "tratamento implementado no cálculo do Simples Nacional.");
    }
}
