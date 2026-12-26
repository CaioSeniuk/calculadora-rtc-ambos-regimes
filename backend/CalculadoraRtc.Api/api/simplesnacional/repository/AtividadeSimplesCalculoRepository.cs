using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public interface IAtividadeCalculoSimples
{
    List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data);

    long ContarVinculosComTpDoc(long atividadeId, int tpDoc, DateOnly data);
}

public class AtividadeSimplesCalculoRepository(BancoReferencia banco) : IAtividadeCalculoSimples
{
    public List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data) => banco.Consultar(
        $"""
        SELECT {Colunas}
        FROM ATIVIDADE_SIMPLES_NACIONAL
        WHERE ATSN_CATIVSN = @cAtivSN
        AND @data BETWEEN ATSN_INICIO_VIGENCIA AND COALESCE(ATSN_FIM_VIGENCIA, @data)
        ORDER BY ATSN_INICIO_VIGENCIA DESC
        """,
        Mapear, ("@cAtivSN", cAtivSN), ("@data", data));

    public long ContarVinculosComTpDoc(long atividadeId, int tpDoc, DateOnly data) => banco.Consultar(
        """
        SELECT COUNT(1)
        FROM TIPO_DFE_ATIVIDADE_SIMPLES_NACIONAL t
        JOIN TIPO_DFE td ON td.TPDF_ID = t.TDAS_TPDF_ID
        WHERE t.TDAS_ATSN_ID = @atividadeId
        AND td.TPDF_TIPO = @tpDoc
        AND @data BETWEEN t.TDAS_INICIO_VIGENCIA AND COALESCE(t.TDAS_FIM_VIGENCIA, @data)
        AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)
        """,
        linha => linha.GetInt64(0), ("@atividadeId", atividadeId), ("@tpDoc", tpDoc), ("@data", data))[0];

    internal const string Colunas =
        "ATSN_ID, ATSN_CATIVSN, ATSN_ANEXO_SEM_FATOR_R, ATSN_ANEXO_COM_FATOR_R, ATSN_IN_NAO_TRIBUTAVEL, " +
        "ATSN_IN_ISS_NO_SIMPLES, ATSN_IN_ADMITE_BENEFICIO_MUNICIPAL, ATSN_ORDEM, ATSN_DESCRICAO, ATSN_ROTULO, " +
        "ATSN_ROTULO_CURTO";

    internal static AtividadeSimplesNacional Mapear(SqliteDataReader linha) => new()
    {
        Id = linha.GetInt64(0),
        CAtivSN = linha.GetString(1),
        AnexoSemFatorR = linha.IsDBNull(2) ? null : linha.GetString(2),
        AnexoComFatorR = linha.IsDBNull(3) ? null : linha.GetString(3),
        NaoTributavel = linha.GetBoolean(4),
        IssNoSimples = linha.GetBoolean(5),
        AdmiteBeneficioMunicipal = linha.GetBoolean(6),
        Ordem = linha.GetInt32(7),
        Descricao = linha.GetString(8),
        Rotulo = linha.GetString(9),
        RotuloCurto = linha.GetString(10),
    };
}
