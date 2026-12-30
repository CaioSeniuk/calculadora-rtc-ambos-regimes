using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Contém os valores dos componentes que compõem a base de cálculo. Tipo compartilhado entre o endpoint unificado e o grupo de componentes do item. Campos ausentes (null) são tratados como zero no cálculo.</summary>
public record ComponentesBaseCalculoInput
{
    /// <summary>Valor dos produtos/serviços</summary>
    /// <example>"1000.00"</example>
    [JsonPropertyName("vProd")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VProd { get; init; }

    /// <summary>Valor do frete</summary>
    /// <example>"50.00"</example>
    [JsonPropertyName("vFrete")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VFrete { get; init; }

    /// <summary>Valor do seguro</summary>
    /// <example>"20.00"</example>
    [JsonPropertyName("vSeg")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VSeg { get; init; }

    /// <summary>Outras despesas acessórias</summary>
    /// <example>"10.00"</example>
    [JsonPropertyName("vOutro")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VOutro { get; init; }

    /// <summary>Imposto de importação</summary>
    /// <example>"150.00"</example>
    [JsonPropertyName("vII")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VII { get; init; }

    /// <summary>Imposto Seletivo</summary>
    /// <example>"30.00"</example>
    [JsonPropertyName("vIS")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VIS { get; init; }

    /// <summary>Desconto incondicional</summary>
    /// <example>"50.00"</example>
    [JsonPropertyName("vDesc")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VDesc { get; init; }

    /// <summary>PIS (vigente 2026)</summary>
    /// <example>"9.25"</example>
    [JsonPropertyName("vPIS")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VPIS { get; init; }

    /// <summary>COFINS (vigente 2026)</summary>
    /// <example>"46.25"</example>
    [JsonPropertyName("vCOFINS")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VCOFINS { get; init; }

    /// <summary>ICMS (vigente 2026-2032)</summary>
    /// <example>"180.00"</example>
    [JsonPropertyName("vICMS")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VICMS { get; init; }

    /// <summary>ICMS UF Destino (vigente 2026-2032)</summary>
    /// <example>"20.00"</example>
    [JsonPropertyName("vICMSUFDest")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VICMSUFDest { get; init; }

    /// <summary>FCP (vigente 2026-2032)</summary>
    /// <example>"10.00"</example>
    [JsonPropertyName("vFCP")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VFCP { get; init; }

    /// <summary>FCP UF Destino (vigente 2026-2032)</summary>
    /// <example>"5.00"</example>
    [JsonPropertyName("vFCPUFDest")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VFCPUFDest { get; init; }

    /// <summary>ICMS Monofásico (vigente 2026-2032)</summary>
    /// <example>"100.00"</example>
    [JsonPropertyName("vICMSMono")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VICMSMono { get; init; }

    /// <summary>ISSQN (vigente 2026-2032, apenas serviço)</summary>
    /// <example>"30.00"</example>
    [JsonPropertyName("vISSQN")]
    [LimiteDecimal(NaoNegativo = true)]
    public BigDecimal? VISSQN { get; init; }

    /// <summary>Se ao menos um componente veio. Exemplo: <c>item.GComponentesBC.PossuiComponentes()</c>.</summary>
    public bool PossuiComponentes() => this != new ComponentesBaseCalculoInput();
}
