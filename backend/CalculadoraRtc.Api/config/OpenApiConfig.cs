using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiConfig
{
    /// <summary>Documento OpenAPI fiel ao JSON trafegado. Exemplo: <c>services.AddOpenApiDaCalculadora()</c>.</summary>
    public static IServiceCollection AddOpenApiDaCalculadora(this IServiceCollection services) =>
        services.AddOpenApi(options => options.AddSchemaTransformer((schema, contexto, _) =>
        {
            Ajustar(schema, contexto.JsonTypeInfo.Type);
            return Task.CompletedTask;
        }));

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
        if (efetivo == typeof(ItemSimplesInput))
        {
            schema.Properties?.Remove("NBS");
            schema.Properties?.Remove("NCM");
        }
    }
}
