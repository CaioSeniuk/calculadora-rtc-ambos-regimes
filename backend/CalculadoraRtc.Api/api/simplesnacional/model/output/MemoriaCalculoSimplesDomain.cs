namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>Memória de cálculo textual do item; o IBS é suprimido no CRT=2.</summary>
public record MemoriaCalculoSimplesDomain(string Cbs, string? Ibs);
