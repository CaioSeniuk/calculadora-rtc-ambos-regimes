using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Dados da operação, já resolvidos, que valem para todos os itens.</summary>
public record ContextoItemSimples(
    DateOnly Data,
    int TpDoc,
    RegimeApuracaoSimples Regime,
    int? TpEnteGov,
    BigDecimal? FatorTransicaoCompraGov,
    string? SiglaDfe,
    bool PermiteNcmZero,
    // Os padrões são o comportamento do contrato clássico.
    VocabularioRegimeSimplesEnum? VocabularioTipoReceita = null,
    bool NormalizarCAtivSN = false,
    bool AdmiteImpostoSeletivo = true,
    int? CasasAliquotaCalculo = null);
