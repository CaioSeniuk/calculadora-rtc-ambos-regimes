using CalculadoraRtc.Api.RegimeGeral.Model.Roc;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Output;

/// <summary>Saída com o resultado do cálculo de CBS e IBS. Retorna valores apurados, tributação regular, reduções, diferimento, monofasia e memória de cálculo quando aplicáveis.</summary>
public record CbsIbsOutput
{
    public BigDecimal? Aliquota { get; init; }

    public BigDecimal? BaseCalculo { get; init; }

    public BigDecimal? Quantidade { get; init; }

    public BigDecimal? TributoCalculado { get; init; }

    public BigDecimal? TributoDevido { get; init; }

    public ReducaoAliquotaDomain? GrupoReducao { get; init; }

    public TributacaoRegularOutput? TributacaoRegular { get; init; }

    public TributacaoCompraGovernamentalDomain? CompraGovernamental { get; init; }

    public DiferimentoDomain? GrupoDiferimento { get; init; }

    public GrupoMonofasiaOutput? GrupoMonofasia { get; init; }
}
