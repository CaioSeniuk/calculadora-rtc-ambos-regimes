namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class AtividadeSimplesNacional
{
    public required long Id { get; init; }
    public required string CAtivSN { get; init; }
    public required int Ordem { get; init; }
    public required string Descricao { get; init; }
    public required string Rotulo { get; init; }
    public required string RotuloCurto { get; init; }
    public string? AnexoSemFatorR { get; init; }
    public string? AnexoComFatorR { get; init; }
    public required bool NaoTributavel { get; init; }
    public required bool IssNoSimples { get; init; }
    public required bool AdmiteBeneficioMunicipal { get; init; }
}
