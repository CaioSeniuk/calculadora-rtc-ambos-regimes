using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>
/// Alíquotas do contrato clássico, informadas no próprio item: a ausência só é erro quando o cálculo as usa.
/// </summary>
public record AliquotasDoItemSimples(string? PCbs, string? PIbs) : IResolvedorAliquotasItem
{
    private static readonly CampoDecimalSimples Cbs = new(
        "pCBSSN", CodigoValidacaoSimples.ALIQUOTA_CBS_AUSENTE, CodigoValidacaoSimples.ALIQUOTA_CBS_INVALIDA);

    private static readonly CampoDecimalSimples Ibs = new(
        "pIBSSN", CodigoValidacaoSimples.ALIQUOTA_IBS_AUSENTE, CodigoValidacaoSimples.ALIQUOTA_IBS_INVALIDA);

    public AliquotasItemSimples Resolver(DadosAliquotasItem dados, ItemCollectorSimples collector)
    {
        // A ordem CBS, IBS define a ordem dos erros na resposta.
        var pCbs = ValidacaoDecimalSimples.ValidarAliquota(PCbs, dados.CbsExigida, Cbs, collector);
        var pIbs = ValidacaoDecimalSimples.ValidarAliquota(PIbs, dados.IbsExigida, Ibs, collector);
        return new(pIbs, pCbs);
    }
}
