using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class TransicaoAliquotaCompraGovSimplesRepository(BancoReferencia banco)
{
    public List<TransicaoAliquotaCompraGovSimples> BuscarVigentes(DateOnly data) => banco.Consultar(
        """
        SELECT TACG_ID, CAST(TACG_FATOR AS TEXT), TACG_INICIO_VIGENCIA, TACG_FIM_VIGENCIA
        FROM TRANSICAO_ALIQUOTA_COMPRA_GOV_SIMPLES_NACIONAL
        WHERE @data BETWEEN TACG_INICIO_VIGENCIA AND COALESCE(TACG_FIM_VIGENCIA, @data)
        ORDER BY TACG_INICIO_VIGENCIA DESC
        """,
        Mapear, ("@data", data));

    private static TransicaoAliquotaCompraGovSimples Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        Fator = linha.Numero(1),
        InicioVigencia = linha.Data(2),
        FimVigencia = linha.DataOpcional(3),
    };
}
