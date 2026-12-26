namespace CalculadoraRtc.Api.Shared.Util;

/// <summary>
/// Política numérica centralizada: conta interna exata, um único arredondamento por número
/// publicado e somas sobre os valores publicados.
/// </summary>
// Só esta classe arredonda (Teste_ArquiteturaArredondamento). Os parâmetros são constantes para o
// cálculo oficial não variar por ambiente.
public static class ArredondamentoUtils
{
    /// <summary>Modo único (ABNT NBR 5891). Convenção do projeto, sem dispositivo legal que o fixe.</summary>
    public const MidpointRounding Modo = MidpointRounding.ToEven;

    public const int EscalaValorFiscal = 2;

    public const int EscalaAliquotaMin = 2;

    public const int EscalaAliquotaMax = 4;

    /// <summary>Dígitos significativos da divisão (decimal128); único arredondamento interno.</summary>
    public const int DigitosDivisao = 34;

    public const int DigitosInteirosAliquotaEntrada = 3;

    /// <summary>Entrada: casas de uma alíquota; comporta a precisão integral do PGDAS.</summary>
    public const int CasasAliquotaEntrada = 34;

    public const int DigitosInteirosValorEntrada = 13;

    private const int EscalaQuantidade = 4;

    public static BigDecimal? Multiplicar(BigDecimal? v1, BigDecimal? v2) => v1 * v2;

    public static BigDecimal? Subtrair(BigDecimal? v1, BigDecimal? v2) => v1 - v2;

    /// <summary>Só para quociente que pode não terminar. Exemplo: <c>Dividir(One, tres)</c>.</summary>
    public static BigDecimal? Dividir(BigDecimal? dividendo, BigDecimal? divisor) =>
        dividendo is { } a && divisor is { } b ? a.Divide(b, DigitosDivisao) : null;

    public static BigDecimal Totalizar(IEnumerable<BigDecimal> valores) =>
        valores.Aggregate(BigDecimal.Zero, (soma, valor) => soma + valor);

    public static BigDecimal? PercentualParaFracao(BigDecimal? percentual) => percentual?.MovePointLeft(2);

    public static BigDecimal? FracaoParaPercentual(BigDecimal? fracao) => fracao?.MovePointRight(2);

    public static BigDecimal? ArredondarValorFiscal(BigDecimal? valor) => valor?.SetScale(EscalaValorFiscal, Modo);

    public static BigDecimal? ArredondarAliquotaPublicada(BigDecimal? aliquota) =>
        aliquota?.SetScale(EscalaAliquotaMax, Modo);

    public static BigDecimal? ArredondarAliquota(BigDecimal? aliquota, int? casas) =>
        casas is { } escala ? aliquota?.SetScale(escala, Modo) : aliquota;

    /// <summary>
    /// Reparte um valor fiscal em parcelas que somam o total: cada uma é truncada no centavo e os
    /// centavos que faltam vão às de maior resto (empate: a primeira).
    /// Exemplo: três parcelas de 0.0033 viram 0.01, 0.00 e 0.00.
    /// </summary>
    /// <param name="parcelasExatas">Valores exatos, não negativos.</param>
    public static List<BigDecimal> RatearValorFiscal(IReadOnlyList<BigDecimal> parcelasExatas)
    {
        var total = Totalizar(parcelasExatas).SetScale(EscalaValorFiscal, Modo);
        var parcelas = parcelasExatas
            .Select(exata => exata.SetScale(EscalaValorFiscal, MidpointRounding.ToZero))
            .ToList();
        var faltantes = (total - Totalizar(parcelas)).SetScale(EscalaValorFiscal, Modo).ValorSemEscala;
        DistribuirCentavos(parcelas, parcelasExatas, (int)faltantes);
        return parcelas;
    }

    public static string FormatarMoeda(BigDecimal valor) => valor.SetScale(EscalaValorFiscal, Modo).ToString();

    public static string FormatarAliquota(BigDecimal valor)
    {
        var semZeros = valor.SetScale(EscalaAliquotaMax, Modo).StripTrailingZeros();
        return semZeros.SetScale(Math.Max(semZeros.Escala, EscalaAliquotaMin), Modo).ToString();
    }

    public static string FormatarQuantidade(BigDecimal valor)
    {
        var escala = valor.StripTrailingZeros().Escala <= 0 ? 0 : EscalaQuantidade;
        return valor.SetScale(escala, Modo).ToString();
    }

    public static string FormatarPtBr(BigDecimal valor, int casasMin, int casasMax)
    {
        var texto = valor.SetScale(casasMax, Modo).ToString().TrimStart('-');
        var (inteiro, fracao) = (texto.Split('.')[0], texto.Split('.')[1]);
        for (var posicao = inteiro.Length - 3; posicao > 0; posicao -= 3)
            inteiro = inteiro.Insert(posicao, ".");
        var casas = Math.Max(casasMin, fracao.TrimEnd('0').Length);
        // Como o DecimalFormat do Java, o sinal fica mesmo quando o valor arredonda para zero.
        return $"{(valor.ValorSemEscala.Sign < 0 ? "-" : "")}{inteiro},{fracao[..casas]}";
    }

    private static void DistribuirCentavos(
        List<BigDecimal> parcelas, IReadOnlyList<BigDecimal> exatas, int centavosFaltantes)
    {
        // OrderByDescending é estável: no empate de resto fica a menor posição.
        var ordem = Enumerable.Range(0, parcelas.Count)
            .OrderByDescending(i => exatas[i] - parcelas[i])
            .ToList();
        var centavo = BigDecimal.One.MovePointLeft(EscalaValorFiscal);
        for (var k = 0; k < centavosFaltantes; k++)
            parcelas[ordem[k % ordem.Count]] += centavo;
    }
}
