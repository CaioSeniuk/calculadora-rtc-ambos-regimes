using System.Text.RegularExpressions;
using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Domain.Service.Exceptions;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Adapter;

public record NomenclaturaItemSimples(string? Ncm, string? Nbs, DateOnly Data);

/// <summary>Adapta as validações de nomenclatura ao coletor de itens do Simples Nacional.</summary>
public partial class ValidacaoNomenclaturaAdapter(
    INcmRepository ncmRepository,
    INbsRepository nbsRepository,
    ValidacaoNomenclaturaService validacaoNomenclaturaService,
    ILogger<ValidacaoNomenclaturaAdapter> logger)
{
    /// <summary>
    /// Formato e existência; falso = falha já registrada no item.
    /// Exemplo: <c>ValidarEstrutural(new("87100000", null, data), collector)</c>.
    /// </summary>
    public bool ValidarEstrutural(NomenclaturaItemSimples item, ItemCollectorSimples collector)
    {
        try
        {
            ValidarNcmNbs(item);
            return true;
        }
        catch (Exception ex)
        {
            Registrar(ex, item, collector);
            return false;
        }
    }

    /// <summary>
    /// Exigência da classificação CBS/IBS, só para item ainda sem erros.
    /// Exemplo: <c>ValidarPorClassificacao(item, "NFe", classificacao, collector)</c>.
    /// </summary>
    public void ValidarPorClassificacao(NomenclaturaItemSimples item, string? siglaDfe,
        ClassificacaoTributariaSimples? classificacao, ItemCollectorSimples collector)
    {
        if (collector.HasErros || classificacao is null)
            return;
        try
        {
            if (siglaDfe is null)
                throw new InvalidOperationException("Sigla TIPO_DFE ausente para o documento habilitado na data");
            validacaoNomenclaturaService.Validar(
                new ItemNomenclatura(SiglasDFe.PorSiglaNormalizada(siglaDfe), classificacao.Id, classificacao.Codigo,
                    item.Ncm, item.Nbs, item.Data, "CBS e IBS"),
                ModoValidacaoNomenclatura.PERMISSIVO);
        }
        catch (Exception ex)
        {
            Registrar(ex, item, collector);
        }
    }

    private void Registrar(Exception ex, NomenclaturaItemSimples item, ItemCollectorSimples collector)
    {
        if (Traduzir(ex, item) is var (codigo, campo))
        {
            collector.AddErroValidacao(codigo, campo, ex.Message);
            return;
        }

        logger.LogError(ex, "Falha técnica na validação de nomenclatura do item {Index}", collector.Index);
        collector.AddFalhaTecnica(ex);
    }

    private static (CodigoValidacaoSimples Codigo, string? Campo)? Traduzir(Exception ex, NomenclaturaItemSimples item) =>
        ex switch
        {
            NcmNbsSimultaneasException => (CodigoValidacaoSimples.NCM_NBS_SIMULTANEOS, "ncm"),
            NcmNaoEncontradaException => (CodigoValidacaoSimples.NCM_NAO_ENCONTRADO, "ncm"),
            NbsNaoEncontradaException => (CodigoValidacaoSimples.NBS_NAO_ENCONTRADO, "nbs"),
            NcmCompletoNaoInformadoException => (CodigoValidacaoSimples.NCM_INCOMPLETO, "ncm"),
            NbsCompletoNaoInformadoException => (CodigoValidacaoSimples.NBS_INCOMPLETO, "nbs"),
            NomenclaturaObrigatoriaNaoInformadaException => (CodigoValidacaoSimples.NOMENCLATURA_OBRIGATORIA, null),
            NomenclaturaIncompativelTipoDfeException => (CodigoValidacaoSimples.NOMENCLATURA_INCOMPATIVEL,
                !string.IsNullOrEmpty(item.Ncm) ? "ncm" : !string.IsNullOrEmpty(item.Nbs) ? "nbs" : null),
            NomenclaturaNaoPermitidaTipoDfeException => (CodigoValidacaoSimples.NOMENCLATURA_NAO_PERMITIDA, null),
            NcmNaoVinculadaException => (CodigoValidacaoSimples.NCM_NAO_APLICAVEL, "ncm"),
            NbsNaoVinculadaException => (CodigoValidacaoSimples.NBS_NAO_APLICAVEL, "nbs"),
            FormatoNomenclaturaInvalidoException formato => (CodigoValidacaoSimples.NOMENCLATURA_FORMATO_INVALIDO, formato.Campo),
            _ => null,
        };

    private void ValidarNcmNbs(NomenclaturaItemSimples item)
    {
        var (ncm, nbs, data) = item;
        if (!string.IsNullOrEmpty(ncm) && !string.IsNullOrEmpty(nbs))
            throw new NcmNbsSimultaneasException();
        if (!string.IsNullOrEmpty(ncm) && !FormatoNcm().IsMatch(ncm))
            throw new FormatoNomenclaturaInvalidoException("ncm", 8);
        if (!string.IsNullOrEmpty(nbs) && !FormatoNbs().IsMatch(nbs))
            throw new FormatoNomenclaturaInvalidoException("nbs", 9);
        if (!string.IsNullOrEmpty(ncm) && !ncmRepository.ExisteNcm(ncm, data))
            throw new NcmNaoEncontradaException(ncm, data);
        if (!string.IsNullOrEmpty(nbs) && !nbsRepository.ExisteNbs(nbs, data))
            throw new NbsNaoEncontradaException(nbs, data);
    }

    [GeneratedRegex(@"\A[0-9]{8}\z")]
    private static partial Regex FormatoNcm();

    [GeneratedRegex(@"\A[0-9]{9}\z")]
    private static partial Regex FormatoNbs();

    private sealed class FormatoNomenclaturaInvalidoException(string campo, int digitos) : Exception(
        $"O {campo.ToUpperInvariant()} deve conter exclusivamente {digitos} dígitos ASCII, sem espaços ou símbolos.")
    {
        public string Campo { get; } = campo;
    }
}
