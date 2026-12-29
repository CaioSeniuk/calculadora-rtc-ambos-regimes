using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiSchemas
{
    /// <summary>Tipos dos schemas como trafegam. Exemplo: <c>options.DocumentarSchemas()</c>.</summary>
    public static OpenApiOptions DocumentarSchemas(this OpenApiOptions options) =>
        options.AddSchemaTransformer((schema, contexto, _) =>
        {
            Ajustar(schema, contexto.JsonTypeInfo.Type);
            return Task.CompletedTask;
        });

    private static void Ajustar(OpenApiSchema schema, Type tipo)
    {
        var efetivo = Nullable.GetUnderlyingType(tipo) ?? tipo;
        // com conversor próprio o gerador não sabe que o valor trafega como texto
        if (efetivo == typeof(string) || efetivo == typeof(BigDecimal))
        {
            schema.Type = JsonSchemaType.String;
            schema.Properties = null;
        }
        // os aliases de escrita são aceitos, mas o Java documenta só nbs e ncm
        if (efetivo == typeof(ItemSimplesInput) || efetivo == typeof(ItemSimplesUnificadoInput))
        {
            schema.Properties?.Remove("NBS");
            schema.Properties?.Remove("NCM");
        }
    }
}
