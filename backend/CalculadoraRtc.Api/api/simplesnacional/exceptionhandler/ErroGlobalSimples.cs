using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;

public static class ErroGlobalSimples
{
    /// <summary>Erro da operação. Exemplo: <c>De(CodigoValidacaoSimples.ITENS_VAZIOS, "itens", "…", baseUrl)</c>.</summary>
    public static ErroDetalhe De(CodigoValidacaoSimples codigo, string campo, string detail, string baseUrl) =>
        NoPonteiro(codigo, "#/" + campo, detail, baseUrl);

    /// <summary>Erro num ponteiro já montado. Exemplo: <c>NoPonteiro(codigo, "#/itens/1", "…", baseUrl)</c>.</summary>
    public static ErroDetalhe NoPonteiro(CodigoValidacaoSimples codigo, string ponteiro, string? detail, string baseUrl) =>
        new($"{baseUrl}/calculadora/observabilidade/simples-nacional/erros?codigo={codigo.Code}",
            codigo.Titulo, codigo.Code, ponteiro, detail);
}
