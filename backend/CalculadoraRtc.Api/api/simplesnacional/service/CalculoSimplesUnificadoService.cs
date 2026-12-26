using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>
/// Cálculo não assistido: a operação traz o regime no vocabulário do documento e a linha de alíquotas do
/// contribuinte. Exemplo: <c>unificado.Processar(operacao, baseUrl)</c>.
/// </summary>
public class CalculoSimplesUnificadoService(
    ValidacaoOperacaoUnificada validacao,
    IParametroCalculoUnificado parametros,
    ProcessadorItemSimples processador)
{
    /// <summary>Exemplo: <c>Processar(operacao, baseUrl)</c>; lança nos erros da operação inteira.</summary>
    public ObservabilidadeSimplesDomain Processar(OperacaoSimplesNaoAssistidaInput operacao, string baseUrl)
    {
        var (data, documento) = validacao.Validar(operacao, baseUrl);
        var informado = RegimeInformadoSimples.De(operacao, documento.VocabularioRegime);
        var regime = parametros.BuscarRegimeApuracao(informado.Vocabulario, informado.Crt, informado.TpRegimeIBSCBS,
            informado.OpSimpNac, informado.RegApIBSCBSSN, data) ?? throw informado.ForaDoEscopo(data, baseUrl);
        var tpEnteGov = TextoEntradaSimples.Inteiro(operacao.TpEnteGov);
        var contexto = new ContextoItemSimples(data, TextoEntradaSimples.Inteiro(operacao.TpDoc)!.Value, regime,
            tpEnteGov, parametros.FatorTransicaoDaOperacao(tpEnteGov, data, baseUrl),
            parametros.BuscarSiglaVigentePorId(documento.TipoDfeId, data),
            parametros.PermiteNcmZeroVigentePorId(documento.TipoDfeId, data),
            informado.Vocabulario, true, documento.AdmiteImpostoSeletivo, documento.CasasAliquotaCalculo);
        var linha = regime.CalculaTributos
            ? LinhaAliquotasDaRequisicao.Montar(operacao.AliquotasEfetivas, baseUrl)
            : null;
        var daLinha = new ParametrosLinhaSimples(informado.Vocabulario, linha, informado.Fatos(),
            linha is null ? [] : parametros.BuscarSituacoesIssParAliquota(data));
        var processados = ProcessarItens(operacao, daLinha, contexto, baseUrl);
        var objetos = processados.Select(p => p.Objeto).OrderBy(objeto => objeto.NObj).ToList();
        return new(Cabecalho(operacao) with { RegimeApuracao = regime.Codigo },
            linha is null ? null : new ResolucaoAliquotasNaoAssistidoDomain
            {
                FatorR = linha.FatorR,
                IndSublimite = linha.ImpedimentoSublimite,
                Itens = [.. processados.Select(p => p.Resolucao!)],
                Avisos = informado.Avisos(regime, linha),
            },
            objetos, TotalSimplesDomain.Totalizar(objetos));
    }

    // Em sequência: o índice original define os ponteiros de erro e a ordem da resolução.
    private List<ItemProcessadoSimples> ProcessarItens(OperacaoSimplesNaoAssistidaInput operacao,
        ParametrosLinhaSimples daLinha, ContextoItemSimples contexto, string baseUrl) =>
        operacao.Itens!.Select((recebido, index) =>
        {
            // um item null na lista vira um item vazio, com os erros dele, e não um 500
            var item = recebido ?? new ItemSimplesUnificadoInput();
            var entrada = new EntradaItemSimples(item.Numero, item.CAtivSN, item.CClassTrib, item.BaseCalculo,
                item.ValorImpostoSeletivo, item.Ncm, item.Nbs);
            return processador.Processar(
                entrada, new ResolvedorAliquotasPorLinha(item, daLinha), index, contexto, baseUrl);
        }).ToList();

    private static OperacaoSimplesDomain Cabecalho(OperacaoSimplesNaoAssistidaInput operacao) => new()
    {
        Data = operacao.Data,
        TpDoc = operacao.TpDoc,
        CRT = operacao.CRT,
        TpRegimeIBSCBS = operacao.TpRegimeIBSCBS,
        OpSimpNac = operacao.OpSimpNac,
        RegApIBSCBSSN = operacao.RegApIBSCBSSN,
        RegApTribSN = operacao.RegApTribSN,
        TpEnteGov = operacao.TpEnteGov,
    };
}
