using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.AtividadeSimples;

internal sealed class FakeAtividadeSimplesRepository : IAtividadeSimplesRepository
{
    public List<VinculoTpDocAtividade> Vinculos { get; set; } = [];
    public int TiposDfeConsultados { get; private set; }

    public List<AtividadeSimplesNacional> BuscarVigentes(DateOnly data) =>
        [Atividade(1, 1, "01", "I"), Atividade(15, 15, "90", null)];

    public List<VinculoTpDocAtividade> BuscarVinculosTpDocVigentes(DateOnly data) => Vinculos;

    public long ContarTiposDfePorTipo(int tpDoc)
    {
        TiposDfeConsultados++;
        return tpDoc is 55 or 65 or 91 or 57 ? 1 : 0;
    }

    private static AtividadeSimplesNacional Atividade(long id, int ordem, string codigo, string? anexo) => new()
    {
        Id = id,
        Ordem = ordem,
        CAtivSN = codigo,
        Descricao = "Atividade " + codigo,
        AnexoSemFatorR = anexo,
        Rotulo = anexo ?? "Não tributável",
        RotuloCurto = anexo ?? "Não tributável",
        NaoTributavel = anexo is null,
        IssNoSimples = false,
        AdmiteBeneficioMunicipal = false,
    };
}

internal sealed class FakeClassificacaoVigenteSimples : IClassificacaoVigenteSimples
{
    public Dictionary<string, int> TpRBSNPorCodigo { get; } = [];
    public int Consultas { get; private set; }

    public List<ClassificacaoTributariaSimples> BuscarVigentes(string codigo, DateOnly data)
    {
        Consultas++;
        return TpRBSNPorCodigo.TryGetValue(codigo, out var tpRBSN)
            ? [new() { Id = 1, Codigo = codigo, TpRBSN = tpRBSN, InicioVigencia = data }]
            : [];
    }
}

internal sealed class FakeParametroReceitaBruta : IParametroReceitaBruta
{
    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) => BuscarTipoReceitaBruta(codigo, data);

    public Dictionary<int, bool> VedadoPorTpRBSN { get; } = [];

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int codigo, DateOnly data) =>
        VedadoPorTpRBSN.TryGetValue(codigo, out var vedado) ? new() { Codigo = codigo, VedadoNaoTributavel = vedado } : null;
}
