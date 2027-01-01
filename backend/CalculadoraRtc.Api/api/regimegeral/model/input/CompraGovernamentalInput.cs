using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.Shared.Serializer;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Input;

/// <summary>Entrada que encapsula os dados de compra governamental usados nas regras tributárias da operação. Informa o tipo de ente público envolvido e o tipo de operação governamental para permitir a aplicação dos redutores e tratamentos específicos do poder público.</summary>
public record CompraGovernamentalInput
{
    [JsonPropertyName("tpEnteGov")]
    [JsonConverter(typeof(CodigoEnumConverter<TipoEnteGovernamental>))]
    [Required]
    public TipoEnteGovernamental? TpEnteGov { get; init; }

    [JsonPropertyName("tpOperGov")]
    [JsonConverter(typeof(CodigoEnumConverter<TipoOperacaoGovernamental>))]
    public TipoOperacaoGovernamental? TpOperGov { get; init; }
}
