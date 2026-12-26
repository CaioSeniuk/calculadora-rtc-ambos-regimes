using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiConfig
{
    /// <summary>Documento OpenAPI fiel ao JSON trafegado. Exemplo: <c>services.AddOpenApiDaCalculadora()</c>.</summary>
    public static IServiceCollection AddOpenApiDaCalculadora(this IServiceCollection services) =>
        services.AddOpenApi(options => options
            .AddDocumentTransformer((documento, _, _) =>
            {
                PrefixarServidores(documento);
                return Task.CompletedTask;
            })
            .AddOperationTransformer((operacao, contexto, _) =>
            {
                MarcarObsoleta(operacao, contexto);
                return Task.CompletedTask;
            })
            .AddSchemaTransformer((schema, contexto, _) =>
            {
                Ajustar(schema, contexto.JsonTypeInfo.Type);
                return Task.CompletedTask;
            }));

    // O gerador do .NET não leva o [Obsolete] ao documento.
    private static void MarcarObsoleta(OpenApiOperation operacao, OpenApiOperationTransformerContext contexto)
    {
        if (contexto.Description.ActionDescriptor.EndpointMetadata.OfType<ObsoleteAttribute>().Any())
            operacao.Deprecated = true;
    }

    // O ApiExplorer ignora o MapGroup("/api") dos controllers: sem isto o cliente gerado leva 404.
    private static void PrefixarServidores(OpenApiDocument documento)
    {
        foreach (var servidor in documento.Servers ?? [])
            servidor.Url = $"{servidor.Url?.TrimEnd('/')}/api";
    }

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
