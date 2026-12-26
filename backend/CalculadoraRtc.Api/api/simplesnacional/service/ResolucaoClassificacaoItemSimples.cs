using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record ClassificacaoItemSimples(
    ClassificacaoTributariaSimples? Classificacao, TipoReceitaBrutaSimples? TipoReceita);

/// <summary>Resolve o cClassTrib do item e, por ele, o efeito do tipo de receita bruta.</summary>
public class ResolucaoClassificacaoItemSimples(
    IClassificacaoItemSimples classificacoes, IParametroReceitaBruta parametros)
{
    private const string Campo = "cClassTrib";

    public bool NaoImplementado(string? cClassTrib, DateOnly data, ItemCollectorSimples collector)
    {
        if (TextoEntradaSimples.EmBranco(cClassTrib))
            return false;
        var codigo = TextoEntradaSimples.Aparar(cClassTrib);
        if (classificacoes.ContarTratamentosNaoImplementados(codigo, data) == 0)
            return false;
        collector.AddNaoImplementado(CodigoValidacaoSimples.CCLASSTRIB_NAO_IMPLEMENTADO, Campo,
            $"A classificação tributária '{codigo}' ainda não possui tratamento implementado no " +
            $"cálculo do Simples Nacional na data '{data:yyyy-MM-dd}'. Essa funcionalidade está prevista no " +
            "roadmap e será disponibilizada em versão futura.");
        return true;
    }

    public ClassificacaoItemSimples Resolver(
        string? cClassTrib, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        if (TextoEntradaSimples.EmBranco(cClassTrib))
        {
            collector.AddErroValidacao(CodigoValidacaoSimples.CCLASSTRIB_AUSENTE, Campo,
                "O código de classificação tributária (cClassTrib) é obrigatório e não foi informado.");
            return new(null, null);
        }

        var codigo = TextoEntradaSimples.Aparar(cClassTrib);
        var classificacao = BuscarAdmissivel(codigo, contexto, collector);
        if (classificacao is null)
            return new(null, null);
        return new(classificacao, BuscarTipoReceita(classificacao.TpRBSN, contexto, collector));
    }

    private ClassificacaoTributariaSimples? BuscarAdmissivel(
        string codigo, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var classificacao = classificacoes.BuscarVigentes(codigo, contexto.Data).FirstOrDefault();
        if (classificacao is null)
            collector.AddErroValidacao(CodigoValidacaoSimples.CCLASSTRIB_DESCONHECIDO, Campo,
                $"O cClassTrib '{codigo}' não existe ou não está vigente na data '{contexto.Data:yyyy-MM-dd}': " +
                "o tpRBSN não pôde ser determinado.");
        else if (classificacoes.ContarVinculosComTpDoc(codigo, contexto.TpDoc, contexto.Data) == 0)
            collector.AddErroValidacao(CodigoValidacaoSimples.CCLASSTRIB_INCOMPATIVEL_TPDOC, Campo,
                $"O cClassTrib '{codigo}' não é admissível para o tipo de documento fiscal {contexto.TpDoc}.");
        else
            return classificacao;
        return null;
    }

    private TipoReceitaBrutaSimples? BuscarTipoReceita(
        int tpRBSN, ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        var data = contexto.Data;
        var tipoReceita = contexto.VocabularioTipoReceita is { } vocabulario
            ? parametros.BuscarTipoReceitaBruta(tpRBSN, vocabulario, data)
            : parametros.BuscarTipoReceitaBruta(tpRBSN, data);
        if (tipoReceita is null)
            collector.AddErroValidacao(CodigoValidacaoSimples.PARAMETRIZACAO_INDISPONIVEL, Campo,
                "Não há parametrização de efeito vigente para o tipo de receita bruta " +
                $"tpRBSN={tpRBSN} na data '{data:yyyy-MM-dd}'.");
        return tipoReceita;
    }
}
