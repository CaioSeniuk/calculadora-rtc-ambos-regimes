using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record AliquotasItemSimples(BigDecimal? PIBSSN, BigDecimal? PCBSSN);

/// <summary>
/// Alíquotas do contrato clássico, informadas no próprio item: a ausência só é erro quando o cálculo as usa.
/// </summary>
public static class AliquotasDoItemSimples
{
    private static readonly CampoDecimalSimples Cbs = new(
        "pCBSSN", CodigoValidacaoSimples.ALIQUOTA_CBS_AUSENTE, CodigoValidacaoSimples.ALIQUOTA_CBS_INVALIDA);

    private static readonly CampoDecimalSimples Ibs = new(
        "pIBSSN", CodigoValidacaoSimples.ALIQUOTA_IBS_AUSENTE, CodigoValidacaoSimples.ALIQUOTA_IBS_INVALIDA);

    public static AliquotasItemSimples Resolver(
        ItemSimplesInput item, bool cbsExigida, bool ibsExigida, ItemCollectorSimples collector)
    {
        // A ordem CBS, IBS define a ordem dos erros na resposta.
        var pCbs = ValidacaoDecimalSimples.ValidarAliquota(item.PCBSSN, cbsExigida, Cbs, collector);
        var pIbs = ValidacaoDecimalSimples.ValidarAliquota(item.PIBSSN, ibsExigida, Ibs, collector);
        return new(pIbs, pCbs);
    }
}
