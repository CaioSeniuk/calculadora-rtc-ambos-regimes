using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.SimplesNacional.Validation;
using CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;
using Microsoft.Extensions.Logging.Abstractions;
using Regime = CalculadoraRtc.Api.SimplesNacional.Enumeration.CodigoRegimeApuracaoSimplesEnum;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

internal sealed class FakeNcmQueFalha(string codigoQueFalha) : INcmRepository
{
    public bool ExisteNcm(string ncm, DateOnly data) =>
        ncm == codigoQueFalha ? throw new InvalidOperationException("banco indisponível") : true;
}

internal sealed class ResolvedorFixo : IResolvedorAliquotasItem
{
    public int Chamadas { get; private set; }

    public AliquotasItemSimples Resolver(DadosAliquotasItem dados, ItemCollectorSimples collector)
    {
        Chamadas++;
        return new(BigDecimal.Parse("0.0263"), BigDecimal.Parse("2.3874"));
    }
}

public partial class Teste_EfeitosPorFamiliaSimples
{
    private static readonly DateOnly Data = new(2027, 3, 15);
    private const string BaseUrl = "http://localhost/api";

    private readonly FakeClassificacoesPorCodigo _classificacoes = new() { Vigentes = { ["000001"] = (1, 1) } };
    private readonly FakeAtividadesDaCarga _atividades = new();
    private readonly ResolvedorFixo _resolvedor = new();
    private bool _existeNomenclatura = true;
    private NomenclaturaResultEnum _exigencia = NomenclaturaResultEnum.SEM;
    private INcmRepository? _ncms;

    private ProcessadorItemSimples Processador(IParametroReceitaBruta? parametros = null)
    {
        var repositorio = new FakeNcmNbsRepository(_existeNomenclatura);
        var nomenclatura = new ValidacaoNomenclaturaAdapter(_ncms ?? repositorio, repositorio,
            new ValidacaoNomenclaturaService(new FakeNomenclaturaService(_exigencia),
                new NcmAplicavelService(new FakeAplicavelRepository()),
                new NbsAplicavelService(new FakeAplicavelRepository())),
            NullLogger<ValidacaoNomenclaturaAdapter>.Instance);
        return new(new SimplesNacionalCalculoService(),
            new ResolucaoClassificacaoItemSimples(_classificacoes, parametros ?? new FakeParametrosNaoAssistido()),
            new ResolucaoAtividadeItemSimples(_atividades), nomenclatura,
            NullLogger<ProcessadorItemSimples>.Instance);
    }

    private static ContextoItemSimples ContextoNfse(Regime regime, bool ncmZero = false) => new(
        Data, 91, CargaNaoAssistido.Regime(regime), null, null, "NFSe", ncmZero,
        VocabularioRegimeSimplesEnum.NFSE, true, false, 2);

    private ObjetoSimplesDomain Processar(EntradaItemSimples item, Regime regime = Regime.SOMENTE_RECEITA,
        bool ncmZero = false) =>
        Processador().Processar(item, _resolvedor, 0, ContextoNfse(regime, ncmZero), BaseUrl).Objeto;

    private static EntradaItemSimples Entrada(string? ncm = null, string? nbs = null, string? @base = "1000.00",
        string cAtivSN = "07", string? vIs = null) => new(1, cAtivSN, "000001", @base, vIs, ncm, nbs);

    private static string Codigo(ObjetoSimplesDomain objeto) => objeto.Erros![0].Code!;

    [Fact]
    public void NomenclaturaAusente_eValidadaQuandoClassificacaoExigeCodigo()
    {
        _exigencia = NomenclaturaResultEnum.MISTO;

        var item = Processar(Entrada());

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, item.EstadoItem);
        Assert.Equal("VSN-044", Codigo(item));
    }

    [Fact]
    public void NomenclaturasSimultaneas_mapeiaPrimeiraFalhaEConservaMensagem()
    {
        var item = Processar(Entrada("22030000", "114051000"));

        Assert.Equal("VSN-041", Codigo(item));
        Assert.Equal("Não é permitido informar NCM e NBS simultaneamente para um item", item.Erros![0].Detail);
    }

    [Theory]
    [InlineData("22030000", null, "VSN-049", "NCM de código 22030000 não encontrada para a data 2027-03-15")]
    [InlineData(null, "114051000", "VSN-050", "NBS de código 114051000 não encontrada para a data 2027-03-15")]
    public void NomenclaturaInexistente_mapeiaMensagemDaExcecao(
        string? ncm, string? nbs, string codigo, string detalhe)
    {
        _existeNomenclatura = false;

        var item = Processar(Entrada(ncm, nbs));

        Assert.Equal((codigo, detalhe), (Codigo(item), item.Erros![0].Detail));
    }

    [Fact]
    public void NomenclaturaValida_eProcessadaSemErro()
    {
        _exigencia = NomenclaturaResultEnum.NBS;

        var item = Processar(Entrada(nbs: "114051000"));

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, item.EstadoItem);
        Assert.Null(item.Erros);
    }

    [Theory]
    [InlineData("00", null)]
    [InlineData("00000000", null)]
    [InlineData("00", "001234567")]
    public void NcmZeroPermitido_converteSomenteOsDoisCodigosExatos(string ncm, string? nbs) =>
        Assert.Null(Processar(Entrada(ncm, nbs), ncmZero: true).Erros);

    [Fact]
    public void NcmZeroNaoPermitido_oitoZerosEhUmNcmComum() =>
        // continua sendo NCM, que a NFS-e não admite
        Assert.Equal("VSN-045", Codigo(Processar(Entrada("00000000"))));

    [Theory]
    [InlineData("00")]
    [InlineData("000000000")]
    [InlineData(" 00 ")]
    public void NcmZeroNaoPermitido_preservaLiterais(string ncm) =>
        Assert.Equal("VSN-051", Codigo(Processar(Entrada(ncm))));

    [Fact]
    public void ConversaoDeNcmZeroAindaPodeExigirNomenclatura()
    {
        _exigencia = NomenclaturaResultEnum.MISTO;

        Assert.Equal("VSN-044", Codigo(Processar(Entrada("00"), ncmZero: true)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void NcmAusente_naoNormalizaZerosDoNbs(string? ncm) =>
        Assert.Null(Processar(Entrada(ncm, "000000000"), ncmZero: true).Erros);

    [Fact]
    public void NbsEmBranco_naoEhNormalizado() =>
        Assert.Equal("VSN-051", Codigo(Processar(Entrada(nbs: "         "), ncmZero: true)));

    [Fact]
    public void NomenclaturaIncompativel_apontaCampoInformadoEPreservaMensagem()
    {
        _exigencia = NomenclaturaResultEnum.NCM;

        var item = Processar(Entrada(nbs: "114051000"));

        Assert.Equal(("VSN-045", "#/itens/0/nbs"), (Codigo(item), item.Erros![0].Pointer));
        Assert.Equal("NBS não permitida para a Classificação Tributária de código 000001 no tipo de documento NFSe",
            item.Erros[0].Detail);
    }

    [Fact]
    public void PrioridadeVsn027_precedeEstruturaNomenclatura()
    {
        _classificacoes.NaoImplementadas.Add("000001");

        Assert.Equal("VSN-027", Codigo(Processar(Entrada("22030000", "114051000"))));
    }

    [Fact]
    public void BaseEIsValidamAntesDaEstruturaNomenclatura()
    {
        var item = Processar(Entrada("22030000", "114051000", null));

        Assert.Equal(["VSN-001", "VSN-041"], item.Erros!.Select(erro => erro.Code));
    }

    [Fact]
    public void ErroAnteriorSuprimeObrigatoriedadeDeNomenclaturaAusente()
    {
        _exigencia = NomenclaturaResultEnum.NCM;

        var item = Processar(Entrada(@base: null));

        Assert.Equal("VSN-001", Assert.Single(item.Erros!).Code);
    }

    [Fact]
    public void FalhaTecnicaEstrutural_ficaNoItemSemInterromperOsDemais()
    {
        _ncms = new FakeNcmQueFalha("22030000");

        var falha = Processar(Entrada("22030000"));
        var seguinte = Processar(Entrada());

        Assert.Equal((EstadoItemSimplesEnum.FALHA_TECNICA, "VSN-999"), (falha.EstadoItem, Codigo(falha)));
        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, seguinte.EstadoItem);
    }

    [Fact]
    public void Nfse_impostoSeletivoDiferenteDeZero_vsn035()
    {
        var item = Processar(Entrada(vIs: "10.00"), Regime.SN_PLENO);

        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, item.EstadoItem);
        Assert.Equal(("VSN-035", "#/itens/0/valorImpostoSeletivo"), (Codigo(item), item.Erros![0].Pointer));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("0.00")]
    public void Nfse_impostoSeletivoAusenteOuZero_aceito(string? vIs)
    {
        var item = Processar(Entrada(vIs: vIs), Regime.SN_PLENO);

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, item.EstadoItem);
        Assert.Null(item.TribCalc!.IS);
        Valor("23.90", item.TribCalc.VCBSSN);
    }

    [Fact]
    public void CAtivSNDeUmDigito_completadoComZero()
    {
        var item = Processar(Entrada(cAtivSN: "7"), Regime.SN_PLENO);

        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, item.EstadoItem);
        Assert.Equal(["07"], _atividades.Consultas);
        Assert.Equal("07", ResolucaoAtividadeItemSimples.Normalizar(" 7 ", true));
        Assert.Equal("7", ResolucaoAtividadeItemSimples.Normalizar("7", false));
    }

    [Fact]
    public void SomenteReceita_naoConsultaAtividadeNemAliquotas()
    {
        var item = Processar(Entrada());

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, item.EstadoItem);
        Valor("1000.00", item.TribCalc!.VRBSNitem);
        Assert.Empty(_atividades.Consultas);
        Assert.Equal(0, _resolvedor.Chamadas);
    }

    private (CalculoSimplesUnificadoService, FakeParametrosNaoAssistido) Unificado()
    {
        var parametros = new FakeParametrosNaoAssistido { Regime = CargaNaoAssistido.Regime(Regime.SOMENTE_RECEITA) };
        return (new(new ValidacaoOperacaoUnificada(parametros), parametros, Processador(parametros)), parametros);
    }

    private static OperacaoSimplesNaoAssistidaInput OperacaoNfse(int itens) => new()
    {
        Id = "op",
        Versao = "3.0.0",
        Data = "2027-03-15",
        TpDoc = "91",
        OpSimpNac = "3",
        RegApIBSCBSSN = "1",
        RegApTribSN = "1",
        Itens = [.. Enumerable.Range(1, itens).Select(n => new ItemSimplesUnificadoInput
        {
            Numero = n, CAtivSN = "07", CClassTrib = "000001", BaseCalculo = "1000.00",
        })],
    };

    [Fact]
    public void Nfse_maisDeUmItem_vsn034()
    {
        var (unificado, _) = Unificado();

        var erro = Assert.Throws<ErrosCalculoException>(() => unificado.Processar(OperacaoNfse(2), BaseUrl));

        Assert.Equal(("VSN-034", "#/itens"), (erro.Erros[0].Code, erro.Erros[0].Pointer));
    }

    [Fact]
    public void NaoAssistido_resolveSiglaDaLinhaDeDocumentoSelecionada()
    {
        var (unificado, parametros) = Unificado();

        unificado.Processar(OperacaoNfse(1), BaseUrl);

        Assert.Equal([910L], parametros.SiglasConsultadas);
        Assert.Equal([910L], parametros.NcmZeroConsultados);
    }

    [Fact]
    public void ContextoClassico_comportamentoDeSempre()
    {
        var classico = new ContextoItemSimples(
            Data, 91, CargaNaoAssistido.Regime(Regime.SN_PLENO), null, null, "NFSe", false);

        Assert.Null(classico.VocabularioTipoReceita);
        Assert.Null(classico.CasasAliquotaCalculo);
        Assert.True(classico.AdmiteImpostoSeletivo);
        Assert.False(classico.NormalizarCAtivSN);
    }
}
