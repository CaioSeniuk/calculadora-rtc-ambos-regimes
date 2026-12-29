using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiOperacoes
{
    private static readonly (string Nome, string Descricao)[] TagsDoJava =
    [
        ("Observabilidade - Calculadora do Simples Nacional",
            "Endpoint de observabilidade da Calculadora de Tributos do Simples Nacional"),
        ("Versão da aplicação",
            "Informações de versão da aplicação, da base de dados e do ambiente"),
        ("Atividades do Simples Nacional",
            "Catálogo de atividades do Simples Nacional e seus anexos (não inclui alíquotas)"),
    ];

    /// <summary>Metadados das operações e do documento. Exemplo: <c>options.DocumentarOperacoes()</c>.</summary>
    public static OpenApiOptions DocumentarOperacoes(this OpenApiOptions options) => options
        .AddDocumentTransformer((documento, _, _) =>
        {
            PrefixarServidores(documento);
            Identificar(documento);
            return Task.CompletedTask;
        })
        .AddOperationTransformer((operacao, contexto, _) =>
        {
            MarcarObsoleta(operacao, contexto);
            return Task.CompletedTask;
        });

    // Título e versão fixos do springdoc; sem isto sai o nome do assembly.
    private static void Identificar(OpenApiDocument documento)
    {
        documento.Info = new OpenApiInfo { Title = "OpenAPI definition", Version = "v0" };
        documento.Tags = TagsDoJava
            .Select(tag => new OpenApiTag { Name = tag.Nome, Description = tag.Descricao })
            .ToHashSet();
    }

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
