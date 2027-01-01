using System.Globalization;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.Shared.Db;

/// <summary>
/// Consultas somente leitura ao banco de referência.
/// Exemplo: <c>banco.Consultar("SELECT @n", linha => linha.GetInt32(0), ("@n", 1))</c>.
/// </summary>
public class BancoReferencia(string arquivo)
{
    private readonly string _conexao = new SqliteConnectionStringBuilder
    {
        DataSource = arquivo,
        Mode = SqliteOpenMode.ReadOnly,
    }.ToString();

    /// <summary>Uma conexão por consulta (o pool reaproveita). Datas vão como "yyyy-MM-dd".</summary>
    public List<T> Consultar<T>(string sql, Func<SqliteDataReader, T> mapear, params (string Nome, object? Valor)[] parametros)
    {
        using var conexao = new SqliteConnection(_conexao);
        conexao.Open();
        using var comando = conexao.CreateCommand();
        comando.CommandText = sql;
        foreach (var (nome, valor) in parametros)
            comando.Parameters.AddWithValue(nome, Converter(valor));
        using var leitor = comando.ExecuteReader();
        var linhas = new List<T>();
        while (leitor.Read())
            linhas.Add(mapear(leitor));
        return linhas;
    }

    private static object Converter(object? valor) => valor switch
    {
        null => DBNull.Value,
        DateOnly data => data.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        Enum codigo => codigo.ToString(),
        _ => valor,
    };
}

internal static class LeituraBancoReferencia
{
    public static DateOnly Data(this SqliteDataReader linha, int coluna) =>
        DateOnly.ParseExact(linha.GetString(coluna), "yyyy-MM-dd", CultureInfo.InvariantCulture);

    public static DateOnly? DataOpcional(this SqliteDataReader linha, int coluna) =>
        linha.IsDBNull(coluna) ? null : linha.Data(coluna);

    public static int? InteiroOpcional(this SqliteDataReader linha, int coluna) =>
        linha.IsDBNull(coluna) ? null : linha.GetInt32(coluna);

    // As colunas numéricas são REAL; o texto do SQLite evita passar por double.
    public static BigDecimal Numero(this SqliteDataReader linha, int coluna) => BigDecimal.Parse(linha.GetString(coluna));

    public static BigDecimal? NumeroOpcional(this SqliteDataReader linha, int coluna) =>
        linha.IsDBNull(coluna) ? null : linha.Numero(coluna);

    public static T Codigo<T>(this SqliteDataReader linha, int coluna) where T : struct, Enum =>
        Enum.Parse<T>(linha.GetString(coluna));

    public static T? CodigoOpcional<T>(this SqliteDataReader linha, int coluna) where T : struct, Enum =>
        linha.IsDBNull(coluna) ? null : linha.Codigo<T>(coluna);
}
