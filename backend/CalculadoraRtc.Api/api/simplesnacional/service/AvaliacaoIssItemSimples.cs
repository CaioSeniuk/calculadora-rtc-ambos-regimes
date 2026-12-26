using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record CamposIssItem(string? TribISSQN, string? TpRetISSQN, string? TpBM);

public record AvaliacaoIssItem(int? TribISSQN, int? TpRetISSQN, int? TpBM, IReadOnlyList<string> Avisos);

/// <summary>Campos do ISS do item: só valem na NFS-e; o que ela recusaria vira aviso, não erro.</summary>
public static class AvaliacaoIssItemSimples
{
    private const int Tributavel = 1;

    /// <summary>Exemplo: <c>Avaliar(NFSE, atividade, new("1", "1", null), collector)</c>.</summary>
    public static AvaliacaoIssItem Avaliar(VocabularioRegimeSimplesEnum vocabulario, AtividadeSimplesNacional atividade,
        CamposIssItem campos, ItemCollectorSimples collector)
    {
        var avisos = new List<string>();
        if (vocabulario != VocabularioRegimeSimplesEnum.NFSE)
            return Desconsiderar(campos, avisos);
        var trib = AvaliarTribIssqn(atividade, campos.TribISSQN, collector);
        var ret = AvaliarTpRetIssqn(atividade, campos.TpRetISSQN, trib, collector, avisos);
        var bm = AvaliarTpBm(atividade, campos.TpBM, collector, avisos);
        if (bm == 1 && ret is 2 or 3)
            avisos.Add($"tpBM 1 (isenção) com tpRetISSQN {ret}: combinação recusada pela NFS-e " +
                "(regra E0594); vale a isenção municipal (par sem redistribuição).");
        return new(trib, ret, bm, avisos);
    }

    private static AvaliacaoIssItem Desconsiderar(CamposIssItem campos, List<string> avisos)
    {
        (string Nome, string? Valor)[] todos =
            [("tribISSQN", campos.TribISSQN), ("tpRetISSQN", campos.TpRetISSQN), ("tpBM", campos.TpBM)];
        var informados = string.Join(", ", todos.Where(c => !EmBranco(c.Valor)).Select(c => c.Nome));
        if (informados.Length > 0)
            avisos.Add($"{informados} desconsiderado(s): os campos do ISS só valem na NFS-e.");
        return new(null, null, null, avisos);
    }

    private static int? AvaliarTribIssqn(
        AtividadeSimplesNacional atividade, string? texto, ItemCollectorSimples collector)
    {
        if (!EmBranco(texto))
            return NoDominio(texto, 4, new(CodigoValidacaoSimples.TRIBISSQN_INVALIDO, "tribISSQN",
                "A tributação do ISSQN (tribISSQN) deve ser 1, 2, 3 ou 4"), collector);
        if (atividade.IssNoSimples)
            collector.AddErroValidacao(CodigoValidacaoSimples.TRIBISSQN_INVALIDO, "tribISSQN",
                $"A tributação do ISSQN (tribISSQN) é obrigatória para a atividade {atividade.CAtivSN}, que tem " +
                "ISS no Simples Nacional.");
        return null;
    }

    private static int? AvaliarTpRetIssqn(AtividadeSimplesNacional atividade, string? texto, int? trib,
        ItemCollectorSimples collector, List<string> avisos)
    {
        var informado = !EmBranco(texto);
        if (informado && trib is not (null or Tributavel))
            avisos.Add($"tpRetISSQN desconsiderado: não há retenção do ISS com tribISSQN {trib} " +
                "(a NFS-e recusaria a combinação: regra E0580).");
        else if (informado)
            return NoDominio(texto!, 3, new(CodigoValidacaoSimples.TPRETISSQN_INVALIDO, "tpRetISSQN",
                "O tipo de retenção do ISSQN (tpRetISSQN) deve ser 1, 2 ou 3"), collector);
        else if (atividade.IssNoSimples && trib == Tributavel)
            collector.AddErroValidacao(CodigoValidacaoSimples.TPRETISSQN_INVALIDO, "tpRetISSQN",
                "O tipo de retenção do ISSQN (tpRetISSQN) é obrigatório com tribISSQN = 1 na atividade " +
                $"{atividade.CAtivSN}, que tem ISS no Simples Nacional.");
        return null;
    }

    private static int? AvaliarTpBm(AtividadeSimplesNacional atividade, string? texto,
        ItemCollectorSimples collector, List<string> avisos)
    {
        if (EmBranco(texto))
            return null;
        if (atividade.AdmiteBeneficioMunicipal)
            return NoDominio(texto, 4, new(CodigoValidacaoSimples.TPBM_INVALIDO, "tpBM",
                "O tipo de benefício municipal (tpBM) deve ser 1, 2, 3 ou 4"), collector);
        avisos.Add($"tpBM desconsiderado: a atividade {atividade.CAtivSN} não admite benefício municipal do ISS " +
            "(regra E0536 da NFS-e: só os subitens 7.02 e 7.05, atividades 12 e 13).");
        return null;
    }

    private sealed record DominioIss(CodigoValidacaoSimples Codigo, string Campo, string Regra);

    private static int? NoDominio(string texto, int maximo, DominioIss dominio, ItemCollectorSimples collector)
    {
        if (Inteiro(texto) is { } valor && valor >= 1 && valor <= maximo)
            return valor;
        collector.AddErroValidacao(dominio.Codigo, dominio.Campo, $"{dominio.Regra}, recebido: '{texto}'.");
        return null;
    }
}
