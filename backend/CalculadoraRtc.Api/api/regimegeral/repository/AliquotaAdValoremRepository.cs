using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

// AADV_VALOR é nulo em boa parte das linhas; o Java devolve null nesses casos.
public class AliquotaAdValoremRepository(BancoReferencia banco)
{
    /// <summary>Linha do NCM mais específico, ou <c>null</c>. Exemplo: <c>BuscarPorNcm("24021000", 1, data)</c>.</summary>
    public AliquotaProduto? BuscarPorNcm(string ncm, long idTributo, DateOnly data) => banco.Consultar(
        $"""
        SELECT CAST(v.AADV_VALOR AS TEXT)
        {AliquotaPorNomenclatura.AdValoremProduto}
        ORDER BY LENGTH(a.AAVP_NCM_CD) DESC
        LIMIT 1
        """,
        linha => new AliquotaProduto(linha.NumeroOpcional(0)),
        ("@codigo", ncm), ("@tributo", idTributo), ("@data", data)).SingleOrDefault();

    public List<BigDecimal?> BuscarPorNbs(string nbs, long idTributo, long? idClassificacao, DateOnly data) =>
        banco.Consultar(
            $"""
            SELECT CAST(v.AADV_VALOR AS TEXT)
            {AliquotaPorNomenclatura.AdValoremServico}
            AND (@classificacao IS NULL OR v.AADV_CLTR_ID = @classificacao)
            ORDER BY LENGTH(a.AAVS_NBS_CD) DESC
            """,
            linha => linha.NumeroOpcional(0),
            ("@codigo", nbs), ("@tributo", idTributo), ("@classificacao", idClassificacao), ("@data", data));

    public bool ExisteNbs(string nbs, long idTributo, DateOnly data) => banco.Consultar(
        $"SELECT COUNT(1) {AliquotaPorNomenclatura.AdValoremServico}",
        linha => linha.GetInt64(0) > 0, ("@codigo", nbs), ("@tributo", idTributo), ("@data", data))[0];

    public List<BigDecimal?> BuscarPorClassificacao(long idTributo, long idClassificacao, DateOnly data) =>
        banco.Consultar(
            """
            SELECT CAST(AADV_VALOR AS TEXT)
            FROM ALIQUOTA_AD_VALOREM
            WHERE AADV_TBTO_ID = @tributo AND AADV_CLTR_ID = @classificacao
            AND @data BETWEEN AADV_INICIO_VIGENCIA AND COALESCE(AADV_FIM_VIGENCIA, @data)
            """,
            linha => linha.NumeroOpcional(0),
            ("@tributo", idTributo), ("@classificacao", idClassificacao), ("@data", data));
}
