using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Campos do item comuns ao contrato clássico e ao não assistido.</summary>
public record EntradaItemSimples(int? Numero, string? CAtivSN, string? CClassTrib, string? BaseCalculo,
    string? ValorImpostoSeletivo, string? Ncm, string? Nbs);

public record DadosAliquotasItem(AtividadeItemSimples Atividade, bool CbsExigida, bool IbsExigida);

public record AliquotasItemSimples(BigDecimal? PIBSSN, BigDecimal? PCBSSN, bool NaoCalcular = false,
    ResolucaoAliquotaItemDomain? Resolucao = null);

/// <summary>De onde vêm as alíquotas do item: dele mesmo (clássico) ou da linha do contribuinte.</summary>
public interface IResolvedorAliquotasItem
{
    AliquotasItemSimples Resolver(DadosAliquotasItem dados, ItemCollectorSimples collector);

    ResolucaoAliquotaItemDomain? NaoAvaliado() => null;
}

public record ItemProcessadoSimples(ObjetoSimplesDomain Objeto, ResolucaoAliquotaItemDomain? Resolucao);
