using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.Shared.Db;

/// <summary>
/// Gera o banco de referência com os scripts Flyway do regime regular, sem depender do Java.
/// Exemplo: <c>MigracaoBancoDados.Gerar("flyway/sql", "calculadora/db/calculadora-pro.db")</c>.
/// </summary>
public static partial class MigracaoBancoDados
{
    /// <summary>
    /// Aplica todos os scripts e só então substitui o destino; numa falha o banco anterior fica.
    /// Exemplo: <c>Gerar(pastaSql, arquivoDb)</c>.
    /// </summary>
    public static void Gerar(string pastaSql, string destino)
    {
        var temporario = destino + ".tmp";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(destino))!);
        File.Delete(temporario);
        using (var conexao = new SqliteConnection($"Data Source={temporario};Pooling=False"))
        {
            conexao.Open();
            foreach (var script in ListarScripts(pastaSql))
                Aplicar(conexao, script);
            ConferirChaves(conexao);
        }

        File.Move(temporario, destino, overwrite: true);
    }

    /// <summary>
    /// Scripts na ordem do Flyway: beforeMigrate, versões em ordem numérica e afterMigrate.
    /// Exemplo: V0002 vem antes de V0010.
    /// </summary>
    public static IReadOnlyList<string> ListarScripts(string pastaSql)
    {
        var arquivos = Directory.GetFiles(pastaSql, "*.sql", SearchOption.AllDirectories);
        var versoes = arquivos
            .Select(arquivo => (arquivo, versao: Versao().Match(Path.GetFileName(arquivo))))
            .Where(item => item.versao.Success)
            .Select(item => (item.arquivo, numero: int.Parse(item.versao.Groups[1].Value)))
            .OrderBy(item => item.numero)
            .ToList();
        var repetida = versoes.GroupBy(item => item.numero).FirstOrDefault(grupo => grupo.Count() > 1);
        if (repetida is not null)
            throw new InvalidOperationException(
                $"Versão {repetida.Key} em {repetida.Count()} scripts; esperado um por versão.");
        return
        [
            arquivos.Single(arquivo => Path.GetFileName(arquivo) == "beforeMigrate.sql"),
            .. versoes.Select(item => item.arquivo),
            arquivos.Single(arquivo => Path.GetFileName(arquivo) == "afterMigrate.sql"),
        ];
    }

    private static void Aplicar(SqliteConnection conexao, string script)
    {
        var sql = File.ReadAllText(script);
        // Como o Flyway: uma transação por script (o defer_foreign_keys depende dela), menos nos que
        // ligam/desligam foreign_keys, pragma que o SQLite ignora dentro de transação.
        if (!AlternaChaves().IsMatch(sql))
            sql = $"BEGIN;\n{sql}\n;COMMIT;";
        using var comando = conexao.CreateCommand();
        comando.CommandText = sql;
        try
        {
            comando.ExecuteNonQuery();
        }
        catch (SqliteException erro)
        {
            throw new InvalidOperationException($"Falha no script {Path.GetFileName(script)}.", erro);
        }
    }

    private static void ConferirChaves(SqliteConnection conexao)
    {
        using var comando = conexao.CreateCommand();
        comando.CommandText = "PRAGMA foreign_key_check";
        using var leitor = comando.ExecuteReader();
        if (leitor.Read())
            throw new InvalidOperationException(
                $"Chave estrangeira violada na tabela {leitor.GetString(0)}; esperado nenhuma violação.");
    }

    [GeneratedRegex(@"^[BV](\d+)__.*\.sql$")]
    private static partial Regex Versao();

    [GeneratedRegex(@"^\s*PRAGMA\s+foreign_keys\s*=", RegexOptions.IgnoreCase | RegexOptions.Multiline)]
    private static partial Regex AlternaChaves();
}
