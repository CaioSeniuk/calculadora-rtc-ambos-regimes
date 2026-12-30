using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.RegimeGeral;

public class Teste_AliquotaPadraoService
{
    private static AliquotaResultado Resolver(string referencia, string? propria, FormaAplicacaoEnum? forma) =>
        AliquotaPadraoService.Resolver(new(
            BigDecimal.Parse(referencia), propria is null ? null : BigDecimal.Parse(propria), forma));

    [Theory]
    [InlineData(null, null, "10")]
    [InlineData("2", FormaAplicacaoEnum.ACRESCIMO, "12")]
    [InlineData("2", FormaAplicacaoEnum.DECRESCIMO, "8")]
    [InlineData("2", FormaAplicacaoEnum.SUBSTITUICAO, "2")]
    public void AplicaAFormaSobreAReferencia(string? propria, FormaAplicacaoEnum? forma, string esperado) =>
        Assert.Equal(esperado, Resolver("10", propria, forma).ValorAplicavel.ToString());

    [Theory]
    [InlineData("-1", null, null)]
    [InlineData("10", "-1", FormaAplicacaoEnum.SUBSTITUICAO)]
    [InlineData("10", "11", FormaAplicacaoEnum.DECRESCIMO)]
    public void RecusaAliquotaNegativa(string referencia, string? propria, FormaAplicacaoEnum? forma) =>
        Assert.Throws<AliquotaNegativaException>(() => Resolver(referencia, propria, forma));

    [Fact]
    public void FormaSemValorEValorSemForma()
    {
        Assert.Throws<AliquotaPadraoNaoEncontradaException>(() => Resolver("10", null, FormaAplicacaoEnum.ACRESCIMO));
        Assert.Throws<InvalidOperationException>(() => Resolver("10", "1", null));
    }
}
