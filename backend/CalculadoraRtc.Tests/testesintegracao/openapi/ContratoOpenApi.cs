using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

/// <summary>
/// O contrato do Java (docs/openapi-original.json) ao lado do documento gerado pelo port.
/// Exemplo: <c>IClassFixture&lt;ContratoOpenApi&gt;</c> e <c>contrato.Port["paths"]</c>.
/// </summary>
public sealed class ContratoOpenApi : IAsyncLifetime
{
    private readonly ApiSemSonda _api = new();

    // Textos do Java que contradizem o cálculo: no script V0050 e em ResolucaoAtividadeItemSimples a associativa
    // de tipos de DFE é uma lista fechada. Ver docs/diferencas-para-a-receita.md.
    private const string Admissibilidade = "a atividade só é admissível nos tpDoc com vínculo vigente na " +
        "associativa de tipos de DFE; sem vínculo vigente, não é admissível em nenhum";

    private static readonly (string Errado, string Certo)[] CorrecoesAoJava =
    [
        ("atividade sem vínculo na associativa de tipos de DFE é admissível em qualquer tpDoc suportado pelo " +
            "cálculo; atividade com vínculos, somente nos tpDoc vinculados", Admissibilidade),
        ("atividade sem vínculo na associativa de tipos de DFE é admissível em qualquer tpDoc suportado; com " +
            "vínculos, somente nos tpDoc vinculados", Admissibilidade),
        // O NBS dos exemplos do Java não existe no banco: o item voltaria com VSN-050.
        ("\"114051000\"", "\"114051200\""),
    ];

    public JsonObject Java { get; } = Ler(Corrigir(File.ReadAllText(
        Path.Combine(RaizDoBackend.Caminho(), "..", "docs", "openapi-original.json"))));

    public JsonObject Port { get; private set; } = [];

    public async Task InitializeAsync()
    {
        using var cliente = _api.CreateClient();
        Port = Ler(await cliente.GetStringAsync("/openapi/v1.json"));
    }

    public async Task DisposeAsync() => await _api.DisposeAsync();

    // Não portados de propósito: ver docs/diferencas-para-a-receita.md.
    private const string RotaNaoPortada = "GET /versao/status";
    public const string SchemaNaoPortado = "VersaoOfflineDomain";

    /// <summary>Schemas nomeados de um documento. Exemplo: <c>Schemas(contrato.Port)</c>.</summary>
    public static JsonObject Schemas(JsonObject documento) => documento["components"]!["schemas"]!.AsObject();

    /// <summary>Operações de um documento, sem a rota não portada. Exemplo: <c>Operacoes(contrato.Java)</c>.</summary>
    public static IEnumerable<(string Rota, JsonObject Corpo)> Operacoes(JsonObject documento) =>
        documento["paths"]!.AsObject()
            .SelectMany(caminho => caminho.Value!.AsObject().Select(operacao => (
                Rota: $"{operacao.Key.ToUpperInvariant()} {caminho.Key}", Corpo: operacao.Value!.AsObject())))
            .Where(operacao => operacao.Rota != RotaNaoPortada);

    /// <summary>JSON com chaves e listas de texto ordenadas. Exemplo: <c>Canonico(schema["type"])</c>.</summary>
    public static string Canonico(JsonNode? no) => Ordenar(no)?.ToJsonString() ?? "null";

    private static JsonNode? Ordenar(JsonNode? no) => no switch
    {
        JsonObject objeto => new JsonObject(objeto
            .OrderBy(par => par.Key, StringComparer.Ordinal)
            .Select(par => KeyValuePair.Create(par.Key, Ordenar(par.Value)))),
        JsonArray lista => new JsonArray([.. lista.Select(Ordenar)
            .OrderBy(item => item?.ToJsonString(), StringComparer.Ordinal)]),
        _ => no?.DeepClone(),
    };

    private static JsonObject Ler(string json) => JsonNode.Parse(json)!.AsObject();

    // Falha se o trecho sumir do documento do Java, para a correção não ficar sobrando sem ninguém notar.
    private static string Corrigir(string documento) => CorrecoesAoJava.Aggregate(documento, (texto, correcao) =>
        texto.Contains(correcao.Errado, StringComparison.Ordinal)
            ? texto.Replace(correcao.Errado, correcao.Certo, StringComparison.Ordinal)
            : throw new InvalidOperationException(
                $"Trecho '{correcao.Errado}' não encontrado; esperado no texto de docs/openapi-original.json."));

    // O contrato é o da API publicada: as rotas de sonda só existem nos testes.
    private sealed class ApiSemSonda : ApiComBanco
    {
        protected override bool ComSonda => false;
    }
}
