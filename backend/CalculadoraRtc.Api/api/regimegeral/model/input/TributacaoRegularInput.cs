using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Entrada que representa a tributação regular de IBS e CBS aplicável ao item da operação. Informa a situação tributária e a classificação tributária usadas para determinar as regras e alíquotas do regime geral.</summary>
public record TributacaoRegularInput
{
    /// <summary>Código da situação tributária</summary>
    /// <example>"000"</example>
    [JsonPropertyName("cst")]
    [Required]
    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("[0-9]+", ErrorMessage = "Informar somente dígitos")]
    public string? Cst { get; init; }

    /// <summary>Código da classificação tributária</summary>
    /// <example>"000000"</example>
    [JsonPropertyName("cClassTrib")]
    [Required]
    [StringLength(6, MinimumLength = 6)]
    [RegularExpression("[0-9]+", ErrorMessage = "Informar somente dígitos")]
    public string? CClassTrib { get; init; }
}
