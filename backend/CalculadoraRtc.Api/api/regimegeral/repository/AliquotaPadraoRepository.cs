using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public enum FormaAplicacaoEnum
{
    SUBSTITUICAO,
    ACRESCIMO,
    DECRESCIMO,
}

public record LinhaAliquotaPadrao(BigDecimal ValorReferencia, BigDecimal? ValorPadrao, FormaAplicacaoEnum? FormaAplicacao);

public class AliquotaPadraoRepository(BancoReferencia banco)
{
    public BigDecimal? BuscarReferencia(long idTributo, DateOnly data) => banco.Consultar(
        """
        SELECT CAST(ALRE_VALOR AS TEXT)
        FROM ALIQUOTA_REFERENCIA
        WHERE ALRE_TBTO_ID = @tributo
        AND @data BETWEEN ALRE_INICIO_VIGENCIA AND COALESCE(ALRE_FIM_VIGENCIA, @data)
        """,
        linha => (BigDecimal?)linha.Numero(0), ("@tributo", idTributo), ("@data", data)).SingleOrDefault();

    /// <summary>UF ou município nulos casam só com a alíquota própria sem UF ou município.</summary>
    public LinhaAliquotaPadrao? Buscar(long idTributo, long? codigoUf, long? municipio, DateOnly data) => banco.Consultar(
        """
        SELECT CAST(r.ALRE_VALOR AS TEXT), CAST(p.ALPA_VALOR AS TEXT), p.ALPA_FORMA_APLICACAO
        FROM ALIQUOTA_REFERENCIA r
        LEFT JOIN ALIQUOTA_PADRAO p
            ON p.ALPA_ALRE_ID = r.ALRE_ID
            AND ((@municipio IS NULL AND p.ALPA_MUNI_CD IS NULL) OR p.ALPA_MUNI_CD = @municipio)
            AND ((@uf IS NULL AND p.ALPA_UF_CD IS NULL) OR p.ALPA_UF_CD = @uf)
            AND p.ALPA_INICIO_VIGENCIA <= @data
            AND (p.ALPA_FIM_VIGENCIA IS NULL OR p.ALPA_FIM_VIGENCIA >= @data)
        WHERE r.ALRE_TBTO_ID = @tributo
            AND r.ALRE_INICIO_VIGENCIA <= @data
            AND (r.ALRE_FIM_VIGENCIA IS NULL OR r.ALRE_FIM_VIGENCIA >= @data)
        """,
        linha => new LinhaAliquotaPadrao(
            linha.Numero(0),
            linha.IsDBNull(1) ? null : linha.Numero(1),
            linha.CodigoOpcional<FormaAplicacaoEnum>(2)),
        ("@tributo", idTributo), ("@uf", codigoUf), ("@municipio", municipio), ("@data", data)).SingleOrDefault();
}
