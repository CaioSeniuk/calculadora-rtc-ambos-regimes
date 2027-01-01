using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public class AliquotaAdValoremRepository(BancoReferencia banco)
{
    // O NBS casa pelo prefixo cadastrado, e a exceção vale tanto para o NBS pedido quanto para o prefixo.
    private const string PorNbs =
        """
        FROM ALIQUOTA_AD_VALOREM_SERVICO a
        JOIN ALIQUOTA_AD_VALOREM v ON v.AADV_ID = a.AAVS_AADV_ID
        WHERE EXISTS (SELECT 1 FROM NBS n WHERE n.NBS_CD = @nbs)
        AND a.AAVS_NBS_CD = SUBSTR(@nbs, 1, LENGTH(a.AAVS_NBS_CD))
        AND v.AADV_TBTO_ID = @tributo
        AND @data BETWEEN a.AAVS_INICIO_VIGENCIA AND COALESCE(a.AAVS_FIM_VIGENCIA, @data)
        AND NOT EXISTS (
            SELECT 1 FROM EXCECAO_AD_VALOREM_SERVICO e
            WHERE e.EAVS_AAVS_ID = a.AAVS_ID
            AND (e.EAVS_NBS_CD = SUBSTR(@nbs, 1, LENGTH(e.EAVS_NBS_CD))
                OR e.EAVS_NBS_CD = SUBSTR(a.AAVS_NBS_CD, 1, LENGTH(e.EAVS_NBS_CD)))
            AND @data BETWEEN e.EAVS_INICIO_VIGENCIA AND COALESCE(e.EAVS_FIM_VIGENCIA, @data))
        """;

    // AADV_VALOR é nulo em boa parte das linhas; o Java devolve null nesses casos.
    private static BigDecimal? Valor(SqliteDataReader linha) => linha.IsDBNull(0) ? null : linha.Numero(0);

    public List<BigDecimal?> BuscarPorNbs(string nbs, long idTributo, long? idClassificacao, DateOnly data) =>
        banco.Consultar(
            $"""
            SELECT CAST(v.AADV_VALOR AS TEXT)
            {PorNbs}
            AND (@classificacao IS NULL OR v.AADV_CLTR_ID = @classificacao)
            ORDER BY LENGTH(a.AAVS_NBS_CD) DESC
            """,
            Valor,
            ("@nbs", nbs), ("@tributo", idTributo), ("@classificacao", idClassificacao), ("@data", data));

    public bool ExisteNbs(string nbs, long idTributo, DateOnly data) => banco.Consultar(
        $"SELECT COUNT(1) {PorNbs}",
        linha => linha.GetInt64(0) > 0, ("@nbs", nbs), ("@tributo", idTributo), ("@data", data))[0];

    public List<BigDecimal?> BuscarPorClassificacao(long idTributo, long idClassificacao, DateOnly data) =>
        banco.Consultar(
            """
            SELECT CAST(AADV_VALOR AS TEXT)
            FROM ALIQUOTA_AD_VALOREM
            WHERE AADV_TBTO_ID = @tributo AND AADV_CLTR_ID = @classificacao
            AND @data BETWEEN AADV_INICIO_VIGENCIA AND COALESCE(AADV_FIM_VIGENCIA, @data)
            """,
            Valor,
            ("@tributo", idTributo), ("@classificacao", idClassificacao), ("@data", data));
}
