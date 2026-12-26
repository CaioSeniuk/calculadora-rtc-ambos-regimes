using System.Text.Json.Serialization;
using CalculadoraRtc.Api.AliquotaSimples.Model;
using CalculadoraRtc.Api.AliquotaSimples.Serializer;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ResolucaoAliquotaItemDomain
{
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int? Numero { get; init; }

    [JsonPropertyName("cAtivSN")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? CAtivSN { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? AnexoAplicado { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public TipoAliquotaSimplesEnum? TipoAliquota { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public RegraAliquotaSimplesEnum? RegraAliquota { get; init; }

    [JsonPropertyName("pIBSSN")]
    [JsonConverter(typeof(BigDecimalTextoIntegralSerializer))]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public BigDecimal? PIBSSN { get; init; }

    [JsonPropertyName("pCBSSN")]
    [JsonConverter(typeof(BigDecimalTextoIntegralSerializer))]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public BigDecimal? PCBSSN { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public MotivoResolucaoAliquota? Motivo { get; init; }

    public IReadOnlyList<string> Avisos { get; init => field = [.. value ?? []]; } = [];
}
