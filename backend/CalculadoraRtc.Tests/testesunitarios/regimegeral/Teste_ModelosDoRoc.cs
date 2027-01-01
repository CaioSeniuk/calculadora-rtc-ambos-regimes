using System.Text.Json;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.RegimeGeral.Model.Roc;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.RegimeGeral;

public class Teste_ModelosDoRoc
{
    [Fact]
    public void Totais_SomamOsItensEZeramOsGruposAusentes()
    {
        ObjetoDomain[] objetos =
        [
            Objeto(new() { VBC = N("100.00"), VIBS = N("0.10"), GIBSUF = new() { VIBSUF = N("0.10"), GDif = new() { VDif = N("0.03") } },
                GCBS = new() { VCBS = N("0.90") } }, N("5.00")),
            Objeto(new() { VBC = N("50.00"), VIBS = N("0.05"), GIBSUF = new() { VIBSUF = N("0.05") } }, null),
        ];

        Assert.Equal(
            """{"tribCalc":{"ISTot":{"vIS":"5.00"},"IBSCBSTot":{"vBCIBSCBS":"150.00","gIBS":{"gIBSUF":{"vDif":"0.03","vDevTrib":"0.00","vIBSUF":"0.15"},"gIBSMun":{"vDif":"0.00","vDevTrib":"0.00","vIBSMun":"0.00"},"vIBS":"0.15","vCredPres":"0.00","vCredPresCondSus":"0.00"},"gCBS":{"vDif":"0.00","vDevTrib":"0.00","vCBS":"0.90","vCredPres":"0.00","vCredPresCondSus":"0.00"},"gMono":{"vIBSMono":"0.00","vCBSMono":"0.00","vIBSMonoReten":"0.00","vCBSMonoReten":"0.00","vIBSMonoRet":"0.00","vCBSMonoRet":"0.00"}}}}""",
            Escrever(ValoresTotaisDomain.Create(objetos)));
    }

    [Fact]
    public void Totais_SemItensNaoTemTributos() =>
        Assert.Equal("""{"tribCalc":{}}""", Escrever(ValoresTotaisDomain.Create([])));

    // No Java o crédito presumido da CBS só entra no total quando o item tem o grupo da CBS.
    [Fact]
    public void CreditoPresumidoDaCbs_SoContaEmItemComCbs()
    {
        var credito = new CreditoPresumidoOperacaoDomain { GCBSCredPres = new() { VCredPres = N("7") }, GIBSCredPres = new() { VCredPres = N("3") } };
        var objeto = new ObjetoDomain { TribCalc = new() { IBSCBS = new() { GCredPresOper = credito } } };

        var total = IBSCBSTotalDomain.Create([objeto])!;

        Assert.Equal((BigDecimal.Zero, N("3")), (total.GCBS!.VCredPres!.Value, total.GIBS!.VCredPres!.Value));
    }

    [Fact]
    public void Serializacao_UsaOsFormatosDoLeiaute()
    {
        var imposto = new ImpostoSeletivoDomain
        { CSTIS = "000", CClassTribIS = "000001", VBCIS = N("10"), PIS = N("1.2300"), UTrib = "LT", QTrib = N("1.5"), VIS = N("0.12") };

        Assert.Equal(
            """{"CSTIS":"000","cClassTribIS":"000001","vBCIS":"10.00","pIS":"1.23","uTrib":"LT","qTrib":"1.5000","vIS":"0.12"}""",
            Escrever(imposto));
        Assert.Throws<JsonException>(() => Escrever(imposto with { CSTIS = "0" }));
        Assert.Throws<JsonException>(() => Escrever(imposto with { UTrib = "LITROS7" }));
        Assert.Equal("""{"tpEnteGov":1,"pRedutor":"0.00"}""",
            Escrever(new CompraGovernamentalDomain { TpEnteGov = TipoEnteGovernamental.UNIAO }));
    }

    [Fact]
    public void MonofasiaPadrao_DependeDoIbsEstadual()
    {
        var cbs = Monofasico("2", "0.5", "1.00");

        var completo = MonofasiaPadraoDomain.Create(cbs, Monofasico("3", "0.7", "2.10"))!;

        Assert.Null(MonofasiaPadraoDomain.Create(cbs, null));
        Assert.Equal("""{"qBCMono":"3","adRemIBS":"0.70","adRemCBS":"0.50","vIBSMono":"2.10","vCBSMono":"1.00"}""", Escrever(completo));
    }

    [Theory]
    [InlineData(TipoEnteGovernamental.UNIAO, "1.0000", "0", "0")]
    [InlineData(TipoEnteGovernamental.ESTADO, "0.4500", "0.5500", "0")]
    [InlineData(TipoEnteGovernamental.MUNICIPIO, "0.4500", "0", "0.5500")]
    public void CompraGovernamental_ConcentraAsAliquotasNoEnteComprador(
        TipoEnteGovernamental ente, string cbs, string uf, string municipio)
    {
        var grupo = new TributacaoCompraGovernamentalDomain
        { PAliqCBS = N("0.9000"), PAliqIBSUF = N("0.0500"), PAliqIBSMun = N("0.0500") };

        var efetivo = grupo.ObterValoresEfetivos(ente, N("50"), new DateOnly(2027, 1, 1), N("1000"))!;

        Assert.Equal((N(cbs), N(uf), N(municipio)),
            (efetivo.PAliqCBS!.Value, efetivo.PAliqIBSUF!.Value, efetivo.PAliqIBSMun!.Value));
        Assert.Same(grupo, grupo.ObterValoresEfetivos(ente, N("50"), new DateOnly(2026, 12, 31), N("1000")));
        Assert.Null(grupo.ObterValoresEfetivos(null, N("50"), new DateOnly(2027, 1, 1), N("1000")));
    }

    private static ObjetoDomain Objeto(GrupoIBSCBSDomain grupo, BigDecimal? impostoSeletivo) => new()
    {
        TribCalc = new()
        {
            IS = impostoSeletivo is null ? null : new() { VIS = impostoSeletivo },
            IBSCBS = new() { GIBSCBS = grupo },
        },
    };

    private static CbsIbsOutput Monofasico(string quantidade, string aliquota, string valor) => new()
    {
        GrupoMonofasia = new()
        {
            TributoMonofasico = new() { Quantidade = N(quantidade), AliquotaAdRem = N(aliquota), Valor = N(valor) },
        },
    };

    private static BigDecimal N(string valor) => BigDecimal.Parse(valor);

    private static string Escrever<T>(T modelo)
    {
        var opcoes = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JacksonConfig.Configurar(opcoes);
        return JsonSerializer.Serialize(modelo, opcoes);
    }
}
