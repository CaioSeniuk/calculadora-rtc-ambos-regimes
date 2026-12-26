using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;
using Catalogo = CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.Teste_SimplesNacionalCalculoService;
using Regime = CalculadoraRtc.Api.SimplesNacional.Enumeration.CodigoRegimeApuracaoSimplesEnum;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

// Porte de Teste_EfeitosPorFamiliaSimples.java: os efeitos no cálculo; o processador está no outro arquivo.
public partial class Teste_EfeitosPorFamiliaSimples
{
    private static BigDecimal? Numero(string? valor) => valor is null ? null : BigDecimal.Parse(valor);

    private static TributosSimplesDomain Calcular(Regime regime, string @base = "1000.00", string pIbs = "0.0263",
        string pCbs = "2.3874", int? tpEnteGov = null, string? fator = null, int? casas = 2, int tpRBSN = 1) =>
        new SimplesNacionalCalculoService().CalcularItem(new InsumoCalculoSimples(
            CargaNaoAssistido.Regime(regime), CargaNaoAssistido.TipoReceitaNfse(tpRBSN), null, Numero(@base)!.Value,
            null, Numero(pIbs), Numero(pCbs), tpEnteGov, Numero(fator), casas)).TribCalc;

    private static void Valor(string esperado, BigDecimal? atual)
    {
        Assert.NotNull(atual);
        Assert.True(Numero(esperado)!.Value.CompareTo(atual.Value) == 0, $"esperado {esperado}, obtido {atual}");
    }

    [Fact]
    public void Nfse_aliquotaDe2Casas_valorSaiDaBaseVezesAAliquotaArredondada()
    {
        var trib = Calcular(Regime.SN_PLENO, "10000.00");
        Valor("2.39", trib.PCBSSN);
        Valor("0.03", trib.PIBSSN);
        Valor("239.00", trib.VCBSSN);
        Valor("3.00", trib.VIBSSN);

        var integral = Calcular(Regime.SN_PLENO, "10000.00", casas: null);
        Valor("238.74", integral.VCBSSN);
        Valor("2.63", integral.VIBSSN);
    }

    [Theory]
    [InlineData(1, null, "2.41", "0.00", "241.00", "0.00")]
    [InlineData(2, "0.10", "2.15", "0.27", "215.00", "27.00")]
    public void Nfse_arredondamentoDepoisDaCompraGovernamental(
        int tpEnteGov, string? fator, string pCbs, string pIbs, string vCbs, string vIbs)
    {
        var trib = Calcular(Regime.SN_PLENO, "10000.00", tpEnteGov: tpEnteGov, fator: fator);
        Valor(pCbs, trib.PCBSSN);
        Valor(pIbs, trib.PIBSSN);
        Valor(vCbs, trib.VCBSSN);
        Valor(vIbs, trib.VIBSSN);
    }

    [Theory]
    [InlineData("0.125", "2.385", "2.38", "0.12")]
    [InlineData("0.135", "2.395", "2.40", "0.14")]
    public void Nfse_arredondamentoNoModoDoAdr001_meioParaOPar(string pIbs, string pCbs, string cbs, string ibs)
    {
        var trib = Calcular(Regime.SN_PLENO, "100.00", pIbs, pCbs);
        Valor(cbs, trib.PCBSSN);
        Valor(ibs, trib.PIBSSN);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    public void Nfse_tpRBSN4e5_zeradosSemPendenteSuspenso(int tpRBSN)
    {
        var trib = Calcular(Regime.SN_PLENO, tpRBSN: tpRBSN);
        Valor("1000.00", trib.VRBSNitem);
        Valor("0.00", trib.VBC);
        Valor("0.00", trib.VCBSSN);
        Valor("0.00", trib.VCBSPendSusp);
        Valor("0.00", trib.VIBSSN);
        Valor("0.00", trib.VIBSPendSusp);
    }

    [Fact]
    public void Crt_tpRBSN4_pendenteSuspenso() => Valor("23.87", new SimplesNacionalCalculoService()
        .CalcularItem(new InsumoCalculoSimples(CargaNaoAssistido.Regime(Regime.SN_PLENO), Catalogo.tipoReceita(4),
            null, Numero("1000.00")!.Value, BigDecimal.Zero, Numero("0.0263"), Numero("2.3874"), null, null))
        .TribCalc.VCBSPendSusp);

    [Fact]
    public void Nfse_pendente_valorVaiParaPendenteSuspenso()
    {
        var trib = Calcular(Regime.PENDENTE);
        Valor("0.00", trib.VCBSSN);
        Valor("23.90", trib.VCBSPendSusp);
        Valor("0.30", trib.VIBSPendSusp);
    }

    [Fact]
    public void PendenteSublimite_soACbs_pendenteSuspensa()
    {
        var trib = Calcular(Regime.PENDENTE_SUBLIMITE);
        Assert.Null(trib.PIBSSN);
        Assert.Null(trib.VIBSSN);
        Assert.Null(trib.VIBSPendSusp);
        Valor("23.90", trib.VCBSPendSusp);
        Valor("0.00", trib.TotalItem);
    }

    [Fact]
    public void SemImpostoSeletivo_grupoISForaDaResposta()
    {
        var trib = Calcular(Regime.SN_PLENO);
        Assert.Null(trib.IS);
        Valor("24.20", trib.TotalItem);
    }

    [Fact]
    public void SomenteReceita_naoCalcula_soAReceitaBruta()
    {
        var resultado = new SimplesNacionalCalculoService().CalcularItem(new InsumoCalculoSimples(
            CargaNaoAssistido.Regime(Regime.SOMENTE_RECEITA), Catalogo.tipoReceita(1), null,
            Numero("1000.00")!.Value, BigDecimal.Zero, null, null, null, null));

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, resultado.EstadoItem);
        Assert.Equal(MotivoNaoCalculoSimplesEnum.REGIME_SOMENTE_RECEITA, resultado.MotivoEstado!.Codigo);
        Valor("1000.00", resultado.TribCalc.VRBSNitem);
        Assert.Equal(1, resultado.TribCalc.TpRBSN);
        Assert.Null(resultado.TribCalc.VBC);
        Assert.Null(resultado.TribCalc.VCBSSN);
    }
}
