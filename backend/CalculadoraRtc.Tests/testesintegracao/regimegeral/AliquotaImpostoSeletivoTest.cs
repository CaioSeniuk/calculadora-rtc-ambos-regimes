using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeGeral;

// O banco traz as linhas do IS sem valor (ainda não há lei). Cada teste que grava usa um código só seu.
public class AliquotaImpostoSeletivoTest(BancoGerado gerado) : IClassFixture<BancoGerado>
{
    private static readonly DateOnly Data = new(2027, 1, 1);

    private static readonly ImpostoSeletivoInput Grupo = new()
    {
        BaseCalculo = BigDecimal.Parse("100"),
        Quantidade = BigDecimal.Parse("1"),
        Unidade = "UN",
    };

    private BancoReferencia Banco => new(gerado.Arquivo);

    private AliquotaImpostoSeletivoService Servico
    {
        get
        {
            var adValorem = new AliquotaAdValoremRepository(Banco);
            return new(adValorem, new AliquotaAdRemRepository(Banco), new AliquotaAdValoremServicoService(adValorem));
        }
    }

    private void Executar(string sql)
    {
        using var conexao = new SqliteConnection($"Data Source={gerado.Arquivo};Pooling=False");
        conexao.Open();
        using var comando = conexao.CreateCommand();
        comando.CommandText = sql;
        comando.ExecuteNonQuery();
    }

    private static AliquotasNominaisInput Nominais(string? adValorem, string? adRem) => new()
    {
        ImpostoSeletivo = new()
        {
            AdValorem = adValorem is null ? null : BigDecimal.Parse(adValorem),
            AdRem = adRem is null ? null : BigDecimal.Parse(adRem),
        },
    };

    private static (string?, string?) Textos(AliquotaImpostoSeletivoModel? aliquota) =>
        (aliquota?.AdValorem?.ToString(), aliquota?.AdRem?.ToString());

    [Fact]
    public void AliquotaDoBanco_SoValeParaOQueNaoFoiInformado()
    {
        Executar(
            """
            INSERT INTO ALIQUOTA_AD_VALOREM (AADV_ID, AADV_VALOR, AADV_TBTO_ID, AADV_INICIO_VIGENCIA)
            VALUES (9001, 7.5, 1, '2027-01-01');
            INSERT INTO ALIQUOTA_AD_REM (AARE_ID, AARE_VALOR, AARE_UNMD_ID, AARE_TBTO_ID, AARE_INICIO_VIGENCIA)
            VALUES (9001, 0.5, 5, 1, '2027-01-01');
            INSERT INTO ALIQUOTA_AD_REM_PRODUTO (AARP_ID, AARP_NCM_CD, AARP_AARE_ID, AARP_INICIO_VIGENCIA)
            VALUES (9001, '22030000', 9001, '2027-01-01');
            UPDATE ALIQUOTA_AD_VALOREM_PRODUTO SET AAVP_AADV_ID = 9001 WHERE AAVP_NCM_CD = '22030000'
            """);
        var item = new ItemOperacaoInput { Ncm = "22030000", ImpostoSeletivo = Grupo };

        Assert.Equal(("7.5", "0.5"), Textos(Servico.Resolver(item, Data)));
        Assert.Equal(("7.5", "2"), Textos(Servico.Resolver(item with { AliquotasNominais = Nominais(null, "2") }, Data)));
        Assert.Equal(("3", "0.5"), Textos(Servico.Resolver(item with { AliquotasNominais = Nominais("3", null) }, Data)));
        Assert.Null(Servico.Resolver(item, Data.AddDays(-1)));

        // Sem o grupo, a alíquota informada é ignorada e a do banco exige o grupo.
        var semGrupo = new ItemOperacaoInput { Ncm = "22030000", AliquotasNominais = Nominais("3", "2") };
        var aliquota = Servico.Resolver(semGrupo, Data);
        Assert.Equal(("7.5", "0.5"), Textos(aliquota));
        Assert.Throws<ImpostoSeletivoNaoInformadoException>(() => Servico.Validar(semGrupo, aliquota, Data));
    }

    // No banco, 88021100 tem linha própria e também está sob o prefixo 8802.
    [Fact]
    public void NcmMaisEspecifico_ValeMesmoSemValor_EAExcecaoDevolveOPrefixo()
    {
        const string ncm = "88021100";
        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_VALOREM (AADV_ID, AADV_VALOR, AADV_TBTO_ID, AADV_INICIO_VIGENCIA)
            VALUES (9002, NULL, 1, '2027-01-01');
            UPDATE ALIQUOTA_AD_VALOREM_PRODUTO SET AAVP_AADV_ID = 9002 WHERE AAVP_NCM_CD = '{ncm}';
            UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = 3.5
            WHERE AADV_ID = (SELECT AAVP_AADV_ID FROM ALIQUOTA_AD_VALOREM_PRODUTO WHERE AAVP_NCM_CD = '8802')
            """);
        var item = new ItemOperacaoInput { Ncm = ncm, ImpostoSeletivo = Grupo };
        Assert.Null(Servico.Resolver(item, Data));

        Executar(
            $"""
            INSERT INTO EXCECAO_AD_VALOREM_PRODUTO (EAVP_ID, EAVP_NCM_CD, EAVP_AAVP_ID, EAVP_INICIO_VIGENCIA)
            SELECT 9002, '{ncm}', AAVP_ID, '2027-01-01' FROM ALIQUOTA_AD_VALOREM_PRODUTO WHERE AAVP_NCM_CD = '{ncm}'
            """);
        Assert.Equal(("3.5", null), Textos(Servico.Resolver(item, Data)));
    }

    [Fact]
    public void Nbs_UsaAAliquotaDoServico()
    {
        var nbs = Banco.Consultar("SELECT MIN(NBS_CD) FROM NBS WHERE LENGTH(NBS_CD) = 9", l => l.GetString(0))[0];
        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_VALOREM (AADV_ID, AADV_VALOR, AADV_TBTO_ID, AADV_INICIO_VIGENCIA)
            VALUES (9003, NULL, 1, '2027-01-01');
            INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO (AAVS_ID, AAVS_NBS_CD, AAVS_AADV_ID, AAVS_INICIO_VIGENCIA)
            VALUES (9003, '{nbs}', 9003, '2027-01-01')
            """);
        var item = new ItemOperacaoInput { Nbs = nbs, ImpostoSeletivo = Grupo };

        var erro = Assert.Throws<AliquotaImpostoSeletivoNaoInformadaException>(() => Servico.Validar(item, null, Data));
        Assert.Contains($"para NBS {nbs} e data 2027-01-01", erro.Message);

        Executar("UPDATE ALIQUOTA_AD_VALOREM SET AADV_VALOR = 4 WHERE AADV_ID = 9003");
        Assert.Equal(("4.0", null), Textos(Servico.Resolver(item, Data)));
    }

    // 24021000 tem linhas ad valorem e ad rem; 87032100, só ad valorem. Nenhuma tem valor.
    [Theory]
    [InlineData("24021000")]
    [InlineData("87032100")]
    public void LinhaSemValor_ExigeOGrupoEAAliquotaAPartirDe2027(string ncm)
    {
        var semGrupo = new ItemOperacaoInput { Ncm = ncm };
        var comGrupo = semGrupo with { ImpostoSeletivo = Grupo };

        Assert.Null(Servico.Resolver(comGrupo, Data));
        var erro = Assert.Throws<ImpostoSeletivoNaoInformadoException>(() => Servico.Validar(semGrupo, null, Data));
        Assert.Equal($"Dados do Imposto Seletivo devem ser informados para NCM {ncm} e data 2027-01-01", erro.Message);
        Assert.Throws<AliquotaImpostoSeletivoNaoInformadaException>(() => Servico.Validar(comGrupo, null, Data));
        Servico.Validar(semGrupo, null, new DateOnly(2026, 12, 31));
    }

    [Fact]
    public void AdRemSozinha_TambemEIncidencia()
    {
        var ncm = Banco.Consultar(
            """
            SELECT MIN(NCM_CD) FROM NCM WHERE LENGTH(NCM_CD) = 8 AND NOT EXISTS (
                SELECT 1 FROM ALIQUOTA_AD_VALOREM_PRODUTO WHERE AAVP_NCM_CD = SUBSTR(NCM_CD, 1, LENGTH(AAVP_NCM_CD)))
            """, l => l.GetString(0))[0];
        var item = new ItemOperacaoInput { Ncm = ncm };
        Servico.Validar(item, null, Data);

        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_REM_PRODUTO (AARP_ID, AARP_NCM_CD, AARP_AARE_ID, AARP_INICIO_VIGENCIA)
            VALUES (9004, '{ncm}', 1, '2027-01-01')
            """);

        Assert.Throws<ImpostoSeletivoNaoInformadoException>(() => Servico.Validar(item, null, Data));
    }

    [Fact]
    public void AdRemInformada_ExigeUnidade()
    {
        var item = new ItemOperacaoInput
        {
            Ncm = "24021000",
            ImpostoSeletivo = Grupo with { Unidade = " " },
            AliquotasNominais = Nominais(null, "2"),
        };

        Assert.Throws<ErroGenericoValidacaoException>(() => Servico.Resolver(item, Data));
    }

    [Theory]
    [InlineData("2402", null)]
    [InlineData(null, "1010")]
    [InlineData(null, null)]
    public void CodigoIncompleto_NaoConsultaOBancoNemIncide(string? ncm, string? nbs)
    {
        var item = new ItemOperacaoInput { Ncm = ncm, Nbs = nbs, ImpostoSeletivo = Grupo };

        Assert.Null(Servico.Resolver(item, Data));
        Servico.Validar(item, null, Data);
    }
}
