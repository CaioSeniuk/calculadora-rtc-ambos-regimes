using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class TipoReceitaBrutaSimplesRepository(BancoReferencia banco)
{
    private const string Colunas =
        "SELECT TRBS_ID, TRBS_CD, TRBS_DESCRICAO, TRBS_IN_COMPOE_RECEITA, TRBS_IN_IS_COMPOE_RECEITA, " +
        "CAST(TRBS_FATOR_RECEITA AS TEXT), TRBS_IN_PENDENTE_SUSPENSO, TRBS_IN_EXIGE_ALIQUOTA, " +
        "TRBS_IN_VEDADO_NAO_TRIBUTAVEL, TRBS_VOCABULARIO_REGIME, TRBS_INICIO_VIGENCIA, TRBS_FIM_VIGENCIA " +
        "FROM TIPO_RECEITA_BRUTA_SIMPLES_NACIONAL " +
        "WHERE TRBS_CD = @codigo AND @data BETWEEN TRBS_INICIO_VIGENCIA AND COALESCE(TRBS_FIM_VIGENCIA, @data) ";

    public List<TipoReceitaBrutaSimples> BuscarVigentesPorCodigo(int codigo, DateOnly data) => banco.Consultar(
        Colunas + "AND TRBS_VOCABULARIO_REGIME IS NULL ORDER BY TRBS_INICIO_VIGENCIA DESC",
        Mapear, ("@codigo", codigo), ("@data", data));

    // A linha específica do vocabulário vem antes da genérica.
    public List<TipoReceitaBrutaSimples> BuscarVigentesPorCodigoEVocabulario(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) => banco.Consultar(
        Colunas + "AND (TRBS_VOCABULARIO_REGIME = @vocabulario OR TRBS_VOCABULARIO_REGIME IS NULL) " +
        "ORDER BY TRBS_VOCABULARIO_REGIME IS NULL, TRBS_INICIO_VIGENCIA DESC",
        Mapear, ("@codigo", codigo), ("@vocabulario", vocabulario), ("@data", data));

    private static TipoReceitaBrutaSimples Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        Codigo = linha.GetInt32(1),
        Descricao = linha.GetString(2),
        CompoeReceita = linha.GetBoolean(3),
        ImpostoSeletivoCompoeReceita = linha.GetBoolean(4),
        FatorReceita = linha.Numero(5),
        PendenteSuspenso = linha.GetBoolean(6),
        ExigeAliquota = linha.GetBoolean(7),
        VedadoNaoTributavel = linha.GetBoolean(8),
        VocabularioRegime = linha.CodigoOpcional<VocabularioRegimeSimplesEnum>(9),
        InicioVigencia = linha.Data(10),
        FimVigencia = linha.DataOpcional(11),
    };
}
