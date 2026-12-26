using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class SituacaoIssParAliquotaSimplesRepository(BancoReferencia banco)
{
    public List<SituacaoIssParAliquotaSimples> BuscarVigentes(DateOnly data) => banco.Consultar(
        """
        SELECT SIPA_ID, SIPA_CAMPO, SIPA_VALOR, SIPA_REGRA, SIPA_TIPO_ALIQUOTA, SIPA_ORDEM,
               SIPA_INICIO_VIGENCIA, SIPA_FIM_VIGENCIA
        FROM SITUACAO_ISS_PAR_ALIQUOTA_SIMPLES_NACIONAL
        WHERE @data BETWEEN SIPA_INICIO_VIGENCIA AND COALESCE(SIPA_FIM_VIGENCIA, @data)
        ORDER BY SIPA_ORDEM, SIPA_ID
        """,
        Mapear, ("@data", data));

    private static SituacaoIssParAliquotaSimples Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        Campo = linha.GetString(1),
        Valor = linha.GetInt32(2),
        Regra = linha.Codigo<RegraAliquotaSimplesEnum>(3),
        TipoAliquota = linha.Codigo<TipoAliquotaSimplesEnum>(4),
        Ordem = linha.GetInt32(5),
        InicioVigencia = linha.Data(6),
        FimVigencia = linha.DataOpcional(7),
    };
}
