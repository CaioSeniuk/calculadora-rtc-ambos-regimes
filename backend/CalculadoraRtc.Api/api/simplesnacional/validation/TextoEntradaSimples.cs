using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

/// <summary>Leitura dos campos texto da requisição, com as regras do Java.</summary>
public static class TextoEntradaSimples
{
    // String.trim() do Java: só até U+0020. O Trim() do .NET aceitaria NBSP e afins em volta de um número.
    private static readonly char[] BrancosDoJava = [.. Enumerable.Range(0, 0x21).Select(i => (char)i)];

    /// <summary>Exemplo: <c>Aparar(" 1.5 ")</c> é "1.5".</summary>
    public static string Aparar(string valor) => valor.Trim(BrancosDoJava);

    /// <summary>
    /// isBlank() do Java: NBSP, U+2007 e U+202F não são brancos. Exemplo: <c>EmBranco(" ")</c> é verdadeiro.
    /// </summary>
    public static bool EmBranco([NotNullWhen(false)] string? valor) =>
        valor is null || valor.All(c => char.IsWhiteSpace(c) && c is not ('\u00a0' or '\u2007' or '\u202f'));

    /// <summary>Nulo quando ausente ou não inteiro. Exemplo: <c>Inteiro(" 3 ")</c> é 3.</summary>
    public static int? Inteiro(string? valor) =>
        valor is not null && int.TryParse(Aparar(valor), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var numero)
            ? numero
            : null;

    /// <summary>Nulo quando ausente ou fora de yyyy-MM-dd. Exemplo: <c>Data("2027-03-15")</c>.</summary>
    public static DateOnly? Data(string? valor) =>
        valor is not null && DateOnly.TryParseExact(Aparar(valor), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
            ? data
            : null;
}
