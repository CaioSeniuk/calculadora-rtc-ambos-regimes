using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Dados da operação, já resolvidos, que valem para todos os itens.</summary>
public record ContextoItemSimples(
    DateOnly Data,
    int TpDoc,
    RegimeApuracaoSimples Regime,
    int? TpEnteGov,
    BigDecimal? FatorTransicaoCompraGov,
    string? SiglaDfe,
    bool PermiteNcmZero);
