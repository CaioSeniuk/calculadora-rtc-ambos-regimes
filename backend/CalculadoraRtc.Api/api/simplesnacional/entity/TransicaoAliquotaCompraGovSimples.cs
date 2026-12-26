using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Entity;

public class TransicaoAliquotaCompraGovSimples
{
    public long Id { get; set; }

    public BigDecimal Fator { get; set; }

    public DateOnly InicioVigencia { get; set; }

    public DateOnly? FimVigencia { get; set; }
}
