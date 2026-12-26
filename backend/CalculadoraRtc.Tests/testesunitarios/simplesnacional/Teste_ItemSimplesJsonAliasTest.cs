using System.Text.Json;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

public class Teste_ItemSimplesJsonAliasTest
{
    private static readonly JsonSerializerOptions Json = Opcoes();

    internal static JsonSerializerOptions Opcoes()
    {
        var json = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JacksonConfig.Configurar(json);
        return json;
    }

    [Fact]
    public void AliasMaiusculoNcmContinuaAceitoPorCompatibilidade()
    {
        var item = JsonSerializer.Deserialize<ItemSimplesUnificadoInput>("""{"numero":1,"NCM":"22030000"}""", Json)!;

        Assert.Equal("22030000", item.Ncm);
    }

    [Fact]
    public void NomesDoJavaEAliasNbsSaoLidos()
    {
        var operacao = JsonSerializer.Deserialize<OperacaoSimplesNaoAssistidaInput>("""
            {"CRT":"1","tpRegimeIBSCBS":"2","regApIBSCBSSN":"3","desconhecido":true,
             "aliquotasEfetivas":{"fatorR":true,"anexoIII":{"pCBSSN":"1","semRedistribuicaoISS":{"pIBSSN":"2"}}},
             "itens":[{"cAtivSN":"01","cClassTrib":"000001","NBS":"115012000","tribISSQN":"1"}]}
            """, Json)!;

        Assert.Equal(("1", "2", "3"), (operacao.CRT, operacao.TpRegimeIBSCBS, operacao.RegApIBSCBSSN));
        Assert.Equal("2", operacao.AliquotasEfetivas!.AnexoIII!.SemRedistribuicaoISS!.PIBSSN);
        var item = Assert.Single(operacao.Itens!);
        Assert.Equal(("01", "000001", "115012000", "1"), (item.CAtivSN, item.CClassTrib, item.Nbs, item.TribISSQN));
    }

    [Fact]
    public void NumeroEmCampoTexto_mantemTodasAsCasas()
    {
        const string aliquota = "1.2345678901234567890123456789012340";

        var item = JsonSerializer.Deserialize<ItemSimplesInput>(
            $$"""{"numero":"7","baseCalculo":1.10,"pIBSSN":{{aliquota}},"pCBSSN":true}""", Json)!;

        Assert.Equal((7, "1.10", aliquota, "true"), (item.Numero, item.BaseCalculo, item.PIBSSN, item.PCBSSN));
    }

    [Fact]
    public void ObjetoEmCampoTexto_falha() => Assert.Throws<JsonException>(
        () => JsonSerializer.Deserialize<ItemSimplesInput>("""{"baseCalculo":{}}""", Json));
}
