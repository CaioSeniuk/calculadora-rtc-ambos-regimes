using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

/// <summary>Exemplo de cada item de uma lista. Exemplo: <c>[ExemploDeItem("55")]</c>.</summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class ExemploDeItemAttribute(string valor) : Attribute
{
    public string Valor { get; } = valor;
}

public static class OpenApiSchemas
{
    private const string NomeDaResolucao = "ResolucaoAliquotasNaoAssistido";

    /// <summary>Tipos dos schemas como trafegam. Exemplo: <c>options.DocumentarSchemas()</c>.</summary>
    public static OpenApiOptions DocumentarSchemas(this OpenApiOptions options)
    {
        options.CreateSchemaReferenceId = NomearSchema;
        return options
            .AddSchemaTransformer((schema, contexto, _) =>
            {
                Ajustar(schema, contexto);
                return Task.CompletedTask;
            })
            .AddDocumentTransformer(RegerarDerivados);
    }

    // O gerador não passa os transformadores de schema no que só alcança por um tipo polimórfico.
    private static async Task RegerarDerivados(
        OpenApiDocument documento, OpenApiDocumentTransformerContext contexto, CancellationToken cancelamento)
    {
        var esquemas = documento.Components!.Schemas!;
        var resolucao = await contexto.GetOrCreateSchemaAsync(
            typeof(ResolucaoAliquotasNaoAssistidoDomain), cancellationToken: cancelamento);
        ((OpenApiSchema)resolucao.Properties!["itens"]).Items =
            new OpenApiSchemaReference(nameof(ResolucaoAliquotaItemDomain), documento);
        esquemas[NomeDaResolucao] = resolucao;
        esquemas[nameof(ResolucaoAliquotaItemDomain)] = await contexto.GetOrCreateSchemaAsync(
            typeof(ResolucaoAliquotaItemDomain), cancellationToken: cancelamento);
        // sobra da geração sem transformadores, que ninguém referencia
        esquemas.Remove("BigInteger");
    }

    // Como no Java, enums e decimais vão no próprio campo, sem schema nomeado.
    private static string? NomearSchema(JsonTypeInfo info)
    {
        var tipo = Nullable.GetUnderlyingType(info.Type) ?? info.Type;
        if (tipo.IsEnum || tipo == typeof(BigDecimal))
            return null;
        return tipo == typeof(ResolucaoAliquotasNaoAssistidoDomain)
            ? NomeDaResolucao
            : OpenApiOptions.CreateDefaultSchemaReferenceId(info);
    }

    private static void Ajustar(OpenApiSchema schema, OpenApiSchemaTransformerContext contexto)
    {
        var tipo = contexto.JsonTypeInfo.Type;
        var efetivo = Nullable.GetUnderlyingType(tipo) ?? tipo;
        // com conversor próprio o gerador não sabe que o valor trafega como texto
        if (efetivo == typeof(string) || efetivo == typeof(BigDecimal))
        {
            schema.Type = JsonSchemaType.String;
            schema.Properties = null;
        }
        if (efetivo.IsEnum)
        {
            schema.Type = JsonSchemaType.String;
            schema.Enum = schema.Enum?.Where(valor => valor is not null).ToList();
        }
        // o binder aceita texto em campo inteiro, mas o contrato documenta só o número
        if (efetivo == typeof(int) || efetivo == typeof(long))
        {
            schema.Type = JsonSchemaType.Integer;
            schema.Pattern = null;
        }
        if (typeof(IEnumerable<string>).IsAssignableFrom(efetivo) && efetivo != typeof(string))
            schema.Items = ItemDeTexto(contexto);
        AjustarObjeto(schema, efetivo);
    }

    private static OpenApiSchema ItemDeTexto(OpenApiSchemaTransformerContext contexto)
    {
        var declarado = contexto.JsonPropertyInfo?.AttributeProvider?
            .GetCustomAttributes(typeof(ExemploDeItemAttribute), false)
            .OfType<ExemploDeItemAttribute>()
            .FirstOrDefault();
        return new OpenApiSchema
        {
            Type = JsonSchemaType.String,
            Examples = declarado is null ? null : [JsonValue.Create(declarado.Valor)!],
        };
    }

    private static void AjustarObjeto(OpenApiSchema schema, Type tipo)
    {
        // o contrato do Java não declara campo obrigatório em schema nenhum
        schema.Required = null;
        // o gerador omite o additionalProperties livre dos membros de extensão do erro
        if (tipo == typeof(IDictionary<string, object>))
            schema.AdditionalProperties = new OpenApiSchema();
        // a resposta não leva o discriminador "$type" que o gerador anuncia
        if (tipo == typeof(ResolucaoAliquotasDomain) && schema.AnyOf is not null)
        {
            (schema.OneOf, schema.AnyOf) = (schema.AnyOf, null);
            (schema.Discriminator, schema.Type) = (null, null);
        }
        // os aliases de escrita são aceitos, mas o Java documenta só nbs e ncm
        if (tipo == typeof(ItemSimplesInput) || tipo == typeof(ItemSimplesUnificadoInput))
        {
            schema.Properties?.Remove("NBS");
            schema.Properties?.Remove("NCM");
        }
    }
}
