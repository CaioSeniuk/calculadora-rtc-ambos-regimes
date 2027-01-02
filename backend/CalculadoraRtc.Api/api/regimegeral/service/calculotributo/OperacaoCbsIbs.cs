using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;

/// <summary>O que o cálculo da CBS e do IBS de um item precisa saber. Serve aos três tributos.</summary>
// Com tributação regular (CST de suspensão, por exemplo), o tratamento e a classificação são os dela, e não os
// do item.
public record OperacaoCbsIbs(ItemOperacaoInput Item, long IdTratamentoTributario, long IdClassificacao, DateOnly Data)
{
    public long? CodigoUf { get; init; }

    public long? CodigoMunicipio { get; init; }

    public BigDecimal ImpostoSeletivoCalculado { get; init; } = BigDecimal.Zero;

    public bool TemTributacaoRegular { get; init; }

    public TipoEnteGovernamental? TpEnteGov { get; init; }

    /// <summary>Redutor de compra governamental, em pontos percentuais.</summary>
    public BigDecimal PRedutorCompraGov { get; init; } = BigDecimal.Zero;
}
