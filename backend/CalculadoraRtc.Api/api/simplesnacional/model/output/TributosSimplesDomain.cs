using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>
/// Tributos de um item (Evento de Tributação do Simples Nacional, NT 2026.005). Campo nulo é
/// suprimido: IBS no CRT=2; no NAO_CALCULADO só há vRBSNitem e tpRBSN.
/// </summary>
// Nomes JSON e serializadores entram com o endpoint (etapa 5).
public record TributosSimplesDomain
{
    public required BigDecimal VRBSNitem { get; init; }

    public required int TpRBSN { get; init; }

    public required string TpRBSNDescricao { get; init; }

    public BigDecimal? VBC { get; init; }

    public BigDecimal? PIBSSN { get; init; }

    public BigDecimal? VIBSSN { get; init; }

    public BigDecimal? VIBSPendSusp { get; init; }

    public BigDecimal? PCBSSN { get; init; }

    public BigDecimal? VCBSSN { get; init; }

    public BigDecimal? VCBSPendSusp { get; init; }

    public ImpostoSeletivoSimplesDomain? IS { get; init; }

    public BigDecimal? TotalItem { get; init; }

    public MemoriaCalculoSimplesDomain? MemoriaCalculo { get; init; }
}
