using System.ComponentModel.DataAnnotations;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>
/// Limites de um decimal do leiaute, como @Digits, @PositiveOrZero e @DecimalMax do Java.
/// Exemplo: <c>[LimiteDecimal(Inteiros = 13, Casas = 2, NaoNegativo = true)]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class LimiteDecimalAttribute : ValidationAttribute
{
    public int Inteiros { get; init; } = int.MaxValue;
    public int Casas { get; init; } = int.MaxValue;
    public bool NaoNegativo { get; init; }
    public string? Maximo { get; init; }

    public override bool IsValid(object? value) => value is not BigDecimal valor
        || (valor.Precisao - valor.Escala <= Inteiros
            && valor.Escala <= Casas
            && (!NaoNegativo || valor.ValorSemEscala.Sign >= 0)
            && (Maximo is null || valor.CompareTo(BigDecimal.Parse(Maximo)) <= 0));

    public override string FormatErrorMessage(string name) =>
        $"{name} fora do limite: até {Inteiros} inteiros e {Casas} casas, máximo {Maximo ?? "livre"}"
        + (NaoNegativo ? ", sem negativos." : ".");
}
