using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ObjetoSimplesDomain(
    int? NObj,
    EstadoItemSimplesEnum? EstadoItem,
    MotivoEstadoSimplesDomain? MotivoEstado,
    TributosSimplesDomain? TribCalc,
    IReadOnlyList<ErroDetalhe>? Erros)
{
    public int? NObj { get; init; } = NObj;

    public EstadoItemSimplesEnum? EstadoItem { get; init; } = EstadoItem;

    /// <summary>Por que o IBS e a CBS do item não foram calculados: presente somente quando estadoItem = NAO_CALCULADO</summary>
    public MotivoEstadoSimplesDomain? MotivoEstado { get; init; } = MotivoEstado;

    public TributosSimplesDomain? TribCalc { get; init; } = TribCalc;

    public IReadOnlyList<ErroDetalhe>? Erros { get; init; } = Erros;
}
