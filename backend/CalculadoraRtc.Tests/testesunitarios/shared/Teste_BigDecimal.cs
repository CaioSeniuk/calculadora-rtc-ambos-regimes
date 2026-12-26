using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.Shared;

// Sem equivalente no Java, onde o tipo vem do JDK. Os esperados seguem java.math.BigDecimal.
public class Teste_BigDecimal
{
    private static BigDecimal N(string texto) => BigDecimal.Parse(texto);

    [Theory]
    [InlineData("-0.05", "-0.05")]
    [InlineData("0E-8", "0.00000000")]
    [InlineData("0E+3", "0")]
    [InlineData("1.5E+3", "1500")]
    [InlineData("+.5", "0.5")]
    [InlineData("12.", "12")]
    [InlineData("-123.450", "-123.450")]
    public void ParseEToString(string entrada, string esperado) => Assert.Equal(esperado, N(entrada).ToString());

    [Theory]
    [InlineData("")]
    [InlineData(".")]
    [InlineData("1,5")]
    [InlineData("1.2.3")]
    [InlineData("1E99999")]
    [InlineData("1E9999")]
    [InlineData("12\n")]
    public void Parse_recusaTextoInvalido(string entrada) => Assert.Throws<FormatException>(() => N(entrada));

    [Fact]
    public void Igualdade_consideraEscala_eCompareToNao()
    {
        Assert.NotEqual(N("2.0"), N("2.00"));
        Assert.Equal(0, N("2.0").CompareTo(N("2.00")));
    }

    [Theory]
    [InlineData("1", "4", "0.25")]
    [InlineData("100", "4", "25")]
    [InlineData("2.400", "2", "1.200")]
    [InlineData("2", "3", "0.6666666666666666666666666666666667")]
    [InlineData("-2", "3", "-0.6666666666666666666666666666666667")]
    // empate exato no 35º dígito: fica o par
    [InlineData("10000000000000000000000000000000005", "1", "10000000000000000000000000000000000")]
    [InlineData("10000000000000000000000000000000015", "1", "10000000000000000000000000000000020")]
    // vai-um que criaria um 35º dígito
    [InlineData("99999999999999999999999999999999999", "1", "100000000000000000000000000000000000")]
    public void Divide_34DigitosHalfEven(string dividendo, string divisor, string esperado) =>
        Assert.Equal(esperado, N(dividendo).Divide(N(divisor), 34).ToString());

    [Fact]
    public void Divide_porZero_falha()
    {
        Assert.Throws<DivideByZeroException>(() => BigDecimal.One.Divide(BigDecimal.Zero, 34));
        Assert.Throws<DivideByZeroException>(() => BigDecimal.Zero.Divide(BigDecimal.Zero, 34));
    }

    [Theory]
    [InlineData("-2.005", "-2.00")]
    [InlineData("-2.015", "-2.02")]
    [InlineData("-2.0051", "-2.01")]
    public void SetScale_halfEvenComNegativos(string entrada, string esperado) =>
        Assert.Equal(esperado, N(entrada).SetScale(2, MidpointRounding.ToEven).ToString());

    [Fact]
    public void SetScale_recusaOutroModo() =>
        Assert.Throws<ArgumentException>(() => N("1.5").SetScale(0, MidpointRounding.AwayFromZero));

    [Fact]
    public void EscalasDoJava()
    {
        Assert.Equal(new BigDecimal(880, 0), N("8.8").MovePointRight(2));
        Assert.Equal(new BigDecimal(1, -3), N("1000").StripTrailingZeros());
        Assert.Equal(BigDecimal.Zero, N("0.000").StripTrailingZeros());
    }
}
