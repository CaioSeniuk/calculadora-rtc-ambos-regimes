using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class EnquadramentoRegimeSimplesRepository(BancoReferencia banco)
{
    public List<RegimeApuracaoSimples> BuscarRegimesVigentes(VocabularioRegimeSimplesEnum vocabulario, int? crt,
        int? tpRegimeIBSCBS, int? opSimpNac, int? regApIBSCBSSN, DateOnly data) => banco.Consultar(
        """
        SELECT r.RASN_ID, r.RASN_CD, r.RASN_DESCRICAO, r.RASN_IN_CALCULA_TRIBUTOS, r.RASN_IN_GERA_IBS,
               r.RASN_DESTINO_DEVIDO, r.RASN_DESTINO_PENDENTE_SUSPENSO, r.RASN_INICIO_VIGENCIA, r.RASN_FIM_VIGENCIA
        FROM ENQUADRAMENTO_REGIME_SIMPLES_NACIONAL e
        JOIN REGIME_APURACAO_SIMPLES_NACIONAL r ON r.RASN_ID = e.ERSN_RASN_ID
        WHERE e.ERSN_VOCABULARIO_REGIME = @vocabulario
          AND e.ERSN_CRT IS @crt AND e.ERSN_TPREGIMEIBSCBS IS @tpRegime
          AND e.ERSN_OPSIMPNAC IS @opSimpNac AND e.ERSN_REGAPIBSCBSSN IS @regAp
          AND @data BETWEEN e.ERSN_INICIO_VIGENCIA AND COALESCE(e.ERSN_FIM_VIGENCIA, @data)
          AND @data BETWEEN r.RASN_INICIO_VIGENCIA AND COALESCE(r.RASN_FIM_VIGENCIA, @data)
        ORDER BY e.ERSN_INICIO_VIGENCIA DESC, r.RASN_INICIO_VIGENCIA DESC
        """,
        Mapear,
        ("@vocabulario", vocabulario), ("@crt", crt), ("@tpRegime", tpRegimeIBSCBS), ("@opSimpNac", opSimpNac),
        ("@regAp", regApIBSCBSSN), ("@data", data));

    private static RegimeApuracaoSimples Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        Codigo = linha.Codigo<CodigoRegimeApuracaoSimplesEnum>(1),
        Descricao = linha.GetString(2),
        CalculaTributos = linha.GetBoolean(3),
        GeraIbs = linha.IsDBNull(4) ? null : linha.GetBoolean(4),
        DestinoDevido = linha.CodigoOpcional<DestinoValorSimplesEnum>(5),
        DestinoPendenteSuspenso = linha.CodigoOpcional<DestinoValorSimplesEnum>(6),
        InicioVigencia = linha.Data(7),
        FimVigencia = linha.DataOpcional(8),
    };
}
