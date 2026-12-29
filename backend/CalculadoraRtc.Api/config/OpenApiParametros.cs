using System.Reflection;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

/// <summary>
/// O que o documento diz de um parâmetro. Não valida: o controller continua recusando, com o corpo do Java.
/// Exemplo: <c>[ParametroDoContrato("Data da consulta", Obrigatorio = true)] string? data</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Parameter)]
public sealed class ParametroDoContratoAttribute(string descricao) : Attribute
{
    public string Descricao { get; } = descricao;
    public bool Obrigatorio { get; init; }
    public object? Exemplo { get; init; }
    public string? Formato { get; init; }
}

/// <summary>
/// Lista lida direto de <c>Request.Query</c>, que o ApiExplorer não enxerga.
/// Exemplo: <c>[ListaNaConsulta("anexos", "Anexos configurados")]</c>.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
public sealed class ListaNaConsultaAttribute(string nome, string descricao) : Attribute
{
    public string Nome { get; } = nome;
    public string Descricao { get; } = descricao;
    public object? Exemplo { get; init; }
}

public static class OpenApiParametros
{
    /// <summary>Parâmetros como o contrato os descreve. Exemplo: <c>options.DocumentarParametros()</c>.</summary>
    public static OpenApiOptions DocumentarParametros(this OpenApiOptions options) =>
        options.AddOperationTransformer((operacao, contexto, _) =>
        {
            Descrever(operacao, contexto);
            AcrescentarListas(operacao, contexto);
            return Task.CompletedTask;
        });

    private static void Descrever(OpenApiOperation operacao, OpenApiOperationTransformerContext contexto)
    {
        foreach (var descricao in contexto.Description.ParameterDescriptions)
        {
            var declarado = (descricao.ParameterDescriptor as ControllerParameterDescriptor)?
                .ParameterInfo.GetCustomAttribute<ParametroDoContratoAttribute>();
            var parametro = operacao.Parameters?.OfType<OpenApiParameter>()
                .FirstOrDefault(item => item.Name == descricao.Name);
            if (declarado is not null && parametro is not null)
                Aplicar(parametro, declarado);
        }
    }

    private static void Aplicar(OpenApiParameter parametro, ParametroDoContratoAttribute declarado)
    {
        parametro.Description = declarado.Descricao;
        parametro.Required |= declarado.Obrigatorio;
        parametro.Example = JsonSerializer.SerializeToNode(declarado.Exemplo);
        if (declarado.Formato is not null)
            parametro.Schema = new OpenApiSchema { Type = JsonSchemaType.String, Format = declarado.Formato };
    }

    private static void AcrescentarListas(OpenApiOperation operacao, OpenApiOperationTransformerContext contexto)
    {
        var listas = contexto.Description.ActionDescriptor.EndpointMetadata.OfType<ListaNaConsultaAttribute>();
        foreach (var lista in listas)
            (operacao.Parameters ??= []).Add(new OpenApiParameter
            {
                Name = lista.Nome,
                In = ParameterLocation.Query,
                Description = lista.Descricao,
                Example = JsonSerializer.SerializeToNode(lista.Exemplo),
                Schema = new OpenApiSchema
                {
                    Type = JsonSchemaType.Array,
                    Items = new OpenApiSchema { Type = JsonSchemaType.String },
                },
            });
    }
}
