using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeGeral;

public class AliquotaCbsIbsTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    // Classificação que não existe no banco: as alíquotas dela são só as que o teste grava.
    private const long Classificacao = 9201;
    private const string Nbs = "114052200";
    private static readonly DateOnly Data = new(2026, 1, 1);

    private BigDecimal Buscar(string? tipo, string? nbs = null, DateOnly? data = null) =>
        api.Services.GetRequiredService<AliquotaCbsIbsService>().Buscar(
            TributoEnum.CBS,
            new ClassificacaoCbsIbs(Classificacao, "999999", tipo, false),
            new OperacaoCbsIbs(new ItemOperacaoInput { Cst = "999", Nbs = nbs }, 1, Classificacao, data ?? Data));

    private void Executar(string sql)
    {
        using var conexao = new SqliteConnection($"Data Source={api.Banco.Arquivo};Pooling=False");
        conexao.Open();
        using var comando = conexao.CreateCommand();
        comando.CommandText = $"PRAGMA foreign_keys = OFF; {sql}";
        comando.ExecuteNonQuery();
    }

    // A alíquota própria é do ente: a da UF não pode valer para o município, nem o contrário.
    [Fact]
    public void Padrao_UsaAAliquotaPropriaDeQuemCobraOTributo()
    {
        var data = Data;
        var operacao = new OperacaoCbsIbs(new ItemOperacaoInput(), 1, Classificacao, data)
        {
            CodigoUf = 43,
            CodigoMunicipio = 4314902,
        };
        var padrao = new ClassificacaoCbsIbs(Classificacao, "999999", "Padrão", false);
        var servico = api.Services.GetRequiredService<AliquotaCbsIbsService>();
        // Em 2026, a referência é 0,1 no IBS estadual e zero no municipal.
        Assert.NotEqual(0, servico.Buscar(TributoEnum.IBS_ESTADUAL, padrao, operacao).CompareTo(BigDecimal.Zero));
        Assert.Equal(0, servico.Buscar(TributoEnum.IBS_MUNICIPAL, padrao, operacao).CompareTo(BigDecimal.Zero));

        Executar(
            """
            INSERT INTO ALIQUOTA_PADRAO (ALPA_ID, ALPA_VALOR, ALPA_UF_CD, ALPA_MUNI_CD, ALPA_ALRE_ID, ALPA_FORMA_APLICACAO, ALPA_INICIO_VIGENCIA)
            SELECT 9301, 0, 43, NULL, ALRE_ID, 'SUBSTITUICAO', '2026-01-01' FROM ALIQUOTA_REFERENCIA
            WHERE ALRE_TBTO_ID = 3 AND '2026-01-01' BETWEEN ALRE_INICIO_VIGENCIA AND COALESCE(ALRE_FIM_VIGENCIA, '2026-01-01');
            INSERT INTO ALIQUOTA_PADRAO (ALPA_ID, ALPA_VALOR, ALPA_UF_CD, ALPA_MUNI_CD, ALPA_ALRE_ID, ALPA_FORMA_APLICACAO, ALPA_INICIO_VIGENCIA)
            SELECT 9302, 1.5, NULL, 4314902, ALRE_ID, 'ACRESCIMO', '2026-01-01' FROM ALIQUOTA_REFERENCIA
            WHERE ALRE_TBTO_ID = 4 AND '2026-01-01' BETWEEN ALRE_INICIO_VIGENCIA AND COALESCE(ALRE_FIM_VIGENCIA, '2026-01-01')
            """);

        Assert.Equal(0, servico.Buscar(TributoEnum.IBS_ESTADUAL, padrao, operacao).CompareTo(BigDecimal.Zero));
        Assert.Equal(0, servico.Buscar(TributoEnum.IBS_MUNICIPAL, padrao, operacao).CompareTo(BigDecimal.Parse("1.5")));
    }

    [Theory]
    [InlineData("Padrão", "0.9")]
    [InlineData("Uniforme nacional (referência)", "0.9")]
    [InlineData("Sem alíquota", "0")]
    public void TiposSemCadastroPorClassificacao(string tipo, string esperada) =>
        Assert.Equal(0, Buscar(tipo).CompareTo(BigDecimal.Parse(esperada)));

    [Fact]
    public void FixaESetorial_UsamAClassificacao_ENoSetorialONbsVemAntes()
    {
        var depois = new DateOnly(2030, 1, 1);
        Assert.Contains("fixa não encontrada em 2026-01-01",
            Assert.Throws<ErroGenericoValidacaoException>(() => Buscar("Fixa")).Message);
        Assert.Contains("uniforme setorial não encontrada em 2026-01-01",
            Assert.Throws<ErroGenericoValidacaoException>(() => Buscar("Uniforme setorial", Nbs)).Message);

        Executar(
            $"""
            INSERT INTO ALIQUOTA_AD_VALOREM (AADV_ID, AADV_VALOR, AADV_TBTO_ID, AADV_INICIO_VIGENCIA, AADV_FIM_VIGENCIA, AADV_CLTR_ID)
            VALUES (9201, 2.5, 2, '2026-01-01', '2029-12-31', {Classificacao}),
                (9202, 3.5, 2, '2030-01-01', NULL, {Classificacao});
            INSERT INTO ALIQUOTA_AD_VALOREM_SERVICO (AAVS_ID, AAVS_NBS_CD, AAVS_AADV_ID, AAVS_INICIO_VIGENCIA)
            VALUES (9201, '{Nbs}', 9201, '2030-01-01')
            """);

        Assert.Equal("2.5", Buscar("Fixa").ToString());
        Assert.Equal("2.5", Buscar("Uniforme setorial", Nbs).ToString());
        Assert.Equal("3.5", Buscar("Uniforme setorial", null, depois).ToString());
        Assert.Equal("2.5", Buscar("Uniforme setorial", Nbs, depois).ToString());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("Outro")]
    public void TipoDesconhecido_Falha(string? tipo) =>
        Assert.Equal(
            $"Tipo de alíquota ({tipo}) desconhecido para cClassTrib 999999 e CST 999",
            Assert.Throws<TipoAliquotaDesconhecidoException>(() => Buscar(tipo)).Message);
}
