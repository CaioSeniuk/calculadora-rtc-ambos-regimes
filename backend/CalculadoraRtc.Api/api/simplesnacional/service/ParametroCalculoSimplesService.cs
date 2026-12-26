using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>
/// Parametrização vigente do cálculo; com várias linhas vigentes vale a de início mais recente.
/// Exemplo: <c>parametros.BuscarRegimeApuracao(RegimeCalculoSimplesEnum.CRT_1, data)</c>.
/// </summary>
public interface IParametroReceitaBruta
{
    TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int codigo, DateOnly data);

    TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int codigo, VocabularioRegimeSimplesEnum vocabulario, DateOnly data);
}

/// <summary>Parametrização consultada para a operação inteira, antes dos itens.</summary>
public interface IParametroOperacaoSimples
{
    bool TpDocSuportado(int tpDoc, DateOnly data);

    bool TpDocSemTratamentoCalculadora(int tpDoc, DateOnly data);

    RegimeApuracaoSimples? BuscarRegimeApuracao(RegimeCalculoSimplesEnum regime, DateOnly data);

    BigDecimal? BuscarFatorTransicaoCompraGov(DateOnly data);

    TipoDfeCalculoSimples? BuscarTipoDfeCalculo(int tpDoc, DateOnly data);

    string? BuscarSiglaVigentePorId(long tipoDfeId, DateOnly data);

    bool PermiteNcmZeroVigentePorId(long tipoDfeId, DateOnly data);
}

/// <summary>O que o cálculo não assistido consulta além do clássico.</summary>
public interface IParametroCalculoUnificado : IParametroOperacaoSimples
{
    RegimeApuracaoSimples? BuscarRegimeApuracao(VocabularioRegimeSimplesEnum vocabulario, int? crt,
        int? tpRegimeIBSCBS, int? opSimpNac, int? regApIBSCBSSN, DateOnly data);

    List<SituacaoIssParAliquotaSimples> BuscarSituacoesIssParAliquota(DateOnly data);
}

public class ParametroCalculoSimplesService(
    TipoDfeCalculoSimplesRepository tipoDfeCalculoRepository,
    TipoReceitaBrutaSimplesRepository tipoReceitaBrutaRepository,
    EnquadramentoRegimeSimplesRepository enquadramentoRepository,
    TransicaoAliquotaCompraGovSimplesRepository transicaoCompraGovRepository,
    SituacaoIssParAliquotaSimplesRepository situacaoIssRepository) : IParametroReceitaBruta, IParametroCalculoUnificado
{
    public string? BuscarSiglaVigentePorId(long tipoDfeId, DateOnly data) =>
        tipoDfeCalculoRepository.BuscarSiglaVigentePorId(tipoDfeId, data);

    public bool PermiteNcmZeroVigentePorId(long tipoDfeId, DateOnly data) =>
        tipoDfeCalculoRepository.PermiteNcmZeroVigentePorId(tipoDfeId, data);

    public bool TpDocSuportado(int tpDoc, DateOnly data) =>
        tipoDfeCalculoRepository.ContarVinculosVigentes(tpDoc, data) > 0;

    public bool TpDocSemTratamentoCalculadora(int tpDoc, DateOnly data) =>
        tipoDfeCalculoRepository.ContarSemTratamentoCalculadoraVigentes(tpDoc, data) > 0;

    public TipoDfeCalculoSimples? BuscarTipoDfeCalculo(int tpDoc, DateOnly data) =>
        tipoDfeCalculoRepository.BuscarVigentes(tpDoc, data).FirstOrDefault();

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(int tpRBSN, DateOnly data) =>
        tipoReceitaBrutaRepository.BuscarVigentesPorCodigo(tpRBSN, data).FirstOrDefault();

    public TipoReceitaBrutaSimples? BuscarTipoReceitaBruta(
        int tpRBSN, VocabularioRegimeSimplesEnum vocabulario, DateOnly data) =>
        tipoReceitaBrutaRepository.BuscarVigentesPorCodigoEVocabulario(tpRBSN, vocabulario, data).FirstOrDefault();

    public RegimeApuracaoSimples? BuscarRegimeApuracao(RegimeCalculoSimplesEnum regime, DateOnly data) => regime switch
    {
        RegimeCalculoSimplesEnum.CRT_1 => BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.CRT, 1, null, null, null, data),
        RegimeCalculoSimplesEnum.CRT_2 => BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.CRT, 2, null, null, null, data),
        RegimeCalculoSimplesEnum.CRT_3_TPREGIME_2 =>
            BuscarRegimeApuracao(VocabularioRegimeSimplesEnum.CRT, 3, 2, null, null, data),
        _ => throw new ArgumentOutOfRangeException(nameof(regime), regime, "Regime sem enquadramento."),
    };

    public RegimeApuracaoSimples? BuscarRegimeApuracao(VocabularioRegimeSimplesEnum vocabulario, int? crt,
        int? tpRegimeIBSCBS, int? opSimpNac, int? regApIBSCBSSN, DateOnly data) =>
        enquadramentoRepository
            .BuscarRegimesVigentes(vocabulario, crt, tpRegimeIBSCBS, opSimpNac, regApIBSCBSSN, data)
            .FirstOrDefault();

    public BigDecimal? BuscarFatorTransicaoCompraGov(DateOnly data) =>
        transicaoCompraGovRepository.BuscarVigentes(data).FirstOrDefault()?.Fator;

    public List<SituacaoIssParAliquotaSimples> BuscarSituacoesIssParAliquota(DateOnly data) =>
        situacaoIssRepository.BuscarVigentes(data);
}
