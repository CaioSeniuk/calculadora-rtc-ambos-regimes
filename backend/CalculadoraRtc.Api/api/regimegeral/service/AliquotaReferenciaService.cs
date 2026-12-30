using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

public class AliquotaReferenciaService(AliquotaPadraoRepository repositorio)
{
    /// <summary>Alíquota de referência vigente. Exemplo: <c>Buscar(2, data)</c> para a CBS.</summary>
    public BigDecimal Buscar(long idTributo, DateOnly data) =>
        repositorio.BuscarReferencia(idTributo, data)
            ?? throw new AliquotaReferenciaNaoEncontradaException(idTributo, data);
}
