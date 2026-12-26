using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ObjetoSimplesDomain(
    int? NObj,
    EstadoItemSimplesEnum? EstadoItem,
    MotivoEstadoSimplesDomain? MotivoEstado,
    TributosSimplesDomain? TribCalc,
    IReadOnlyList<ErroDetalhe>? Erros);
