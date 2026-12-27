namespace CalculadoraRtc.Api.Domain.Service.Exceptions;

public sealed class TratamentoTributarioNaoEncontradoException(long id)
    : EntidadeNaoEncontradaException($"Tratamento tributário com id {id} não encontrado");

public sealed class PercentualReducaoNaoEncontradoException(long idClassificacao, DateOnly data)
    : EntidadeNaoEncontradaException(
        $"Percentual de redução não encontrado para classificação tributária com id {idClassificacao} e data {data:yyyy-MM-dd}");
