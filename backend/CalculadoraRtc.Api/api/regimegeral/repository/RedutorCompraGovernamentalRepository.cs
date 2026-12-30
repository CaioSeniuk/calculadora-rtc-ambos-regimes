using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public class RedutorCompraGovernamentalRepository(BancoReferencia banco)
{
    public BigDecimal? Buscar(DateOnly data) => banco.Consultar(
        """
        SELECT CAST(RCGO_VALOR AS TEXT)
        FROM REDUTOR_COMPRA_GOVERNAMENTAL
        WHERE RCGO_INICIO_VIGENCIA <= @data AND (RCGO_FIM_VIGENCIA IS NULL OR RCGO_FIM_VIGENCIA >= @data)
        """,
        linha => (BigDecimal?)linha.Numero(0), ("@data", data)).SingleOrDefault();
}
