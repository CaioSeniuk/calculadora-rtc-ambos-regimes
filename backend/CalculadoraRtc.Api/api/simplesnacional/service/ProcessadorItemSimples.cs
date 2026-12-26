using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Valida um item, resolve sua parametrização e o calcula.</summary>
public class ProcessadorItemSimples(
    SimplesNacionalCalculoService calculoService,
    ResolucaoClassificacaoItemSimples classificacoes,
    ResolucaoAtividadeItemSimples atividades,
    ValidacaoNomenclaturaAdapter nomenclatura,
    ILogger<ProcessadorItemSimples> logger)
{
    private static readonly CampoDecimalSimples Base = new(
        "baseCalculo", CodigoValidacaoSimples.BASE_AUSENTE, CodigoValidacaoSimples.BASE_INVALIDA);

    private static readonly CampoDecimalSimples ImpostoSeletivo = new(
        "valorImpostoSeletivo", CodigoValidacaoSimples.IS_INVALIDO, CodigoValidacaoSimples.IS_INVALIDO);

    public ObjetoSimplesDomain Processar(
        ItemSimplesInput item, int index, ContextoItemSimples contexto, string baseUrl)
    {
        var collector = new ItemCollectorSimples(index, baseUrl);
        if (item.Numero is null)
            collector.AddErroValidacao(CodigoValidacaoSimples.NUMERO_AUSENTE, "numero",
                "O número do item é obrigatório.");
        if (classificacoes.NaoImplementado(item.CClassTrib, contexto.Data, collector))
            return ComErro(item, collector);

        var (baseCalculo, valorIs, classificacao) = ValidarCampos(item, contexto, collector);
        var (motivo, aliquotas) = contexto.Regime.CalculaTributos
            ? ResolverAtividadeEAliquotas(item, classificacao, contexto, collector)
            : (null, new AliquotasItemSimples(null, null));
        if (collector.HasErros)
            return ComErro(item, collector);

        try
        {
            var resultado = calculoService.CalcularItem(new InsumoCalculoSimples(
                contexto.Regime, classificacao.TipoReceita!, motivo, baseCalculo!.Value, valorIs,
                aliquotas.PIBSSN, aliquotas.PCBSSN, contexto.TpEnteGov, contexto.FatorTransicaoCompraGov));
            return new(item.Numero, resultado.EstadoItem, resultado.MotivoEstado, resultado.TribCalc, null);
        }
        catch (Exception ex)
        {
            logger.LogDebug(ex, "Erro ao processar o item de índice {Indice}", index);
            collector.AddFalhaTecnica(ex);
            return ComErro(item, collector);
        }
    }

    private (BigDecimal? Base, BigDecimal? ValorIs, ClassificacaoItemSimples Classificacao) ValidarCampos(
        ItemSimplesInput item, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var ncm = contexto.PermiteNcmZero && item.Ncm is "00" or "00000000" ? null : item.Ncm;
        var codigos = new NomenclaturaItemSimples(ncm, item.Nbs, contexto.Data);
        // A ordem destas chamadas define a ordem dos erros na resposta.
        var baseCalculo = ValidacaoDecimalSimples.ValidarDecimal(item.BaseCalculo, Base, collector);
        nomenclatura.ValidarEstrutural(codigos, collector);
        var valorIs = ValidacaoDecimalSimples.ValidarDecimal(item.ValorImpostoSeletivo, ImpostoSeletivo, collector);
        var classificacao = classificacoes.Resolver(item.CClassTrib, contexto, collector);
        nomenclatura.ValidarPorClassificacao(codigos, contexto.SiglaDfe, classificacao.Classificacao, collector);
        return (baseCalculo, valorIs, classificacao);
    }

    private (MotivoEstadoSimplesDomain?, AliquotasItemSimples) ResolverAtividadeEAliquotas(ItemSimplesInput item,
        ClassificacaoItemSimples classificacao, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var tipoReceita = classificacao.TipoReceita;
        var atividade = atividades.Resolver(item.CAtivSN, tipoReceita, contexto, collector);
        var exigidas = atividade.Valida && tipoReceita is { ExigeAliquota: true };
        var aliquotas = AliquotasDoItemSimples.Resolver(
            item, exigidas, exigidas && contexto.Regime.GeraIbs == true, collector);
        return (ResolucaoAtividadeItemSimples.MotivoNaoCalculo(atividade, contexto), aliquotas);
    }

    private static ObjetoSimplesDomain ComErro(ItemSimplesInput item, ItemCollectorSimples collector) =>
        new(item.Numero ?? collector.Index + 1, collector.Estado, null, null, collector.Erros);
}
