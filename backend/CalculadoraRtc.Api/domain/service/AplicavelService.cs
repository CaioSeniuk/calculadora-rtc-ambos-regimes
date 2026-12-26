using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.Domain.Service;

/// <summary>Crítica do código contra o anexo da classificação; sem anexo, aceita sem criticar.</summary>
public abstract class AplicavelService(IAplicavelRepository repository, int tamanhoCompleto)
{
    /// <summary>Exige o código completo só quando há anexo; código incompleto sem anexo passa.</summary>
    public void Validar(string? codigo, long idClassificacao, string cClassTrib, DateOnly data, string tributos)
    {
        var completo = codigo?.Length == tamanhoCompleto;
        var temAnexo = repository.Tem(idClassificacao, data);
        if (temAnexo && !completo)
            throw Incompleto();
        if (completo && temAnexo)
            CriticarVinculo(codigo!, idClassificacao, cClassTrib, data, tributos);
    }

    public void Criticar(string codigo, long idClassificacao, string cClassTrib, DateOnly data, string tributos)
    {
        if (repository.Tem(idClassificacao, data))
            CriticarVinculo(codigo, idClassificacao, cClassTrib, data, tributos);
    }

    protected abstract ValidacaoException Incompleto();

    protected abstract ValidacaoException NaoVinculado(string codigo, string cClassTrib, string tributos);

    private void CriticarVinculo(string codigo, long id, string cClassTrib, DateOnly data, string tributos)
    {
        var vinculado = repository.TemAplicavel(codigo, id, data)
            && (!repository.TemExcecao(codigo, id, data) || repository.TemAplicavelSemExcecao(codigo, id, data));
        if (!vinculado)
            throw NaoVinculado(codigo, cClassTrib, tributos);
    }
}

public class NcmAplicavelService(IAplicavelRepository repository) : AplicavelService(repository, 8)
{
    protected override ValidacaoException Incompleto() => new NcmCompletoNaoInformadoException();

    protected override ValidacaoException NaoVinculado(string codigo, string cClassTrib, string tributos) =>
        new NcmNaoVinculadaException(codigo, cClassTrib, tributos);
}

public class NbsAplicavelService(IAplicavelRepository repository) : AplicavelService(repository, 9)
{
    protected override ValidacaoException Incompleto() => new NbsCompletoNaoInformadoException();

    protected override ValidacaoException NaoVinculado(string codigo, string cClassTrib, string tributos) =>
        new NbsNaoVinculadaException(codigo, cClassTrib, tributos);
}
