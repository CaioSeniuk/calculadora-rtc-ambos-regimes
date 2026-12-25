using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using static CalculadoraRtc.Api.Shared.Util.ArredondamentoUtils;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>
/// Cálculo do Simples Nacional (NT 2026.005, 5.3.2 a 5.3.4). Puro: sem banco. Aritmética exata,
/// um arredondamento por valor publicado. Exemplo: <c>new SimplesNacionalCalculoService().CalcularItem(insumo)</c>.
/// </summary>
public class SimplesNacionalCalculoService
{
    private readonly record struct ValorTributo(BigDecimal Devido, BigDecimal PendenteSuspenso);

    /// <summary>Calcula um item; regime sem cálculo ou motivo no insumo dão NAO_CALCULADO, sem erro.</summary>
    public ResultadoCalculoSimples CalcularItem(InsumoCalculoSimples insumo)
    {
        var vRbsnItem = CalcularReceitaBruta(insumo);
        var motivo = insumo.Regime.CalculaTributos
            ? insumo.MotivoNaoCalculo
            : MotivoNaoCalculoSimplesEnum.REGIME_SOMENTE_RECEITA.Motivo();
        var tributos = new TributosSimplesDomain
        {
            VRBSNitem = vRbsnItem,
            TpRBSN = insumo.TipoReceitaBruta.Codigo,
            TpRBSNDescricao = insumo.TipoReceitaBruta.Descricao,
        };
        return motivo is null
            ? new(EstadoItemSimplesEnum.CALCULADO, null, CalcularTributos(insumo, tributos))
            : new(EstadoItemSimplesEnum.NAO_CALCULADO, motivo, tributos);
    }

    // Campo P26 da NT. O vIS só entra se parametrizado (hoje nenhuma vigência liga).
    private static BigDecimal CalcularReceitaBruta(InsumoCalculoSimples insumo)
    {
        var tipo = insumo.TipoReceitaBruta;
        var total = BigDecimal.Zero;
        if (tipo.CompoeReceita)
            total = tipo.ImpostoSeletivoCompoeReceita && insumo.ValorImpostoSeletivo is { } vIs
                ? insumo.BaseCalculo + vIs
                : insumo.BaseCalculo;
        return ArredondarValorFiscal(total)!.Value;
    }

    private static TributosSimplesDomain CalcularTributos(InsumoCalculoSimples insumo, TributosSimplesDomain tributos)
    {
        var aliquotas = TransformacaoCompraGovSimples.Transformar(insumo);
        var geraIbs = insumo.Regime.GeraIbs == true;
        ValorTributo? ibs = geraIbs ? CalcularTributo(insumo, tributos.VRBSNitem, aliquotas.PIBSSN) : null;
        var cbs = CalcularTributo(insumo, tributos.VRBSNitem, aliquotas.PCBSSN);
        var vIs = insumo.ValorImpostoSeletivo;
        var comValores = tributos with
        {
            // O vBC é apresentação: o tributo incide sobre vRBSNitem × fator exato (P29 a P33).
            VBC = ArredondarValorFiscal(tributos.VRBSNitem * insumo.TipoReceitaBruta.FatorReceita),
            PIBSSN = geraIbs ? aliquotas.PIBSSN : null,
            VIBSSN = ibs?.Devido,
            VIBSPendSusp = ibs?.PendenteSuspenso,
            PCBSSN = aliquotas.PCBSSN,
            VCBSSN = cbs.Devido,
            VCBSPendSusp = cbs.PendenteSuspenso,
            IS = vIs is { } valor ? new ImpostoSeletivoSimplesDomain(valor) : null,
            TotalItem = Totalizar(new[] { ibs?.Devido, cbs.Devido, vIs }.OfType<BigDecimal>()),
        };
        return comValores with { MemoriaCalculo = MontarMemoria(comValores, ibs, cbs) };
    }

    private static ValorTributo CalcularTributo(InsumoCalculoSimples insumo, BigDecimal vRbsnItem, BigDecimal? aliquota)
    {
        var fator = insumo.TipoReceitaBruta.FatorReceita;
        var exato = aliquota is { } p && fator.CompareTo(BigDecimal.Zero) != 0
            ? vRbsnItem * fator * PercentualParaFracao(p)!.Value
            : BigDecimal.Zero;
        return RepartirPorRegime(insumo.Regime, ArredondarValorFiscal(exato)!.Value,
            insumo.TipoReceitaBruta.PendenteSuspenso);
    }

    private static ValorTributo RepartirPorRegime(RegimeApuracaoSimples regime, BigDecimal valor, bool suspenso)
    {
        var destino = suspenso ? regime.DestinoPendenteSuspenso : regime.DestinoDevido;
        return destino switch
        {
            DestinoValorSimplesEnum.DEVIDO => new(valor, BigDecimal.Zero),
            DestinoValorSimplesEnum.PENDENTE_SUSPENSO => new(BigDecimal.Zero, valor),
            DestinoValorSimplesEnum.ZERO => new(BigDecimal.Zero, BigDecimal.Zero),
            _ => throw new InvalidOperationException(
                $"Regime {regime.Codigo} sem destino '{destino}'; esperado DEVIDO, PENDENTE_SUSPENSO ou ZERO."),
        };
    }

    private static MemoriaCalculoSimplesDomain MontarMemoria(
        TributosSimplesDomain tributos, ValorTributo? ibs, ValorTributo cbs) => new(
        DescreverCalculo(tributos, tributos.PCBSSN, cbs),
        ibs is { } valor ? DescreverCalculo(tributos, tributos.PIBSSN, valor) : null);

    private static string DescreverCalculo(TributosSimplesDomain tributos, BigDecimal? aliquota, ValorTributo valor) =>
        $"Receita bruta do Simples Nacional de R$ {Moeda(tributos.VRBSNitem)} ({tributos.TpRBSNDescricao}). " +
        $"A base de cálculo utilizada é de R$ {Moeda(tributos.VBC!.Value)}, com alíquota efetiva de " +
        $"{FormatarPtBr(aliquota ?? BigDecimal.Zero, 2, 4)}%. Valor devido de R$ {Moeda(valor.Devido)} e " +
        $"pendente/suspenso de R$ {Moeda(valor.PendenteSuspenso)}.";

    private static string Moeda(BigDecimal valor) => FormatarPtBr(valor, 2, 2);
}
