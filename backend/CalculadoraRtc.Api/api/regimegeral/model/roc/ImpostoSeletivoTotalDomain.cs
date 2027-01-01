using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Consolida o valor total do Imposto Seletivo apurado no ROC.</summary>
public record ImpostoSeletivoTotalDomain
{
    /// <summary>Total do imposto seletivo</summary>
    [JsonPropertyName("vIS")]
    [JsonConverter(typeof(BigDecimalTDec1302Serializer))]
    public BigDecimal? VIS { get; init; } = BigDecimal.Zero;

    /// <summary>Nulo quando nenhum item tem o imposto. Exemplo: <c>ImpostoSeletivoTotalDomain.Create(objetos)</c>.</summary>
    public static ImpostoSeletivoTotalDomain? Create(IReadOnlyList<ObjetoDomain> objetos) =>
        objetos.All(objeto => objeto.TribCalc?.IS is null)
            ? null
            : new() { VIS = objetos.Somar(objeto => objeto.TribCalc?.IS?.VIS) };
}
