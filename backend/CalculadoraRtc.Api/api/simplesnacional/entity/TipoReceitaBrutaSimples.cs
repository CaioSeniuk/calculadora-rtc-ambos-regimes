using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class TipoReceitaBrutaSimples
{
    public long Id { get; set; }

    public int Codigo { get; set; }

    public string Descricao { get; set; } = "";

    public bool CompoeReceita { get; set; }

    public bool ImpostoSeletivoCompoeReceita { get; set; }

    public BigDecimal FatorReceita { get; set; }

    public bool PendenteSuspenso { get; set; }

    public bool ExigeAliquota { get; set; }

    public bool VedadoNaoTributavel { get; set; }

    public VocabularioRegimeSimplesEnum? VocabularioRegime { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
