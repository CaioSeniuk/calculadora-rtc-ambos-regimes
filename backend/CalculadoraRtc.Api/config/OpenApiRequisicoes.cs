using System.Text.Json.Nodes;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

/// <summary>
/// Exemplo de corpo exibido no documento. Exemplo:
/// <c>[ExemploDeCorpo("NF-e — CRT 1", "Anexo I, par único", ExemplosDoNaoAssistido.NotaFiscal)]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
public sealed class ExemploDeCorpoAttribute(string nome, string resumo, string json) : Attribute
{
    public string Nome { get; } = nome;
    public string Resumo { get; } = resumo;
    public string Json { get; } = json;
}

public static class OpenApiRequisicoes
{
    private const string Json = "application/json";

    /// <summary>Corpos de requisição como o contrato os descreve. Exemplo: <c>options.DocumentarRequisicoes()</c>.</summary>
    public static OpenApiOptions DocumentarRequisicoes(this OpenApiOptions options) =>
        options.AddOperationTransformer((operacao, contexto, _) =>
        {
            if (operacao.RequestBody?.Content is not { } conteudo)
                return Task.CompletedTask;
            // o formatador também aceita application/*+json, que o contrato não anuncia
            foreach (var tipo in conteudo.Keys.Where(tipo => tipo != Json).ToList())
                conteudo.Remove(tipo);
            foreach (var exemplo in contexto.Description.ActionDescriptor.EndpointMetadata.OfType<ExemploDeCorpoAttribute>())
                Acrescentar(conteudo[Json], exemplo);
            return Task.CompletedTask;
        });

    private static void Acrescentar(OpenApiMediaType corpo, ExemploDeCorpoAttribute exemplo) =>
        (corpo.Examples ??= new Dictionary<string, IOpenApiExample>())[exemplo.Nome] = new OpenApiExample
        {
            Summary = exemplo.Resumo,
            Description = exemplo.Nome,
            Value = JsonNode.Parse(exemplo.Json),
        };
}
