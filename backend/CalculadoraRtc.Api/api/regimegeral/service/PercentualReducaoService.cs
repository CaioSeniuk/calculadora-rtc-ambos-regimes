using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

public class PercentualReducaoService(PercentualReducaoRepository repositorio)
{
    /// <summary>Redução vigente, em percentual. Exemplo: <c>Buscar(idClassificacao, 2, data)</c>.</summary>
    public BigDecimal Buscar(long idClassificacao, long idTributo, DateOnly data) =>
        repositorio.Buscar(idClassificacao, idTributo, data)
            ?? throw new PercentualReducaoNaoEncontradoException(idClassificacao, data);
}
