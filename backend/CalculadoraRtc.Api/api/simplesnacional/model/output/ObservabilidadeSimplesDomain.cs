namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ObservabilidadeSimplesDomain(
    OperacaoSimplesDomain? Oper,
    ResolucaoAliquotasDomain? ResolucaoAliquotas,
    IReadOnlyList<ObjetoSimplesDomain>? Objetos,
    TotalSimplesDomain? Total)
{
    public OperacaoSimplesDomain? Oper { get; init; } = Oper;

    /// <summary>Resolução das alíquotas efetivas por item. Ausente no endpoint clássico e no regime SOMENTE_RECEITA</summary>
    public ResolucaoAliquotasDomain? ResolucaoAliquotas { get; init; } = ResolucaoAliquotas;

    public IReadOnlyList<ObjetoSimplesDomain>? Objetos { get; init; } = Objetos;

    public TotalSimplesDomain? Total { get; init; } = Total;
}
