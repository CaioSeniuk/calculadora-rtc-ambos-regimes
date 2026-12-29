using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiOperacoes
{
    /// <summary>Metadados das operações e do documento. Exemplo: <c>options.DocumentarOperacoes()</c>.</summary>
    public static OpenApiOptions DocumentarOperacoes(this OpenApiOptions options) => options
        .AddDocumentTransformer((documento, _, _) =>
        {
            PrefixarServidores(documento);
            return Task.CompletedTask;
        })
        .AddOperationTransformer((operacao, contexto, _) =>
        {
            MarcarObsoleta(operacao, contexto);
            return Task.CompletedTask;
        });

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
}
