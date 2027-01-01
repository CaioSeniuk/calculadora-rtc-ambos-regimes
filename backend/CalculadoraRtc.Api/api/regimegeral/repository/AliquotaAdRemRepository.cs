using CalculadoraRtc.Api.Shared.Db;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public class AliquotaAdRemRepository(BancoReferencia banco)
{
    /// <summary>Linha do NCM mais específico, ou <c>null</c>. Exemplo: <c>BuscarPorNcm("24021000", 1, data)</c>.</summary>
    public AliquotaProduto? BuscarPorNcm(string ncm, long idTributo, DateOnly data) => banco.Consultar(
        $"""
        SELECT CAST(v.AARE_VALOR AS TEXT)
        {AliquotaPorNomenclatura.AdRemProduto}
        ORDER BY LENGTH(a.AARP_NCM_CD) DESC
        LIMIT 1
        """,
        linha => new AliquotaProduto(linha.NumeroOpcional(0)),
        ("@codigo", ncm), ("@tributo", idTributo), ("@data", data)).SingleOrDefault();
}
