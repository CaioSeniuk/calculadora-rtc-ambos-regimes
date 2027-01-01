using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Model.Roc;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeGeral;

public class CalculoImpostoSeletivoTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private const long ComCalculo = 1;
    private const long SemCalculo = 2;

    private static BigDecimal? Numero(string? texto) => texto is null ? null : BigDecimal.Parse(texto);

    private static void TemValor(string? esperado, BigDecimal? obtido)
    {
        Assert.Equal(esperado is null, obtido is null);
        Assert.Equal(0, esperado is null ? 0 : obtido!.Value.CompareTo(BigDecimal.Parse(esperado)));
    }

    private static ItemOperacaoInput Item(string ncm, string baseCalculo, string quantidade, string? adValorem, string? adRem) => new()
    {
        Ncm = ncm,
        ImpostoSeletivo = new()
        {
            Cst = "000",
            CClassTrib = "000001",
            BaseCalculo = Numero(baseCalculo),
            Quantidade = Numero(quantidade),
            Unidade = "UN",
        },
        AliquotasNominais = new() { ImpostoSeletivo = new() { AdValorem = Numero(adValorem), AdRem = Numero(adRem) } },
    };

    private ImpostoSeletivoDomain Calcular(ItemOperacaoInput item, DateOnly data, long tratamento = ComCalculo)
    {
        var aliquotas = api.Services.GetRequiredService<AliquotaImpostoSeletivoService>();
        var aliquota = aliquotas.Resolver(item, data);
        aliquotas.Validar(item, aliquota, data);
        return api.Services.GetRequiredService<CalculoImpostoSeletivoService>()
            .Calcular(item.ImpostoSeletivo!, tratamento, aliquota!);
    }

    // Os oito testes do Java com IS (Teste_000001, Teste_200002 e Teste_200032) repetem estas duas entradas.
    [Theory]
    [InlineData(2027, "24021000", "13", "21.3", "47.30")]
    [InlineData(2028, "87032100", "5.27", null, "10.54")]
    public void CasosDoJava(int ano, string ncm, string adValorem, string? adRem, string valor)
    {
        var resultado = Calcular(Item(ncm, "200", "1", adValorem, adRem), new DateOnly(ano, 1, 1));

        TemValor("200.00", resultado.VBCIS);
        TemValor(adValorem, resultado.PIS);
        TemValor(adRem, resultado.PISEspec);
        TemValor(adRem, resultado.AdRemIS);
        TemValor(valor, resultado.VIS);
        TemValor("1", resultado.QTrib);
        Assert.Equal(("000", "000001", "UN"), (resultado.CSTIS, resultado.CClassTribIS, resultado.UTrib));
    }

    // A base e as alíquotas são arredondadas (meio para o par) antes da conta, e o valor, depois.
    [Theory]
    [InlineData("10.005", "100", null, "10.00", "10.00")]
    [InlineData("100000", "0.12345", null, "100000", "123.40")]
    [InlineData("0", null, "0.00005", "0", "0.00")]
    [InlineData("100", "0.125", null, "100", "0.12")]
    public void ArredondaOsNumerosPublicados(string baseCalculo, string? adValorem, string? adRem, string baseEsperada, string valor)
    {
        var resultado = Calcular(Item("24021000", baseCalculo, "1000", adValorem, adRem), new DateOnly(2027, 1, 1));

        TemValor(baseEsperada, resultado.VBCIS);
        TemValor(valor, resultado.VIS);
    }

    [Fact]
    public void TratamentoSemCalculo_PublicaABaseEValorZero()
    {
        var resultado = Calcular(Item("24021000", "200", "1", "13", null), new DateOnly(2027, 1, 1), SemCalculo);

        TemValor("200", resultado.VBCIS);
        TemValor("0", resultado.VIS);
    }
}
