namespace CalculadoraRtc.Api.Config;

public static class OpenApiConfig
{
    /// <summary>Documento OpenAPI fiel ao JSON trafegado. Exemplo: <c>services.AddOpenApiDaCalculadora()</c>.</summary>
    public static IServiceCollection AddOpenApiDaCalculadora(this IServiceCollection services) =>
        services.AddOpenApi(options => options
            .DocumentarSchemas()
            .DocumentarAnulaveis()
            .DocumentarParametros()
            .DocumentarRequisicoes()
            .DocumentarOperacoes()
            .PublicarExemploUnico());
}
