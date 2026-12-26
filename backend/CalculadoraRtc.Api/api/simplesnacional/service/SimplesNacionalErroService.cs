using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public class SimplesNacionalErroService
{
    /// <summary>Descrição do código, ou nulo. Exemplo: <c>BuscarPorCodigo("VSN-027")</c>.</summary>
    public ErroDescricaoSimples? BuscarPorCodigo(string codigo) =>
        CodigoValidacaoSimples.BuscarPorCodigo(codigo) is { } erro
            ? new(codigo, erro.Titulo, erro.Descricao)
            : null;
}
