using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>O que a operação inteira fornece à resolução; linha nula quando o regime não calcula tributos.</summary>
public record ParametrosLinhaSimples(VocabularioRegimeSimplesEnum Vocabulario, LinhaAliquotasSimples? Linha,
    IReadOnlyDictionary<string, int> FatosDaOperacao, IReadOnlyList<SituacaoIssParAliquotaSimples> Situacoes);

/// <summary>Resolve as alíquotas de um item pela linha do contribuinte e explica a escolha.</summary>
public class ResolvedorAliquotasPorLinha(ItemSimplesUnificadoInput item, ParametrosLinhaSimples operacao)
    : IResolvedorAliquotasItem
{
    // O processador só chama Resolver quando o regime calcula tributos, e então há linha.
    private LinhaAliquotasSimples Linha => operacao.Linha!;

    public AliquotasItemSimples Resolver(DadosAliquotasItem dados, ItemCollectorSimples collector)
    {
        var (cAtivSN, atividade, admissivel) = dados.Atividade;
        if (atividade is null)
            return SemPar(cAtivSN, MotivoResolucaoAliquota.ATIVIDADE_DESCONHECIDA);
        var avisos = new List<string>();
        var escolha = Escolher(atividade, admissivel, avisos, collector);
        Registrar(escolha, cAtivSN, avisos, collector);
        var naoCalcular = ExigirPar(dados, escolha, collector);
        return new(escolha.Par?.PIBSSN, escolha.Par?.PCBSSN, naoCalcular, Explicar(cAtivSN, escolha, avisos));
    }

    private EscolhaParAliquotas Escolher(AtividadeSimplesNacional atividade, bool admissivel, List<string> avisos,
        ItemCollectorSimples collector)
    {
        var fatos = new Dictionary<string, int>(operacao.FatosDaOperacao);
        if (admissivel)
            AvaliarIss(atividade, fatos, avisos, collector);
        return EscolhaParAliquotasSimples.Escolher(atividade, admissivel, Linha, new(fatos, operacao.Situacoes));
    }

    private void Registrar(EscolhaParAliquotas escolha, string? cAtivSN, List<string> avisos,
        ItemCollectorSimples collector)
    {
        if (escolha.Motivo == MotivoResolucaoAliquota.FATOR_R_AUSENTE)
            collector.AddErroValidacaoNoPonteiro(CodigoValidacaoSimples.FATOR_R_AUSENTE,
                Ponteiro(collector, "fatorR"),
                $"O fatorR é exigido: a atividade {cAtivSN} é sujeita ao fator \"r\" (Anexo III ou V).");
        if (escolha.ParSemRedistribuicaoAusente)
            avisos.Add(EscolhaParAliquotasSimples.AvisoParSemRedistribuicaoAusente(escolha.Anexo!));
    }

    private ResolucaoAliquotaItemDomain Explicar(
        string? cAtivSN, EscolhaParAliquotas escolha, List<string> avisos) => new()
        {
            Numero = item.Numero,
            CAtivSN = cAtivSN,
            AnexoAplicado = escolha.Anexo,
            TipoAliquota = escolha.TipoAliquota,
            RegraAliquota = escolha.Regra,
            PIBSSN = escolha.Par?.PIBSSN,
            PCBSSN = escolha.Par?.PCBSSN,
            Motivo = escolha.Motivo,
            Avisos = avisos,
        };

    public ResolucaoAliquotaItemDomain NaoAvaliado() =>
        SemPar(ResolucaoAtividadeItemSimples.Normalizar(item.CAtivSN, true),
            MotivoResolucaoAliquota.ITEM_NAO_IMPLEMENTADO).Resolucao!;

    private void AvaliarIss(AtividadeSimplesNacional atividade, Dictionary<string, int> fatos, List<string> avisos,
        ItemCollectorSimples collector)
    {
        var iss = AvaliacaoIssItemSimples.Avaliar(operacao.Vocabulario, atividade,
            new(item.TribISSQN, item.TpRetISSQN, item.TpBM), collector);
        avisos.AddRange(iss.Avisos);
        fatos.Colocar("tribISSQN", iss.TribISSQN);
        fatos.Colocar("tpRetISSQN", iss.TpRetISSQN);
        fatos.Colocar("tpBM", iss.TpBM);
    }

    private AliquotasItemSimples SemPar(string? cAtivSN, MotivoResolucaoAliquota motivo) =>
        new(null, null, false, new ResolucaoAliquotaItemDomain { Numero = item.Numero, CAtivSN = cAtivSN, Motivo = motivo });

    // Verdadeiro quando a tabela não traz a CBS: o item fica sem cálculo, sem erro.
    private bool ExigirPar(DadosAliquotasItem dados, EscolhaParAliquotas escolha, ItemCollectorSimples collector)
    {
        if (escolha.CaminhoPar is null)
            return false;
        if (Linha.Origem == OrigemLinhaAliquotasEnum.TABELA_ALIQUOTAS_EFETIVAS && escolha.Par?.PCBSSN is null)
            return true;
        if (dados.CbsExigida && escolha.Par?.PCBSSN is null)
            Ausente(CodigoValidacaoSimples.ALIQUOTA_CBS_AUSENTE, "pCBSSN", escolha, collector);
        if (dados.IbsExigida && escolha.Par?.PIBSSN is null)
            Ausente(CodigoValidacaoSimples.ALIQUOTA_IBS_AUSENTE, "pIBSSN", escolha, collector);
        return false;
    }

    private void Ausente(CodigoValidacaoSimples codigo, string campo, EscolhaParAliquotas escolha,
        ItemCollectorSimples collector)
    {
        var par = escolha.TipoAliquota == TipoAliquotaSimplesEnum.SEM_REDISTRIBUICAO
            && !escolha.ParSemRedistribuicaoAusente ? "sem" : "com";
        var detalhe = escolha.TipoAliquota == TipoAliquotaSimplesEnum.PAR_UNICO
            ? $"A alíquota {campo} do anexo {escolha.Anexo} é exigida para o cálculo do item e não está na linha " +
              "de alíquotas."
            : $"A alíquota {campo} do anexo {escolha.Anexo} (par {par} redistribuição do ISS, regra {escolha.Regra}) " +
              "é exigida para o cálculo do item e não está na linha de alíquotas.";
        collector.AddErroValidacaoNoPonteiro(codigo, Ponteiro(collector, $"{escolha.CaminhoPar}/{campo}"), detalhe);
    }

    // A tabela não vem na requisição: o erro dela aponta o item.
    private string Ponteiro(ItemCollectorSimples collector, string caminho) =>
        Linha.Origem == OrigemLinhaAliquotasEnum.REQUISICAO
            ? $"#/aliquotasEfetivas/{caminho}"
            : $"#/itens/{collector.Index}/cAtivSN";
}
