using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record AliquotasEfetivasInput
{
    /// <summary>true = fator "r" igual ou superior a 28% (Anexo III para a atividade 09); false = inferior (Anexo V). Exigido quando algum item tem a atividade 09 (VSN-040)</summary>
    /// <example>false</example>
    public bool? FatorR { get; init; }

    /// <summary>true = impedido de recolher IBS e ISS pelo Simples por exceder o sublimite (o IBS da linha vem nulo e os anexos III a V usam o par sem redistribuição do ISS). Padrão false</summary>
    /// <example>false</example>
    public bool? ImpedimentoSublimite { get; init; }

    /// <summary>Alíquotas do Anexo I</summary>
    public AnexoParUnicoInput? AnexoI { get; init; }

    /// <summary>Alíquotas do Anexo II</summary>
    public AnexoParUnicoInput? AnexoII { get; init; }

    /// <summary>Alíquotas do Anexo III, com o par sem redistribuição do ISS</summary>
    public AnexoComIssInput? AnexoIII { get; init; }

    /// <summary>Alíquotas do Anexo IV, com o par sem redistribuição do ISS</summary>
    public AnexoComIssInput? AnexoIV { get; init; }

    /// <summary>Alíquotas do Anexo V, com o par sem redistribuição do ISS</summary>
    public AnexoComIssInput? AnexoV { get; init; }

    public record ParAliquotasInput(
        string? PCBSSN,
        string? PIBSSN)
    {
        /// <summary>Alíquota efetiva da CBS, em pontos percentuais (texto)</summary>
        /// <example>"2.3591"</example>
        /// <summary>Alíquota efetiva da CBS, em pontos percentuais (texto)</summary>
        /// <example>"2.3591"</example>
        [JsonPropertyName("pCBSSN")]
        public string? PCBSSN { get; init; } = PCBSSN;

        /// <summary>Alíquota efetiva do IBS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0260"</example>
        /// <summary>Alíquota efetiva do IBS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0260"</example>
        [JsonPropertyName("pIBSSN")]
        public string? PIBSSN { get; init; } = PIBSSN;
    }

    public record AnexoParUnicoInput(
        string? PCBSSN,
        string? PIBSSN)
    {
        /// <summary>Alíquota efetiva da CBS, em pontos percentuais (texto)</summary>
        /// <example>"1.1612"</example>
        /// <summary>Alíquota efetiva da CBS, em pontos percentuais (texto)</summary>
        /// <example>"1.1612"</example>
        [JsonPropertyName("pCBSSN")]
        public string? PCBSSN { get; init; } = PCBSSN;

        /// <summary>Alíquota efetiva do IBS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0129"</example>
        /// <summary>Alíquota efetiva do IBS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0129"</example>
        [JsonPropertyName("pIBSSN")]
        public string? PIBSSN { get; init; } = PIBSSN;
    }

    public record AnexoComIssInput(
        string? PCBSSN,
        string? PIBSSN,
        ParAliquotasInput? SemRedistribuicaoISS)
    {
        /// <summary>Alíquota efetiva da CBS com redistribuição do ISS, em pontos percentuais (texto)</summary>
        /// <example>"2.3874"</example>
        /// <summary>Alíquota efetiva da CBS com redistribuição do ISS, em pontos percentuais (texto)</summary>
        /// <example>"2.3874"</example>
        [JsonPropertyName("pCBSSN")]
        public string? PCBSSN { get; init; } = PCBSSN;

        /// <summary>Alíquota efetiva do IBS com redistribuição do ISS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0263"</example>
        /// <summary>Alíquota efetiva do IBS com redistribuição do ISS, em pontos percentuais (texto); nula com impedimento pelo sublimite</summary>
        /// <example>"0.0263"</example>
        [JsonPropertyName("pIBSSN")]
        public string? PIBSSN { get; init; } = PIBSSN;

        /// <summary>Par sem redistribuição do ISS (usado quando o ISS não entra no cálculo do Simples). Ausente: vale o par com redistribuição, com aviso (os dois coincidem quando o ISS não passa do teto)</summary>
        /// <summary>Par sem redistribuição do ISS (usado quando o ISS não entra no cálculo do Simples). Ausente: vale o par com redistribuição, com aviso (os dois coincidem quando o ISS não passa do teto)</summary>
        public ParAliquotasInput? SemRedistribuicaoISS { get; init; } = SemRedistribuicaoISS;
    }
}
