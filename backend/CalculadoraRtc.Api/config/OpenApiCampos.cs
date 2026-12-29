using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

/// <summary>Anotações dos campos dos schemas como o springdoc as publica.</summary>
public static class OpenApiCampos
{
    /// <summary>
    /// Publica o exemplo de cada campo em <c>example</c>, e não na lista <c>examples</c> do .NET.
    /// Exemplo: <c>options.PublicarExemploUnico()</c>.
    /// </summary>
    public static OpenApiOptions PublicarExemploUnico(this OpenApiOptions options) =>
        options.AddDocumentTransformer((documento, _, _) =>
        {
            foreach (var campo in Campos(documento))
            {
                SubirAnotacoes(campo);
                Converter(campo);
            }

            return Task.CompletedTask;
        });

    private static IEnumerable<OpenApiSchema> Campos(OpenApiDocument documento) =>
        (documento.Components?.Schemas?.Values ?? [])
            .SelectMany(schema => schema.Properties?.Values ?? [])
            .OfType<OpenApiSchema>();

    // O campo anulável vira oneOf [null, tipo] e a anotação fica no ramo do tipo; o Java a
    // publica no próprio campo.
    private static void SubirAnotacoes(OpenApiSchema campo)
    {
        var tipo = campo.OneOf?.FirstOrDefault(ramo => ramo.Type != JsonSchemaType.Null);
        if (tipo is null) return;

        campo.Description ??= tipo.Description;
        campo.Examples ??= tipo.Examples;
        if (tipo is OpenApiSchemaReference referencia)
            (referencia.Description, referencia.Examples) = (null, null);
    }

    private static void Converter(OpenApiSchema campo)
    {
        if (campo.Items is OpenApiSchema itens)
            Converter(itens);
        if (campo.Examples is not [var exemplo, ..]) return;

        // Obsoleto no .NET, mas é o campo que o contrato do Java publica.
#pragma warning disable CS0618
        campo.Example = exemplo;
#pragma warning restore CS0618
        campo.Examples = null;
    }
}
