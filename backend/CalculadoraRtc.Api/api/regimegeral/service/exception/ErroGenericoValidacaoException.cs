using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;

/// <summary>Validações que o Java agrupa em um só título; a mensagem diz qual falhou.</summary>
public sealed class ErroGenericoValidacaoException(string mensagem) : ValidacaoException(mensagem);
