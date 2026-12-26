using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.SimplesNacional.Validation;
using Catalogo = CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.Teste_SimplesNacionalCalculoService;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

/// <summary>Como o mock do Java: código não preparado não existe e não tem tratamento pendente.</summary>
internal sealed class FakeClassificacoesPorCodigo : IClassificacaoItemSimples
{
    public Dictionary<string, (int TpRBSN, long Vinculos)> Vigentes { get; } = [];
    public HashSet<string> NaoImplementadas { get; } = [];
    public List<string> Consultas { get; } = [];

    public List<ClassificacaoTributariaSimples> BuscarVigentes(string codigo, DateOnly data)
    {
        Consultas.Add($"vigentes:{codigo}");
        return Vigentes.TryGetValue(codigo, out var linha)
            ? [new() { Id = 1, Codigo = codigo, TpRBSN = linha.TpRBSN, InicioVigencia = data }]
            : [];
    }

    public long ContarVinculosComTpDoc(string codigo, int tpDoc, DateOnly data)
    {
        Consultas.Add($"vinculos:{codigo}");
        return Vigentes.TryGetValue(codigo, out var linha) ? linha.Vinculos : 0;
    }

    public long ContarTratamentosNaoImplementados(string codigo, DateOnly data)
    {
        Consultas.Add($"naoImplementados:{codigo}");
        return NaoImplementadas.Contains(codigo) ? 1 : 0;
    }
}

internal sealed class FakeAtividadesPorCodigo : IAtividadeCalculoSimples
{
    public Dictionary<string, (long Id, long Vinculos, bool NaoTributavel)> Vigentes { get; } = [];
    public int Consultas { get; private set; }

    public List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data)
    {
        Consultas++;
        return Vigentes.TryGetValue(cAtivSN, out var linha)
            ? [new()
            {
                Id = linha.Id, CAtivSN = cAtivSN, Ordem = 1, Descricao = "", Rotulo = "", RotuloCurto = "",
                NaoTributavel = linha.NaoTributavel, IssNoSimples = false, AdmiteBeneficioMunicipal = false,
            }]
            : [];
    }

    public long ContarVinculosComTpDoc(long atividadeId, int tpDoc, DateOnly data)
    {
        Consultas++;
        return Vigentes.Values.First(linha => linha.Id == atividadeId).Vinculos;
    }
}

internal sealed class FakeParametrosOperacao : IParametroOperacaoSimples, IParametroReceitaBruta
{
    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) => BuscarTipoReceitaBruta(codigo, data);

    public bool SemRegime { get; set; }
    public bool SemTipoReceita { get; set; }
    public List<(long TipoDfeId, DateOnly Data)> SiglasConsultadas { get; } = [];

    public bool TpDocSuportado(int tpDoc, DateOnly data) => tpDoc is 55 or 65;

    public bool TpDocSemTratamentoCalculadora(int tpDoc, DateOnly data) => tpDoc is 77 or 94 or 95 or 96;

    public RegimeApuracaoSimples? BuscarRegimeApuracao(RegimeCalculoSimplesEnum regime, DateOnly data) => SemRegime
        ? null
        : regime switch
        {
            RegimeCalculoSimplesEnum.CRT_1 => Catalogo.regimeCrt1(),
            RegimeCalculoSimplesEnum.CRT_2 => Catalogo.regimeCrt2(),
            _ => Catalogo.regimeCrt3TpRegime2(),
        };

    public BigDecimal? BuscarFatorTransicaoCompraGov(DateOnly data) =>
        data < new DateOnly(2027, 1, 1) ? null : BigDecimal.Parse("0.00");

    public TipoDfeCalculoSimples? BuscarTipoDfeCalculo(int tpDoc, DateOnly data) =>
        new() { TipoDfeId = tpDoc, InicioVigencia = data };

    public string? BuscarSiglaVigentePorId(long tipoDfeId, DateOnly data)
    {
        SiglasConsultadas.Add((tipoDfeId, data));
        return tipoDfeId == 65 ? "NFCe" : "NFe";
    }

    public bool PermiteNcmZeroVigentePorId(long tipoDfeId, DateOnly data) => false;

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int codigo, DateOnly data) =>
        SemTipoReceita ? null : Catalogo.tipoReceita(codigo);
}

internal sealed class FakeNomenclaturaRegistrada : INomenclaturaService
{
    public List<(SiglasDFeEnum Dfe, string CClassTrib, DateOnly Data)> Consultas { get; } = [];

    public NomenclaturaResultEnum DeterminarNomenclatura(SiglasDFeEnum dfe, string cClassTrib, DateOnly data)
    {
        Consultas.Add((dfe, cClassTrib, data));
        return NomenclaturaResultEnum.SEM;
    }
}
