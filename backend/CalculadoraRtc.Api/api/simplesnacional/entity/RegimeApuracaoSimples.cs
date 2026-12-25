using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

/// <summary>Linha da tabela REGIME_APURACAO_SIMPLES_NACIONAL: a matriz de regime (NT 2026.005, P28 a P33).</summary>
public class RegimeApuracaoSimples
{
    public long Id { get; set; }

    public CodigoRegimeApuracaoSimplesEnum Codigo { get; set; }

    public string Descricao { get; set; } = "";

    /// <summary>Falso só no SOMENTE_RECEITA; nesse caso os três campos seguintes são nulos.</summary>
    public bool CalculaTributos { get; set; }

    /// <summary>Falso no excesso de sublimite: o IBS é declarado pelo emitente, fora do Simples.</summary>
    public bool? GeraIbs { get; set; }

    public DestinoValorSimplesEnum? DestinoDevido { get; set; }

    /// <summary>ZERO no regime PENDENTE reproduz literalmente as fórmulas P32/P33 da NT: intencional.</summary>
    public DestinoValorSimplesEnum? DestinoPendenteSuspenso { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
