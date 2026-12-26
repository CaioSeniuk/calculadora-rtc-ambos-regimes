using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Service;
using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

public record OperacaoUnificadaValidada(DateOnly Data, TipoDfeCalculoSimples Documento);

/// <summary>Validações da operação inteira no cálculo não assistido; a ordem das chamadas é a dos erros.</summary>
public class ValidacaoOperacaoUnificada(IParametroOperacaoSimples parametros)
{
    /// <summary>Lança com todos os erros. Exemplo: <c>Validar(operacao, baseUrl)</c>.</summary>
    public OperacaoUnificadaValidada Validar(OperacaoSimplesNaoAssistidaInput operacao, string baseUrl)
    {
        var erros = new ErrosGlobaisSimples(baseUrl);
        var data = ValidarCamposGlobais(operacao, erros);
        var documento = ValidarDocumento(operacao.TpDoc, data, erros);
        if (documento is not null)
        {
            ValidacaoRegimeUnificado.Validar(operacao, documento.VocabularioRegime, erros);
            ValidarQuantidadeItens(operacao, documento, erros);
        }
        return erros.Lista.Count > 0
            ? throw new ErrosCalculoException(erros.Lista)
            : new(data!.Value, documento!);
    }

    private static DateOnly? ValidarCamposGlobais(OperacaoSimplesNaoAssistidaInput operacao, ErrosGlobaisSimples erros)
    {
        if (EmBranco(operacao.Id))
            erros.Add(CodigoValidacaoSimples.DADO_GLOBAL_AUSENTE, "id", "O identificador da operação (id) é obrigatório.");
        if (EmBranco(operacao.Versao))
            erros.Add(CodigoValidacaoSimples.DADO_GLOBAL_AUSENTE, "versao", "A versão do payload (versao) é obrigatória.");
        var data = ValidacaoGlobalSimples.ValidarData(operacao.Data, erros);
        ValidacaoGlobalSimples.ValidarTpEnteGov(operacao.TpEnteGov, erros);
        if (operacao.Itens is not { Count: > 0 })
            erros.Add(CodigoValidacaoSimples.ITENS_VAZIOS, "itens", "A lista de itens é obrigatória e não pode estar vazia.");
        return data;
    }

    private TipoDfeCalculoSimples? ValidarDocumento(string? texto, DateOnly? data, ErrosGlobaisSimples erros)
    {
        if (EmBranco(texto))
        {
            erros.Add(CodigoValidacaoSimples.TPDOC_AUSENTE, "tpDoc",
                "O tipo de documento fiscal (tpDoc) é obrigatório e não foi informado.");
            return null;
        }
        var tpDoc = Inteiro(texto);
        if (tpDoc is { } codigo && data is { } dia)
            return BuscarDocumento(codigo, texto, dia, erros);
        if (tpDoc is null)
            NaoSuportado(texto, erros);
        return null;
    }

    private TipoDfeCalculoSimples? BuscarDocumento(int tpDoc, string texto, DateOnly data, ErrosGlobaisSimples erros)
    {
        if (parametros.TpDocSemTratamentoCalculadora(tpDoc, data))
        {
            erros.Add(CodigoValidacaoSimples.TPDOC_NAO_SUPORTADO, "tpDoc",
                $"Tipo de documento fiscal (tpDoc) de código {tpDoc} ainda não possui " +
                "tratamento implementado no cálculo do Simples Nacional.");
            return null;
        }
        var documento = parametros.BuscarTipoDfeCalculo(tpDoc, data);
        if (documento is null)
            NaoSuportado(texto, erros);
        return documento;
    }

    private static void NaoSuportado(string texto, ErrosGlobaisSimples erros) =>
        erros.Add(CodigoValidacaoSimples.TPDOC_NAO_SUPORTADO, "tpDoc",
            $"Tipo de documento não suportado pelo cálculo do Simples Nacional, recebido: '{texto}'.");

    private static void ValidarQuantidadeItens(
        OperacaoSimplesNaoAssistidaInput operacao, TipoDfeCalculoSimples documento, ErrosGlobaisSimples erros)
    {
        if (documento.MaximoItens is not { } maximo || operacao.Itens?.Count is not { } quantidade || quantidade <= maximo)
            return;
        var admitidos = maximo == 1 ? "exatamente 1 item" : $"no máximo {maximo} itens";
        erros.Add(CodigoValidacaoSimples.QUANTIDADE_ITENS_INVALIDA, "itens",
            $"O documento {Aparar(operacao.TpDoc!)} admite {admitidos}, recebidos {quantidade}.");
    }
}
