using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

public record AliquotasNominaisImpostoSeletivo
{
    /// <summary>Alíquota ad valorem do Imposto Seletivo (%)</summary>
    /// <example>"10.0"</example>
    [JsonPropertyName("adValorem")]
    [LimiteDecimal(Inteiros = 3, Casas = 4, NaoNegativo = true, Maximo = "100.00")]
    public BigDecimal? AdValorem { get; init; }

    /// <summary>Alíquota ad rem do Imposto Seletivo</summary>
    /// <example>"0.5"</example>
    [JsonPropertyName("adRem")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? AdRem { get; init; }
}
