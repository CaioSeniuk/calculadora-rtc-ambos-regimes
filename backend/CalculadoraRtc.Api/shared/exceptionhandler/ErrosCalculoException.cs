using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;

namespace CalculadoraRtc.Api.Shared.ExceptionHandler;

public sealed class ErrosCalculoException(IReadOnlyList<ErroDetalhe> erros) : Exception("Erros de cálculo encontrados")
{
    public IReadOnlyList<ErroDetalhe> Erros { get; } = [.. erros];
}
