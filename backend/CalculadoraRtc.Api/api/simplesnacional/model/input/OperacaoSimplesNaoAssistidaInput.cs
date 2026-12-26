using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Input;

public record OperacaoSimplesNaoAssistidaInput
{
    public string? Id { get; init; }

    public string? Versao { get; init; }

    public string? Data { get; init; }

    public string? TpDoc { get; init; }

    [JsonPropertyName("CRT")]
    public string? CRT { get; init; }

    public string? TpRegimeIBSCBS { get; init; }

    public string? OpSimpNac { get; init; }

    public string? RegApIBSCBSSN { get; init; }

    public string? RegApTribSN { get; init; }

    public string? TpEnteGov { get; init; }

    public AliquotasEfetivasInput? AliquotasEfetivas { get; init; }

    public List<ItemSimplesUnificadoInput>? Itens { get; init; }
}
