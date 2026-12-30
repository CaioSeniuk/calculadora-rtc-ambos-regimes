using System.Globalization;
using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;

namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;

public record FiltroAtividades(
    DateOnly Data, IReadOnlyCollection<string>? Anexos = null, string? TpDoc = null, string? CClassTrib = null);

public class AtividadeSimplesService(
    IAtividadeSimplesRepository atividades,
    IClassificacaoVigenteSimples classificacoes,
    IParametroReceitaBruta parametros)
{
    /// <summary>Catálogo vigente na data. Exemplo: <c>Listar(new FiltroAtividades(data, TpDoc: "55"))</c>.</summary>
    public List<AtividadeSimplesDomain> Listar(FiltroAtividades filtro)
    {
        var tpDoc = ValidarTpDoc(filtro.TpDoc);
        var vedadoNaoTributavel = ResolverVedadoNaoTributavel(filtro.CClassTrib, filtro.Data);
        var tpDocs = atividades.BuscarVinculosTpDocVigentes(filtro.Data)
            .OrderBy(vinculo => vinculo.TpDoc)
            .ToLookup(vinculo => vinculo.AtividadeId, vinculo => vinculo.TpDoc.ToString(CultureInfo.InvariantCulture));
        return atividades.BuscarVigentes(filtro.Data)
            .Select(atividade => Montar(
                atividade, filtro.Anexos, tpDocs[atividade.Id].ToList(), tpDoc, vedadoNaoTributavel))
            .ToList();
    }

    /// <summary>Uma atividade pelo cAtivSN. Exemplo: <c>BuscarPorCodigo("09", filtro)</c>.</summary>
    public AtividadeSimplesDomain? BuscarPorCodigo(string codigo, FiltroAtividades filtro) =>
        Listar(filtro).FirstOrDefault(atividade => atividade.Codigo == codigo);

    private string? ValidarTpDoc(string? tpDoc)
    {
        if (string.IsNullOrWhiteSpace(tpDoc))
            return null;
        var informado = tpDoc.Trim();
        if (!int.TryParse(informado, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var tipo))
            throw new ResponseStatusException(
                $"Tipo de documento fiscal inválido: '{informado}'. " +
                "Informe o valor numérico da coluna TPDF_TIPO da TIPO_DFE (ex.: 55, 65, 91).");
        if (tipo < 0 || atividades.ContarTiposDfePorTipo(tipo) == 0)
            throw new ResponseStatusException(
                $"Tipo de documento fiscal desconhecido: '{informado}'. " +
                "Não há linha na TIPO_DFE com TPDF_TIPO correspondente.");
        return tipo.ToString(CultureInfo.InvariantCulture);
    }

    private bool? ResolverVedadoNaoTributavel(string? cClassTrib, DateOnly data)
    {
        if (string.IsNullOrWhiteSpace(cClassTrib))
            return null;
        var codigo = cClassTrib.Trim();
        var vigentes = classificacoes.BuscarVigentes(codigo, data);
        if (vigentes.Count == 0)
            throw new ResponseStatusException(
                $"Código de classificação tributária desconhecido ou fora de vigência: '{codigo}'. " +
                "Informe um cClassTrib do grupo da CBS vigente na data de referência.");
        var tpRBSN = vigentes[0].TpRBSN;
        return parametros.BuscarTipoReceitaBruta(tpRBSN, data)?.VedadoNaoTributavel
            ?? throw new ResponseStatusException(
                $"Não há parametrização de efeito vigente para o tipo de receita bruta tpRBSN={tpRBSN} " +
                $"do cClassTrib '{codigo}' na data de referência.");
    }

    private static AtividadeSimplesDomain Montar(
        AtividadeSimplesNacional atividade, IReadOnlyCollection<string>? anexos,
        List<string> tpDocsAdmissiveis, string? tpDoc, bool? vedadoNaoTributavel)
    {
        var derivacao = DerivacaoAnexosSimples.Derivar(atividade.AnexoSemFatorR, atividade.AnexoComFatorR, anexos);
        bool? admissivel = tpDoc is null ? null : tpDocsAdmissiveis.Contains(tpDoc);
        bool? compativel = vedadoNaoTributavel is null ? null : !(vedadoNaoTributavel.Value && atividade.NaoTributavel);
        return new AtividadeSimplesDomain(
            atividade.CAtivSN, atividade.Ordem, atividade.Descricao,
            atividade.AnexoSemFatorR, atividade.AnexoComFatorR, atividade.AnexoComFatorR is not null,
            atividade.Rotulo, atividade.RotuloCurto,
            derivacao.Disponivel && admissivel != false && compativel != false,
            derivacao.AnexosFaltantes, derivacao.ModoFatorR, tpDocsAdmissiveis, admissivel, compativel);
    }
}
