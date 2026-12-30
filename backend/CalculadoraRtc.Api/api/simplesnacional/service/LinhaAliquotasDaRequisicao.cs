using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Validation;

using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Converte <c>aliquotasEfetivas</c>, validando todos os anexos informados, usados ou não.</summary>
internal static class LinhaAliquotasDaRequisicao
{
    private const string Raiz = "aliquotasEfetivas";

    public static LinhaAliquotasSimples Montar(AliquotasEfetivasInput? aliquotas, string baseUrl)
    {
        if (aliquotas is null)
            throw new ErrosCalculoException([ErroGlobalSimples.De(CodigoValidacaoSimples.ALIQUOTAS_EFETIVAS_AUSENTES,
                Raiz, "A linha de alíquotas efetivas do contribuinte (aliquotasEfetivas) é obrigatória no cálculo " +
                "não assistido quando o regime calcula tributos.", baseUrl)]);
        var erros = new ErrosGlobaisSimples(baseUrl);
        var linha = new LinhaAliquotasSimples(aliquotas.FatorR, aliquotas.ImpedimentoSublimite == true,
            ParUnico(aliquotas.AnexoI, "anexoI", erros),
            ParUnico(aliquotas.AnexoII, "anexoII", erros),
            ComIss(aliquotas.AnexoIII, "anexoIII", erros),
            ComIss(aliquotas.AnexoIV, "anexoIV", erros),
            ComIss(aliquotas.AnexoV, "anexoV", erros),
            OrigemLinhaAliquotasEnum.REQUISICAO);
        return erros.Lista.Count > 0 ? throw new ErrosCalculoException(erros.Lista) : linha;
    }

    private static AliquotasAnexoSimples? ParUnico(
        AliquotasEfetivasInput.AnexoParUnicoInput? anexo, string caminho, ErrosGlobaisSimples erros) =>
        anexo is null ? null : new(Par(anexo.PCBSSN, anexo.PIBSSN, caminho, erros), null);

    private static AliquotasAnexoSimples? ComIss(
        AliquotasEfetivasInput.AnexoComIssInput? anexo, string caminho, ErrosGlobaisSimples erros)
    {
        if (anexo is null)
            return null;
        var par = Par(anexo.PCBSSN, anexo.PIBSSN, caminho, erros);
        var sem = anexo.SemRedistribuicaoISS;
        var semInformado = sem is not null && !(EmBranco(sem.PCBSSN) && EmBranco(sem.PIBSSN));
        return new(par, semInformado
            ? Par(sem!.PCBSSN, sem.PIBSSN, caminho + "/semRedistribuicaoISS", erros)
            : null);
    }

    private static ParAliquotasSimples Par(string? pCbs, string? pIbs, string caminho, ErrosGlobaisSimples erros) => new(
        Aliquota(pCbs, caminho + "/pCBSSN", CodigoValidacaoSimples.ALIQUOTA_CBS_INVALIDA, erros),
        Aliquota(pIbs, caminho + "/pIBSSN", CodigoValidacaoSimples.ALIQUOTA_IBS_INVALIDA, erros));

    private static BigDecimal? Aliquota(
        string? texto, string caminho, CodigoValidacaoSimples codigo, ErrosGlobaisSimples erros)
    {
        if (EmBranco(texto))
            return null;
        var (valor, erro) = ValidacaoDecimalSimples.LerAliquota(texto);
        if (erro is not null)
            erros.Add(codigo, $"{Raiz}/{caminho}", erro);
        return valor;
    }
}
