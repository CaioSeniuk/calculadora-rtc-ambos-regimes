using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class TipoDfeCalculoSimples
{
    public long Id { get; set; }

    public long TipoDfeId { get; set; }

    public VocabularioRegimeSimplesEnum VocabularioRegime { get; set; }

    public int? CasasAliquotaCalculo { get; set; }

    public int? MaximoItens { get; set; }

    public bool AdmiteImpostoSeletivo { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
