using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Representa o diferimento aplicado à tributação monofásica, com percentuais e valores diferidos de IBS e CBS.</summary>
public record MonofasiaDiferimentoDomain
{
    /// <summary>Percentual do diferimento do imposto monofásico do IBS</summary>
    [JsonPropertyName("pDifIBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PDifIBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor do IBS monofásico diferido</summary>
    [JsonPropertyName("vIBSMonoDif")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSMonoDif { get; init; } = BigDecimal.Zero;

    /// <summary>Percentual do diferimento do imposto monofásico da CBS</summary>
    [JsonPropertyName("pDifCBS")]
    [JsonConverter(typeof(BigDecimalTDec0302_04Serializer))]
    public BigDecimal? PDifCBS { get; init; } = BigDecimal.Zero;

    /// <summary>Valor da CBS monofásica diferida</summary>
    [JsonPropertyName("vCBSMonoDif")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSMonoDif { get; init; } = BigDecimal.Zero;

    // Como no Java: o município é ignorado e, sem o IBS estadual, não há grupo nem com CBS.
    /// <summary>Grupo do item. Exemplo: <c>MonofasiaDiferimentoDomain.Create(cbs, ibsEstadual)</c>.</summary>
    public static MonofasiaDiferimentoDomain? Create(CbsIbsOutput? cbs, CbsIbsOutput? ibsEstadual)
    {
        if (ibsEstadual?.GrupoMonofasia?.TributoDiferido is not { } ibs) return null;

        var grupo = new MonofasiaDiferimentoDomain
        {
            PDifIBS = ibs.PercentualDiferimento,
            VIBSMonoDif = ibs.ValorDiferimento,
        };
        return cbs?.GrupoMonofasia?.TributoDiferido is not { } daCbs ? grupo : grupo with
        {
            PDifCBS = daCbs.PercentualDiferimento,
            VCBSMonoDif = daCbs.ValorDiferimento,
        };
    }
}
