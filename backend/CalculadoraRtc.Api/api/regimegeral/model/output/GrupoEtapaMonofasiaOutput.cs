using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Output;

/// <summary>Saída de uma etapa da tributação monofásica, com quantidade, alíquota ad rem e valor calculado.</summary>
public record GrupoEtapaMonofasiaOutput
{
    public BigDecimal? Quantidade { get; init; }

    public BigDecimal? AliquotaAdRem { get; init; }

    public BigDecimal? Valor { get; init; }
}
