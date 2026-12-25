using System.Numerics;
using System.Text.RegularExpressions;

namespace CalculadoraRtc.Api.Shared.Util;

/// <summary>
/// Decimal exato (inteiro × 10^-Escala), com a semântica do java.math.BigDecimal usada pelo cálculo.
/// Exemplo: <c>BigDecimal.Parse("1.25") * BigDecimal.Parse("0.4")</c> é 0.500.
/// </summary>
// System.Decimal não serve: 28-29 dígitos, e a alíquota do PGDAS chega com até 34 casas.
// Como no equals do Java, a igualdade considera a escala (2.0 != 2.00); CompareTo compara o valor.
public readonly partial record struct BigDecimal(BigInteger ValorSemEscala, int Escala) : IComparable<BigDecimal>
{
    // Limita o custo de potências de 10 sobre texto vindo de fora.
    private const int TamanhoMaximoDoTexto = 1000;

    public static BigDecimal Zero => default;

    public static BigDecimal One => new(BigInteger.One, 0);

    /// <summary>Quantidade de dígitos significativos. Exemplo: 0.0012 tem 2.</summary>
    public int Precisao => ContarDigitos(ValorSemEscala);

    /// <summary>Lê texto com ponto decimal e expoente opcional. Exemplo: <c>Parse("0E-8")</c>.</summary>
    public static BigDecimal Parse(string texto)
    {
        if (texto.Length > TamanhoMaximoDoTexto || Formato().Match(texto) is not { Success: true } partes)
            throw CriarErroDeFormato(texto);
        var fracao = partes.Groups["fracao"].Value;
        var expoente = partes.Groups["expoente"].Success ? int.Parse(partes.Groups["expoente"].Value) : 0;
        var escala = fracao.Length - expoente;
        if (Math.Abs(escala) > TamanhoMaximoDoTexto)
            throw CriarErroDeFormato(texto);
        var valor = BigInteger.Parse(partes.Groups["inteiro"].Value + fracao);
        return new(partes.Groups["sinal"].Value == "-" ? -valor : valor, escala);
    }

    public static BigDecimal operator +(BigDecimal a, BigDecimal b)
    {
        var escala = Math.Max(a.Escala, b.Escala);
        return new(a.ElevarPara(escala) + b.ElevarPara(escala), escala);
    }

    public static BigDecimal operator -(BigDecimal a, BigDecimal b) => a + new BigDecimal(-b.ValorSemEscala, b.Escala);

    public static BigDecimal operator *(BigDecimal a, BigDecimal b) =>
        new(a.ValorSemEscala * b.ValorSemEscala, a.Escala + b.Escala);

    /// <summary>
    /// Quociente com <paramref name="digitos"/> dígitos significativos, half-even.
    /// Exemplo: <c>One.Divide(Parse("4"), 34)</c> é 0.25.
    /// </summary>
    public BigDecimal Divide(BigDecimal divisor, int digitos)
    {
        var escalaPreferida = Escala - divisor.Escala;
        if (ValorSemEscala.IsZero && !divisor.ValorSemEscala.IsZero)
            return new(BigInteger.Zero, escalaPreferida);
        var deslocamento = Math.Max(0, digitos + divisor.Precisao - Precisao + 1);
        var numerador = ValorSemEscala * Potencia(deslocamento);
        var excesso = Math.Max(0, ContarDigitos(numerador / divisor.ValorSemEscala) - digitos);
        var denominador = divisor.ValorSemEscala * Potencia(excesso);
        var quociente = DividirInteiros(numerador, denominador, MidpointRounding.ToEven);
        var resultado = new BigDecimal(quociente, escalaPreferida + deslocamento - excesso);
        if (quociente * denominador == numerador)
            return resultado.RemoverZeros(escalaPreferida);
        // o arredondamento pode ter criado um dígito a mais (999… → 1000…)
        return resultado.Precisao > digitos ? new(quociente / 10, resultado.Escala - 1) : resultado;
    }

    /// <summary>
    /// Muda a escala; aceita ToEven e ToZero (truncar). Exemplo: 2.005 com 2 casas e ToEven é 2.00.
    /// </summary>
    public BigDecimal SetScale(int escala, MidpointRounding modo) => escala >= Escala
        ? new(ElevarPara(escala), escala)
        : new(DividirInteiros(ValorSemEscala, Potencia(Escala - escala), modo), escala);

    /// <summary>Exemplo: 1.25 movido 2 casas à esquerda é 0.0125.</summary>
    public BigDecimal MovePointLeft(int casas)
    {
        var escala = Escala + casas;
        return escala >= 0 ? new(ValorSemEscala, escala) : new(ValorSemEscala * Potencia(-escala), 0);
    }

    /// <summary>Exemplo: 0.0125 movido 2 casas à direita é 1.25.</summary>
    public BigDecimal MovePointRight(int casas) => MovePointLeft(-casas);

    /// <summary>Exemplo: 1000 vira 1 com escala -3.</summary>
    public BigDecimal StripTrailingZeros() => ValorSemEscala.IsZero ? Zero : RemoverZeros(int.MinValue);

    /// <summary>Compara o valor, ignorando a escala. Exemplo: 2.0 e 2.00 dão 0.</summary>
    public int CompareTo(BigDecimal outro)
    {
        var escala = Math.Max(Escala, outro.Escala);
        return ElevarPara(escala).CompareTo(outro.ElevarPara(escala));
    }

    /// <summary>Texto sem notação científica. Exemplo: "-0.05".</summary>
    public override string ToString()
    {
        var digitos = BigInteger.Abs(ValorSemEscala).ToString();
        if (Escala > 0)
        {
            digitos = digitos.PadLeft(Escala + 1, '0');
            digitos = digitos.Insert(digitos.Length - Escala, ".");
        }
        else if (!ValorSemEscala.IsZero)
        {
            digitos += new string('0', -Escala);
        }

        return ValorSemEscala.Sign < 0 ? "-" + digitos : digitos;
    }

    private BigInteger ElevarPara(int escala) => ValorSemEscala * Potencia(escala - Escala);

    private BigDecimal RemoverZeros(int escalaMinima)
    {
        var (valor, escala) = this;
        while (escala > escalaMinima && !valor.IsZero && (valor % 10).IsZero)
            (valor, escala) = (valor / 10, escala - 1);
        return new(valor, escala);
    }

    private static BigInteger DividirInteiros(BigInteger dividendo, BigInteger divisor, MidpointRounding modo)
    {
        if (modo is not (MidpointRounding.ToEven or MidpointRounding.ToZero))
            throw new ArgumentException($"Modo {modo}; esperado ToEven ou ToZero.", nameof(modo));
        var quociente = BigInteger.DivRem(dividendo, divisor, out var resto);
        if (modo == MidpointRounding.ToZero || resto.IsZero)
            return quociente;
        var comparacao = (BigInteger.Abs(resto) * 2).CompareTo(BigInteger.Abs(divisor));
        var sobe = comparacao > 0 || (comparacao == 0 && !quociente.IsEven);
        return sobe ? quociente + dividendo.Sign * divisor.Sign : quociente;
    }

    private static BigInteger Potencia(int expoente) => BigInteger.Pow(10, expoente);

    private static int ContarDigitos(BigInteger valor) => BigInteger.Abs(valor).ToString().Length;

    private static FormatException CriarErroDeFormato(string texto) => new(
        $"Número inválido: '{texto[..Math.Min(texto.Length, 50)]}' ({texto.Length} caracteres); " +
        $"esperado decimal como -12.34 ou 1E-8, com até {TamanhoMaximoDoTexto} caracteres e casas.");

    [GeneratedRegex(@"^(?<sinal>[+-])?(?=\.?[0-9])(?<inteiro>[0-9]*)(\.(?<fracao>[0-9]*))?([eE](?<expoente>[+-]?[0-9]{1,4}))?\z")]
    private static partial Regex Formato();
}
