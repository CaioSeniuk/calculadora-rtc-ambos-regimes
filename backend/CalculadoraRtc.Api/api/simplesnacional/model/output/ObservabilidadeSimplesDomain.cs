namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ObservabilidadeSimplesDomain(
    OperacaoSimplesDomain? Oper,
    ResolucaoAliquotasDomain? ResolucaoAliquotas,
    IReadOnlyList<ObjetoSimplesDomain>? Objetos,
    TotalSimplesDomain? Total);
