using System.Text.Json.Nodes;

namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

/// <summary>
/// O contrato do Java (docs/openapi-original.json) ao lado do documento gerado pelo port.
/// Exemplo: <c>IClassFixture&lt;ContratoOpenApi&gt;</c> e <c>contrato.Port["paths"]</c>.
/// </summary>
public sealed class ContratoOpenApi : IAsyncLifetime
{
    private readonly ApiSemSonda _api = new();

    public JsonObject Java { get; } = Ler(File.ReadAllText(
        Path.Combine(RaizDoBackend.Caminho(), "..", "docs", "openapi-original.json")));

    public JsonObject Port { get; private set; } = [];

    public async Task InitializeAsync()
    {
        using var cliente = _api.CreateClient();
        Port = Ler(await cliente.GetStringAsync("/openapi/v1.json"));
    }

    public async Task DisposeAsync() => await _api.DisposeAsync();

    private static JsonObject Ler(string json) => JsonNode.Parse(json)!.AsObject();

    // O contrato é o da API publicada: as rotas de sonda só existem nos testes.
    private sealed class ApiSemSonda : ApiComBanco
    {
        protected override bool ComSonda => false;
    }
}
