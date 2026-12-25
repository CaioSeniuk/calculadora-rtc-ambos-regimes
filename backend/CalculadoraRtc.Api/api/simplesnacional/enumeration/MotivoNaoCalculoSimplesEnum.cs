using System.Globalization;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Enumeration;

/// <summary>Motivo do item NAO_CALCULADO (não é erro). Precedência: regime, cAtivSN, anexo.</summary>
public enum MotivoNaoCalculoSimplesEnum
{
    REGIME_SOMENTE_RECEITA,
    CATIVSN_AUSENTE,
    CATIVSN_DESCONHECIDO,
    CATIVSN_INADMISSIVEL_NO_DOCUMENTO,
    ANEXO_SEM_ALIQUOTA_CBS,
}

public static class MotivoNaoCalculoSimplesExtensions
{
    /// <summary>Descrição para o usuário. Exemplo: <c>CATIVSN_DESCONHECIDO.Descrever("99")</c>.</summary>
    public static string Descrever(this MotivoNaoCalculoSimplesEnum codigo, params object[] parametros)
    {
        var texto = codigo switch
        {
            MotivoNaoCalculoSimplesEnum.REGIME_SOMENTE_RECEITA =>
                "O optante apura o IBS e a CBS pelo regime regular, fora do Simples Nacional; o item leva ao Simples apenas a receita bruta.",
            MotivoNaoCalculoSimplesEnum.CATIVSN_AUSENTE =>
                "O código de atividade do Simples Nacional (cAtivSN) não foi informado; sem ele o IBS e a CBS do item não são calculados (NT 2026.005, §5.3.3).",
            MotivoNaoCalculoSimplesEnum.CATIVSN_DESCONHECIDO =>
                "O código de atividade '{0}' não existe ou não está vigente na data do fato gerador; o IBS e a CBS do item não são calculados.",
            MotivoNaoCalculoSimplesEnum.CATIVSN_INADMISSIVEL_NO_DOCUMENTO =>
                "A atividade '{0}' não é admitida no tipo de documento {1} (tpDoc {2}); o IBS e a CBS do item não são calculados.",
            MotivoNaoCalculoSimplesEnum.ANEXO_SEM_ALIQUOTA_CBS =>
                "A Tabela de Alíquotas Efetivas do Simples Nacional não traz a alíquota de CBS do Anexo {0} para o contribuinte no período; o IBS e a CBS do item não são calculados.",
            _ => throw new ArgumentOutOfRangeException(nameof(codigo), codigo, "Motivo sem descrição."),
        };
        return parametros.Length == 0 ? texto : string.Format(CultureInfo.InvariantCulture, texto, parametros);
    }

    /// <summary>O motivo como valor da resposta. Exemplo: <c>REGIME_SOMENTE_RECEITA.Motivo()</c>.</summary>
    public static MotivoEstadoSimplesDomain Motivo(
        this MotivoNaoCalculoSimplesEnum codigo, params object[] parametros) =>
        new(codigo, codigo.Descrever(parametros));
}
