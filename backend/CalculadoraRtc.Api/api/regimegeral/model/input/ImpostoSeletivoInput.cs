using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Entrada que reúne as informações necessárias para cálculo e validação do Imposto Seletivo de um item. Transporta CST, classificação tributária, base de cálculo, quantidade, unidade de medida e valor informado para o imposto seletivo.</summary>
public record ImpostoSeletivoInput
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

    /// <summary>Base de cálculo do Imposto Seletivo. Obrigatória quando o grupo do Imposto Seletivo é informado; serve de referência para a base de cálculo de CBS e IBS</summary>
    /// <example>"188.00"</example>
    [JsonPropertyName("baseCalculo")]
    [Required]
    [LimiteDecimal(Inteiros = 13, Casas = 2, NaoNegativo = true)]
    public BigDecimal? BaseCalculo { get; init; }

    /// <summary>Quantidade</summary>
    /// <example>"1"</example>
    [JsonPropertyName("quantidade")]
    [LimiteDecimal(Inteiros = 11, Casas = 4, NaoNegativo = true)]
    public BigDecimal? Quantidade { get; init; }

    /// <summary>Unidade de medida</summary>
    /// <example>"LT"</example>
    [JsonPropertyName("unidade")]
    public string? Unidade { get; init; }

    /// <summary>Imposto Seletivo informado pelo contribuinte. Opcional; quando presente junto com a base de cálculo de CBS e IBS, deve satisfazer baseCalculo (CBS/IBS) = baseCalculo (IS) + impostoInformado. Quando ausente, é tratado como zero</summary>
    /// <example>"12.00"</example>
    [JsonPropertyName("impostoInformado")]
    [LimiteDecimal(Inteiros = 13, Casas = 2, NaoNegativo = true)]
    public BigDecimal? ImpostoInformado { get; init; }

    [JsonIgnore]
    public BigDecimal ValorImpostoSeletivoInformado => ImpostoInformado ?? BigDecimal.Zero;
}
