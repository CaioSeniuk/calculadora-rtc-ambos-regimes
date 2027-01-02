using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;

public sealed class ClassificacaoTributariaIdNaoEncontradaException(long id)
    : EntidadeNaoEncontradaException($"Classificação tributária não encontrada para id {id}");

public sealed class ErroFaltaImplementacaoException(string cClassTrib)
    : ValidacaoException(
        $"A classificação tributária {cClassTrib} ainda não possui tratamento tributário implementado na Calculadora. " +
        "Essa funcionalidade está prevista no roadmap e será disponibilizada em versão futura.");

public sealed class TipoAliquotaDesconhecidoException(string? tipoAliquota, string cClassTrib, string? cst)
    : ValidacaoException($"Tipo de alíquota ({tipoAliquota}) desconhecido para cClassTrib {cClassTrib} e CST {cst}");
