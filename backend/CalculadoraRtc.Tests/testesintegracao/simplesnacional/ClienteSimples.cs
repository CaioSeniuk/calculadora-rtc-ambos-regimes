using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

internal sealed class ClienteSimples(HttpClient cliente)
{
    private const string Endpoint = "/api/calculadora/observabilidade/simples-nacional";

    public Task<RespostaJson> Calcular(string json) => Enviar(Endpoint, json);

    public Task<RespostaJson> CalcularNaoAssistido(string json) => Enviar(Endpoint + "/nao-assistido", json);

    private async Task<RespostaJson> Enviar(string rota, string json) => await Ler(
        await cliente.PostAsync(rota, new StringContent(json, Encoding.UTF8, "application/json")));

    public async Task<RespostaJson> Obter(string caminho) => await Ler(await cliente.GetAsync(Endpoint + caminho));

    private static async Task<RespostaJson> Ler(HttpResponseMessage resposta) =>
        new(resposta, await resposta.Content.ReadAsStringAsync());
}

/// <summary>Equivalente aos jsonPath do MockMvc: o tipo JSON (texto ou número) também é conferido.</summary>
internal sealed record RespostaJson(HttpResponseMessage Http, string Corpo)
{
    public JsonElement Raiz => JsonDocument.Parse(Corpo).RootElement;

    public RespostaJson Status(HttpStatusCode esperado)
    {
        Assert.True(esperado == Http.StatusCode, $"{(int)Http.StatusCode}: {Corpo}");
        return this;
    }

    public RespostaJson Valor(string caminho, string esperado) => Conferir(caminho, JsonSerializer.Serialize(esperado));

    public RespostaJson Valor(string caminho, int esperado) => Conferir(caminho, JsonSerializer.Serialize(esperado));

    public RespostaJson Ausente(string caminho)
    {
        Assert.Null(Buscar(caminho));
        return this;
    }

    public RespostaJson Tamanho(string caminho, int esperado)
    {
        Assert.Equal(esperado, Buscar(caminho)!.Value.GetArrayLength());
        return this;
    }

    public RespostaJson TerminaCom(string caminho, string sufixo)
    {
        Assert.EndsWith(sufixo, Buscar(caminho)!.Value.GetString());
        return this;
    }

    public RespostaJson Contem(string caminho, string trecho)
    {
        Assert.Contains(trecho, Buscar(caminho)!.Value.GetString());
        return this;
    }

    // Compara o valor desserializado para não depender de como o texto foi escapado.
    private RespostaJson Conferir(string caminho, string esperadoJson)
    {
        var atual = Buscar(caminho);
        Assert.True(atual is not null, $"'{caminho}' ausente em {Corpo}");
        Assert.Equal((caminho, esperadoJson), (caminho, JsonSerializer.Serialize(atual.Value)));
        return this;
    }

    private JsonElement? Buscar(string caminho)
    {
        var atual = Raiz;
        foreach (var parte in Regex.Matches(caminho, @"\w+").Select(m => m.Value))
        {
            if (int.TryParse(parte, out var indice))
                atual = atual[indice];
            else if (!atual.TryGetProperty(parte, out atual))
                return null;
        }
        return atual;
    }
}

internal static class TextoJava
{
    /// <summary>String.formatted do Java para %s e %d. Exemplo: <c>"%s-%d".Formatado("a", 1)</c>.</summary>
    public static string Formatado(this string modelo, params object[] valores)
    {
        var i = 0;
        return Regex.Replace(modelo, "%[sd]", _ => valores[i++].ToString()!);
    }
}
