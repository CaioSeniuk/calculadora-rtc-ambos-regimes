using System.Text.RegularExpressions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;

/// <summary>
/// Avalia as fórmulas de TRATAMENTO_TRIBUTARIO com conta exata; só a divisão arredonda (34 dígitos).
/// Exemplo: <c>new AvaliadorExpressaoAritmetica().Avaliar("baseCalculo*aliquotaEfetiva", variaveis)</c>.
/// </summary>
// O Java usa JEXL. As fórmulas do banco só têm + - * /, parênteses, números e variáveis; qualquer
// outra coisa é erro aqui.
public partial class AvaliadorExpressaoAritmetica
{
    [GeneratedRegex(@"\s*(?:(?<t>[0-9]+(?:\.[0-9]+)?|[A-Za-z_][A-Za-z0-9_]*|[-+*/()])|(?<erro>\S))")]
    private static partial Regex Simbolo();

    public BigDecimal Avaliar(string expressao, IReadOnlyDictionary<string, BigDecimal?> variaveis)
    {
        var simbolos = new Queue<string>(Simbolo().Matches(expressao.Trim()).Select(m =>
            m.Groups["t"].Success ? m.Groups["t"].Value : throw Invalida(expressao)));
        var resultado = Soma(simbolos, variaveis, expressao);
        return simbolos.Count == 0 ? resultado : throw Invalida(expressao);
    }

    private static BigDecimal Soma(Queue<string> s, IReadOnlyDictionary<string, BigDecimal?> v, string expressao)
    {
        var total = Produto(s, v, expressao);
        while (s.TryPeek(out var op) && op is "+" or "-")
        {
            s.Dequeue();
            var parcela = Produto(s, v, expressao);
            total = op == "+" ? total + parcela : total - parcela;
        }
        return total;
    }

    private static BigDecimal Produto(Queue<string> s, IReadOnlyDictionary<string, BigDecimal?> v, string expressao)
    {
        var total = Fator(s, v, expressao);
        while (s.TryPeek(out var op) && op is "*" or "/")
        {
            s.Dequeue();
            var fator = Fator(s, v, expressao);
            total = op == "*" ? total * fator : Dividir(total, fator, expressao);
        }
        return total;
    }

    private static BigDecimal Fator(Queue<string> s, IReadOnlyDictionary<string, BigDecimal?> v, string expressao)
    {
        if (!s.TryDequeue(out var simbolo))
            throw Invalida(expressao);
        if (char.IsAsciiDigit(simbolo[0]))
            return BigDecimal.Parse(simbolo);
        if (simbolo == "(")
        {
            var interno = Soma(s, v, expressao);
            return s.TryDequeue(out var fecha) && fecha == ")" ? interno : throw Invalida(expressao);
        }
        if (v.GetValueOrDefault(simbolo) is { } valor)
            return valor;
        throw new InvalidOperationException($"Valor não mapeado na expressão '{expressao}': {simbolo}");
    }

    private static BigDecimal Dividir(BigDecimal dividendo, BigDecimal divisor, string expressao) =>
        divisor.CompareTo(BigDecimal.Zero) == 0
            ? throw new DivideByZeroException($"Divisão por zero na expressão '{expressao}'")
            : ArredondamentoUtils.Dividir(dividendo, divisor)!.Value;

    private static FormatException Invalida(string expressao) =>
        new($"Erro ao avaliar expressão: '{expressao}' (esperado + - * / ( ), números e variáveis)");
}
