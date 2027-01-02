using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

/// <summary>Resolve a alíquota do Imposto Seletivo de um item e exige o grupo quando há incidência.</summary>
// No Java, estes métodos são privados do ProcessamentoItemService. Resolver e Validar ficam separados porque,
// entre um e outro, ele recusa os tipos de documento que não admitem o imposto.
public class AliquotaImpostoSeletivoService(
    AliquotaAdValoremRepository adValorem, AliquotaAdRemRepository adRem, AliquotaAdValoremServicoService servicos)
{
    private const long IdTributo = (long)TributoEnum.IS;
    private const int PrimeiroAnoDeIncidencia = 2027;

    /// <summary>
    /// A alíquota informada prevalece sobre a do banco; <c>null</c> quando nenhuma tem valor.
    /// Exemplo: <c>Resolver(item, new DateOnly(2027, 1, 1))</c>.
    /// </summary>
    public AliquotaImpostoSeletivoModel? Resolver(ItemOperacaoInput item, DateOnly data)
    {
        // Sem o grupo impostoSeletivo, as alíquotas informadas são ignoradas.
        var informadas = item.ImpostoSeletivo is null ? null : item.AliquotasNominais?.ImpostoSeletivo;
        if (informadas?.AdRem is not null && string.IsNullOrWhiteSpace(item.ImpostoSeletivo?.Unidade))
            throw new ErroGenericoValidacaoException(
                "A unidade de medida do Imposto Seletivo deve ser informada quando a alíquota ad rem é informada pelo usuário");

        var valorem = informadas?.AdValorem ?? BuscarAdValorem(item, data);
        var rem = informadas?.AdRem ?? (TemNcmCompleto(item) ? adRem.BuscarPorNcm(item.Ncm!, IdTributo, data)?.Valor : null);
        return valorem is null && rem is null ? null : new(valorem, rem);
    }

    /// <summary>
    /// Confere se o item traz o que a alíquota resolvida exige. Exemplo: <c>Validar(item, Resolver(item, data), data)</c>.
    /// </summary>
    public void Validar(ItemOperacaoInput item, AliquotaImpostoSeletivoModel? aliquota, DateOnly data)
    {
        // A linha no banco já indica incidência, mesmo que a lei ainda não tenha definido o valor.
        if (aliquota is null && (data.Year < PrimeiroAnoDeIncidencia || !TemIncidencia(item, data)))
            return;

        var (nomenclatura, codigo) = string.IsNullOrWhiteSpace(item.Ncm) ? ("NBS", item.Nbs) : ("NCM", item.Ncm);
        if (item.ImpostoSeletivo is null)
            throw new ImpostoSeletivoNaoInformadoException(nomenclatura, codigo, data);
        if (aliquota is null)
            throw new AliquotaImpostoSeletivoNaoInformadaException(nomenclatura, codigo, data);
        ValidarQuantidadeEUnidade(item, aliquota);
    }

    /// <summary>
    /// A alíquota ad rem exige quantidade e unidade no grupo. Exemplo: <c>ValidarQuantidadeEUnidade(item, aliquota)</c>.
    /// </summary>
    // A unidade não é comparada com a cadastrada para o NCM: o Java só exige que ela venha preenchida.
    public static void ValidarQuantidadeEUnidade(ItemOperacaoInput item, AliquotaImpostoSeletivoModel aliquota)
    {
        if (aliquota.AdRem is not null && item.ImpostoSeletivo is { } grupo)
        {
            if (grupo.Quantidade is null)
                throw new ErroGenericoValidacaoException("A quantidade do Imposto Seletivo deve ser informada para alíquota ad rem");
            if (!Positiva(grupo.Quantidade))
                throw new ErroGenericoValidacaoException("A quantidade do Imposto Seletivo deve ser maior do que zero para alíquota ad rem");
            if (grupo.Unidade is null)
                throw new ErroGenericoValidacaoException("A unidade de medida do Imposto Seletivo deve ser informada para alíquota ad rem");
        }
        if (item.Quantidade is not null && !Positiva(item.Quantidade))
            throw new ErroGenericoValidacaoException("A quantidade do item deve ser maior do que zero");
    }

    private static bool Positiva(BigDecimal? quantidade) => quantidade?.CompareTo(BigDecimal.Zero) > 0;

    private BigDecimal? BuscarAdValorem(ItemOperacaoInput item, DateOnly data)
    {
        if (TemNcmCompleto(item))
            return adValorem.BuscarPorNcm(item.Ncm!, IdTributo, data)?.Valor;
        return TemNbsCompleto(item) ? servicos.BuscarPorNbs(item.Nbs!, IdTributo, null, data) : null;
    }

    private bool TemIncidencia(ItemOperacaoInput item, DateOnly data)
    {
        if (TemNcmCompleto(item))
            return adValorem.BuscarPorNcm(item.Ncm!, IdTributo, data) is not null
                || adRem.BuscarPorNcm(item.Ncm!, IdTributo, data) is not null;
        return TemNbsCompleto(item) && servicos.ExisteNbs(item.Nbs!, IdTributo, data);
    }

    private static bool TemNcmCompleto(ItemOperacaoInput item) => item.Ncm?.Length == 8 && !string.IsNullOrWhiteSpace(item.Ncm);

    private static bool TemNbsCompleto(ItemOperacaoInput item) => item.Nbs?.Length == 9 && !string.IsNullOrWhiteSpace(item.Nbs);
}
