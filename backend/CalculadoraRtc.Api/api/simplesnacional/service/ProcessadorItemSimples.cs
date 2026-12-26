using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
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

    /// <summary>Item do contrato clássico. Exemplo: <c>Processar(item, 0, contexto, baseUrl)</c>.</summary>
    public ObjetoSimplesDomain Processar(ItemSimplesInput item, int index, ContextoItemSimples contexto, string baseUrl) =>
        Processar(new EntradaItemSimples(item.Numero, item.CAtivSN, item.CClassTrib, item.BaseCalculo,
                item.ValorImpostoSeletivo, item.Ncm, item.Nbs),
            new AliquotasDoItemSimples(item.PCBSSN, item.PIBSSN), index, contexto, baseUrl).Objeto;

    /// <summary>Exemplo: <c>Processar(entrada, resolvedor, 0, contexto, baseUrl)</c>.</summary>
    public ItemProcessadoSimples Processar(EntradaItemSimples item, IResolvedorAliquotasItem resolvedor, int index,
        ContextoItemSimples contexto, string baseUrl)
    {
        var collector = new ItemCollectorSimples(index, baseUrl);
        if (item.Numero is null)
            collector.AddErroValidacao(CodigoValidacaoSimples.NUMERO_AUSENTE, "numero",
                "O número do item é obrigatório.");
        return classificacoes.NaoImplementado(item.CClassTrib, contexto.Data, collector)
            ? new(ComErro(item, collector), resolvedor.NaoAvaliado())
            : Avaliar(item, resolvedor, contexto, collector);
    }

    private ItemProcessadoSimples Avaliar(EntradaItemSimples item, IResolvedorAliquotasItem resolvedor,
        ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var (baseCalculo, valorIs, classificacao) = ValidarCampos(item, contexto, collector);
        var (motivo, aliquotas) = contexto.Regime.CalculaTributos
            ? ResolverAtividadeEAliquotas(item, resolvedor, classificacao, contexto, collector)
            : (null, new AliquotasItemSimples(null, null));
        var objeto = collector.HasErros
            ? ComErro(item, collector)
            : Calcular(item, new(baseCalculo, valorIs, classificacao), motivo, aliquotas, contexto, collector);
        return new(objeto, aliquotas.Resolucao);
    }

    private sealed record ValoresItem(BigDecimal? Base, BigDecimal? ValorIs, ClassificacaoItemSimples Classificacao);

    private ObjetoSimplesDomain Calcular(EntradaItemSimples item, ValoresItem valores, MotivoEstadoSimplesDomain? motivo,
        AliquotasItemSimples aliquotas, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        try
        {
            var resultado = calculoService.CalcularItem(new InsumoCalculoSimples(contexto.Regime,
                valores.Classificacao.TipoReceita!, motivo, valores.Base!.Value, valores.ValorIs, aliquotas.PIBSSN,
                aliquotas.PCBSSN, contexto.TpEnteGov, contexto.FatorTransicaoCompraGov, contexto.CasasAliquotaCalculo));
            return new(item.Numero, resultado.EstadoItem, resultado.MotivoEstado, resultado.TribCalc, null);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar o item de índice {Indice}", collector.Index);
            collector.AddFalhaTecnica(ex);
            return ComErro(item, collector);
        }
    }

    private (BigDecimal? Base, BigDecimal? ValorIs, ClassificacaoItemSimples Classificacao) ValidarCampos(
        EntradaItemSimples item, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var ncm = contexto.PermiteNcmZero && item.Ncm is "00" or "00000000" ? null : item.Ncm;
        var codigos = new NomenclaturaItemSimples(ncm, item.Nbs, contexto.Data);
        // A ordem destas chamadas define a ordem dos erros na resposta.
        var baseCalculo = ValidacaoDecimalSimples.ValidarDecimal(item.BaseCalculo, Base, collector);
        nomenclatura.ValidarEstrutural(codigos, collector);
        var valorIs = ValidarImpostoSeletivo(item.ValorImpostoSeletivo, contexto, collector);
        var classificacao = classificacoes.Resolver(item.CClassTrib, contexto, collector);
        nomenclatura.ValidarPorClassificacao(codigos, contexto.SiglaDfe, classificacao.Classificacao, collector);
        return (baseCalculo, valorIs, classificacao);
    }

    private static BigDecimal? ValidarImpostoSeletivo(
        string? valor, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        if (contexto.AdmiteImpostoSeletivo)
            return ValidacaoDecimalSimples.ValidarDecimal(valor, ImpostoSeletivo, collector);
        ValidacaoDecimalSimples.ValidarImpostoSeletivoNaoAdmitido(valor, collector);
        return null;
    }

    private (MotivoEstadoSimplesDomain?, AliquotasItemSimples) ResolverAtividadeEAliquotas(EntradaItemSimples item,
        IResolvedorAliquotasItem resolvedor, ClassificacaoItemSimples classificacao, ContextoItemSimples contexto,
        ItemCollectorSimples collector)
    {
        var tipoReceita = classificacao.TipoReceita;
        var atividade = atividades.Resolver(item.CAtivSN, tipoReceita, contexto, collector);
        var exigidas = atividade.Valida && tipoReceita is { ExigeAliquota: true };
        var aliquotas = resolvedor.Resolver(
            new DadosAliquotasItem(atividade, exigidas, exigidas && contexto.Regime.GeraIbs == true), collector);
        var motivo = ResolucaoAtividadeItemSimples.MotivoNaoCalculo(atividade, contexto);
        if (motivo is null && aliquotas.NaoCalcular)
            motivo = MotivoNaoCalculoSimplesEnum.ANEXO_SEM_ALIQUOTA_CBS.Motivo(
                aliquotas.Resolucao?.AnexoAplicado ?? "aplicado");
        return (motivo, aliquotas);
    }

    private static ObjetoSimplesDomain ComErro(EntradaItemSimples item, ItemCollectorSimples collector) =>
        new(item.Numero ?? collector.Index + 1, collector.Estado, null, null, collector.Erros);
}
