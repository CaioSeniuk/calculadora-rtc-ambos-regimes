using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Output;

/// <summary>Saída da tributação regular, com CST, classificação tributária, base de cálculo, alíquota efetiva e tributo devido.</summary>
public record TributacaoRegularOutput
{
    public string? Cst { get; init; }

    public string? CClassTrib { get; init; }

    public BigDecimal? BaseCalculo { get; init; }

    public BigDecimal? AliquotaEfetiva { get; init; }

    public BigDecimal? TributoDevido { get; init; }
}
