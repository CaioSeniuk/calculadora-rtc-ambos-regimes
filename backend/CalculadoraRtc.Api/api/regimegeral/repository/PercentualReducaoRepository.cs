using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public class PercentualReducaoRepository(BancoReferencia banco)
{
    public BigDecimal? Buscar(long idClassificacao, long idTributo, DateOnly data) => banco.Consultar(
        """
        SELECT CAST(PERE_VALOR AS TEXT)
        FROM PERCENTUAL_REDUCAO
        WHERE PERE_CLTR_ID = @classificacao AND PERE_TBTO_ID = @tributo
        AND PERE_INICIO_VIGENCIA <= @data AND (PERE_FIM_VIGENCIA IS NULL OR PERE_FIM_VIGENCIA >= @data)
        """,
        linha => (BigDecimal?)linha.Numero(0),
        ("@classificacao", idClassificacao), ("@tributo", idTributo), ("@data", data)).SingleOrDefault();
}
