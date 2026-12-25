using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

// Porte de Teste_SimplesNacionalCalculoService.java, com os mesmos casos e valores.
public class Teste_SimplesNacionalCalculoService
{

    private readonly SimplesNacionalCalculoService service = new();


    // ─── Fixtures das linhas de parametrização (espelham a carga oficial) ──────

    // Linha do efeito do tpRBSN, com os valores da carga oficial da tabela
    // (o vIS NÃO compõe a receita bruta em nenhuma vigência).
    static TipoReceitaBrutaSimples tipoReceita(int codigo)
    {
        TipoReceitaBrutaSimples tipo = new TipoReceitaBrutaSimples();
        tipo.Id = codigo;
        tipo.Codigo = codigo;
        switch (codigo)
        {
            case 0: preencher(tipo, "Não é receita bruta", false, "0.0", false, false, false); break;
            case 1: preencher(tipo, "Receita bruta - interna", true, "1.0", false, true, true); break;
            case 2: preencher(tipo, "Receita bruta - interna sem cálculo de IBS e CBS", true, "0.0", false, false, true); break;
            case 3: preencher(tipo, "Receita bruta - exportação direta", true, "0.0", false, false, true); break;
            case 4: preencher(tipo, "Receita bruta - exportação indireta", true, "1.0", true, true, true); break;
            case 5: preencher(tipo, "Receita bruta - mercado interno e exportação", true, "0.5", false, true, true); break;
            case 9: preencher(tipo, "Fornecimento incompatível com SN", true, "0.0", false, false, false); break;
            default: throw new ArgumentException("tpRBSN sem carga: " + codigo);
        }
        return tipo;
    }

    // Linha do efeito do tpRBSN com o vIS compondo a receita bruta. SEM carga
    // correspondente hoje ({@code TRBS_IN_IS_COMPOE_RECEITA} é 0 em todas as
    // vigências): cobre a alavanca de parametrização que permanece no código
    // para uma eventual mudança legal futura, ativável só por script de
    // vigência.
    static TipoReceitaBrutaSimples tipoReceitaComIsNaReceitaBruta(int codigo)
    {
        TipoReceitaBrutaSimples tipo = tipoReceita(codigo);
        tipo.ImpostoSeletivoCompoeReceita = true;
        return tipo;
    }

    private static void preencher(TipoReceitaBrutaSimples tipo, string descricao, bool compoeReceita,
            string fatorReceita, bool pendenteSuspenso, bool exigeAliquota, bool vedadoNaoTributavel)
    {
        tipo.Descricao = descricao;
        tipo.CompoeReceita = compoeReceita;
        tipo.ImpostoSeletivoCompoeReceita = false;
        tipo.FatorReceita = BigDecimal.Parse(fatorReceita);
        tipo.PendenteSuspenso = pendenteSuspenso;
        tipo.ExigeAliquota = exigeAliquota;
        tipo.VedadoNaoTributavel = vedadoNaoTributavel;
    }

    // CRT=1 — Simples Nacional pleno: gera IBS; devido fica devido, suspenso fica suspenso.
    static RegimeApuracaoSimples regimeCrt1()
    {
        return regime(1, null, true, DestinoValorSimplesEnum.DEVIDO, DestinoValorSimplesEnum.PENDENTE_SUSPENSO);
    }

    // CRT=2 — excesso de sublimite: NÃO gera o bloco de IBS na saída.
    static RegimeApuracaoSimples regimeCrt2()
    {
        return regime(2, null, false, DestinoValorSimplesEnum.DEVIDO, DestinoValorSimplesEnum.PENDENTE_SUSPENSO);
    }

    // CRT=3 + tpRegimeIBSCBS=2: devido vira pendente/suspenso; o já suspenso vira ZERO (literal na NT).
    static RegimeApuracaoSimples regimeCrt3TpRegime2()
    {
        return regime(3, 2, true, DestinoValorSimplesEnum.PENDENTE_SUSPENSO, DestinoValorSimplesEnum.ZERO);
    }

    private static RegimeApuracaoSimples regime(int crt, int? tpRegime, bool geraIbs,
            DestinoValorSimplesEnum destinoDevido, DestinoValorSimplesEnum destinoPendenteSuspenso)
    {
        RegimeApuracaoSimples regime = new RegimeApuracaoSimples();
        regime.Id = (long)crt;
        // Linhas da carga oficial, identificadas pelo código neutro (a combinação
        // CRT × tpRegimeIBSCBS vive na tabela de enquadramento desde a V0067).
        regime.Codigo = crt switch
        {
            1 => CodigoRegimeApuracaoSimplesEnum.SN_PLENO,
            2 => CodigoRegimeApuracaoSimplesEnum.SN_SUBLIMITE,
            _ => CodigoRegimeApuracaoSimplesEnum.PENDENTE,
        };
        regime.CalculaTributos = true;
        regime.Descricao = "CRT " + crt + (tpRegime != null ? " + tpRegimeIBSCBS " + tpRegime : "");
        regime.GeraIbs = geraIbs;
        regime.DestinoDevido = destinoDevido;
        regime.DestinoPendenteSuspenso = destinoPendenteSuspenso;
        return regime;
    }

    // ─── Fábricas de insumo e asserções ────────────────────────────────────────

    private InsumoCalculoSimples insumo(RegimeApuracaoSimples regime, int tpRBSN,
            string baseCalculo, string vIs, string? pIbs, string? pCbs, int? tpEnteGov, string? fatorTransicao)
    {
        return insumo(regime, tipoReceita(tpRBSN), baseCalculo, vIs, pIbs, pCbs, tpEnteGov, fatorTransicao);
    }

    private InsumoCalculoSimples insumo(RegimeApuracaoSimples regime, TipoReceitaBrutaSimples tipoReceita,
            string baseCalculo, string vIs, string? pIbs, string? pCbs, int? tpEnteGov, string? fatorTransicao)
    {
        return new InsumoCalculoSimples(regime, tipoReceita, null,
                BigDecimal.Parse(baseCalculo), BigDecimal.Parse(vIs),
                pIbs != null ? BigDecimal.Parse(pIbs) : null,
                pCbs != null ? BigDecimal.Parse(pCbs) : null,
                tpEnteGov,
                fatorTransicao != null ? BigDecimal.Parse(fatorTransicao) : null);
    }

    private InsumoCalculoSimples insumoPadrao(RegimeApuracaoSimples regime, int tpRBSN)
    {
        return insumo(regime, tpRBSN, "1000.00", "0.00", "1.25", "2.75", null, null);
    }

    private TributosSimplesDomain calcular(InsumoCalculoSimples insumo)
    {
        ResultadoCalculoSimples resultado = service.CalcularItem(insumo);
        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, resultado.EstadoItem);
        Assert.NotNull(resultado.TribCalc);
        return resultado.TribCalc;
    }

    private void assertValor(string esperado, BigDecimal? atual)
    {
        Assert.NotNull(atual);
        Assert.True(BigDecimal.Parse(esperado).CompareTo(atual!.Value) == 0, $"esperado {esperado}, obtido {atual}");
    }

    // ─── Casos dourados 1 a 8: CRT=1 ───────────────────────────────────────────

    [Fact]
    void caso01_crt1_tpRBSN1()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt1(), 1));
        assertValor("1000.00", trib.VRBSNitem);
        Assert.Equal(1, trib.TpRBSN);
        Assert.Equal("Receita bruta - interna", trib.TpRBSNDescricao);
        // Fator de receita 1.0: vBC = vRBSNitem.
        assertValor("1000.00", trib.VBC);
        assertValor("12.50", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("27.50", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
        assertValor("40.00", trib.TotalItem);
    }

    [Fact]
    void caso02_crt1_tpRBSN1_impostoSeletivoForaDaReceitaBruta()
    {
        // Carga vigente (todas as vigências): vRBSNitem = 950 (o vIS NÃO compõe
        // a receita bruta), mas o IS segue repassado e entra no totalItem.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 1, "950.00", "50.00", "1.25", "2.75", null, null));
        assertValor("950.00", trib.VRBSNitem);
        // Valores fiscais (um único arredondamento, HALF_EVEN): 11,875 → 11,88 e
        // 26,125 → 26,12; o totalItem soma os valores fiscais (11,88 + 26,12 + 50).
        assertValor("11.88", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("26.12", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
        assertValor("50.00", trib.IS!.Valor);
        assertValor("88.00", trib.TotalItem);
    }

    [Fact]
    void caso02b_crt1_tpRBSN1_impostoSeletivoNaReceitaBrutaQuandoParametrizado()
    {
        // Alavanca de parametrização SEM carga hoje (TRBS_IN_IS_COMPOE_RECEITA
        // ligado por hipótese): vRBSNitem = 950 + 50 e o IS entra no totalItem.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), tipoReceitaComIsNaReceitaBruta(1), "950.00", "50.00", "1.25", "2.75",
                        null, null));
        assertValor("1000.00", trib.VRBSNitem);
        assertValor("12.50", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("27.50", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
        assertValor("50.00", trib.IS!.Valor);
        assertValor("90.00", trib.TotalItem);
    }

    [Fact]
    void caso03_crt1_tpRBSN5_metadeDaReceita()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt1(), 5));
        assertValor("1000.00", trib.VRBSNitem);
        // Fator de receita 0.5: vBC = metade do vRBSNitem.
        assertValor("500.00", trib.VBC);
        assertValor("6.25", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("13.75", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
    }

    [Fact]
    void caso04_crt1_tpRBSN4_exportacaoIndiretaSuspende()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt1(), 4));
        assertValor("1000.00", trib.VRBSNitem);
        assertValor("0.00", trib.VIBSSN);
        assertValor("12.50", trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("27.50", trib.VCBSPendSusp);
        // Pendente/suspenso fica fora do totalItem.
        assertValor("0.00", trib.TotalItem);
    }

    [Fact]
    void caso05a07_crt1_tpRBSN2_3_9_tudoZero()
    {
        foreach (int tpRBSN in new[] { 2, 3, 9 })
        {
            TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt1(), tpRBSN));
            assertValor("1000.00", trib.VRBSNitem);
            // Fator de receita 0: vBC zerado (mas presente — o item é CALCULADO).
            assertValor("0.00", trib.VBC);
            assertValor("0.00", trib.VIBSSN);
            assertValor("0.00", trib.VIBSPendSusp);
            assertValor("0.00", trib.VCBSSN);
            assertValor("0.00", trib.VCBSPendSusp);
        }
    }

    [Fact]
    void caso08_crt1_tpRBSN0_receitaBrutaZerada()
    {
        // tpRBSN=0 (não compõe receita): vRBSNitem = 0, mesmo com base e vIS informados.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 0, "1000.00", "50.00", "1.25", "2.75", null, null));
        assertValor("0.00", trib.VRBSNitem);
        Assert.Equal(0, trib.TpRBSN);
        Assert.Equal("Não é receita bruta", trib.TpRBSNDescricao);
        assertValor("0.00", trib.VBC);
        assertValor("0.00", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
    }

    // ─── Casos dourados 9 e 10: CRT=2 (IBS suprimido) ──────────────────────────

    [Fact]
    void caso09_crt2_tpRBSN1_camposDeIbsSuprimidos()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt2(), 1));
        assertValor("1000.00", trib.VRBSNitem);
        // O vBC não depende da matriz de regime: presente também no CRT=2.
        assertValor("1000.00", trib.VBC);
        Assert.Null(trib.PIBSSN);
        Assert.Null(trib.VIBSSN);
        Assert.Null(trib.VIBSPendSusp);
        assertValor("27.50", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
        // totalItem sem IBS: apenas CBS + IS.
        assertValor("27.50", trib.TotalItem);
    }

    [Fact]
    void caso10_crt2_tpRBSN4_cbsSuspensa()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt2(), 4));
        assertValor("1000.00", trib.VRBSNitem);
        Assert.Null(trib.VIBSSN);
        Assert.Null(trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("27.50", trib.VCBSPendSusp);
    }

    // ─── Casos dourados 11 a 13: CRT=3 + tpRegimeIBSCBS=2 ──────────────────────

    [Fact]
    void caso11_crt3tpReg2_tpRBSN1_tudoPendenteSuspenso()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt3TpRegime2(), 1));
        assertValor("1000.00", trib.VRBSNitem);
        assertValor("0.00", trib.VIBSSN);
        assertValor("12.50", trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("27.50", trib.VCBSPendSusp);
    }

    [Fact]
    void caso12_crt3tpReg2_tpRBSN5_metadePendenteSuspensa()
    {
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt3TpRegime2(), 5));
        assertValor("1000.00", trib.VRBSNitem);
        assertValor("0.00", trib.VIBSSN);
        assertValor("6.25", trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("13.75", trib.VCBSPendSusp);
    }

    [Fact]
    void caso13_crt3tpReg2_tpRBSN4_tudoZeroLiteralDaNT()
    {
        // Literal nas fórmulas P32/P33 da NT 2026.005: exportação indireta nesse
        // regime cai em "outro valor" — contraintuitivo e intencional. Na
        // parametrização, é o destino ZERO do valor pendente/suspenso.
        TributosSimplesDomain trib = calcular(insumoPadrao(regimeCrt3TpRegime2(), 4));
        assertValor("1000.00", trib.VRBSNitem);
        assertValor("0.00", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("0.00", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
    }

    // ─── Casos dourados 14 a 17: compra governamental (arts. 372/473) ──────────

    [Fact]
    void caso14_compraGovUniao_deslocaIbsParaCbs()
    {
        // União (tpEnteGov=1): regra estrutural, sem fator de transição.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 1, "1000.00", "0.00", "1.25", "2.75", 1, null));
        assertValor("0.00", trib.PIBSSN);
        assertValor("0.00", trib.VIBSSN);
        assertValor("0.00", trib.VIBSPendSusp);
        assertValor("4.00", trib.PCBSSN);
        assertValor("40.00", trib.VCBSSN);
        assertValor("0.00", trib.VCBSPendSusp);
        assertSomaPreservada(trib);
    }

    [Fact]
    void caso15_compraGovEstado_fator010()
    {
        // Fator 0.10 (vigência de 2029 na tabela de transição).
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 1, "1000.00", "0.00", "1.25", "2.75", 2, "0.10"));
        // pIBS' = 1.25 + 0.10 × 2.75 = 1.5250; pCBS' = 0.90 × 2.75 = 2.4750.
        assertValor("1.525", trib.PIBSSN);
        assertValor("15.25", trib.VIBSSN);
        assertValor("2.475", trib.PCBSSN);
        assertValor("24.75", trib.VCBSSN);
        assertSomaPreservada(trib);
    }

    [Fact]
    void caso16_compraGovDf_fator100_transicaoCompleta()
    {
        // Fator 1.00 (vigência a partir de 2033).
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 1, "1000.00", "0.00", "1.25", "2.75", 3, "1.00"));
        // f = 1.00: pIBS' = 1.25 + 2.75 = 4.00; pCBS' = 0.
        assertValor("4.00", trib.PIBSSN);
        assertValor("40.00", trib.VIBSSN);
        assertValor("0.00", trib.PCBSSN);
        assertValor("0.00", trib.VCBSSN);
        assertSomaPreservada(trib);
    }

    [Fact]
    void caso17_compraGovMunicipio_fatorZero_preTransicao()
    {
        // Fator 0.00 (vigência de 2027 a 2028): as alíquotas não mudam.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 1, "1000.00", "0.00", "1.25", "2.75", 4, "0.00"));
        assertValor("1.25", trib.PIBSSN);
        assertValor("12.50", trib.VIBSSN);
        assertValor("2.75", trib.PCBSSN);
        assertValor("27.50", trib.VCBSSN);
        assertSomaPreservada(trib);
    }

    // Invariante dos casos 14-17: a transformação preserva a soma vIBSSN + vCBSSN = 40.00.
    private void assertSomaPreservada(TributosSimplesDomain trib)
    {
        assertValor("40.00", trib.VIBSSN!.Value + trib.VCBSSN!.Value);
    }

    // ─── Código de atividade inválido e alíquotas dispensadas ──────────────────

    [Fact]
    void caso18_cAtivSNInvalido_naoCalculado_somenteReceitaBrutaETipo()
    {
        MotivoEstadoSimplesDomain motivo = MotivoNaoCalculoSimplesEnum.CATIVSN_DESCONHECIDO.Motivo("99");
        InsumoCalculoSimples semAtividade = new InsumoCalculoSimples(
                regimeCrt1(), tipoReceita(1), motivo,
                BigDecimal.Parse("1000.00"), BigDecimal.Parse("0.00"),
                BigDecimal.Parse("1.25"), BigDecimal.Parse("2.75"), null, null);

        ResultadoCalculoSimples resultado = service.CalcularItem(semAtividade);

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, resultado.EstadoItem);
        // O motivo resolvido por quem montou o insumo vai para o resultado.
        Assert.Same(motivo, resultado.MotivoEstado);
        TributosSimplesDomain trib = resultado.TribCalc;
        assertValor("1000.00", trib.VRBSNitem);
        Assert.Equal(1, trib.TpRBSN);
        Assert.Equal("Receita bruta - interna", trib.TpRBSNDescricao);
        // NAO_CALCULADO: sem vBC — o cálculo não ocorreu.
        Assert.Null(trib.VBC);
        Assert.Null(trib.PIBSSN);
        Assert.Null(trib.VIBSSN);
        Assert.Null(trib.VIBSPendSusp);
        Assert.Null(trib.PCBSSN);
        Assert.Null(trib.VCBSSN);
        Assert.Null(trib.VCBSPendSusp);
        Assert.Null(trib.IS);
        Assert.Null(trib.TotalItem);
    }

    [Fact]
    void compraGovUniao_crt2_usaPIbsApenasComoInsumoDaTransformacao()
    {
        // CRT=2 + União: pCBS' = pCBS + pIBS, mas os campos de IBS seguem suprimidos.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt2(), 1, "1000.00", "0.00", "1.25", "2.75", 1, null));
        Assert.Null(trib.PIBSSN);
        Assert.Null(trib.VIBSSN);
        assertValor("4.00", trib.PCBSSN);
        assertValor("40.00", trib.VCBSSN);
    }

    [Fact]
    void compraGovUniao_crt2_semPIbs_trataInsumoComoZero()
    {
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt2(), 1, "1000.00", "0.00", null, "2.75", 1, null));
        Assert.Null(trib.PIBSSN);
        assertValor("2.75", trib.PCBSSN);
        assertValor("27.50", trib.VCBSSN);
    }

    [Fact]
    void aliquotasDispensadas_tpRBSN2_calculadoComTudoZero()
    {
        // tpRBSN=2 sem alíquotas (dispensadas pela parametrização) — cálculo com tudo zero.
        TributosSimplesDomain trib = calcular(
                insumo(regimeCrt1(), 2, "1000.00", "0.00", null, null, null, null));
        assertValor("1000.00", trib.VRBSNitem);
        Assert.Null(trib.PIBSSN);
        Assert.Null(trib.PCBSSN);
        assertValor("0.00", trib.VIBSSN);
        assertValor("0.00", trib.VCBSSN);
        assertValor("0.00", trib.TotalItem);
    }
}
