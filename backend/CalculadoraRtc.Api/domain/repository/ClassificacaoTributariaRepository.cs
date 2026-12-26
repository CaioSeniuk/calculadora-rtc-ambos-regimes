using CalculadoraRtc.Api.Shared.Db;

namespace CalculadoraRtc.Api.Domain.Repository;

public interface IClassificacaoNomenclaturaRepository
{
    /// <summary>Ids da classificação vigente com tributo CBS.</summary>
    List<long> BuscarIdsCbsIbs(string codigo, DateOnly data);

    /// <summary>Siglas dos documentos em que a classificação é admitida.</summary>
    List<string> BuscarSiglasDfe(long idClassificacao, DateOnly data);
}

public class ClassificacaoTributariaRepository(BancoReferencia banco) : IClassificacaoNomenclaturaRepository
{
    public List<long> BuscarIdsCbsIbs(string codigo, DateOnly data) => banco.Consultar(
        """
        SELECT ct.CLTR_ID
        FROM CLASSIFICACAO_TRIBUTARIA ct
        JOIN SITUACAO_TRIBUTARIA st ON ct.CLTR_SITR_ID = st.SITR_ID
        JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = st.SITR_ID
        JOIN TRIBUTO tb ON tst.TRST_TBTO_ID = tb.TBTO_ID
        WHERE ct.CLTR_CD = @codigo AND tb.TBTO_ID = 2
        AND @data BETWEEN ct.CLTR_INICIO_VIGENCIA AND COALESCE(ct.CLTR_FIM_VIGENCIA, @data)
        AND @data BETWEEN st.SITR_INICIO_VIGENCIA AND COALESCE(st.SITR_FIM_VIGENCIA, @data)
        AND @data BETWEEN tst.TRST_INICIO_VIGENCIA AND COALESCE(tst.TRST_FIM_VIGENCIA, @data)
        AND @data BETWEEN tb.TBTO_INICIO_VIGENCIA AND COALESCE(tb.TBTO_FIM_VIGENCIA, @data)
        """,
        linha => linha.GetInt64(0), ("@codigo", codigo), ("@data", data));

    public List<string> BuscarSiglasDfe(long idClassificacao, DateOnly data) => banco.Consultar(
        """
        SELECT td.TPDF_SIGLA
        FROM TIPO_DFE_CLASSIFICACAO tdcl
        JOIN TIPO_DFE td ON td.TPDF_ID = tdcl.TDCL_TPDF_ID
        WHERE tdcl.TDCL_CLTR_ID = @id
        AND tdcl.TDCL_INICIO_VIGENCIA <= @data
        AND (tdcl.TDCL_FIM_VIGENCIA IS NULL OR tdcl.TDCL_FIM_VIGENCIA >= @data)
        """,
        linha => linha.GetString(0), ("@id", idClassificacao), ("@data", data));
}
