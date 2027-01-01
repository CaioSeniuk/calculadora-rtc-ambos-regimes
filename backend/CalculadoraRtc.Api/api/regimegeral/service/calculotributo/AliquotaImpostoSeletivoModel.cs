using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;

/// <summary>Alíquotas do Imposto Seletivo do item: ad valorem em pontos percentuais e ad rem em reais por unidade.</summary>
public record AliquotaImpostoSeletivoModel(BigDecimal? AdValorem, BigDecimal? AdRem);
