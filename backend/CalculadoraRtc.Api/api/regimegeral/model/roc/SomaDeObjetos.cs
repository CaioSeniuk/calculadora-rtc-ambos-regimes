using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

internal static class SomaDeObjetos
{
    /// <summary>Soma exata de um valor dos itens; ausente vale zero. Exemplo: <c>objetos.Somar(o => o.TribCalc?.IS?.VIS)</c>.</summary>
    public static BigDecimal Somar(this IEnumerable<ObjetoDomain> objetos, Func<ObjetoDomain, BigDecimal?> valor) =>
        ArredondamentoUtils.Totalizar(objetos.Select(objeto => valor(objeto) ?? BigDecimal.Zero));
}
