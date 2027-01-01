using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.RegimeGeral;

public class Teste_ModelosDeEntrada
{
    private static readonly JsonSerializerOptions Json = CriarOpcoes();

    [Fact]
    public void Operacao_LeOsNomesDoContratoEDecimalComoNumeroOuTexto()
    {
        var operacao = Ler<OperacaoInput>("""
            {"id":"a","versao":"0.0.1","dhFatoGerador":"2026-01-01T23:50:05-03:00","municipio":4314902,"uf":"RS",
             "gCompraGov":{"tpEnteGov":4,"tpOperGov":1},
             "itens":[{"numero":1,"cst":"000","cClassTrib":"000001","baseCalculo":200.10,"quantidade":"1.5",
                       "gComponentesBC":{"vICMSUFDest":""}}]}
            """);

        var item = Assert.Single(operacao.Itens!);
        Assert.Equal(TipoEnteGovernamental.MUNICIPIO, operacao.TpEnteGov);
        Assert.Equal(new DateOnly(2026, 1, 1), operacao.FatoGeradorAplicavel);
        Assert.Equal("200.10", item.BaseCalculo.ToString());
        Assert.Equal("1.5", item.Quantidade.ToString());
        Assert.False(item.GComponentesBC!.PossuiComponentes());
    }

    [Fact]
    public void FatoGerador_UsaADataDeEmissaoSoNaFaltaDoFatoGerador()
    {
        var emissao = Ler<OperacaoInput>("""{"dataHoraEmissao":"2026-02-03T00:00:00Z"}""");

        Assert.Equal(new DateOnly(2026, 2, 3), emissao.FatoGeradorAplicavel);
        Assert.Throws<DataFatoGeradorNaoInformadaException>(() => new OperacaoInput().FatoGeradorAplicavel);
    }

    [Theory]
    [InlineData("7")]
    [InlineData("\"UNIAO\"")]
    [InlineData("1.5")]
    public void EnteGovernamental_RecusaCodigoDesconhecido(string codigo) =>
        Assert.Throws<JsonException>(() => Ler<CompraGovernamentalInput>($$"""{"tpEnteGov":{{codigo}}}"""));

    [Theory]
    [InlineData("0", true)]
    [InlineData("9999999999999.99", true)]
    [InlineData("10000000000000", false)]
    [InlineData("1.001", false)]
    [InlineData("-0.01", false)]
    public void BaseCalculo_SegueOLeiaute13v2(string valor, bool valida)
    {
        var item = new ItemOperacaoInput
        { Numero = 1, Cst = "000", CClassTrib = "000001", BaseCalculo = BigDecimal.Parse(valor) };

        Assert.Equal(valida, Invalidos(item) is []);
    }

    [Fact]
    public void Item_ExigeNumeroCstEClassificacaoNoFormato()
    {
        var item = new ItemOperacaoInput { Cst = "00A", CClassTrib = "1" };

        Assert.Equal(["CClassTrib", "Cst", "Numero"], Invalidos(item));
    }

    [Fact]
    public void AliquotaNominal_NaoPassaDe100() =>
        Assert.Equal(["Cbs"], Invalidos(new AliquotasNominaisInput
        { Cbs = BigDecimal.Parse("100.01"), IbsEstadual = BigDecimal.Parse("100.00") }));

    [Fact]
    public void ImpostoSeletivoSemValorInformado_ValeZero() =>
        Assert.Equal(BigDecimal.Zero, new ImpostoSeletivoInput().ValorImpostoSeletivoInformado);

    private static T Ler<T>(string json) => JsonSerializer.Deserialize<T>(json, Json)!;

    private static List<string> Invalidos(object modelo)
    {
        var erros = new List<ValidationResult>();
        Validator.TryValidateObject(modelo, new ValidationContext(modelo), erros, validateAllProperties: true);
        return [.. erros.SelectMany(erro => erro.MemberNames).Distinct().Order(StringComparer.Ordinal)];
    }

    private static JsonSerializerOptions CriarOpcoes()
    {
        var opcoes = new JsonSerializerOptions(JsonSerializerDefaults.Web);
        JacksonConfig.Configurar(opcoes);
        return opcoes;
    }
}
