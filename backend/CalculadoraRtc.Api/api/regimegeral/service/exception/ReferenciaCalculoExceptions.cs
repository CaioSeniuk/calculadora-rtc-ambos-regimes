using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;

public sealed class TratamentoTributarioNaoEncontradoException(long id)
    : EntidadeNaoEncontradaException($"Tratamento tributário com id {id} não encontrado");

public sealed class PercentualReducaoNaoEncontradoException(long idClassificacao, DateOnly data)
    : EntidadeNaoEncontradaException(
        $"Percentual de redução não encontrado para classificação tributária com id {idClassificacao} e data {data:yyyy-MM-dd}");

public sealed class AliquotaReferenciaNaoEncontradaException(long idTributo, DateOnly data)
    : EntidadeNaoEncontradaException(
        $"Alíquota de referência não encontrada para o tributo com id {idTributo} e data {data:yyyy-MM-dd}");

public sealed class AliquotaNaoEncontradaException(long idTributo, long? codigoUf, long? municipio, DateOnly data)
    : EntidadeNaoEncontradaException(
        // "null" como no String.format do Java.
        $"Alíquota de referencia ou padrão não encontrada para o tributo com id {idTributo}, UF {codigoUf?.ToString() ?? "null"}, município {municipio?.ToString() ?? "null"} e data {data:yyyy-MM-dd}");

public sealed class AliquotaPadraoNaoEncontradaException()
    : EntidadeNaoEncontradaException("Alíquota padrão não encontrada");

public sealed class AliquotaNegativaException(string mensagem) : ValidacaoException(mensagem);

public sealed class ConsultaComMultiplosValoresException()
    : ValidacaoException("Consulta retornou múltiplos valores quando apenas um era esperado.");

public sealed class DataFatoGeradorNaoInformadaException()
    : ValidacaoException("A data do fato gerador não foi informada.");
