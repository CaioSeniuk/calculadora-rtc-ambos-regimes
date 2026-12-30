using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace CalculadoraRtc.Api.Config;

public static class OpenApiAnulaveis
{
    // Cópia do contrato do Java (docs/openapi-original.json), conferida pelo ContratoSchemasTest. As anotações "?"
    // do C# não servem de fonte: marcam mais campos do que o Java declara.
    private static readonly HashSet<string> Campos = new[]
    {
        "AliquotasEfetivasInput: anexoI anexoII anexoIII anexoIV anexoV fatorR impedimentoSublimite",
        "AnexoComIssInput: pCBSSN pIBSSN semRedistribuicaoISS",
        "AnexoParUnicoInput: pCBSSN pIBSSN",
        "AtividadeSimplesDomain: anexoSemFatorR anexoComFatorR admissivelNoDocumento compativelComClassTrib",
        "ItemSimplesInput: cAtivSN nbs ncm pIBSSN pCBSSN",
        "ItemSimplesUnificadoInput: cAtivSN nbs ncm valorImpostoSeletivo tribISSQN tpRetISSQN tpBM",
        "ObservabilidadeSimplesDomain: resolucaoAliquotas",
        "OperacaoSimplesDomain: regimeApuracao",
        "OperacaoSimplesInput: tpRegimeIBSCBS tpEnteGov",
        "OperacaoSimplesNaoAssistidaInput: CRT tpRegimeIBSCBS opSimpNac regApIBSCBSSN regApTribSN tpEnteGov aliquotasEfetivas",
        "ParAliquotasInput: pCBSSN pIBSSN",
        "ResolucaoAliquotaItemDomain: cAtivSN anexoAplicado tipoAliquota regraAliquota pIBSSN pCBSSN",
        "ResolucaoAliquotasNaoAssistido: fatorR",
    }.SelectMany(Separar).ToHashSet(StringComparer.Ordinal);

    private static IEnumerable<string> Separar(string linha)
    {
        var partes = linha.Split(": ");
        return partes[1].Split(' ').Select(campo => $"{partes[0]}.{campo}");
    }

    /// <summary>Anula só o que o contrato anula. Exemplo: <c>options.DocumentarAnulaveis()</c>.</summary>
    public static OpenApiOptions DocumentarAnulaveis(this OpenApiOptions options) =>
        options.AddDocumentTransformer((documento, _, _) =>
        {
            foreach (var (nome, schema) in documento.Components?.Schemas ?? new Dictionary<string, IOpenApiSchema>())
                Ajustar(nome, schema);
            return Task.CompletedTask;
        });

    private static void Ajustar(string nome, IOpenApiSchema componente)
    {
        foreach (var (campo, schema) in componente.Properties?.ToList() ?? [])
        {
            var anulavel = Campos.Contains($"{nome}.{campo}");
            if (schema is OpenApiSchema { Type: { } tipo } proprio)
                proprio.Type = anulavel ? tipo | JsonSchemaType.Null : tipo & ~JsonSchemaType.Null;
            else if (!anulavel && Referenciado(schema) is { } referencia)
                componente.Properties![campo] = referencia;
        }
    }

    // O gerador anula uma referência com oneOf [null, ref].
    private static IOpenApiSchema? Referenciado(IOpenApiSchema schema) =>
        schema.OneOf is [{ Type: JsonSchemaType.Null }, OpenApiSchemaReference referencia] ? referencia : null;
}
