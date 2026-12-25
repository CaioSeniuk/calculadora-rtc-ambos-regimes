using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

/// <summary>Linha da tabela TIPO_RECEITA_BRUTA_SIMPLES_NACIONAL: o efeito de cada tpRBSN no cálculo.</summary>
// VocabularioRegime entra junto com a consulta que o usa (etapa do banco).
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

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
