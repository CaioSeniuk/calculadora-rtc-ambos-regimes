using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Reúne a memória de cálculo textual da CBS, do IBS estadual e do IBS municipal do item.</summary>
public record MemoriaCalculoDomain
{
    /// <summary>Memória de cálculo da CBS</summary>
    [JsonPropertyName("cbs")]
    public string? Cbs { get; init; }

    /// <summary>Memória de cálculo do IBS estadual</summary>
    [JsonPropertyName("ibsUF")]
    public string? IbsUF { get; init; }

    /// <summary>Memória de cálculo do IBS municipal</summary>
    [JsonPropertyName("ibsMun")]
    public string? IbsMun { get; init; }
}
