using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.Shared.Db;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Tests.TestesIntegracao;

// Gera o banco uma vez para a classe toda: aplicar os scripts é o passo caro.
public sealed class BancoGerado : IDisposable
{
    private readonly DirectoryInfo _pasta = Directory.CreateTempSubdirectory("rtc-banco-");

    public BancoGerado()
    {
        var destino = Path.Combine(_pasta.FullName, "calculadora-pro.db");
        MigracaoBancoDados.Gerar(Path.Combine(RaizDoBackend.Caminho(), "flyway", "sql"), destino);
        Arquivo = destino;
        Conexao = new SqliteConnection($"Data Source={destino};Mode=ReadOnly;Pooling=False");
        Conexao.Open();
    }

    public string Arquivo { get; }

    public SqliteConnection Conexao { get; }

    public List<string> Consultar(string sql)
    {
        using var comando = Conexao.CreateCommand();
        comando.CommandText = sql;
        using var leitor = comando.ExecuteReader();
        var linhas = new List<string>();
        while (leitor.Read())
            linhas.Add(Convert.ToString(leitor.GetValue(0), System.Globalization.CultureInfo.InvariantCulture)!);
        return linhas;
    }

    public void Dispose()
    {
        Conexao.Dispose();
        // O WebApplicationFactory descarta duas vezes quem o estende, e a segunda não pode falhar.
        if (Directory.Exists(_pasta.FullName))
            _pasta.Delete(recursive: true);
    }
}

public class Teste_MigracaoBancoDados(BancoGerado banco) : IClassFixture<BancoGerado>
{
    [Fact]
    public void BancoIntegro_semChaveEstrangeiraViolada()
    {
        Assert.Equal(["ok"], banco.Consultar("PRAGMA integrity_check"));
        Assert.Empty(banco.Consultar("PRAGMA foreign_key_check"));
    }

    // EXCECAO_NBS_APLICAVEL fica de fora: vem vazia na origem.
    [Theory]
    [InlineData("ANEXO")]
    [InlineData("ATIVIDADE_SIMPLES_NACIONAL")]
    [InlineData("CLASSIFICACAO_TRIBUTARIA")]
    [InlineData("ENQUADRAMENTO_REGIME_SIMPLES_NACIONAL")]
    [InlineData("EXCECAO_NCM_APLICAVEL")]
    [InlineData("NBS")]
    [InlineData("NBS_APLICAVEL")]
    [InlineData("NCM")]
    [InlineData("NCM_APLICAVEL")]
    [InlineData("REGIME_APURACAO_SIMPLES_NACIONAL")]
    [InlineData("SITUACAO_ISS_PAR_ALIQUOTA_SIMPLES_NACIONAL")]
    [InlineData("SITUACAO_TRIBUTARIA")]
    [InlineData("TIPO_DFE")]
    [InlineData("TIPO_DFE_CALCULO_SIMPLES_NACIONAL")]
    [InlineData("TIPO_DFE_CLASSIFICACAO")]
    [InlineData("TIPO_RECEITA_BRUTA_SIMPLES_NACIONAL")]
    [InlineData("TOMADOR_ESPECIFICO")]
    [InlineData("TRANSICAO_ALIQUOTA_COMPRA_GOV_SIMPLES_NACIONAL")]
    [InlineData("VERSAO_BASE_DADO")]
    public void TabelaUsadaPeloSimples_temDados(string tabela) =>
        Assert.NotEqual(["0"], banco.Consultar($"SELECT COUNT(*) FROM {tabela}"));

    [Fact]
    public void TransicaoCompraGov_temOsFatoresPorPeriodo()
    {
        var periodos = banco.Consultar(
            "SELECT TACG_INICIO_VIGENCIA || ' ' || IFNULL(TACG_FIM_VIGENCIA, '-') || ' ' || TACG_FATOR " +
            "FROM TRANSICAO_ALIQUOTA_COMPRA_GOV_SIMPLES_NACIONAL ORDER BY TACG_INICIO_VIGENCIA");

        Assert.Equal(
            [
                "2027-01-01 2028-12-31 0.0", "2029-01-01 2029-12-31 0.1", "2030-01-01 2030-12-31 0.2",
                "2031-01-01 2031-12-31 0.3", "2032-01-01 2032-12-31 0.4", "2033-01-01 - 1.0",
            ],
            periodos);
    }

    [Fact]
    public void CodigosDeRegimeEDestino_existemNosEnums()
    {
        var codigos = banco.Consultar("SELECT RASN_CD FROM REGIME_APURACAO_SIMPLES_NACIONAL");
        var destinos = banco.Consultar(
            "SELECT RASN_DESTINO_DEVIDO FROM REGIME_APURACAO_SIMPLES_NACIONAL WHERE RASN_DESTINO_DEVIDO IS NOT NULL " +
            "UNION SELECT RASN_DESTINO_PENDENTE_SUSPENSO FROM REGIME_APURACAO_SIMPLES_NACIONAL " +
            "WHERE RASN_DESTINO_PENDENTE_SUSPENSO IS NOT NULL");

        Assert.Equal(Enum.GetNames<CodigoRegimeApuracaoSimplesEnum>().Order(), codigos.Order());
        Assert.All(destinos, destino => Assert.Contains(destino, Enum.GetNames<DestinoValorSimplesEnum>()));
    }

    [Fact]
    public void ListarScripts_ordenaPorNumeroDaVersao()
    {
        var nomes = MigracaoBancoDados.ListarScripts(Path.Combine(RaizDoBackend.Caminho(), "flyway", "sql"))
            .Select(script => Path.GetFileName(script)!)
            .ToList();

        Assert.Equal("beforeMigrate.sql", nomes[0]);
        Assert.StartsWith("B0001__", nomes[1]);
        Assert.StartsWith("V0010__", nomes[10]);
        Assert.Equal("afterMigrate.sql", nomes[^1]);
    }

    [Fact]
    public void Gerar_comScriptInvalido_falhaEPreservaOBancoAnterior()
    {
        var pasta = Directory.CreateTempSubdirectory("rtc-sql-");
        var destino = Path.Combine(pasta.FullName, "banco.db");
        File.WriteAllText(destino, "banco anterior");
        File.WriteAllText(Path.Combine(pasta.FullName, "beforeMigrate.sql"), "");
        File.WriteAllText(Path.Combine(pasta.FullName, "afterMigrate.sql"), "");
        File.WriteAllText(Path.Combine(pasta.FullName, "V0001__quebrado.sql"), "CREATE TABELA X;");

        var erro = Assert.Throws<InvalidOperationException>(() => MigracaoBancoDados.Gerar(pasta.FullName, destino));

        Assert.Contains("V0001__quebrado.sql", erro.Message);
        Assert.Equal("banco anterior", File.ReadAllText(destino));
        pasta.Delete(recursive: true);
    }
}
