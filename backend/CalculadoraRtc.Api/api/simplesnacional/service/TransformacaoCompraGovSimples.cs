using CalculadoraRtc.Api.Shared.Util;
using static CalculadoraRtc.Api.Shared.Util.ArredondamentoUtils;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

internal readonly record struct ParAliquotas(BigDecimal? PIBSSN, BigDecimal? PCBSSN);

/// <summary>Pipeline de alíquotas da compra governamental (arts. 372 e 473 da LC 214/2025; NT 2026.005, 5.3.3).</summary>
// O redutor pRedutor (arts. 370 e 472) NÃO é aplicado, de propósito: a NT invoca só o tpEnteGov.
internal static class TransformacaoCompraGovSimples
{
    public static ParAliquotas Transformar(InsumoCalculoSimples insumo)
    {
        var deslocadas = DeslocarCbsIbs(
            new ParAliquotas(insumo.PIBSSN, insumo.PCBSSN), insumo.TpEnteGov, insumo.FatorTransicaoCompraGov);
        return ArredondarDoLeiaute(deslocadas, insumo.CasasAliquotaCalculo);
    }

    private static ParAliquotas DeslocarCbsIbs(ParAliquotas aliquotas, int? tpEnteGov, BigDecimal? fator)
    {
        if (tpEnteGov is null || aliquotas is { PIBSSN: null, PCBSSN: null })
            return aliquotas;
        var pIbs = aliquotas.PIBSSN ?? BigDecimal.Zero;
        var pCbs = aliquotas.PCBSSN ?? BigDecimal.Zero;
        // União: regra estrutural, sem parâmetro de transição.
        if (tpEnteGov == 1)
            return new(BigDecimal.Zero, Totalizar([pCbs, pIbs]));
        var f = fator ?? throw new ArgumentNullException(nameof(fator),
            $"Fator de transição de compra governamental não resolvido para tpEnteGov {tpEnteGov}.");
        return new(Totalizar([pIbs, f * pCbs]), (BigDecimal.One - f) * pCbs);
    }

    // AnexoVI da NFS-e (regras 200, 202, 205 e 206): o valor sai de base × alíquota já arredondada.
    private static ParAliquotas ArredondarDoLeiaute(ParAliquotas aliquotas, int? casas) => casas is null
        ? aliquotas
        : new(ArredondarAliquota(aliquotas.PIBSSN, casas), ArredondarAliquota(aliquotas.PCBSSN, casas));
}
