using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class TipoDfeCalculoSimplesRepository(BancoReferencia banco)
{
    private const string Vinculos =
        "FROM TIPO_DFE_CALCULO_SIMPLES_NACIONAL t JOIN TIPO_DFE td ON td.TPDF_ID = t.TDCS_TPDF_ID " +
        "WHERE td.TPDF_TIPO = @tpDoc AND @data BETWEEN t.TDCS_INICIO_VIGENCIA AND COALESCE(t.TDCS_FIM_VIGENCIA, @data) AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)";

    private const string TipoDfePorId =
        "FROM TIPO_DFE td WHERE td.TPDF_ID = @id " +
        "AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)";

    public List<TipoDfeCalculoSimples> BuscarVigentes(int tpDoc, DateOnly data) => banco.Consultar(
        "SELECT t.TDCS_ID, t.TDCS_TPDF_ID, t.TDCS_VOCABULARIO_REGIME, t.TDCS_CASAS_ALIQUOTA_CALCULO, " +
        "t.TDCS_MAXIMO_ITENS, t.TDCS_IN_ADMITE_IS, t.TDCS_INICIO_VIGENCIA, t.TDCS_FIM_VIGENCIA " +
        Vinculos + " ORDER BY t.TDCS_INICIO_VIGENCIA DESC",
        Mapear, ("@tpDoc", tpDoc), ("@data", data));

    public long ContarVinculosVigentes(int tpDoc, DateOnly data) => banco.Consultar(
        "SELECT COUNT(1) " + Vinculos, linha => linha.GetInt64(0), ("@tpDoc", tpDoc), ("@data", data))[0];

    public long ContarSemTratamentoCalculadoraVigentes(int tpDoc, DateOnly data) => banco.Consultar(
        "SELECT COUNT(1) FROM TIPO_DFE td WHERE td.TPDF_TIPO = @tpDoc " +
        "AND td.TPDF_B_POSSUI_TRATAMENTO_CALCULADORA = 0 AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)",
        linha => linha.GetInt64(0), ("@tpDoc", tpDoc), ("@data", data))[0];

    public string? BuscarSiglaVigentePorId(long tipoDfeId, DateOnly data) => banco.Consultar(
        "SELECT td.TPDF_SIGLA " + TipoDfePorId,
        linha => linha.GetString(0), ("@id", tipoDfeId), ("@data", data)).FirstOrDefault();

    public bool PermiteNcmZeroVigentePorId(long tipoDfeId, DateOnly data) => banco.Consultar(
        "SELECT td.TPDF_B_PERMITE_NCM_ZERO " + TipoDfePorId,
        linha => !linha.IsDBNull(0) && linha.GetBoolean(0), ("@id", tipoDfeId), ("@data", data)).FirstOrDefault();

    private static TipoDfeCalculoSimples Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        TipoDfeId = linha.GetInt64(1),
        VocabularioRegime = linha.Codigo<VocabularioRegimeSimplesEnum>(2),
        CasasAliquotaCalculo = linha.InteiroOpcional(3),
        MaximoItens = linha.InteiroOpcional(4),
        AdmiteImpostoSeletivo = linha.GetBoolean(5),
        InicioVigencia = linha.Data(6),
        FimVigencia = linha.DataOpcional(7),
    };
}
