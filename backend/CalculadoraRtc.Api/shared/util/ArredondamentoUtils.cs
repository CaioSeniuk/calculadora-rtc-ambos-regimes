namespace CalculadoraRtc.Api.Shared.Util;

/// <summary>
/// Política numérica centralizada: conta interna exata, um único arredondamento por número
/// publicado e somas sobre os valores publicados. Porte de ArredondamentoUtils.java.
/// </summary>
// Só esta classe arredonda (Teste_ArquiteturaArredondamento). Os parâmetros são constantes para o
// cálculo oficial não variar por ambiente.
public static class ArredondamentoUtils
{
    /// <summary>Modo único (ABNT NBR 5891). Convenção do projeto, sem dispositivo legal que o fixe.</summary>
    public const MidpointRounding Modo = MidpointRounding.ToEven;

    /// <summary>Casas do valor fiscal (tipo 13v2 do leiaute).</summary>
    public const int EscalaValorFiscal = 2;

    /// <summary>Casas mínimas na apresentação de alíquotas (tipo 3v2-4).</summary>
    public const int EscalaAliquotaMin = 2;

    /// <summary>Casas máximas de uma alíquota publicada (tipo 3v2-4).</summary>
    public const int EscalaAliquotaMax = 4;

    /// <summary>Dígitos significativos da divisão (decimal128); único arredondamento interno.</summary>
    public const int DigitosDivisao = 34;

    /// <summary>Entrada: dígitos inteiros de uma alíquota em pontos percentuais.</summary>
    public const int DigitosInteirosAliquotaEntrada = 3;

    /// <summary>Entrada: casas de uma alíquota; comporta a precisão integral do PGDAS.</summary>
    public const int CasasAliquotaEntrada = 34;

    /// <summary>Entrada: dígitos inteiros de um valor monetário (tipo 13v2).</summary>
    public const int DigitosInteirosValorEntrada = 13;

    private const int EscalaQuantidade = 4;

    /// <summary>Produto exato; nulo se faltar operando. Exemplo: <c>Multiplicar(base, fracao)</c>.</summary>
    public static BigDecimal? Multiplicar(BigDecimal? v1, BigDecimal? v2) => v1 * v2;

    /// <summary>Diferença exata; nulo se faltar operando. Exemplo: <c>Subtrair(One, fator)</c>.</summary>
    public static BigDecimal? Subtrair(BigDecimal? v1, BigDecimal? v2) => v1 - v2;

    /// <summary>Só para quociente que pode não terminar. Exemplo: <c>Dividir(One, tres)</c>.</summary>
    public static BigDecimal? Dividir(BigDecimal? dividendo, BigDecimal? divisor) =>
        dividendo is { } a && divisor is { } b ? a.Divide(b, DigitosDivisao) : null;

    /// <summary>Soma exata. Exemplo: <c>Totalizar([ibs, cbs])</c>.</summary>
    public static BigDecimal Totalizar(IEnumerable<BigDecimal> valores) =>
        valores.Aggregate(BigDecimal.Zero, (soma, valor) => soma + valor);

    /// <summary>Exemplo: 1.25 (pontos percentuais) vira 0.0125.</summary>
    public static BigDecimal? PercentualParaFracao(BigDecimal? percentual) => percentual?.MovePointLeft(2);

    /// <summary>Exemplo: 0.006132 vira 0.6132.</summary>
    public static BigDecimal? FracaoParaPercentual(BigDecimal? fracao) => fracao?.MovePointRight(2);

    /// <summary>Valor que vai para o documento. Exemplo: 2.015 vira 2.02.</summary>
    public static BigDecimal? ArredondarValorFiscal(BigDecimal? valor) => valor?.SetScale(EscalaValorFiscal, Modo);

    /// <summary>Alíquota publicada, 4 casas. Exemplo: 3.52492 vira 3.5249.</summary>
    public static BigDecimal? ArredondarAliquotaPublicada(BigDecimal? aliquota) =>
        aliquota?.SetScale(EscalaAliquotaMax, Modo);

    /// <summary>Casas do documento (NFS-e: 2); casas nulo mantém a precisão. Exemplo: 1.6839 vira 1.68.</summary>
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

    /// <summary>Exatamente 2 casas. Exemplo: "804.37".</summary>
    public static string FormatarMoeda(BigDecimal valor) => valor.SetScale(EscalaValorFiscal, Modo).ToString();

    /// <summary>De 2 a 4 casas, sem zeros à direita além da segunda. Exemplo: "0.208".</summary>
    public static string FormatarAliquota(BigDecimal valor)
    {
        var semZeros = valor.SetScale(EscalaAliquotaMax, Modo).StripTrailingZeros();
        return semZeros.SetScale(Math.Max(semZeros.Escala, EscalaAliquotaMin), Modo).ToString();
    }

    /// <summary>Inteiro quando possível, senão 4 casas. Exemplo: "1000" ou "55.5500".</summary>
    public static string FormatarQuantidade(BigDecimal valor)
    {
        var escala = valor.StripTrailingZeros().Escala <= 0 ? 0 : EscalaQuantidade;
        return valor.SetScale(escala, Modo).ToString();
    }

    /// <summary>Texto pt-BR com milhar, para a memória de cálculo. Exemplo: 1234.5 vira "1.234,50".</summary>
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
