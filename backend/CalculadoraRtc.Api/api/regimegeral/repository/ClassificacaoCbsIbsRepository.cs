using CalculadoraRtc.Api.Shared.Db;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public record ClassificacaoCbsIbs(long Id, string Codigo, string? TipoAliquota, bool InGrupoReducao);

public class ClassificacaoCbsIbsRepository(BancoReferencia banco)
{
    // Sem filtro de vigência, como no Java: o id já foi escolhido pela data.
    public ClassificacaoCbsIbs? Buscar(long id) => banco.Consultar(
        """
        SELECT ct.CLTR_ID, ct.CLTR_CD, ct.CLTR_TIPO_ALIQUOTA, st.SITR_IND_GRED
        FROM CLASSIFICACAO_TRIBUTARIA ct
        JOIN SITUACAO_TRIBUTARIA st ON st.SITR_ID = ct.CLTR_SITR_ID
        WHERE ct.CLTR_ID = @id
        """,
        linha => new ClassificacaoCbsIbs(
            linha.GetInt64(0), linha.GetString(1), linha.IsDBNull(2) ? null : linha.GetString(2), linha.GetBoolean(3)),
        ("@id", id)).SingleOrDefault();

    /// <summary>Se o CST publica o grupo da CBS e do IBS; <c>null</c> se ele não existe na data.</summary>
    // O tributo entra no filtro porque o IS tem CSTs com os mesmos códigos e outros indicadores.
    public bool? TemGrupoIbsCbs(string cst, long idTributo, DateOnly data) => banco.Consultar(
        """
        SELECT st.SITR_IND_GIBSCBS
        FROM SITUACAO_TRIBUTARIA st
        JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = st.SITR_ID
        JOIN TRIBUTO tb ON tb.TBTO_ID = tst.TRST_TBTO_ID
        WHERE st.SITR_CD = @cst AND tb.TBTO_ID = @tributo
        AND @data BETWEEN tst.TRST_INICIO_VIGENCIA AND COALESCE(tst.TRST_FIM_VIGENCIA, @data)
        AND @data BETWEEN st.SITR_INICIO_VIGENCIA AND COALESCE(st.SITR_FIM_VIGENCIA, @data)
        AND @data BETWEEN tb.TBTO_INICIO_VIGENCIA AND COALESCE(tb.TBTO_FIM_VIGENCIA, @data)
        LIMIT 1
        """,
        linha => (bool?)linha.GetBoolean(0), ("@cst", cst), ("@tributo", idTributo), ("@data", data)).SingleOrDefault();
}
