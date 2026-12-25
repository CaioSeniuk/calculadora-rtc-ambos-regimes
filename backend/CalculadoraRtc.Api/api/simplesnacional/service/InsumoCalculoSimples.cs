using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Insumos de um item, já resolvidos e validados por quem chama o cálculo.</summary>
/// <param name="MotivoNaoCalculo">Motivo do NAO_CALCULADO já resolvido; nulo = item calculável.</param>
/// <param name="PIBSSN">Alíquota efetiva de IBS em pontos percentuais; nula quando dispensada.</param>
/// <param name="TpEnteGov">Ente governamental adquirente (1 = União), da operação inteira.</param>
/// <param name="FatorTransicaoCompraGov">Fração da transição; obrigatória para tpEnteGov 2, 3 e 4.</param>
/// <param name="CasasAliquotaCalculo">Casas do leiaute (NFS-e: 2); nulo mantém a precisão integral.</param>
public record InsumoCalculoSimples(
    RegimeApuracaoSimples Regime,
    TipoReceitaBrutaSimples TipoReceitaBruta,
    MotivoEstadoSimplesDomain? MotivoNaoCalculo,
    BigDecimal BaseCalculo,
    BigDecimal? ValorImpostoSeletivo,
    BigDecimal? PIBSSN,
    BigDecimal? PCBSSN,
    int? TpEnteGov,
    BigDecimal? FatorTransicaoCompraGov,
    int? CasasAliquotaCalculo = null);
