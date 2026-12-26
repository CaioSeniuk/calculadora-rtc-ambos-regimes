using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

/// <summary>Acumula os erros da operação inteira. Exemplo: <c>new ErrosGlobaisSimples(baseUrl)</c>.</summary>
internal sealed class ErrosGlobaisSimples(string baseUrl)
{
    public List<ErroDetalhe> Lista { get; } = [];

    public void Add(CodigoValidacaoSimples codigo, string campo, string detail) =>
        Lista.Add(ErroGlobalSimples.De(codigo, campo, detail, baseUrl));
}
