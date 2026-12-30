using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.RegimeGeral;

public class Teste_AvaliadorExpressaoAritmetica
{
    private static BigDecimal Avaliar(string expressao, params (string Nome, string Valor)[] variaveis) =>
        new AvaliadorExpressaoAritmetica().Avaliar(
            expressao, variaveis.ToDictionary(v => v.Nome, v => (BigDecimal?)BigDecimal.Parse(v.Valor)));

    [Theory]
    [InlineData("1+2*3", "7")]
    [InlineData("(1+2)*3", "9")]
    [InlineData("10-4-3", "3")]
    [InlineData("8/2/2", "2")]
    [InlineData(" 1.00 ", "1")]
    public void RespeitaPrecedenciaEAssociatividade(string expressao, string esperado) =>
        Assert.Equal(0, Avaliar(expressao).CompareTo(BigDecimal.Parse(esperado)));

    [Fact]
    public void NaoArredondaMultiplicacao() => Assert.Equal(
        "0.00000002", Avaliar("a*b", ("a", "0.0001"), ("b", "0.0002")).ToString());

    [Fact]
    public void DivisaoUsa34Digitos() => Assert.Equal("0." + new string('3', 34), Avaliar("1/3").ToString());

    [Theory]
    [InlineData("1+")]
    [InlineData("(1")]
    [InlineData("1 2")]
    [InlineData("a>1")]
    public void ExpressaoInvalida(string expressao) =>
        Assert.Throws<FormatException>(() => Avaliar(expressao, ("a", "1")));

    [Fact]
    public void VariavelAusente() => Assert.Throws<InvalidOperationException>(() => Avaliar("baseCalculo*2"));

    [Fact]
    public void DivisaoPorZero() => Assert.Throws<DivideByZeroException>(() => Avaliar("1/(1-1)"));
}
