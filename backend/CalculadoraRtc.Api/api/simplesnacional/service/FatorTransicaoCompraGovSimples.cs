using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public static class FatorTransicaoCompraGovSimples
{
    /// <summary>
    /// Nulo sem compra governamental ou para a União, regra estrutural sem fator de transição.
    /// Exemplo: <c>parametros.FatorTransicaoDaOperacao(2, data, baseUrl)</c>.
    /// </summary>
    public static BigDecimal? FatorTransicaoDaOperacao(
        this IParametroOperacaoSimples parametros, int? tpEnteGov, DateOnly data, string baseUrl) =>
        tpEnteGov is null or 1
            ? null
            : parametros.BuscarFatorTransicaoCompraGov(data) ?? throw new ErrosCalculoException([ErroGlobalSimples.De(
                CodigoValidacaoSimples.COMPRA_GOV_SEM_VIGENCIA, "tpEnteGov",
                "Não há parametrização de transição de compra governamental vigente " +
                $"para a data '{data:yyyy-MM-dd}'.", baseUrl)]);
}
