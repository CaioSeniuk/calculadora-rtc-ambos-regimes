using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record AtividadeItemSimples(string? CAtivSN, AtividadeSimplesNacional? Atividade, bool Admissivel)
{
    public bool Valida => Atividade is not null && Admissivel;
}

/// <summary>Resolve o cAtivSN do item; atividade não resolvida não é erro, só impede o cálculo.</summary>
public class ResolucaoAtividadeItemSimples(IAtividadeCalculoSimples atividades)
{
    public AtividadeItemSimples Resolver(string? cAtivSN, TipoReceitaBrutaSimples? tipoReceita,
        ContextoItemSimples contexto, ItemCollectorSimples collector)
    {
        if (Normalizar(cAtivSN, contexto.NormalizarCAtivSN) is not { } codigo)
            return new(null, null, false);
        var atividade = atividades.BuscarVigentesPorCAtivSN(codigo, contexto.Data).FirstOrDefault();
        if (atividade is null)
            return new(codigo, null, false);
        if (atividades.ContarVinculosComTpDoc(atividade.Id, contexto.TpDoc, contexto.Data) == 0)
            return new(codigo, atividade, false);

        if (atividade.NaoTributavel && tipoReceita is { VedadoNaoTributavel: true })
            collector.AddErroValidacao(CodigoValidacaoSimples.CATIVSN_INCOMPATIVEL_CCLASSTRIB, "cAtivSN",
                $"O código de atividade '{codigo}' (Operações não Tributáveis) é incompatível com " +
                $"cClassTrib de tpRBSN={tipoReceita.Codigo}.");
        return new(codigo, atividade, true);
    }

    /// <summary>Exemplo: <c>Normalizar(" 7 ", true)</c> é "07"; em branco é nulo.</summary>
    public static string? Normalizar(string? cAtivSN, bool completarZero)
    {
        if (TextoEntradaSimples.EmBranco(cAtivSN))
            return null;
        var codigo = TextoEntradaSimples.Aparar(cAtivSN);
        return completarZero && codigo is [>= '0' and <= '9'] ? "0" + codigo : codigo;
    }

    public static MotivoEstadoSimplesDomain? MotivoNaoCalculo(
        AtividadeItemSimples atividade, ContextoItemSimples contexto) => atividade switch
        {
            { CAtivSN: null } => MotivoNaoCalculoSimplesEnum.CATIVSN_AUSENTE.Motivo(),
            { Atividade: null } => MotivoNaoCalculoSimplesEnum.CATIVSN_DESCONHECIDO.Motivo(atividade.CAtivSN),
            { Admissivel: false } => MotivoNaoCalculoSimplesEnum.CATIVSN_INADMISSIVEL_NO_DOCUMENTO.Motivo(
                atividade.CAtivSN, contexto.SiglaDfe ?? "informado", contexto.TpDoc),
            _ => null,
        };
}
