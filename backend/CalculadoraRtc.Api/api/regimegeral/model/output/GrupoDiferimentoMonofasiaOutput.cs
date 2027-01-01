using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Output;

/// <summary>Saída do grupo de diferimento aplicado à tributação monofásica.</summary>
public record GrupoDiferimentoMonofasiaOutput
{
    public BigDecimal? ValorDiferimento { get; init; }

    public BigDecimal? PercentualDiferimento { get; init; }
}
