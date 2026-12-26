using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public class AtividadeSimplesCalculoRepository(BancoReferencia banco)
{
    public List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data) => banco.Consultar(
        """
        SELECT ATSN_ID, ATSN_CATIVSN, ATSN_ANEXO_SEM_FATOR_R, ATSN_ANEXO_COM_FATOR_R,
               ATSN_IN_NAO_TRIBUTAVEL, ATSN_IN_ISS_NO_SIMPLES, ATSN_IN_ADMITE_BENEFICIO_MUNICIPAL
        FROM ATIVIDADE_SIMPLES_NACIONAL
        WHERE ATSN_CATIVSN = @cAtivSN
        AND @data BETWEEN ATSN_INICIO_VIGENCIA AND COALESCE(ATSN_FIM_VIGENCIA, @data)
        ORDER BY ATSN_INICIO_VIGENCIA DESC
        """,
        linha => new AtividadeSimplesNacional
        {
            Id = linha.GetInt64(0),
            CAtivSN = linha.GetString(1),
            AnexoSemFatorR = linha.IsDBNull(2) ? null : linha.GetString(2),
            AnexoComFatorR = linha.IsDBNull(3) ? null : linha.GetString(3),
            NaoTributavel = linha.GetBoolean(4),
            IssNoSimples = linha.GetBoolean(5),
            AdmiteBeneficioMunicipal = linha.GetBoolean(6),
        },
        ("@cAtivSN", cAtivSN), ("@data", data));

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
}
