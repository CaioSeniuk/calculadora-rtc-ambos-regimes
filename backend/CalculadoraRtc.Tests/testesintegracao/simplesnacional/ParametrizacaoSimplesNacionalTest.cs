using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Domain.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte de ParametrizacaoSimplesNacionalTest.java.
public class ParametrizacaoSimplesNacionalTest(BancoGerado gerado) : IClassFixture<BancoGerado>
{
    private static readonly DateOnly DataPadrao = new(2027, 3, 15);

    private readonly ClassificacaoTributariaSimplesRepository _classificacoes = new(new BancoReferencia(gerado.Arquivo));

    private readonly ParametroCalculoSimplesService _parametros = Criar(new BancoReferencia(gerado.Arquivo));

    [Theory]
    [InlineData(2, "NF-e", true, "2027-03-15")]
    [InlineData(10, "NFS-e", false, "2027-03-15")]
    [InlineData(2, null, false, "2025-12-31")]
    public void TipoDfe_siglaENcmZeroSoNaVigencia(long tipoDfeId, string? sigla, bool permiteNcmZero, string data)
    {
        var dia = DateOnly.Parse(data);

        Assert.Equal(sigla, _parametros.BuscarSiglaVigentePorId(tipoDfeId, dia));
        Assert.Equal(permiteNcmZero, _parametros.PermiteNcmZeroVigentePorId(tipoDfeId, dia));
    }

    [Fact]
    public void CatalogoDeAtividades_indicadoresDeIss()
    {
        string[] comIss = ["07", "09", "10", "12", "13", "14"];
        string[] comBeneficio = ["12", "13"];

        Assert.All(Atividades().BuscarVigentes(DataPadrao), atividade =>
        {
            Assert.Equal(comIss.Contains(atividade.CAtivSN), atividade.IssNoSimples);
            Assert.Equal(comBeneficio.Contains(atividade.CAtivSN), atividade.AdmiteBeneficioMunicipal);
        });
    }

    [Fact]
    public void CatalogoDeAtividades_quinzeLinhasComCodigosOficiaisEIndicadorNaoTributavel()
    {
        var atividades = Atividades().BuscarVigentes(DataPadrao);
        var porOrdem = atividades.ToDictionary(a => a.Ordem);

        Assert.Equal(15, atividades.Count);
        Assert.All(Enumerable.Range(1, 14), ordem =>
        {
            Assert.Equal(ordem.ToString("00", System.Globalization.CultureInfo.InvariantCulture), porOrdem[ordem].CAtivSN);
            Assert.False(porOrdem[ordem].NaoTributavel);
            Assert.Equal(ordem == 9 ? "III" : null, porOrdem[ordem].AnexoComFatorR);
        });
        Assert.Equal(("90", true), (porOrdem[15].CAtivSN, porOrdem[15].NaoTributavel));
        Assert.Null(porOrdem[15].AnexoSemFatorR);
        Assert.Null(porOrdem[15].AnexoComFatorR);
        Assert.Equal("V", porOrdem[9].AnexoSemFatorR);
        Assert.Contains("7.02 e 7.05", porOrdem[12].Descricao);
        Assert.Contains("7.02 e 7.05", porOrdem[13].Descricao);
        Assert.Contains("ferroviário", porOrdem[10].Descricao);
        Assert.Contains("16.01", porOrdem[10].Descricao);
    }

    [Fact]
    public void AssociativaDeAtividades_vinculosVigentesConformeACarga()
    {
        var porId = Atividades().BuscarVigentes(DataPadrao).ToDictionary(a => a.Id, a => a.CAtivSN);
        var vinculos = Atividades().BuscarVinculosTpDocVigentes(DataPadrao);
        var porCodigo = vinculos.ToLookup(v => porId[v.AtividadeId], v => v.TpDoc);

        Assert.Equal(29, vinculos.Count);
        Assert.All(["01", "02", "03", "04"], codigo => Assert.Equal([55, 65], porCodigo[codigo].Order()));
        Assert.All(["07", "08", "09", "10", "11", "12", "13", "14"],
            codigo => Assert.Equal([91], porCodigo[codigo].Order()));
        Assert.Equal([57, 63, 67, 93], porCodigo["05"].Order());
        Assert.Equal([62], porCodigo["06"].Order());
        Assert.Equal([55, 57, 62, 63, 65, 67, 91, 93], porCodigo["90"].Order());
    }

    private AtividadeSimplesRepository Atividades() => new(new BancoReferencia(gerado.Arquivo));

    [Theory]
    [InlineData(55, true)]
    [InlineData(65, true)]
    [InlineData(91, true)]
    [InlineData(57, true)]
    [InlineData(67, true)]
    [InlineData(63, true)]
    [InlineData(93, true)]
    [InlineData(62, true)]
    [InlineData(97, false)]
    [InlineData(83, false)]
    public void TiposDeDocumentoSuportados(int tpDoc, bool suportado) =>
        Assert.Equal(suportado, _parametros.TpDocSuportado(tpDoc, DataPadrao));

    [Theory]
    [InlineData(0, "Não é receita bruta", false, "0", false, false, false)]
    [InlineData(1, "Receita bruta - interna", true, "1", false, true, true)]
    [InlineData(2, "Receita bruta - interna sem cálculo de IBS e CBS", true, "0", false, false, true)]
    [InlineData(3, "Receita bruta - exportação direta", true, "0", false, false, true)]
    [InlineData(4, "Receita bruta - exportação indireta", true, "1", true, true, true)]
    [InlineData(5, "Receita bruta - mercado interno e exportação", true, "0.5", false, true, true)]
    [InlineData(9, "Fornecimento incompatível com SN", true, "0", false, false, false)]
    public void TiposDeReceitaBruta_cargaConformeAMatrizDaNt(int codigo, string descricao, bool compoeReceita,
        string fator, bool pendenteSuspenso, bool exigeAliquota, bool vedadoNaoTributavel)
    {
        foreach (var data in new[] { DataPadrao, new DateOnly(2028, 6, 15), new DateOnly(2033, 6, 15) })
        {
            var tipo = _parametros.BuscarTipoReceitaBruta(codigo, data);

            Assert.NotNull(tipo);
            Assert.Equal(descricao, tipo.Descricao);
            Assert.Equal(compoeReceita, tipo.CompoeReceita);
            Assert.False(tipo.ImpostoSeletivoCompoeReceita);
            Assert.Equal(0, BigDecimal.Parse(fator).CompareTo(tipo.FatorReceita));
            Assert.Equal(pendenteSuspenso, tipo.PendenteSuspenso);
            Assert.Equal(exigeAliquota, tipo.ExigeAliquota);
            Assert.Equal(vedadoNaoTributavel, tipo.VedadoNaoTributavel);
        }
    }

    [Theory]
    [InlineData(RegimeCalculoSimplesEnum.CRT_1, true, DestinoValorSimplesEnum.DEVIDO, DestinoValorSimplesEnum.PENDENTE_SUSPENSO)]
    [InlineData(RegimeCalculoSimplesEnum.CRT_2, false, DestinoValorSimplesEnum.DEVIDO, DestinoValorSimplesEnum.PENDENTE_SUSPENSO)]
    [InlineData(RegimeCalculoSimplesEnum.CRT_3_TPREGIME_2, true, DestinoValorSimplesEnum.PENDENTE_SUSPENSO, DestinoValorSimplesEnum.ZERO)]
    public void MatrizDeRegime_cargaConformeANt(RegimeCalculoSimplesEnum regime, bool geraIbs,
        DestinoValorSimplesEnum devido, DestinoValorSimplesEnum pendenteSuspenso)
    {
        var vigente = _parametros.BuscarRegimeApuracao(regime, DataPadrao);

        Assert.NotNull(vigente);
        Assert.Equal(geraIbs, vigente.GeraIbs);
        Assert.Equal(devido, vigente.DestinoDevido);
        Assert.Equal(pendenteSuspenso, vigente.DestinoPendenteSuspenso);
    }

    [Fact]
    public void TiposDeDocumento_caracteristicasDoCalculoPorDocumento()
    {
        foreach (var tpDoc in new[] { 55, 65, 57, 67, 63, 93, 62 })
        {
            var documento = _parametros.BuscarTipoDfeCalculo(tpDoc, DataPadrao)!;
            Assert.Equal(VocabularioRegimeSimplesEnum.CRT, documento.VocabularioRegime);
            Assert.Null(documento.CasasAliquotaCalculo);
            Assert.Null(documento.MaximoItens);
            Assert.True(documento.AdmiteImpostoSeletivo);
        }

        var nfse = _parametros.BuscarTipoDfeCalculo(91, DataPadrao)!;
        Assert.Equal(VocabularioRegimeSimplesEnum.NFSE, nfse.VocabularioRegime);
        Assert.Equal(2, nfse.CasasAliquotaCalculo);
        Assert.Equal(1, nfse.MaximoItens);
        Assert.False(nfse.AdmiteImpostoSeletivo);
        Assert.Null(_parametros.BuscarTipoDfeCalculo(97, DataPadrao));
    }

    [Theory]
    [InlineData(1, null, CodigoRegimeApuracaoSimplesEnum.SN_PLENO)]
    [InlineData(2, null, CodigoRegimeApuracaoSimplesEnum.SN_SUBLIMITE)]
    [InlineData(1, 1, CodigoRegimeApuracaoSimplesEnum.SOMENTE_RECEITA)]
    [InlineData(2, 1, CodigoRegimeApuracaoSimplesEnum.SOMENTE_RECEITA)]
    [InlineData(3, 2, CodigoRegimeApuracaoSimplesEnum.PENDENTE)]
    public void Enquadramento_porCrt(int crt, int? tpRegime, CodigoRegimeApuracaoSimplesEnum codigo) =>
        Assert.Equal(codigo, PorCrt(crt, tpRegime)?.Codigo);

    [Theory]
    [InlineData(3, 1, CodigoRegimeApuracaoSimplesEnum.SN_PLENO)]
    [InlineData(3, 2, CodigoRegimeApuracaoSimplesEnum.SN_SUBLIMITE)]
    [InlineData(3, 3, CodigoRegimeApuracaoSimplesEnum.SOMENTE_RECEITA)]
    [InlineData(4, 1, CodigoRegimeApuracaoSimplesEnum.PENDENTE)]
    [InlineData(4, 2, CodigoRegimeApuracaoSimplesEnum.PENDENTE_SUBLIMITE)]
    [InlineData(4, 3, CodigoRegimeApuracaoSimplesEnum.SOMENTE_RECEITA)]
    public void Enquadramento_porNfse(int opSimpNac, int regAp, CodigoRegimeApuracaoSimplesEnum codigo) =>
        Assert.Equal(codigo, PorNfse(opSimpNac, regAp)?.Codigo);

    [Fact]
    public void Enquadramento_combinacoesValidasSemLinha_foraDoEscopo()
    {
        Assert.Null(PorCrt(3, null));
        Assert.Null(PorCrt(4, null));
        foreach (var opSimpNac in new[] { 1, 2 })
            Assert.All(new[] { 1, 2, 3 }, regAp => Assert.Null(PorNfse(opSimpNac, regAp)));
        Assert.Null(_parametros.BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.CRT, null, null, 3, 1, DataPadrao));
    }

    [Fact]
    public void RegimesDeApuracao_comportamentoPorCodigoNeutro()
    {
        var sublimite = PorNfse(4, 2)!;
        Assert.False(sublimite.GeraIbs);
        Assert.Equal(DestinoValorSimplesEnum.ZERO, sublimite.DestinoPendenteSuspenso);

        var somenteReceita = PorCrt(1, 1)!;
        Assert.False(somenteReceita.CalculaTributos);
        Assert.Null(somenteReceita.GeraIbs);
        Assert.Null(somenteReceita.DestinoDevido);
        Assert.Null(somenteReceita.DestinoPendenteSuspenso);

        Assert.Equal(1, PorCrt(1, null)!.Id);
        Assert.Equal(2, PorCrt(2, null)!.Id);
        Assert.Equal(3, PorCrt(3, 2)!.Id);
        Assert.Equal(PorCrt(2, null)!.Id, PorNfse(3, 2)!.Id);
    }

    [Fact]
    public void FatorCompraGov_eSituacoesIss_conformeAVigencia()
    {
        Assert.Equal(0, BigDecimal.Parse("0.1").CompareTo(
            _parametros.BuscarFatorTransicaoCompraGov(new DateOnly(2029, 1, 1))!.Value));
        Assert.Null(_parametros.BuscarFatorTransicaoCompraGov(new DateOnly(2026, 12, 31)));
        var situacoes = _parametros.BuscarSituacoesIssParAliquota(DataPadrao);
        Assert.NotEmpty(situacoes);
        Assert.Equal(situacoes.OrderBy(s => s.Ordem).ThenBy(s => s.Id), situacoes);
        Assert.Empty(_parametros.BuscarSituacoesIssParAliquota(new DateOnly(2026, 12, 31)));
    }

    private static ParametroCalculoSimplesService Criar(BancoReferencia banco) => new(
        new TipoDfeCalculoSimplesRepository(banco),
        new TipoReceitaBrutaSimplesRepository(banco),
        new EnquadramentoRegimeSimplesRepository(banco),
        new TransicaoAliquotaCompraGovSimplesRepository(banco),
        new SituacaoIssParAliquotaSimplesRepository(banco));

    private RegimeApuracaoSimples? PorCrt(int crt, int? tpRegime) =>
        _parametros.BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.CRT, crt, tpRegime, null, null, DataPadrao);

    private RegimeApuracaoSimples? PorNfse(int opSimpNac, int regAp) =>
        _parametros.BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.NFSE, null, null, opSimpNac, regAp, DataPadrao);

    [Theory]
    [InlineData("550023 620001 620002 620006 620007 800001 800002 810001 811001 811003 830001 221002 221004", true)]
    [InlineData("820001 820002 820003 820004 820005 820006 820007 820008 820009 000001 410001 010001 222001 999999", false)]
    public void ClassificacoesSemTratamentoImplementado_conformeACargaVigente(string codigos, bool semImplementacao) =>
        Assert.All(codigos.Split(' '), codigo => Assert.Equal(
            semImplementacao, _classificacoes.ContarTratamentosNaoImplementados(codigo, DataPadrao) > 0));

    [Theory]
    [InlineData("220001")]
    [InlineData("220002")]
    [InlineData("220003")]
    public void ClassificacaoSemImplementacaoEncerradaEm2026_naoContaEm2027(string codigo)
    {
        Assert.True(_classificacoes.ContarTratamentosNaoImplementados(codigo, new DateOnly(2026, 1, 1)) > 0);
        Assert.Equal(0, _classificacoes.ContarTratamentosNaoImplementados(codigo, DataPadrao));
    }

    [Fact]
    public void ConsultasDeClassificacaoEAtividade_usadasPeloCalculo()
    {
        var classificacao = Assert.Single(_classificacoes.BuscarVigentes("000001", DataPadrao));
        var atividades = new AtividadeSimplesCalculoRepository(new BancoReferencia(gerado.Arquivo));
        var atividade = atividades.BuscarVigentesPorCAtivSN("09", DataPadrao)[0];

        Assert.Equal("000001", classificacao.Codigo);
        Assert.True(_classificacoes.ContarVinculosComTpDoc("000001", 55, DataPadrao) > 0);
        Assert.Equal(("V", "III", true), (atividade.AnexoSemFatorR, atividade.AnexoComFatorR, atividade.IssNoSimples));
        Assert.True(atividades.ContarVinculosComTpDoc(atividade.Id, 91, DataPadrao) > 0);
        Assert.Equal(0, atividades.ContarVinculosComTpDoc(atividade.Id, 55, DataPadrao));
    }

    [Theory]
    [InlineData("NFe")]
    [InlineData("NFSe")]
    public void NomenclaturaDaTributacaoIntegral_naoExigeCodigo(string sigla)
    {
        var banco = new BancoReferencia(gerado.Arquivo);
        var service = new NomenclaturaService(
            new ClassificacaoTributariaRepository(banco), new NcmAplicavelRepository(banco), new NbsAplicavelRepository(banco));

        Assert.Equal(NomenclaturaResultEnum.SEM,
            service.DeterminarNomenclatura(SiglasDFe.PorSiglaNormalizada(sigla), "000001", DataPadrao));
        Assert.Throws<ClassificacaoTributariaNaoEncontradaException>(
            () => service.DeterminarNomenclatura(SiglasDFeEnum.NFE, "999999", DataPadrao));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void VinculoDeAnexo_consultasRodamNoBancoReal(bool ncm)
    {
        var banco = new BancoReferencia(gerado.Arquivo);
        var (nome, repositorio) = ncm
            ? ("NCM", (IAplicavelRepository)new NcmAplicavelRepository(banco))
            : ("NBS", new NbsAplicavelRepository(banco));
        var (codigo, id, inicio) = banco.Consultar(
            $"SELECT {nome}A_{nome}_CD, {nome}A_CLTR_ID, {nome}A_INICIO_VIGENCIA FROM {nome}_APLICAVEL LIMIT 1",
            linha => (linha.GetString(0), linha.GetInt64(1), DateOnly.Parse(linha.GetString(2), System.Globalization.CultureInfo.InvariantCulture)))[0];

        Assert.True(repositorio.Tem(id, inicio));
        Assert.True(repositorio.TemAplicavel(codigo, id, inicio));
        repositorio.TemExcecao(codigo, id, inicio);
        repositorio.TemAplicavelSemExcecao(codigo, id, inicio);
    }
}
