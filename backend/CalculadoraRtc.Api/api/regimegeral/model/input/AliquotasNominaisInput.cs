using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

public record AliquotasNominaisInput
{
    /// <summary>Alíquota nominal CBS (%)</summary>
    /// <example>"8.8"</example>
    [JsonPropertyName("cbs")]
    [LimiteDecimal(Inteiros = 3, Casas = 4, NaoNegativo = true, Maximo = "100.00")]
    public BigDecimal? Cbs { get; init; }

    /// <summary>Alíquota nominal IBS estadual (%)</summary>
    /// <example>"8.85"</example>
    [JsonPropertyName("ibsEstadual")]
    [LimiteDecimal(Inteiros = 3, Casas = 4, NaoNegativo = true, Maximo = "100.00")]
    public BigDecimal? IbsEstadual { get; init; }

    /// <summary>Alíquota nominal IBS municipal (%)</summary>
    /// <example>"8.85"</example>
    [JsonPropertyName("ibsMunicipal")]
    [LimiteDecimal(Inteiros = 3, Casas = 4, NaoNegativo = true, Maximo = "100.00")]
    public BigDecimal? IbsMunicipal { get; init; }

    /// <summary>Alíquotas nominais do Imposto Seletivo</summary>
    [JsonPropertyName("impostoSeletivo")]
    public AliquotasNominaisImpostoSeletivo? ImpostoSeletivo { get; init; }
}
