using CalculadoraRtc.Api.Shared.Db;

namespace CalculadoraRtc.Api.Domain.Repository;

/// <summary>Vínculos de um código (NCM ou NBS) com o anexo de uma classificação tributária.</summary>
public interface IAplicavelRepository
{
    bool Tem(long idClassificacao, DateOnly data);

    bool TemAplicavel(string codigo, long idClassificacao, DateOnly data);

    bool TemExcecao(string codigo, long idClassificacao, DateOnly data);

    bool TemAplicavelSemExcecao(string codigo, long idClassificacao, DateOnly data);
}

// NCM e NBS têm tabelas espelhadas: mudam só o nome e os prefixos das colunas.
public abstract class AplicavelRepository(BancoReferencia banco, string nomenclatura) : IAplicavelRepository
{
    private readonly string _tabela = $"{nomenclatura}_APLICAVEL";
    private readonly string _excecao = $"EXCECAO_{nomenclatura}_APLICAVEL";

    public bool Tem(long idClassificacao, DateOnly data) => Existe(
        $"SELECT 1 FROM {_tabela} n WHERE n.{nomenclatura}A_CLTR_ID = @id AND {Vigente($"n.{nomenclatura}A")}",
        ("@id", idClassificacao), ("@data", data));

    public bool TemAplicavel(string codigo, long idClassificacao, DateOnly data) => Existe(
        $"SELECT 1 FROM {_tabela} n WHERE {Prefixo()} AND n.{nomenclatura}A_CLTR_ID = @id AND {Vigente($"n.{nomenclatura}A")}",
        Parametros(codigo, idClassificacao, data));

    public bool TemExcecao(string codigo, long idClassificacao, DateOnly data) => Existe(
        $"SELECT 1 FROM {_excecao} e JOIN {_tabela} n ON n.{nomenclatura}A_ID = e.E{nomenclatura}_{nomenclatura}A_ID " +
        $"WHERE {Prefixo()} AND e.E{nomenclatura}_{nomenclatura}_CD = SUBSTR(@codigo, 1, LENGTH(e.E{nomenclatura}_{nomenclatura}_CD)) " +
        $"AND n.{nomenclatura}A_CLTR_ID = @id AND {Vigente($"e.E{nomenclatura}")}",
        Parametros(codigo, idClassificacao, data));

    public bool TemAplicavelSemExcecao(string codigo, long idClassificacao, DateOnly data) => Existe(
        $"SELECT 1 FROM {_tabela} n LEFT JOIN {_excecao} e ON e.E{nomenclatura}_{nomenclatura}A_ID = n.{nomenclatura}A_ID " +
        $"WHERE {Prefixo()} AND n.{nomenclatura}A_CLTR_ID = @id AND {Vigente($"n.{nomenclatura}A")} " +
        $"AND (e.E{nomenclatura}_ID IS NULL OR NOT ({Vigente($"e.E{nomenclatura}")}))",
        Parametros(codigo, idClassificacao, data));

    private string Prefixo() =>
        $"n.{nomenclatura}A_{nomenclatura}_CD = SUBSTR(@codigo, 1, LENGTH(n.{nomenclatura}A_{nomenclatura}_CD))";

    private static string Vigente(string prefixoColuna) =>
        $"@data BETWEEN {prefixoColuna}_INICIO_VIGENCIA AND COALESCE({prefixoColuna}_FIM_VIGENCIA, @data)";

    private static (string, object?)[] Parametros(string codigo, long id, DateOnly data) =>
        [("@codigo", codigo), ("@id", id), ("@data", data)];

    private bool Existe(string sql, params (string, object?)[] parametros) =>
        banco.Consultar($"SELECT EXISTS ({sql})", linha => linha.GetBoolean(0), parametros)[0];
}

public class NcmAplicavelRepository(BancoReferencia banco) : AplicavelRepository(banco, "NCM");

public class NbsAplicavelRepository(BancoReferencia banco) : AplicavelRepository(banco, "NBS");
