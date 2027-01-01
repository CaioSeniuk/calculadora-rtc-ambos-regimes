namespace CalculadoraRtc.Api.RegimeGeral.Model.Output;

/// <summary>Saída com os valores de tributação monofásica, retenção e diferimento da operação.</summary>
public record GrupoMonofasiaOutput
{
    public GrupoEtapaMonofasiaOutput? TributoMonofasico { get; init; }

    public GrupoEtapaMonofasiaOutput? TributoSujeitoRetencao { get; init; }

    public GrupoEtapaMonofasiaOutput? TributoRetido { get; init; }

    public GrupoDiferimentoMonofasiaOutput? TributoDiferido { get; init; }
}
