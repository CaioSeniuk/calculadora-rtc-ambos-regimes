using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>
/// Cálculo clássico de uma operação: valida os dados globais, processa os itens e totaliza.
/// Exemplo: <c>service.ProcessarOperacao(operacao, "http://localhost")</c>.
/// </summary>
public class SimplesNacionalObservabilidadeService(
    ValidacaoGlobalSimples validacaoGlobal,
    IParametroOperacaoSimples parametros,
    ProcessadorItemSimples processador)
{
    public ObservabilidadeSimplesDomain ProcessarOperacao(OperacaoSimplesInput operacao, string baseUrl)
    {
        var erros = validacaoGlobal.Validar(operacao, baseUrl);
        if (erros.Count > 0)
            throw new ErrosCalculoException(erros);
        var contexto = MontarContexto(operacao, baseUrl);
        // em sequência: o índice original define os ponteiros de erro, e a ordenação é estável
        var objetos = operacao.Itens!
            .Select((item, index) => processador.Processar(item ?? new ItemSimplesInput(), index, contexto, baseUrl))
            .OrderBy(objeto => objeto.NObj)
            .ToList();
        var oper = new OperacaoSimplesDomain
        {
            Data = operacao.Data,
            TpDoc = operacao.TpDoc,
            CRT = operacao.CRT,
            TpRegimeIBSCBS = operacao.TpRegimeIBSCBS,
            TpEnteGov = operacao.TpEnteGov,
        };
        return new(oper, null, objetos, TotalSimplesDomain.Totalizar(objetos));
    }

    // Só roda depois da validação global: data, tpDoc e CRT já são válidos.
    private ContextoItemSimples MontarContexto(OperacaoSimplesInput operacao, string baseUrl)
    {
        var data = TextoEntradaSimples.Data(operacao.Data)!.Value;
        var regime = parametros.BuscarRegimeApuracao(ValidacaoGlobalSimples.ResolverRegime(operacao.CRT!), data)
            ?? throw Indisponivel(CodigoValidacaoSimples.PARAMETRIZACAO_INDISPONIVEL, "CRT",
                "Não há parametrização de regime de apuração do Simples Nacional vigente para " +
                $"CRT={operacao.CRT} e tpRegimeIBSCBS={operacao.TpRegimeIBSCBS ?? "null"} na data '{data:yyyy-MM-dd}'.",
                baseUrl);
        var tpEnteGov = TextoEntradaSimples.Inteiro(operacao.TpEnteGov);
        var tpDoc = TextoEntradaSimples.Inteiro(operacao.TpDoc)!.Value;
        var fator = BuscarFatorTransicao(tpEnteGov, data, baseUrl);
        var documento = parametros.BuscarTipoDfeCalculo(tpDoc, data);
        var sigla = documento is null ? null : parametros.BuscarSiglaVigentePorId(documento.TipoDfeId, data);
        var ncmZero = documento is not null && parametros.PermiteNcmZeroVigentePorId(documento.TipoDfeId, data);
        return new(data, tpDoc, regime, tpEnteGov, fator, sigla, ncmZero);
    }

    // A União (tpEnteGov=1) é regra estrutural, sem fator de transição.
    private BigDecimal? BuscarFatorTransicao(int? tpEnteGov, DateOnly data, string baseUrl) =>
        tpEnteGov is null or 1
            ? null
            : parametros.BuscarFatorTransicaoCompraGov(data)
                ?? throw Indisponivel(CodigoValidacaoSimples.COMPRA_GOV_SEM_VIGENCIA, "tpEnteGov",
                    "Não há parametrização de transição de compra governamental vigente " +
                    $"para a data '{data:yyyy-MM-dd}'.", baseUrl);

    private static ErrosCalculoException Indisponivel(
        CodigoValidacaoSimples codigo, string campo, string detail, string baseUrl) =>
        new([ErroGlobalSimples.De(codigo, campo, detail, baseUrl)]);
}
