using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Db;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeGeral;

public class ReferenciaCalculoTest(BancoGerado gerado) : IClassFixture<BancoGerado>
{
    private static readonly DateOnly Data = new(2027, 1, 1);

    private BancoReferencia Banco => new(gerado.Arquivo);

    private AliquotaPadraoRepository Aliquotas => new(Banco);

    private void Executar(string sql)
    {
        using var conexao = new SqliteConnection($"Data Source={gerado.Arquivo};Pooling=False");
        conexao.Open();
        using var comando = conexao.CreateCommand();
        comando.CommandText = sql;
        comando.ExecuteNonQuery();
    }

    [Fact]
    public void TratamentoTributario_vemDoBanco_eIdInexistenteFalha()
    {
        var servico = new TratamentoTributarioService(new(Banco));

        Assert.NotEmpty(servico.Buscar(1).ExpressaoBaseCalculo);
        Assert.Throws<TratamentoTributarioNaoEncontradoException>(() => servico.Buscar(-1));
    }

    [Fact]
    public void PercentualReducao_respeitaAVigencia()
    {
        var servico = new PercentualReducaoService(new(Banco));

        Assert.Equal("0.0", servico.Buscar(1, 2, new DateOnly(2026, 1, 1)).ToString());
        Assert.Throws<PercentualReducaoNaoEncontradoException>(() => servico.Buscar(1, 2, new DateOnly(2025, 12, 31)));
    }

    [Fact]
    public void AliquotaReferencia_incluiAsDuasBordas()
    {
        var servico = new AliquotaReferenciaService(Aliquotas);

        Assert.Equal("0.9", servico.Buscar(2, new DateOnly(2026, 1, 1)).ToString());
        Assert.Equal("0.9", servico.Buscar(2, new DateOnly(2026, 12, 31)).ToString());
        Assert.Throws<AliquotaReferenciaNaoEncontradaException>(() => servico.Buscar(2, new DateOnly(2025, 12, 31)));
    }

    [Fact]
    public void AliquotaPadrao_aplicaAPropriaSoNaUfInformada()
    {
        Executar(
            """
            INSERT INTO ALIQUOTA_PADRAO
                (ALPA_ID, ALPA_VALOR, ALPA_UF_CD, ALPA_ALRE_ID, ALPA_FORMA_APLICACAO, ALPA_INICIO_VIGENCIA)
            VALUES (9001, 1.5, 35, 2, 'ACRESCIMO', '2026-01-01')
            """);
        var servico = new AliquotaPadraoService(Aliquotas);
        var data = new DateOnly(2026, 6, 1);

        Assert.Equal("1.6", servico.Buscar(3, 35, null, data).ValorAplicavel.ToString());
        Assert.Equal("0.1", servico.Buscar(3, null, null, data).ValorAplicavel.ToString());
        Assert.Throws<AliquotaNaoEncontradaException>(() => servico.Buscar(3, 35, null, new DateOnly(2025, 1, 1)));
    }

    [Fact]
    public void AdValoremPorNbs_casaPeloPrefixo_eRespeitaExcecaoEDuplicidade()
    {
        var nbs = Banco.Consultar("SELECT MIN(NBS_CD) FROM NBS WHERE LENGTH(NBS_CD) = 9", l => l.GetString(0))[0];
        var prefixo = nbs[..5];
        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO (AAVS_ID, AAVS_NBS_CD, AAVS_AADV_ID, AAVS_INICIO_VIGENCIA)
            VALUES (9001, '{prefixo}', 1, '2027-01-01')
            """);
        var servico = new AliquotaAdValoremServicoService(new(Banco));
        var tributo = Banco.Consultar(
            "SELECT AADV_TBTO_ID FROM ALIQUOTA_AD_VALOREM WHERE AADV_ID = 1", l => l.GetInt64(0))[0];

        Assert.True(servico.ExisteNbs(nbs, tributo, Data));
        // A linha 1 tem AADV_VALOR nulo no banco.
        Assert.Null(servico.BuscarPorNbs(nbs, tributo, null, Data));
        Executar(
            """
            UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = 1.5, AADV_CLTR_ID = (
                SELECT MIN(CLTR_ID) FROM CLASSIFICACAO_TRIBUTARIA WHERE CLTR_ID NOT IN
                    (SELECT AADV_CLTR_ID FROM ALIQUOTA_AD_VALOREM WHERE AADV_CLTR_ID IS NOT NULL))
            WHERE AADV_ID = 1
            """);
        Assert.Equal("1.5", servico.BuscarPorNbs(nbs, tributo, null, Data).ToString());
        var classificacao = Banco.Consultar(
            "SELECT AADV_CLTR_ID FROM ALIQUOTA_AD_VALOREM WHERE AADV_ID = 1", l => l.GetInt64(0))[0];
        Assert.Equal("1.5", servico.BuscarPorClassificacao(tributo, classificacao, Data).ToString());
        Assert.Null(servico.BuscarPorClassificacao(tributo, -1, Data));
        Assert.False(servico.ExisteNbs(nbs, tributo, Data.AddDays(-1)));

        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO (AAVS_ID, AAVS_NBS_CD, AAVS_AADV_ID, AAVS_INICIO_VIGENCIA)
            VALUES (9002, '{nbs}', 1, '2027-01-01')
            """);
        Assert.Throws<ConsultaComMultiplosValoresException>(() => servico.BuscarPorNbs(nbs, tributo, null, Data));

        Executar(
            $"""
            INSERT INTO EXCECAO_AD_VALOREM_SERVICO (EAVS_ID, EAVS_NBS_CD, EAVS_AAVS_ID, EAVS_INICIO_VIGENCIA)
            VALUES (9001, '{prefixo}', 9001, '2027-01-01'), (9002, '{nbs}', 9002, '2027-01-01')
            """);
        Assert.False(servico.ExisteNbs(nbs, tributo, Data));
    }

    [Fact]
    public void RedutorCompraGovernamental_eZeroForaDeCompraGovernamental()
    {
        var servico = new RedutorCompraGovernamentalService(new(Banco));

        Assert.Equal("0", servico.Buscar(false, Data).ToString());
        Assert.Equal("0.0", servico.Buscar(true, new DateOnly(2026, 1, 1)).ToString());
        Assert.Throws<InvalidOperationException>(() => servico.Buscar(true, new DateOnly(2025, 12, 31)));
    }
}
