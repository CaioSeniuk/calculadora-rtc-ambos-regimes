using System.Text.Json.Serialization;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record OperacaoSimplesDomain
{
    public string? Data { get; init; }

    public string? TpDoc { get; init; }

    [JsonPropertyName("CRT")]
    public string? CRT { get; init; }

    public string? TpRegimeIBSCBS { get; init; }

    public string? OpSimpNac { get; init; }

    public string? RegApIBSCBSSN { get; init; }

    public string? RegApTribSN { get; init; }

    public string? TpEnteGov { get; init; }

    public CodigoRegimeApuracaoSimplesEnum? RegimeApuracao { get; init; }
}
