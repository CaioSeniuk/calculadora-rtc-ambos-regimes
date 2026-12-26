namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class ClassificacaoTributariaSimples
{
    public required long Id { get; init; }
    public required string Codigo { get; init; }
    public required int TpRBSN { get; init; }
    public required DateOnly InicioVigencia { get; init; }
    public DateOnly? FimVigencia { get; init; }
}
