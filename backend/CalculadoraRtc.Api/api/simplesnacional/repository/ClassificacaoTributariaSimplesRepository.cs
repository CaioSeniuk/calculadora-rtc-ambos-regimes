using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Entity;

namespace CalculadoraRtc.Api.SimplesNacional.Repository;

public interface IClassificacaoVigenteSimples
{
    List<ClassificacaoTributariaSimples> BuscarVigentes(string codigo, DateOnly data);
}

public interface IClassificacaoItemSimples : IClassificacaoVigenteSimples
{
    long ContarVinculosComTpDoc(string codigo, int tpDoc, DateOnly data);

    long ContarTratamentosNaoImplementados(string codigo, DateOnly data);
}

public class ClassificacaoTributariaSimplesRepository(BancoReferencia banco) : IClassificacaoItemSimples
{
    private const string SituacaoDaCbs =
        "ct.CLTR_SITR_ID IN (SELECT tst.TRST_SITR_ID FROM TRIBUTO_SITUACAO_TRIBUTARIA tst WHERE tst.TRST_TBTO_ID = 2)";

    public List<ClassificacaoTributariaSimples> BuscarVigentes(string codigo, DateOnly data) => banco.Consultar(
        $"""
        SELECT ct.CLTR_ID, ct.CLTR_CD, ct.CLTR_TPRBSN, ct.CLTR_INICIO_VIGENCIA, ct.CLTR_FIM_VIGENCIA
        FROM CLASSIFICACAO_TRIBUTARIA ct
        WHERE ct.CLTR_CD = @codigo
        AND @data BETWEEN ct.CLTR_INICIO_VIGENCIA AND COALESCE(ct.CLTR_FIM_VIGENCIA, @data)
        AND {SituacaoDaCbs}
        ORDER BY ct.CLTR_INICIO_VIGENCIA DESC
        """,
        linha => new ClassificacaoTributariaSimples
        {
            Id = linha.GetInt64(0),
            Codigo = linha.GetString(1),
            TpRBSN = linha.GetInt32(2),
            InicioVigencia = linha.Data(3),
            FimVigencia = linha.DataOpcional(4),
        },
        ("@codigo", codigo), ("@data", data));

    public long ContarVinculosComTpDoc(string codigo, int tpDoc, DateOnly data) => Contar(
        $"""
        SELECT COUNT(1)
        FROM TIPO_DFE_CLASSIFICACAO tdcl
        JOIN TIPO_DFE td ON td.TPDF_ID = tdcl.TDCL_TPDF_ID
        JOIN CLASSIFICACAO_TRIBUTARIA ct ON ct.CLTR_ID = tdcl.TDCL_CLTR_ID
        WHERE ct.CLTR_CD = @codigo
        AND td.TPDF_TIPO = @tpDoc
        AND {SituacaoDaCbs}
        AND @data BETWEEN tdcl.TDCL_INICIO_VIGENCIA AND COALESCE(tdcl.TDCL_FIM_VIGENCIA, @data)
        AND @data BETWEEN td.TPDF_INICIO_VIGENCIA AND COALESCE(td.TPDF_FIM_VIGENCIA, @data)
        """,
        ("@codigo", codigo), ("@tpDoc", tpDoc), ("@data", data));

    public long ContarTratamentosNaoImplementados(string codigo, DateOnly data) => Contar(
        $"""
        SELECT COUNT(1)
        FROM TRATAMENTO_CLASSIFICACAO tc
        JOIN TRATAMENTO_TRIBUTARIO tt ON tt.TRTR_ID = tc.TRCL_TRTR_ID
        JOIN CLASSIFICACAO_TRIBUTARIA ct ON ct.CLTR_ID = tc.TRCL_CLTR_ID
        WHERE ct.CLTR_CD = @codigo
        AND tt.TRTR_IN_POSSUI_AJUSTE = 1
        AND {SituacaoDaCbs}
        AND @data BETWEEN ct.CLTR_INICIO_VIGENCIA AND COALESCE(ct.CLTR_FIM_VIGENCIA, @data)
        AND @data BETWEEN tc.TRCL_INICIO_VIGENCIA AND COALESCE(tc.TRCL_FIM_VIGENCIA, @data)
        AND @data BETWEEN tt.TRTR_INICIO_VIGENCIA AND COALESCE(tt.TRTR_FIM_VIGENCIA, @data)
        """,
        ("@codigo", codigo), ("@data", data));

    private long Contar(string sql, params (string, object?)[] parametros) =>
        banco.Consultar(sql, linha => linha.GetInt64(0), parametros)[0];
}
