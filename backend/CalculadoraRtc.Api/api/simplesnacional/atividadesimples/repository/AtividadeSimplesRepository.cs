using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Repository;

namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;

public record VinculoTpDocAtividade(long AtividadeId, int TpDoc);

public interface IAtividadeSimplesRepository
{
    List<AtividadeSimplesNacional> BuscarVigentes(DateOnly data);

    List<VinculoTpDocAtividade> BuscarVinculosTpDocVigentes(DateOnly data);

    long ContarTiposDfePorTipo(int tpDoc);
}

public class AtividadeSimplesRepository(BancoReferencia banco) : IAtividadeSimplesRepository
{
    public List<AtividadeSimplesNacional> BuscarVigentes(DateOnly data) => banco.Consultar(
        $"""
        SELECT {AtividadeSimplesCalculoRepository.Colunas}
        FROM ATIVIDADE_SIMPLES_NACIONAL
        WHERE @data BETWEEN ATSN_INICIO_VIGENCIA AND COALESCE(ATSN_FIM_VIGENCIA, @data)
        ORDER BY ATSN_ORDEM
        """,
        AtividadeSimplesCalculoRepository.Mapear, ("@data", data));

    public List<VinculoTpDocAtividade> BuscarVinculosTpDocVigentes(DateOnly data) => banco.Consultar(
        """
        SELECT t.TDAS_ATSN_ID, td.TPDF_TIPO
        FROM TIPO_DFE_ATIVIDADE_SIMPLES_NACIONAL t
        JOIN TIPO_DFE td ON td.TPDF_ID = t.TDAS_TPDF_ID
            AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)
        WHERE @data BETWEEN t.TDAS_INICIO_VIGENCIA AND COALESCE(t.TDAS_FIM_VIGENCIA, @data)
        """,
        linha => new VinculoTpDocAtividade(linha.GetInt64(0), linha.GetInt32(1)), ("@data", data));

    public long ContarTiposDfePorTipo(int tpDoc) => banco.Consultar(
        "SELECT COUNT(1) FROM TIPO_DFE td WHERE td.TPDF_TIPO = @tpDoc",
        linha => linha.GetInt64(0), ("@tpDoc", tpDoc))[0];
}
