using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record TotalSimplesDomain
{
    /// <summary>Soma de vRBSNitem dos itens CALCULADO e NAO_CALCULADO (NT 2026.005)</summary>
    [JsonPropertyName("vRBSNtot")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VRBSNtot { get; init; }

    /// <summary>Soma de vBC (base de cálculo de IBS/CBS) dos itens CALCULADO. Itens NAO_CALCULADO não têm vBC e ficam fora desta soma; suprimido quando nenhum item o tem</summary>
    [JsonPropertyName("vBC")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VBC { get; init; }

    /// <summary>Soma de vIBSSN dos itens calculados. Suprimido quando nenhum item gera IBS (CRT=2)</summary>
    [JsonPropertyName("vIBSSNtot")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSSNtot { get; init; }

    /// <summary>Soma de vIBSPendSusp dos itens calculados. Suprimido quando nenhum item gera IBS (CRT=2)</summary>
    [JsonPropertyName("vIBSSNtotPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIBSSNtotPendSusp { get; init; }

    /// <summary>Soma de vCBSSN dos itens calculados</summary>
    [JsonPropertyName("vCBSSNtot")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSSNtot { get; init; }

    /// <summary>Soma de vCBSPendSusp dos itens calculados</summary>
    [JsonPropertyName("vCBSSNtotPendSusp")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VCBSSNtotPendSusp { get; init; }

    /// <summary>Soma de IS.valor dos itens calculados (conveniência do projeto: o IS não integra o evento da NT)</summary>
    [JsonPropertyName("totalIs")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? TotalIs { get; init; }

    /// <summary>vIBSSNtot + vCBSSNtot + totalIs (somente os valores devidos)</summary>
    [JsonPropertyName("totalTributos")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? TotalTributos { get; init; }

    /// <summary>
    /// Totais dos itens com tribCalc; nulo se nenhum tiver. Exemplo: <c>TotalSimplesDomain.Totalizar(objetos)</c>.
    /// </summary>
    public static TotalSimplesDomain? Totalizar(IEnumerable<ObjetoSimplesDomain> objetos)
    {
        var tributos = objetos.Select(o => o.TribCalc).OfType<TributosSimplesDomain>().ToList();
        return tributos.Count == 0 ? null : Somar(tributos);
    }

    private static TotalSimplesDomain Somar(List<TributosSimplesDomain> tributos)
    {
        BigDecimal? Soma(Func<TributosSimplesDomain, BigDecimal?> campo) => SomarPresentes(tributos.Select(campo));
        var vIbs = Soma(t => t.VIBSSN);
        var vCbs = Soma(t => t.VCBSSN);
        var totalIs = Soma(t => t.IS?.Valor);
        return new TotalSimplesDomain
        {
            VRBSNtot = Soma(t => t.VRBSNitem),
            VBC = Soma(t => t.VBC),
            VIBSSNtot = vIbs,
            VIBSSNtotPendSusp = Soma(t => t.VIBSPendSusp),
            VCBSSNtot = vCbs,
            VCBSSNtotPendSusp = Soma(t => t.VCBSPendSusp),
            TotalIs = totalIs,
            TotalTributos = SomarPresentes([vIbs, vCbs, totalIs]),
        };
    }

    // Sem nenhum valor o total é omitido, não zero.
    private static BigDecimal? SomarPresentes(IEnumerable<BigDecimal?> valores)
    {
        var presentes = valores.OfType<BigDecimal>().ToList();
        return presentes.Count == 0 ? null : ArredondamentoUtils.Totalizar(presentes);
    }
}
