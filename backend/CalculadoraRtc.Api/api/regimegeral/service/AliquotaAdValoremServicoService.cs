using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

public class AliquotaAdValoremServicoService(AliquotaAdValoremRepository repositorio)
{
    /// <summary>Alíquota do serviço, ou <c>null</c>. Exemplo: <c>BuscarPorNbs("101011100", 1, null, data)</c>.</summary>
    public BigDecimal? BuscarPorNbs(string nbs, long idTributo, long? idClassificacao, DateOnly data) =>
        NoMaximoUm(repositorio.BuscarPorNbs(nbs, idTributo, idClassificacao, data));

    /// <summary>Alíquota da classificação, ou <c>null</c>. Exemplo: <c>BuscarPorClassificacao(1, 7, data)</c>.</summary>
    public BigDecimal? BuscarPorClassificacao(long idTributo, long idClassificacao, DateOnly data) =>
        NoMaximoUm(repositorio.BuscarPorClassificacao(idTributo, idClassificacao, data));

    /// <summary>Exemplo: <c>ExisteNbs("101011100", 1, data)</c>.</summary>
    public bool ExisteNbs(string nbs, long idTributo, DateOnly data) => repositorio.ExisteNbs(nbs, idTributo, data);

    private static BigDecimal? NoMaximoUm(List<BigDecimal?> valores) => valores.Count switch
    {
        0 => null,
        1 => valores[0],
        _ => throw new ConsultaComMultiplosValoresException(),
    };
}
