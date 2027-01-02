using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

/// <summary>Linha de alíquota do produto. O valor é nulo enquanto a lei não o define.</summary>
public record AliquotaProduto(BigDecimal? Valor);

// Produto e serviço, ad valorem e ad rem, têm tabelas espelhadas: mudam só o nome e os prefixos das colunas.
internal static class AliquotaPorNomenclatura
{
    public static readonly string AdValoremProduto = Vigente("NCM", "AD_VALOREM", "PRODUTO", "AAVP", "AADV", "EAVP");
    public static readonly string AdRemProduto = Vigente("NCM", "AD_REM", "PRODUTO", "AARP", "AARE", "EARP");
    public static readonly string AdValoremServico = Vigente("NBS", "AD_VALOREM", "SERVICO", "AAVS", "AADV", "EAVS");

    // O código casa pelo prefixo cadastrado, e a exceção vale tanto para o código pedido quanto para o prefixo.
    private static string Vigente(
        string nomenclatura, string tipo, string objeto, string vinculo, string aliquota, string excecao) =>
        $"""
        FROM ALIQUOTA_{tipo}_{objeto} a
        JOIN ALIQUOTA_{tipo} v ON v.{aliquota}_ID = a.{vinculo}_{aliquota}_ID
        WHERE EXISTS (SELECT 1 FROM {nomenclatura} n WHERE n.{nomenclatura}_CD = @codigo)
        AND a.{vinculo}_{nomenclatura}_CD = SUBSTR(@codigo, 1, LENGTH(a.{vinculo}_{nomenclatura}_CD))
        AND v.{aliquota}_TBTO_ID = @tributo
        AND @data BETWEEN a.{vinculo}_INICIO_VIGENCIA AND COALESCE(a.{vinculo}_FIM_VIGENCIA, @data)
        AND NOT EXISTS (
            SELECT 1 FROM EXCECAO_{tipo}_{objeto} e
            WHERE e.{excecao}_{vinculo}_ID = a.{vinculo}_ID
            AND (e.{excecao}_{nomenclatura}_CD = SUBSTR(@codigo, 1, LENGTH(e.{excecao}_{nomenclatura}_CD))
                OR e.{excecao}_{nomenclatura}_CD
                    = SUBSTR(a.{vinculo}_{nomenclatura}_CD, 1, LENGTH(e.{excecao}_{nomenclatura}_CD)))
            AND @data BETWEEN e.{excecao}_INICIO_VIGENCIA AND COALESCE(e.{excecao}_FIM_VIGENCIA, @data))
        """;
}
