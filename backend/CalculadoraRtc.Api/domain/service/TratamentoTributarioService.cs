using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.Domain.Service;

public class TratamentoTributarioService(TratamentoTributarioRepository repositorio)
{
    /// <summary>Fórmulas e marcadores de um tratamento. Exemplo: <c>Buscar(1)</c>.</summary>
    public TratamentoTributario Buscar(long id) =>
        repositorio.Buscar(id) ?? throw new TratamentoTributarioNaoEncontradoException(id);
}
