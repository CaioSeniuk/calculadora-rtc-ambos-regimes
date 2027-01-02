using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

/// <summary>Escolhe a alíquota da CBS ou do IBS de um item, em pontos percentuais.</summary>
public class AliquotaCbsIbsService(
    AliquotaPadraoService padrao, AliquotaReferenciaService referencia, AliquotaAdValoremServicoService servicos)
{
    /// <summary>Alíquota que o usuário informou, ou <c>null</c>. Exemplo: <c>Informada(TributoEnum.CBS, item)</c>.</summary>
    public static BigDecimal? Informada(TributoEnum tributo, ItemOperacaoInput item) => tributo switch
    {
        TributoEnum.CBS => item.AliquotasNominais?.Cbs,
        TributoEnum.IBS_ESTADUAL => item.AliquotasNominais?.IbsEstadual,
        TributoEnum.IBS_MUNICIPAL => item.AliquotasNominais?.IbsMunicipal,
        _ => null,
    };

    /// <summary>
    /// Alíquota do banco, conforme o tipo da classificação.
    /// Exemplo: <c>Buscar(TributoEnum.CBS, classificacao, operacao)</c>.
    /// </summary>
    public BigDecimal Buscar(TributoEnum tributo, ClassificacaoCbsIbs classificacao, OperacaoCbsIbs operacao)
    {
        var idTributo = (long)tributo;
        return classificacao.TipoAliquota switch
        {
            "Padrão" => BuscarPadrao(tributo, operacao),
            "Uniforme nacional (referência)" => referencia.Buscar(idTributo, operacao.Data),
            "Uniforme setorial" =>
                servicos.BuscarPorNbs(operacao.Item.Nbs ?? "", idTributo, classificacao.Id, operacao.Data)
                ?? BuscarDaClassificacao(idTributo, classificacao, operacao.Data, "uniforme setorial"),
            "Fixa" => BuscarDaClassificacao(idTributo, classificacao, operacao.Data, "fixa"),
            "Sem alíquota" => BigDecimal.Zero,
            _ => throw new TipoAliquotaDesconhecidoException(
                classificacao.TipoAliquota, classificacao.Codigo, operacao.Item.Cst),
        };
    }

    // A alíquota própria é do ente que cobra o tributo: a do IBS estadual não leva o município, nem o contrário.
    private BigDecimal BuscarPadrao(TributoEnum tributo, OperacaoCbsIbs operacao) => padrao.Buscar(
        (long)tributo,
        tributo == TributoEnum.IBS_ESTADUAL ? operacao.CodigoUf : null,
        tributo == TributoEnum.IBS_MUNICIPAL ? operacao.CodigoMunicipio : null,
        operacao.Data).ValorAplicavel;

    private BigDecimal BuscarDaClassificacao(
        long idTributo, ClassificacaoCbsIbs classificacao, DateOnly data, string tipo) =>
        servicos.BuscarPorClassificacao(idTributo, classificacao.Id, data)
            ?? throw new ErroGenericoValidacaoException($"Alíquota {tipo} não encontrada em {data:yyyy-MM-dd}");
}
