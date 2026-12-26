using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record ItemSimplesInput
{
    public int? Numero { get; init; }

    [JsonPropertyName("cAtivSN")]
    public string? CAtivSN { get; init; }

    [JsonPropertyName("cClassTrib")]
    public string? CClassTrib { get; init; }

    public string? Nbs { get; init; }

    // Alias do Java (@JsonAlias): só de escrita.
    [JsonPropertyName("NBS")]
    public string? NbsMaiusculo { init => Nbs = value; }

    public string? Ncm { get; init; }

    [JsonPropertyName("NCM")]
    public string? NcmMaiusculo { init => Ncm = value; }

    public string? BaseCalculo { get; init; }

    public string? ValorImpostoSeletivo { get; init; }

    [JsonPropertyName("pIBSSN")]
    public string? PIBSSN { get; init; }

    [JsonPropertyName("pCBSSN")]
    public string? PCBSSN { get; init; }
}
