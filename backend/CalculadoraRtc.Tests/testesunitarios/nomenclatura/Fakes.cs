using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;

internal sealed class FakeAplicavelRepository : IAplicavelRepository
{
    public bool TemAnexo { get; init; } = true;
    public bool Aplicavel { get; init; } = true;
    public bool Excecao { get; init; }
    public bool SemExcecao { get; init; }

    public List<string> Consultados { get; } = [];

    public bool Tem(long idClassificacao, DateOnly data) => TemAnexo;

    public bool TemAplicavel(string codigo, long idClassificacao, DateOnly data)
    {
        Consultados.Add(codigo);
        return Aplicavel;
    }

    public bool TemExcecao(string codigo, long idClassificacao, DateOnly data) => Excecao;

    public bool TemAplicavelSemExcecao(string codigo, long idClassificacao, DateOnly data) => SemExcecao;
}

internal sealed class FakeNomenclaturaService(NomenclaturaResultEnum resultado) : INomenclaturaService
{
    public NomenclaturaResultEnum DeterminarNomenclatura(SiglasDFeEnum dfe, string cClassTrib, DateOnly data) =>
        resultado;
}
