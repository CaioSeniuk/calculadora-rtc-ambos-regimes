using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Entrada de um item da operação. Concentra a classificação tributária, a base de cálculo e os grupos opcionais de Imposto Seletivo e tributação regular do item.</summary>
public record ItemOperacaoInput
{
    /// <summary>Número do Item</summary>
    /// <example>"1"</example>
    [JsonPropertyName("numero")]
    [Required]
    [Range(1, 9999999)]
    public int? Numero { get; init; }

    /// <summary>Código NCM</summary>
    /// <example>"24021000"</example>
    [JsonPropertyName("ncm")]
    public string? Ncm { get; init; }

    /// <summary>Código NBS</summary>
    /// <example>"109052100"</example>
    [JsonPropertyName("nbs")]
    public string? Nbs { get; init; }

    /// <summary>Código de situação tributária</summary>
    /// <example>"000"</example>
    [JsonPropertyName("cst")]
    [Required]
    [StringLength(3, MinimumLength = 3)]
    [RegularExpression("[0-9]+", ErrorMessage = "Informar somente dígitos")]
    public string? Cst { get; init; }

    /// <summary>Código de classificação tributária</summary>
    /// <example>"000001"</example>
    [JsonPropertyName("cClassTrib")]
    [Required]
    [StringLength(6, MinimumLength = 6)]
    [RegularExpression("[0-9]+", ErrorMessage = "Informar somente dígitos")]
    public string? CClassTrib { get; init; }

    /// <summary>Base de cálculo de CBS e IBS. Obrigatória quando impostoSeletivo e gComponentesBC não são informados; opcional com impostoSeletivo (derivada) ou com gComponentesBC (calculada automaticamente)</summary>
    /// <example>"200.00"</example>
    [JsonPropertyName("baseCalculo")]
    [LimiteDecimal(Inteiros = 13, Casas = 2, NaoNegativo = true)]
    public BigDecimal? BaseCalculo { get; init; }

    /// <summary>Quantidade</summary>
    /// <example>"1"</example>
    [JsonPropertyName("quantidade")]
    [LimiteDecimal(Inteiros = 11, Casas = 4)]
    public BigDecimal? Quantidade { get; init; }

    /// <summary>Unidade de medida</summary>
    /// <example>"LT"</example>
    [JsonPropertyName("unidade")]
    public string? Unidade { get; init; }

    /// <summary>Informações do Imposto Seletivo</summary>
    [JsonPropertyName("impostoSeletivo")]
    public ImpostoSeletivoInput? ImpostoSeletivo { get; init; }

    /// <summary>Informações sobre tributação regular</summary>
    [JsonPropertyName("tributacaoRegular")]
    public TributacaoRegularInput? TributacaoRegular { get; init; }

    /// <summary>Grupo de componentes para cálculo/validação da Base de Cálculo. Quando informado, permite o cálculo automático da BC ou a validação cruzada com a BC declarada</summary>
    [JsonPropertyName("gComponentesBC")]
    public ComponentesBaseCalculoInput? GComponentesBC { get; init; }

    /// <summary>Alíquotas nominais aplicáveis à operação. Obrigatório para operações a partir de 01/01/2027 e proibido antes dessa data</summary>
    [JsonPropertyName("aliquotasNominais")]
    public AliquotasNominaisInput? AliquotasNominais { get; init; }
}
