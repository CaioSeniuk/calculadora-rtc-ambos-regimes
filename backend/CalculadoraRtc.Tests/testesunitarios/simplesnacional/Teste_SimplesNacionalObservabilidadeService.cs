using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.SimplesNacional.Validation;
using CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;
using Microsoft.Extensions.Logging.Abstractions;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

// Porte de Teste_SimplesNacionalObservabilidadeService.java, com os mesmos casos e valores.
public class Teste_SimplesNacionalObservabilidadeService
{
    private const string BaseUrl = "http://localhost/api";
    private const string DataPadrao = "2027-03-15";

    private readonly FakeClassificacoesPorCodigo _classificacoes = new();
    private readonly FakeAtividadesPorCodigo _atividades = new();
    private readonly FakeParametrosOperacao _parametros = new();
    private readonly FakeNomenclaturaRegistrada _nomenclatura = new();

    private SimplesNacionalObservabilidadeService Servico()
    {
        var ncms = new FakeNcmNbsRepository(true);
        var adapter = new ValidacaoNomenclaturaAdapter(ncms, ncms,
            new ValidacaoNomenclaturaService(_nomenclatura,
                new NcmAplicavelService(new FakeAplicavelRepository()),
                new NbsAplicavelService(new FakeAplicavelRepository())),
            NullLogger<ValidacaoNomenclaturaAdapter>.Instance);
        var processador = new ProcessadorItemSimples(
            new SimplesNacionalCalculoService(),
            new ResolucaoClassificacaoItemSimples(_classificacoes, _parametros),
            new ResolucaoAtividadeItemSimples(_atividades),
            adapter, NullLogger<ProcessadorItemSimples>.Instance);
        return new(new ValidacaoGlobalSimples(_parametros), _parametros, processador);
    }

    private static OperacaoSimplesInput Operacao(string data, string? tpDoc, string? crt, string? tpRegime,
        params ItemSimplesInput[] itens) => OperacaoCompraGov(data, tpDoc, crt, tpRegime, null, itens);

    private static OperacaoSimplesInput OperacaoCompraGov(string data, string? tpDoc, string? crt, string? tpRegime,
        string? tpEnteGov, params ItemSimplesInput[] itens) => new()
        {
            Id = "507f1f77bcf86cd799439011",
            Versao = "2.0.0",
            Data = data,
            TpDoc = tpDoc,
            CRT = crt,
            TpRegimeIBSCBS = tpRegime,
            TpEnteGov = tpEnteGov,
            Itens = [.. itens],
        };

    private static ItemSimplesInput Item(int? numero, string? cAtivSN, string? cClassTrib, string? pIbs, string? pCbs,
        string baseCalculo = "1000.00") => new()
        {
            Numero = numero,
            CAtivSN = cAtivSN,
            CClassTrib = cClassTrib,
            BaseCalculo = baseCalculo,
            ValorImpostoSeletivo = "0.00",
            PIBSSN = pIbs,
            PCBSSN = pCbs,
        };

    private static ItemSimplesInput ItemPadrao(string? cAtivSN, string? cClassTrib) =>
        Item(1, cAtivSN, cClassTrib, "1.25", "2.75");

    private void StubClassTrib(string codigo, int tpRBSN) => _classificacoes.Vigentes[codigo] = (tpRBSN, 1);

    private void StubAtividade(string cAtivSN, long id, long vinculos = 1, bool naoTributavel = false) =>
        _atividades.Vigentes[cAtivSN] = (id, vinculos, naoTributavel);

    private ObservabilidadeSimplesDomain Processar(string tpDoc, string crt, params ItemSimplesInput[] itens) =>
        Servico().ProcessarOperacao(Operacao(DataPadrao, tpDoc, crt, null, itens), BaseUrl);

    private ObjetoSimplesDomain Unico(ItemSimplesInput item, string tpDoc = "55", string crt = "1") =>
        Assert.Single(Processar(tpDoc, crt, item).Objetos!);

    private string[] CodigosDoErroGlobal(OperacaoSimplesInput operacao) =>
        [.. Assert.Throws<ErrosCalculoException>(() => Servico().ProcessarOperacao(operacao, BaseUrl))
            .Erros.Select(erro => erro.Code!)];

    private static string[] Codigos(ObjetoSimplesDomain objeto) => [.. objeto.Erros!.Select(erro => erro.Code!)];

    private static void Igual(string esperado, BigDecimal? atual) =>
        Assert.Equal(0, BigDecimal.Parse(esperado).CompareTo(atual!.Value));

    [Fact]
    public void Caso18_cAtivSNAusente_naoCalculadoEContribuiSoParaVRBSNtot()
    {
        StubClassTrib("000001", 1);

        var resultado = Processar("55", "1", ItemPadrao(null, "000001"));

        var objeto = Assert.Single(resultado.Objetos!);
        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, objeto.EstadoItem);
        Igual("1000.00", objeto.TribCalc!.VRBSNitem);
        Assert.Equal(1, objeto.TribCalc.TpRBSN);
        Assert.Equal("Receita bruta - interna", objeto.TribCalc.TpRBSNDescricao);
        Assert.Null(objeto.TribCalc.VIBSSN);
        Assert.Null(objeto.TribCalc.VCBSSN);
        Igual("1000.00", resultado.Total!.VRBSNtot);
        Assert.Null(resultado.Total.VIBSSNtot);
        Assert.Null(resultado.Total.VCBSSNtot);
        Assert.Null(resultado.Total.TotalIs);
        Assert.Null(resultado.Total.TotalTributos);
    }

    [Fact]
    public void Caso19_cAtivSNSemLinhaNoCatalogo_naoCalculado()
    {
        StubClassTrib("000001", 1);

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, Unico(ItemPadrao("99", "000001")).EstadoItem);
    }

    [Fact]
    public void Caso20_atividadeComVinculoParaOTpDoc_calculadoNormalmente()
    {
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        var objeto = Unico(ItemPadrao("01", "000001"));

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
        Igual("12.50", objeto.TribCalc!.VIBSSN);
        Igual("27.50", objeto.TribCalc.VCBSSN);
    }

    [Theory]
    [InlineData("55")]
    [InlineData("65")]
    public void AtividadeSemVinculoAlgum_naoCalculadaEmTpDocNenhum(string tpDoc)
    {
        StubClassTrib("000001", 1);
        StubAtividade("05", 5, 0);

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, Unico(ItemPadrao("05", "000001"), tpDoc).EstadoItem);
    }

    private EstadoItemSimplesEnum EstadoComVinculos(string cAtivSN, long vinculos)
    {
        StubClassTrib("000001", 1);
        StubAtividade(cAtivSN, 12, vinculos);
        return Unico(ItemPadrao(cAtivSN, "000001")).EstadoItem!.Value;
    }

    [Fact]
    public void AtividadeVinculadaApenasAOutroTpDoc_naoCalculado() =>
        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, EstadoComVinculos("12", 0));

    [Fact]
    public void AtividadeVinculadaAoTpDocDaOperacao_calculado() =>
        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, EstadoComVinculos("01", 1));

    [Fact]
    public void VinculoComVigenciaEncerrada_ehIgnorado_atividadeFicaInadmissivel() =>
        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, EstadoComVinculos("01", 0));

    [Fact]
    public void Caso21_atividadeNaoTributavelComReceitaTributavel_erroDeItem()
    {
        StubClassTrib("000001", 1);
        StubAtividade("90", 15, naoTributavel: true);

        var resultado = Processar("55", "1", ItemPadrao("90", "000001"));

        var objeto = Assert.Single(resultado.Objetos!);
        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-023", Codigos(objeto));
        Assert.Null(objeto.TribCalc);
        Assert.Null(resultado.Total);
    }

    [Fact]
    public void AtividadeNaoTributavelComTpRBSN0_calculadoComTudoZero()
    {
        StubClassTrib("410001", 0);
        StubAtividade("90", 15, naoTributavel: true);

        var objeto = Unico(ItemPadrao("90", "410001"));

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
        Igual("0", objeto.TribCalc!.VRBSNitem);
        Assert.Equal(0, objeto.TribCalc.TpRBSN);
        Igual("0", objeto.TribCalc.VIBSSN);
        Igual("0", objeto.TribCalc.VCBSSN);
    }

    [Fact]
    public void CClassTribNaoImplementado_estadoNaoImplementadoSemCalculoNemTotal()
    {
        _classificacoes.NaoImplementadas.Add("620001");

        var resultado = Processar("55", "1", ItemPadrao("01", "620001"));

        var objeto = Assert.Single(resultado.Objetos!);
        Assert.Equal(EstadoItemSimplesEnum.NAO_IMPLEMENTADO, objeto.EstadoItem);
        Assert.Equal(["VSN-027"], Codigos(objeto));
        var erro = objeto.Erros![0];
        Assert.Equal("#/itens/0/cClassTrib", erro.Pointer);
        Assert.Equal(BaseUrl + "/calculadora/observabilidade/simples-nacional/erros?codigo=VSN-027", erro.Type);
        Assert.Contains("620001", erro.Detail);
        Assert.Null(objeto.TribCalc);
        Assert.Null(resultado.Total);
    }

    [Fact]
    public void CClassTribNaoImplementado_ehAPrimeiraConsultaEEncerraOItem()
    {
        _classificacoes.NaoImplementadas.Add("800001");

        var objeto = Unico(Item(1, "01", "800001", null, null, "-10.00"));

        Assert.Equal(EstadoItemSimplesEnum.NAO_IMPLEMENTADO, objeto.EstadoItem);
        Assert.Equal(["VSN-027"], Codigos(objeto));
        Assert.Equal(["naoImplementados:800001"], _classificacoes.Consultas);
        Assert.Equal(0, _atividades.Consultas);
    }

    [Fact]
    public void CClassTribNaoImplementado_prevaleceSobreNumeroAusente()
    {
        _classificacoes.NaoImplementadas.Add("620001");

        var objeto = Unico(Item(null, "01", "620001", "1.25", "2.75"));

        Assert.Equal(1, objeto.NObj);
        Assert.Equal(EstadoItemSimplesEnum.NAO_IMPLEMENTADO, objeto.EstadoItem);
        Assert.Equal(["VSN-010", "VSN-027"], Codigos(objeto));
    }

    [Fact]
    public void CClassTribNaoImplementado_naoContaminaOsDemaisItensNemOsTotais()
    {
        _classificacoes.NaoImplementadas.Add("620001");
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        var resultado = Processar("55", "1",
            Item(1, "01", "620001", "1.25", "2.75"), Item(2, "01", "000001", "1.25", "2.75"));

        Assert.Equal([EstadoItemSimplesEnum.NAO_IMPLEMENTADO, EstadoItemSimplesEnum.CALCULADO],
            resultado.Objetos!.Select(objeto => objeto.EstadoItem));
        Igual("1000.00", resultado.Total!.VRBSNtot);
        Igual("12.50", resultado.Total.VIBSSNtot);
        Igual("27.50", resultado.Total.VCBSSNtot);
    }

    [Fact]
    public void CClassTribImplementado_segueOFluxoNormal()
    {
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, Unico(ItemPadrao("01", "000001")).EstadoItem);

        var data = DateOnly.Parse(DataPadrao);
        Assert.Contains("naoImplementados:000001", _classificacoes.Consultas);
        Assert.Equal([(55L, data)], _parametros.SiglasConsultadas);
        Assert.Equal([(SiglasDFeEnum.NFE, "000001", data)], _nomenclatura.Consultas);
    }

    [Fact]
    public void CClassTribAusente_naoConsultaImplementacao()
    {
        var objeto = Unico(ItemPadrao("01", " "));

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-020", Codigos(objeto));
        Assert.Empty(_classificacoes.Consultas);
    }

    [Fact]
    public void Caso22_cClassTribDesconhecido_erroDeItem()
    {
        var objeto = Unico(ItemPadrao("01", "999999"));

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-021", Codigos(objeto));
    }

    [Fact]
    public void CClassTribIncompativelComTpDoc_erroDeItem()
    {
        _classificacoes.Vigentes["222001"] = (5, 0);

        var objeto = Unico(ItemPadrao("01", "222001"));

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-022", Codigos(objeto));
    }

    [Fact]
    public void CClassTribAusente_erroDeItem() =>
        Assert.Contains("VSN-020", Codigos(Unico(ItemPadrao("01", null))));

    [Fact]
    public void TipoReceitaBrutaSemLinhaVigente_erroDeItemVsn026()
    {
        StubClassTrib("000001", 1);
        _parametros.SemTipoReceita = true;

        var objeto = Unico(ItemPadrao("01", "000001"));

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-026", Codigos(objeto));
    }

    [Fact]
    public void RegimeSemLinhaVigente_erroGlobalVsn026()
    {
        _parametros.SemRegime = true;

        Assert.Contains("VSN-026",
            CodigosDoErroGlobal(Operacao(DataPadrao, "55", "1", null, ItemPadrao("01", "000001"))));
    }

    private void ExigirErroGlobal(string codigo, string? tpDoc, string? crt, string? tpRegime) =>
        Assert.Contains(codigo,
            CodigosDoErroGlobal(Operacao(DataPadrao, tpDoc, crt, tpRegime, ItemPadrao("01", "000001"))));

    [Fact]
    public void Caso23_tpRegimeIbsCbs1_regimeRegularForaDeEscopo() => ExigirErroGlobal("VSN-019", "55", "1", "1");

    [Fact]
    public void Caso24_crt4_meiForaDeEscopo() => ExigirErroGlobal("VSN-019", "55", "4", null);

    [Fact]
    public void Caso25_crt1ComTpRegime2_incompativel() => ExigirErroGlobal("VSN-018", "55", "1", "2");

    [Fact]
    public void Caso26_crt3SemTpRegime_regimeNormalPuroForaDeEscopo() => ExigirErroGlobal("VSN-019", "55", "3", null);

    [Fact]
    public void Caso27_tpDoc91_naoSuportado() => ExigirErroGlobal("VSN-015", "91", "1", null);

    [Fact]
    public void Caso28_tpDocAusente_erroGlobal() => ExigirErroGlobal("VSN-014", null, "1", null);

    [Fact]
    public void CrtAusente_erroGlobal() => ExigirErroGlobal("VSN-016", "55", null, null);

    [Fact]
    public void TpRegimeInvalido_erroGlobal() => ExigirErroGlobal("VSN-017", "55", "3", "9");

    [Fact]
    public void TpDocSemTratamento_rejeitadoGlobalmente()
    {
        foreach (var tpDoc in new[] { "77", "94", "95", "96" })
            ExigirErroGlobal("VSN-015", tpDoc, "1", null);
    }

    [Fact]
    public void DataInvalida_reportaApenasErroDeData_semVerificarSuporteDoTpDoc() =>
        Assert.Equal(["VSN-012"],
            CodigosDoErroGlobal(Operacao("2027-13-99", "55", "1", null, ItemPadrao("01", "000001"))));

    [Fact]
    public void Caso29_tpRBSN1SemPCbssn_erroDeAliquotaExigida()
    {
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        var objeto = Unico(Item(1, "01", "000001", "1.25", null));

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Contains("VSN-004", Codigos(objeto));
    }

    [Fact]
    public void Caso30_tpRBSN2SemAliquotas_calculadoComTudoZero()
    {
        StubClassTrib("410008", 2);
        StubAtividade("01", 1);

        var objeto = Unico(Item(1, "01", "410008", null, null));

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
        Igual("0", objeto.TribCalc!.VIBSSN);
        Igual("0", objeto.TribCalc.VCBSSN);
        Assert.Null(objeto.TribCalc.PIBSSN);
        Assert.Null(objeto.TribCalc.PCBSSN);
    }

    [Fact]
    public void Crt2_pIbssnNuncaExigida()
    {
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        var resultado = Processar("55", "2", Item(1, "01", "000001", null, "2.75"));

        var objeto = Assert.Single(resultado.Objetos!);
        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
        Assert.Null(objeto.TribCalc!.PIBSSN);
        Assert.Null(objeto.TribCalc.VIBSSN);
        Igual("27.50", objeto.TribCalc.VCBSSN);
        Assert.Null(resultado.Total!.VIBSSNtot);
        Assert.Null(resultado.Total.VIBSSNtotPendSusp);
    }

    private void ExigirErroCompraGov(string codigo, string data, string tpEnteGov) =>
        Assert.Contains(codigo, CodigosDoErroGlobal(
            OperacaoCompraGov(data, "55", "1", null, tpEnteGov, ItemPadrao("01", "000001"))));

    [Fact]
    public void Caso31_compraGovComDataForaDasVigencias_erroGlobal() =>
        ExigirErroCompraGov("VSN-025", "2025-06-01", "2");

    [Fact]
    public void TpEnteGovForaDoDominio_erroGlobal() => ExigirErroCompraGov("VSN-024", DataPadrao, "5");

    [Fact]
    public void TpEnteGovDaOperacao_aplicadoATodosOsItens()
    {
        StubClassTrib("000001", 1);
        StubAtividade("01", 1);

        var resultado = Servico().ProcessarOperacao(OperacaoCompraGov(DataPadrao, "55", "1", null, "1",
            Item(1, "01", "000001", "1.25", "2.75"), Item(2, "01", "000001", "1.25", "2.75")), BaseUrl);

        Assert.Equal(2, resultado.Objetos!.Count);
        Assert.All(resultado.Objetos!, objeto =>
        {
            Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
            Igual("0", objeto.TribCalc!.PIBSSN);
            Igual("0", objeto.TribCalc.VIBSSN);
            Igual("4.00", objeto.TribCalc.PCBSSN);
            Igual("40.00", objeto.TribCalc.VCBSSN);
        });
    }
}
