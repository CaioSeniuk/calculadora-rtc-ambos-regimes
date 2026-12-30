using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record EscolhaParAliquotas(string? Anexo, TipoAliquotaSimplesEnum? TipoAliquota,
    RegraAliquotaSimplesEnum? Regra, ParAliquotasSimples? Par, bool ParSemRedistribuicaoAusente, string? CaminhoPar,
    MotivoResolucaoAliquota Motivo);

public record FatosAliquotaItem(IReadOnlyDictionary<string, int> Fatos,
    IReadOnlyList<SituacaoIssParAliquotaSimples> Situacoes);

/// <summary>Escolhe o anexo e o par (com ou sem redistribuição do ISS) do item.</summary>
public static class EscolhaParAliquotasSimples
{
    // A primeira situação que casar decide.
    private static readonly RegraAliquotaSimplesEnum[] RegrasDoIss =
    [
        RegraAliquotaSimplesEnum.ISS_NAO_INCIDE,
        RegraAliquotaSimplesEnum.ISENCAO_MUNICIPAL,
        RegraAliquotaSimplesEnum.ISS_RETIDO,
    ];

    /// <summary>Exemplo: <c>Escolher(atividade, true, linha, new(fatos, situacoes))</c>.</summary>
    public static EscolhaParAliquotas Escolher(AtividadeSimplesNacional atividade, bool admissivel,
        LinhaAliquotasSimples linha, FatosAliquotaItem fatos)
    {
        if (!admissivel)
            return new(null, null, RegraAliquotaSimplesEnum.DOCUMENTO, null, false, null,
                MotivoResolucaoAliquota.ATIVIDADE_INADMISSIVEL_NO_DOCUMENTO);
        if (atividade.AnexoComFatorR is null && atividade.AnexoSemFatorR is null)
            return new(null, TipoAliquotaSimplesEnum.SEM_ALIQUOTA, RegraAliquotaSimplesEnum.ATIVIDADE_NAO_TRIBUTADA,
                ParAliquotasSimples.Zero, false, null, MotivoResolucaoAliquota.ATIVIDADE_SEM_ANEXO);
        if (atividade.AnexoComFatorR is not null && linha.FatorR is null)
            return new(null, null, null, null, false, null, MotivoResolucaoAliquota.FATOR_R_AUSENTE);
        var anexo = atividade.AnexoComFatorR is { } comFatorR && linha.FatorR == true
            ? comFatorR
            : atividade.AnexoSemFatorR!;
        return EscolherNoAnexo(anexo, atividade, linha, fatos);
    }

    /// <summary>Exemplo: <c>AvisoParSemRedistribuicaoAusente("V")</c>.</summary>
    public static string AvisoParSemRedistribuicaoAusente(string anexo) =>
        $"Par sem redistribuição do ISS ausente no anexo {anexo}; aplicado o par com redistribuição, " +
        "igual quando o ISS não passa do teto.";

    private static EscolhaParAliquotas EscolherNoAnexo(string anexo, AtividadeSimplesNacional atividade,
        LinhaAliquotasSimples linha, FatosAliquotaItem fatos)
    {
        var aliquotas = linha.Anexo(anexo);
        if (!LinhaAliquotasSimples.AnexoComIss(anexo))
            return Escolhido(anexo, TipoAliquotaSimplesEnum.PAR_UNICO, RegraAliquotaSimplesEnum.ANEXO_SEM_ISS,
                aliquotas?.Par);
        var (regra, tipo) = RegraDoIss(atividade, linha, fatos);
        var sem = tipo == TipoAliquotaSimplesEnum.SEM_REDISTRIBUICAO;
        if (sem && aliquotas?.SemRedistribuicaoISS is { } par)
            return Escolhido(anexo, tipo, regra, par) with { CaminhoPar = $"anexo{anexo}/semRedistribuicaoISS" };
        return Escolhido(anexo, tipo, regra, aliquotas?.Par) with { ParSemRedistribuicaoAusente = sem };
    }

    private static (RegraAliquotaSimplesEnum, TipoAliquotaSimplesEnum) RegraDoIss(
        AtividadeSimplesNacional atividade, LinhaAliquotasSimples linha, FatosAliquotaItem fatos)
    {
        if (linha.ImpedimentoSublimite)
            return (RegraAliquotaSimplesEnum.ISS_FORA_DO_SIMPLES, TipoAliquotaSimplesEnum.SEM_REDISTRIBUICAO);
        if (Situacao(RegraAliquotaSimplesEnum.ISS_FORA_DO_SIMPLES, fatos) is { } foraDoSimples)
            return (foraDoSimples.Regra, foraDoSimples.TipoAliquota);
        if (!atividade.IssNoSimples)
            return (RegraAliquotaSimplesEnum.ATIVIDADE_SEM_ISS, TipoAliquotaSimplesEnum.SEM_REDISTRIBUICAO);
        var situacao = RegrasDoIss.Select(regra => Situacao(regra, fatos)).FirstOrDefault(s => s is not null);
        return situacao is null
            ? (RegraAliquotaSimplesEnum.PADRAO, TipoAliquotaSimplesEnum.COM_REDISTRIBUICAO)
            : (situacao.Regra, situacao.TipoAliquota);
    }

    private static SituacaoIssParAliquotaSimples? Situacao(RegraAliquotaSimplesEnum regra, FatosAliquotaItem fatos) =>
        fatos.Situacoes.FirstOrDefault(s =>
            s.Regra == regra && fatos.Fatos.TryGetValue(s.Campo, out var valor) && valor == s.Valor);

    private static EscolhaParAliquotas Escolhido(string anexo, TipoAliquotaSimplesEnum tipo,
        RegraAliquotaSimplesEnum regra, ParAliquotasSimples? par) =>
        new(anexo, tipo, regra, par, false, $"anexo{anexo}", par?.PCBSSN is null
            ? MotivoResolucaoAliquota.ANEXO_SEM_ALIQUOTA
            : MotivoResolucaoAliquota.RESOLVIDA);
}
