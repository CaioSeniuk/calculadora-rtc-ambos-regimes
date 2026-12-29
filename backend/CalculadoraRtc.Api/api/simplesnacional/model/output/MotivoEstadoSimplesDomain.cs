using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>Motivo do estado NAO_CALCULADO do item (presente somente nesse estado)</summary>
public record MotivoEstadoSimplesDomain(
    MotivoNaoCalculoSimplesEnum Codigo,
    string Descricao)
{
    /// <summary>Código do motivo. REGIME_SOMENTE_RECEITA: o optante apura o IBS e a CBS pelo regime regular; CATIVSN_AUSENTE: cAtivSN não informado; CATIVSN_DESCONHECIDO: cAtivSN inexistente ou fora de vigência; CATIVSN_INADMISSIVEL_NO_DOCUMENTO: atividade não admitida no tipo de documento; ANEXO_SEM_ALIQUOTA_CBS: a Tabela de Alíquotas Efetivas do Simples Nacional não traz a CBS do anexo (só no cálculo assistido)</summary>
    /// <example>"REGIME_SOMENTE_RECEITA"</example>
    public MotivoNaoCalculoSimplesEnum Codigo { get; init; } = Codigo;

    /// <summary>Descrição do motivo, pronta para exibição ao usuário</summary>
    /// <example>"O optante apura o IBS e a CBS pelo regime regular, fora do Simples Nacional; o item leva ao Simples apenas a receita bruta."</example>
    public string Descricao { get; init; } = Descricao;
}
