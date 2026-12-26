using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class SituacaoIssParAliquotaSimples
{
    public long Id { get; set; }

    public string Campo { get; set; } = "";

    public int Valor { get; set; }

    public RegraAliquotaSimplesEnum Regra { get; set; }

    public TipoAliquotaSimplesEnum TipoAliquota { get; set; }

    public int Ordem { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
