using System.Net;
using System.Text.Json;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

/// <summary>Monta as requisições dos testes Java; um campo null fica fora do JSON.</summary>
internal static class OperacaoNaoAssistida
{
    public static Dictionary<string, object?> Mapa(params (string Chave, object? Valor)[] campos) =>
        campos.Where(c => c.Valor is not null).ToDictionary(c => c.Chave, c => c.Valor);

    public static Dictionary<string, object?> Par(string? cbs, string? ibs) => Mapa(("pCBSSN", cbs), ("pIBSSN", ibs));

    public static Dictionary<string, object?> ComIss(string? cbs, string? ibs, Dictionary<string, object?>? sem)
    {
        var anexo = Par(cbs, ibs);
        if (sem is not null)
            anexo["semRedistribuicaoISS"] = sem;
        return anexo;
    }

    public static Dictionary<string, object?> Linha() => Mapa(("fatorR", true), ("impedimentoSublimite", false),
        ("anexoI", Par("1.1612", "0.0129")), ("anexoII", Par("1.1184", "0.0121")),
        ("anexoIII", ComIss("2.2154", "0.0257", Par("1.99", "0.0231"))),
        ("anexoIV", ComIss("2.0119", "0.022", Par("1.85", "0.0202"))),
        ("anexoV", ComIss("3.2534", "0.0363", null)));

    public static Dictionary<string, object?> Item(params (string Chave, object? Valor)[] campos)
    {
        var item = Mapa(("numero", 1), ("cClassTrib", "000001"), ("baseCalculo", "10000.00"));
        foreach (var (chave, valor) in Mapa(campos))
            item[chave] = valor;
        return item;
    }

    public static Dictionary<string, object?> ItemCrt(int numero, string? cAtivSN, string cClassTrib, string @base) =>
        Mapa(("numero", numero), ("cAtivSN", cAtivSN), ("cClassTrib", cClassTrib), ("baseCalculo", @base),
            ("valorImpostoSeletivo", "0.00"));

    public static Dictionary<string, object?> Nfse(string? opSimpNac, string? regAp, string? regApTrib,
        Dictionary<string, object?>? aliquotas, Dictionary<string, object?> item) => Mapa(("id", "op-1"),
        ("versao", "3.0.0"), ("data", "2027-03-15"), ("tpDoc", "91"), ("opSimpNac", opSimpNac),
        ("regApIBSCBSSN", regAp), ("regApTribSN", regApTrib), ("aliquotasEfetivas", aliquotas),
        ("itens", new[] { item }));

    public static Dictionary<string, object?> Crt(string tpDoc, string? crt, string? tpRegime,
        Dictionary<string, object?>? aliquotas, params Dictionary<string, object?>[] itens) => Mapa(("id", "op-1"),
        ("versao", "3.0.0"), ("data", "2027-03-15"), ("tpDoc", tpDoc), ("CRT", crt),
        ("tpRegimeIBSCBS", tpRegime), ("aliquotasEfetivas", aliquotas), ("itens", itens));

    public static async Task<RespostaNaoAssistida> Enviar(
        this ClienteSimples cliente, Dictionary<string, object?> operacao,
        HttpStatusCode esperado = HttpStatusCode.OK)
    {
        var resposta = await cliente.CalcularNaoAssistido(JsonSerializer.Serialize(operacao));
        return new(resposta.Status(esperado).Raiz);
    }
}

/// <summary>Atalhos para os caminhos que os testes leem.</summary>
internal sealed record RespostaNaoAssistida(JsonElement Raiz)
{
    public JsonElement Objeto(int i = 0) => Raiz.GetProperty("objetos")[i];

    public JsonElement Trib(int i = 0) => Objeto(i).GetProperty("tribCalc");

    public JsonElement Bloco => Raiz.GetProperty("resolucaoAliquotas");

    public JsonElement Resolucao(int i = 0) => Bloco.GetProperty("itens")[i];

    public JsonElement ErroDoItem(int i = 0) => Objeto(i).GetProperty("erros")[0];

    public string[] CodigosErro => [.. Raiz.GetProperty("errors").EnumerateArray().Select(e => e.Texto("code"))];

    public JsonElement Erro(int i = 0) => Raiz.GetProperty("errors")[i];
}

internal static class LeituraJson
{
    /// <summary>asText() do Java. Exemplo: <c>objeto.Texto("estadoItem")</c>.</summary>
    public static string Texto(this JsonElement elemento, string campo) => elemento.GetProperty(campo).ToString();

    public static bool Tem(this JsonElement elemento, string campo) => elemento.TryGetProperty(campo, out _);
}
