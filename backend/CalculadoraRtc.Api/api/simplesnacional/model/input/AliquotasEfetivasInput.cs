using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record AliquotasEfetivasInput
{
    public bool? FatorR { get; init; }

    public bool? ImpedimentoSublimite { get; init; }

    public AnexoParUnicoInput? AnexoI { get; init; }

    public AnexoParUnicoInput? AnexoII { get; init; }

    public AnexoComIssInput? AnexoIII { get; init; }

    public AnexoComIssInput? AnexoIV { get; init; }

    public AnexoComIssInput? AnexoV { get; init; }

    public record ParAliquotasInput(
        [property: JsonPropertyName("pCBSSN")] string? PCBSSN,
        [property: JsonPropertyName("pIBSSN")] string? PIBSSN);

    public record AnexoParUnicoInput(
        [property: JsonPropertyName("pCBSSN")] string? PCBSSN,
        [property: JsonPropertyName("pIBSSN")] string? PIBSSN);

    public record AnexoComIssInput(
        [property: JsonPropertyName("pCBSSN")] string? PCBSSN,
        [property: JsonPropertyName("pIBSSN")] string? PIBSSN,
        ParAliquotasInput? SemRedistribuicaoISS);
}
