using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

internal sealed class FakeClassificacaoItem : IClassificacaoItemSimples
{
    public bool Existe { get; init; } = true;
    public long Vinculos { get; init; } = 1;
    public long NaoImplementados { get; init; }

    public List<ClassificacaoTributariaSimples> BuscarVigentes(string codigo, DateOnly data) => Existe
        ? [new() { Id = 1, Codigo = codigo, TpRBSN = 1, InicioVigencia = data }]
        : [];

    public long ContarVinculosComTpDoc(string codigo, int tpDoc, DateOnly data) => Vinculos;

    public long ContarTratamentosNaoImplementados(string codigo, DateOnly data) => NaoImplementados;
}

internal sealed class FakeAtividadeCalculo : IAtividadeCalculoSimples
{
    public bool Existe { get; init; } = true;
    public long Vinculos { get; init; } = 1;
    public bool NaoTributavel { get; init; }

    public List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data) => Existe
        ? [new()
        {
            Id = 1, CAtivSN = cAtivSN, Ordem = 1, Descricao = "", Rotulo = "", RotuloCurto = "",
            NaoTributavel = NaoTributavel, IssNoSimples = false, AdmiteBeneficioMunicipal = false,
        }]
        : [];

    public long ContarVinculosComTpDoc(long atividadeId, int tpDoc, DateOnly data) => Vinculos;
}

internal sealed class FakeParametroReceita : IParametroReceitaBruta
{
    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) => BuscarTipoReceitaBruta(codigo, data);

    public bool Existe { get; init; } = true;
    public bool ExigeAliquota { get; init; } = true;
    public bool VedadoNaoTributavel { get; init; }

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int codigo, DateOnly data) => Existe
        ? new()
        {
            Codigo = codigo,
            CompoeReceita = true,
            FatorReceita = BigDecimal.One,
            ExigeAliquota = ExigeAliquota,
            VedadoNaoTributavel = VedadoNaoTributavel,
        }
        : null;
}
