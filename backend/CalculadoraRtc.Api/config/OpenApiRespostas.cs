using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraRtc.Api.Config;

/// <summary>
/// Erro documentado com o corpo RFC 9457. Só descreve: quem monta a resposta é o ApiExceptionHandler.
/// Exemplo: <c>[RespostaDeErro(StatusCodes.Status500InternalServerError, "Erro interno na API")]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class RespostaDeErroAttribute : ProducesResponseTypeAttribute
{
    public RespostaDeErroAttribute(int status, string descricao)
        : base(typeof(ProblemDetail), status, "application/problem+json") => Description = descricao;
}
