using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;
using Catalogo = CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.Teste_SimplesNacionalCalculoService;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

internal static class CargaNaoAssistido
{
    public static AtividadeSimplesNacional Atividade(string cAtivSN) => new()
    {
        Id = long.Parse(cAtivSN),
        CAtivSN = cAtivSN,
        Ordem = 1,
        Descricao = "",
        Rotulo = "",
        RotuloCurto = "",
        NaoTributavel = cAtivSN == "90",
        AnexoSemFatorR = cAtivSN switch
        {
            "01" or "02" => "I",
            "03" or "04" => "II",
            "13" or "14" => "IV",
            "09" => "V",
            "90" => null,
            _ => "III",
        },
        AnexoComFatorR = cAtivSN == "09" ? "III" : null,
        IssNoSimples = cAtivSN is "07" or "09" or "10" or "12" or "13" or "14",
        AdmiteBeneficioMunicipal = cAtivSN is "12" or "13",
    };

    public static TipoReceitaBrutaSimples TipoReceitaNfse(int codigo)
    {
        var tipo = Catalogo.tipoReceita(codigo);
        tipo.VocabularioRegime = VocabularioRegimeSimplesEnum.NFSE;
        tipo.FatorReceita = codigo == 1 ? BigDecimal.One : BigDecimal.Zero;
        tipo.PendenteSuspenso = false;
        tipo.ExigeAliquota = codigo == 1;
        return tipo;
    }

    public static RegimeApuracaoSimples Regime(CodigoRegimeApuracaoSimplesEnum codigo)
    {
        var calcula = codigo != CodigoRegimeApuracaoSimplesEnum.SOMENTE_RECEITA;
        var pendente = codigo is CodigoRegimeApuracaoSimplesEnum.PENDENTE
            or CodigoRegimeApuracaoSimplesEnum.PENDENTE_SUBLIMITE;
        return new()
        {
            Codigo = codigo,
            Descricao = codigo.ToString(),
            CalculaTributos = calcula,
            GeraIbs = calcula
                ? codigo is CodigoRegimeApuracaoSimplesEnum.SN_PLENO or CodigoRegimeApuracaoSimplesEnum.PENDENTE
                : null,
            DestinoDevido = !calcula ? null
                : pendente ? DestinoValorSimplesEnum.PENDENTE_SUSPENSO : DestinoValorSimplesEnum.DEVIDO,
            DestinoPendenteSuspenso = !calcula ? null
                : pendente ? DestinoValorSimplesEnum.ZERO : DestinoValorSimplesEnum.PENDENTE_SUSPENSO,
        };
    }
}

internal sealed class FakeAtividadesDaCarga : IAtividadeCalculoSimples
{
    public List<string> Consultas { get; } = [];

    public List<AtividadeSimplesNacional> BuscarVigentesPorCAtivSN(string cAtivSN, DateOnly data)
    {
        Consultas.Add(cAtivSN);
        return [CargaNaoAssistido.Atividade(cAtivSN)];
    }

    public long ContarVinculosComTpDoc(long atividadeId, int tpDoc, DateOnly data) => 1;
}

internal sealed class FakeParametrosNaoAssistido : IParametroCalculoUnificado, IParametroReceitaBruta
{
    public RegimeApuracaoSimples? Regime { get; init; }
    public List<long> SiglasConsultadas { get; } = [];
    public List<long> NcmZeroConsultados { get; } = [];

    public bool TpDocSuportado(int tpDoc, DateOnly data) => true;

    public bool TpDocSemTratamentoCalculadora(int tpDoc, DateOnly data) => false;

    public RegimeApuracaoSimples? BuscarRegimeApuracao(RegimeCalculoSimplesEnum regime, DateOnly data) => Regime;

    public RegimeApuracaoSimples? BuscarRegimeApuracao(VocabularioRegimeSimplesEnum vocabulario, int? crt,
        int? tpRegimeIBSCBS, int? opSimpNac, int? regApIBSCBSSN, DateOnly data) => Regime;

    public BigDecimal? BuscarFatorTransicaoCompraGov(DateOnly data) => null;

    public TipoDfeCalculoSimples? BuscarTipoDfeCalculo(int tpDoc, DateOnly data) => new()
    {
        TipoDfeId = 910,
        VocabularioRegime = VocabularioRegimeSimplesEnum.NFSE,
        MaximoItens = 1,
        CasasAliquotaCalculo = 2,
        AdmiteImpostoSeletivo = false,
    };

    public string? BuscarSiglaVigentePorId(long tipoDfeId, DateOnly data)
    {
        SiglasConsultadas.Add(tipoDfeId);
        return "NFSe";
    }

    public bool PermiteNcmZeroVigentePorId(long tipoDfeId, DateOnly data)
    {
        NcmZeroConsultados.Add(tipoDfeId);
        return true;
    }

    public List<SituacaoIssParAliquotaSimples> BuscarSituacoesIssParAliquota(DateOnly data) => [];

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int codigo, DateOnly data) => null;

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) =>
        CargaNaoAssistido.TipoReceitaNfse(codigo);
}
