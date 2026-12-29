namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

// Memória de cálculo textual do item; o IBS é suprimido no CRT=2.</summary>
public record MemoriaCalculoSimplesDomain(
    string Cbs,
    string? Ibs)
{
    /// <summary>Memória de cálculo da CBS</summary>
    public string Cbs { get; init; } = Cbs;

    /// <summary>Memória de cálculo do IBS. Suprimida para CRT=2</summary>
    public string? Ibs { get; init; } = Ibs;
}
