using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Service;

using Tipo = CalculadoraRtc.Api.SimplesNacional.Enumeration.TipoAliquotaSimplesEnum;
using Regra = CalculadoraRtc.Api.SimplesNacional.Enumeration.RegraAliquotaSimplesEnum;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

// Porte de Teste_EscolhaParAliquotasService.java.
public class Teste_EscolhaParAliquotasSimples
{
    private static readonly ParAliquotasSimples ParI = Par("1.1612", "0.0129");
    private static readonly ParAliquotasSimples ParIIICom = Par("2.2154", "0.0257");
    private static readonly ParAliquotasSimples ParIIISem = Par("1.99", "0.0231");
    private static readonly ParAliquotasSimples ParIVCom = Par("2.0119", "0.022");
    private static readonly ParAliquotasSimples ParIVSem = Par("1.85", "0.0202");
    private static readonly ParAliquotasSimples ParVCom = Par("3.2534", "0.0363");

    private static ParAliquotasSimples Par(string cbs, string ibs) => new(BigDecimal.Parse(cbs), BigDecimal.Parse(ibs));

    private static LinhaAliquotasSimples Linha(bool? fatorR, bool impedimento = false) => new(fatorR, impedimento,
        new(ParI, null), new(Par("1.1184", "0.0121"), null), new(ParIIICom, ParIIISem), new(ParIVCom, ParIVSem),
        new(ParVCom, null), OrigemLinhaAliquotasEnum.REQUISICAO);

    private static readonly List<SituacaoIssParAliquotaSimples> Carga =
    [
        Situacao("CRT", 2, Regra.ISS_FORA_DO_SIMPLES), Situacao("regApIBSCBSSN", 2, Regra.ISS_FORA_DO_SIMPLES),
        Situacao("regApTribSN", 2, Regra.ISS_FORA_DO_SIMPLES), Situacao("regApTribSN", 3, Regra.ISS_FORA_DO_SIMPLES),
        Situacao("tribISSQN", 2, Regra.ISS_NAO_INCIDE), Situacao("tribISSQN", 3, Regra.ISS_NAO_INCIDE),
        Situacao("tribISSQN", 4, Regra.ISS_NAO_INCIDE), Situacao("tpBM", 1, Regra.ISENCAO_MUNICIPAL),
        Situacao("tpRetISSQN", 2, Regra.ISS_RETIDO), Situacao("tpRetISSQN", 3, Regra.ISS_RETIDO),
    ];

    private static SituacaoIssParAliquotaSimples Situacao(string campo, int valor, Regra regra) =>
        new() { Campo = campo, Valor = valor, Regra = regra, TipoAliquota = Tipo.SEM_REDISTRIBUICAO };

    private static EscolhaParAliquotas Escolher(string cAtivSN, LinhaAliquotasSimples linha,
        params (string Campo, int Valor)[] fatos) => EscolhaParAliquotasSimples.Escolher(
            CargaNaoAssistido.Atividade(cAtivSN), true, linha,
            new(fatos.ToDictionary(f => f.Campo, f => f.Valor), Carga));

    private static EscolhaParAliquotas Escolher(string cAtivSN, params (string Campo, int Valor)[] fatos) =>
        Escolher(cAtivSN, Linha(false), fatos);

    private static void Confere(EscolhaParAliquotas atual, string? anexo, Tipo? tipo, Regra? regra,
        ParAliquotasSimples? par) =>
        Assert.Equal((anexo, tipo, regra, par), (atual.Anexo, atual.TipoAliquota, atual.Regra, atual.Par));

    [Fact]
    public void Regra1_documento_atividadeNaoAdmitidaNoTpDoc()
    {
        var atual = EscolhaParAliquotasSimples.Escolher(
            CargaNaoAssistido.Atividade("07"), false, Linha(false), new(new Dictionary<string, int>(), Carga));

        Confere(atual, null, null, Regra.DOCUMENTO, null);
        Assert.Equal(MotivoResolucaoAliquota.ATIVIDADE_INADMISSIVEL_NO_DOCUMENTO, atual.Motivo);
    }

    [Fact]
    public void Regra2_atividadeNaoTributada_semAliquotaZero()
    {
        var atual = Escolher("90", ("tpRetISSQN", 2));

        Confere(atual, null, Tipo.SEM_ALIQUOTA, Regra.ATIVIDADE_NAO_TRIBUTADA, ParAliquotasSimples.Zero);
        Assert.Equal(MotivoResolucaoAliquota.ATIVIDADE_SEM_ANEXO, atual.Motivo);
    }

    [Fact]
    public void Regra3_anexoSemIss_parUnico_mesmoComFatosDoIss()
    {
        var atual = Escolher("01", ("CRT", 2));

        Confere(atual, "I", Tipo.PAR_UNICO, Regra.ANEXO_SEM_ISS, ParI);
        Assert.Equal((MotivoResolucaoAliquota.RESOLVIDA, "anexoI"), (atual.Motivo, atual.CaminhoPar));
    }

    [Fact]
    public void Regra4_impedimentoPeloSublimite_vemDaLinha()
    {
        var atual = Escolher("07", Linha(false, true));

        Confere(atual, "III", Tipo.SEM_REDISTRIBUICAO, Regra.ISS_FORA_DO_SIMPLES, ParIIISem);
        Assert.Equal("anexoIII/semRedistribuicaoISS", atual.CaminhoPar);
    }

    [Theory]
    [InlineData("CRT", 2)]
    [InlineData("regApIBSCBSSN", 2)]
    [InlineData("regApTribSN", 2)]
    [InlineData("regApTribSN", 3)]
    public void Regra4_issForaDoSimples_pelosCamposDoDocumento(string campo, int valor) =>
        Confere(Escolher("07", (campo, valor)), "III", Tipo.SEM_REDISTRIBUICAO, Regra.ISS_FORA_DO_SIMPLES, ParIIISem);

    [Theory]
    [InlineData("05")]
    [InlineData("06")]
    [InlineData("08")]
    [InlineData("11")]
    public void Regra5_atividadeSemIssNoSimples(string cAtivSN) =>
        Confere(Escolher(cAtivSN), "III", Tipo.SEM_REDISTRIBUICAO, Regra.ATIVIDADE_SEM_ISS, ParIIISem);

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Regra6_issNaoIncide(int tribISSQN) => Confere(Escolher("14", ("tribISSQN", tribISSQN)),
        "IV", Tipo.SEM_REDISTRIBUICAO, Regra.ISS_NAO_INCIDE, ParIVSem);

    [Fact]
    public void Regra7_isencaoMunicipal() =>
        Confere(Escolher("12", ("tribISSQN", 1), ("tpRetISSQN", 1), ("tpBM", 1)),
            "III", Tipo.SEM_REDISTRIBUICAO, Regra.ISENCAO_MUNICIPAL, ParIIISem);

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void Regra8_issRetido(int tpRetISSQN) =>
        Confere(Escolher("07", ("tribISSQN", 1), ("tpRetISSQN", tpRetISSQN)),
            "III", Tipo.SEM_REDISTRIBUICAO, Regra.ISS_RETIDO, ParIIISem);

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Regra9_padrao_reducaoDaBaseEAliquotaDiferenciada(int tpBM) =>
        Confere(Escolher("13", ("tribISSQN", 1), ("tpRetISSQN", 1), ("tpBM", tpBM)),
            "IV", Tipo.COM_REDISTRIBUICAO, Regra.PADRAO, ParIVCom);

    [Fact]
    public void Regra9_padrao_semFatosDoIss()
    {
        var atual = Escolher("10", ("tribISSQN", 1), ("tpRetISSQN", 1), ("regApTribSN", 1));

        Confere(atual, "III", Tipo.COM_REDISTRIBUICAO, Regra.PADRAO, ParIIICom);
        Assert.Equal("anexoIII", atual.CaminhoPar);
    }

    [Fact]
    public void Ordem_regra4AntesDaRegra5() =>
        Assert.Equal(Regra.ISS_FORA_DO_SIMPLES, Escolher("11", ("regApTribSN", 3)).Regra);

    [Fact]
    public void Ordem_regras6a8_formamUmOu_aPrimeiraDecide()
    {
        var atual = Escolher("12", ("tribISSQN", 2), ("tpBM", 1), ("tpRetISSQN", 2));

        Assert.Equal((Regra.ISS_NAO_INCIDE, Tipo.SEM_REDISTRIBUICAO), (atual.Regra, atual.TipoAliquota));
        Assert.Equal(Regra.ISENCAO_MUNICIPAL, Escolher("12", ("tribISSQN", 1), ("tpBM", 1), ("tpRetISSQN", 2)).Regra);
    }

    [Fact]
    public void FatorR_atividade09_anexoIIIouV()
    {
        Confere(Escolher("09", Linha(true), ("tribISSQN", 1), ("tpRetISSQN", 1)),
            "III", Tipo.COM_REDISTRIBUICAO, Regra.PADRAO, ParIIICom);
        Confere(Escolher("09", Linha(false), ("tribISSQN", 1), ("tpRetISSQN", 1)),
            "V", Tipo.COM_REDISTRIBUICAO, Regra.PADRAO, ParVCom);
    }

    [Fact]
    public void FatorR_ausente_comAtividade09_semPar()
    {
        var atual = Escolher("09", Linha(null));

        Assert.Equal(MotivoResolucaoAliquota.FATOR_R_AUSENTE, atual.Motivo);
        Assert.Null(atual.Anexo);
        Assert.Null(atual.Par);
        Assert.Equal(MotivoResolucaoAliquota.RESOLVIDA, Escolher("07", Linha(null)).Motivo);
    }

    [Fact]
    public void ParSemNulo_valeOParCom_comAviso()
    {
        var atual = Escolher("09", ("regApTribSN", 2));

        Confere(atual, "V", Tipo.SEM_REDISTRIBUICAO, Regra.ISS_FORA_DO_SIMPLES, ParVCom);
        Assert.True(atual.ParSemRedistribuicaoAusente);
        Assert.Equal("anexoV", atual.CaminhoPar);
        Assert.Contains("aplicado o par com", EscolhaParAliquotasSimples.AvisoParSemRedistribuicaoAusente("V"));
    }

    [Fact]
    public void AnexoAusenteNaLinha_motivoAnexoSemAliquota()
    {
        var vazia = new LinhaAliquotasSimples(
            false, false, null, null, null, null, null, OrigemLinhaAliquotasEnum.REQUISICAO);

        var atual = Escolher("14", vazia, ("tribISSQN", 1), ("tpRetISSQN", 1));

        Assert.Equal(("IV", MotivoResolucaoAliquota.ANEXO_SEM_ALIQUOTA), (atual.Anexo, atual.Motivo));
        Assert.Null(atual.Par);
    }

    private readonly ItemCollectorSimples _coletor = new(0, "http://localhost/api");

    private AvaliacaoIssItem Avaliar(string cAtivSN, string? trib, string? ret, string? bm,
        VocabularioRegimeSimplesEnum vocabulario = VocabularioRegimeSimplesEnum.NFSE) =>
        AvaliacaoIssItemSimples.Avaliar(
            vocabulario, CargaNaoAssistido.Atividade(cAtivSN), new(trib, ret, bm), _coletor);

    private string[] Codigos() => [.. _coletor.Erros.Select(erro => erro.Code!)];

    [Fact]
    public void CamposIss_familiaCrt_desconsideradosComAviso()
    {
        var atual = Avaliar("05", "2", "2", "1", VocabularioRegimeSimplesEnum.CRT);

        Assert.Equal((null, null, null), (atual.TribISSQN, atual.TpRetISSQN, atual.TpBM));
        Assert.Contains("tribISSQN, tpRetISSQN, tpBM", Assert.Single(atual.Avisos));
        Assert.False(_coletor.HasErros);
    }

    [Fact]
    public void CamposIss_tribIssqnObrigatorioNaAtividadeComIss()
    {
        Avaliar("07", null, null, null);

        Assert.Equal(["VSN-036"], Codigos());
        Assert.Equal("#/itens/0/tribISSQN", _coletor.Erros[0].Pointer);
    }

    [Fact]
    public void CamposIss_tribIssqnDispensadoSemIssNoSimples()
    {
        Avaliar("11", null, null, null);

        Assert.False(_coletor.HasErros);
    }

    [Fact]
    public void CamposIss_foraDoDominio()
    {
        Avaliar("12", "5", "4", "9");

        Assert.Equal(["VSN-036", "VSN-037", "VSN-038"], Codigos());
    }

    [Fact]
    public void CamposIss_tpRetIssqnObrigatorioComTribIssqn1()
    {
        Avaliar("14", "1", null, null);

        Assert.Equal(["VSN-037"], Codigos());
    }

    [Fact]
    public void CamposIss_tpRetIssqnComImunidade_desconsideradoComAviso()
    {
        var atual = Avaliar("07", "2", "2", null);

        Assert.False(_coletor.HasErros);
        Assert.Equal((2, null), (atual.TribISSQN, atual.TpRetISSQN));
        Assert.Contains("E0580", atual.Avisos[0]);
    }

    [Fact]
    public void CamposIss_tpBmAusente_semBeneficio_nuncaErro()
    {
        var atual = Avaliar("12", "1", "1", null);

        Assert.False(_coletor.HasErros);
        Assert.Null(atual.TpBM);
        Assert.Empty(atual.Avisos);
    }

    [Fact]
    public void CamposIss_tpBmForaDas12e13_desconsideradoComAviso()
    {
        var atual = Avaliar("07", "1", "1", "1");

        Assert.False(_coletor.HasErros);
        Assert.Null(atual.TpBM);
        Assert.Contains("E0536", atual.Avisos[0]);
    }

    [Fact]
    public void CamposIss_isencaoComRetencao_avisoE0594()
    {
        var atual = Avaliar("13", "1", "2", "1");

        Assert.False(_coletor.HasErros);
        Assert.Equal((1, 2), (atual.TpBM, atual.TpRetISSQN));
        Assert.Contains("E0594", atual.Avisos[0]);
    }

    [Fact]
    public void Resolvedor_tabelaSemCbs_naoCalculaSemErro()
    {
        var linha = new LinhaAliquotasSimples(false, false, null, null, null, null, null,
            OrigemLinhaAliquotasEnum.TABELA_ALIQUOTAS_EFETIVAS);
        var resolvedor = new ResolvedorAliquotasPorLinha(new() { Numero = 1 },
            new(VocabularioRegimeSimplesEnum.CRT, linha, new Dictionary<string, int>(), []));

        var atual = resolvedor.Resolver(new(new("01", CargaNaoAssistido.Atividade("01"), true), true, true), _coletor);

        Assert.True(atual.NaoCalcular);
        Assert.False(_coletor.HasErros);
    }
}
