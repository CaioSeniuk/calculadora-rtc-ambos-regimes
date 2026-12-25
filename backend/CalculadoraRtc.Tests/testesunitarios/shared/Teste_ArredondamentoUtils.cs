using CalculadoraRtc.Api.Shared.Util;
using static CalculadoraRtc.Api.Shared.Util.ArredondamentoUtils;

namespace CalculadoraRtc.Tests.TestesUnitarios.Shared;

// Porte de Teste_ArredondamentoUtils.java, com os mesmos casos e valores esperados.
public class Teste_ArredondamentoUtils
{
    private static readonly BigDecimal CbsIntegral = N("1.6839379378389463610262954");

    private static BigDecimal N(string texto) => BigDecimal.Parse(texto);

    private static List<BigDecimal> Lista(params string[] textos) => textos.Select(N).ToList();

    private static List<BigDecimal> Trechos(BigDecimal total) => Lista("10", "13", "10")
        .Select(extensao => Dividir(total * extensao, N("33"))!.Value)
        .ToList();

    [Fact]
    public void ModoUnico_eHalfEven() => Assert.Equal(MidpointRounding.ToEven, Modo);

    [Fact]
    public void MultiplicarESubtrair_saoExatos_semEscalaFixa()
    {
        Assert.Equal(N("1.51554414405505172492366586"), Multiplicar(N("0.9"), CbsIntegral));
        Assert.Equal(N("0.90"), Subtrair(BigDecimal.One, N("0.10")));
        Assert.Null(Multiplicar(null, BigDecimal.One));
        Assert.Null(Subtrair(BigDecimal.One, null));
    }

    [Fact]
    public void ConversaoPercentualFracao_eExataNosDoisSentidos()
    {
        var fracao = PercentualParaFracao(CbsIntegral);
        Assert.Equal(N("0.016839379378389463610262954"), fracao);
        Assert.Equal(CbsIntegral, FracaoParaPercentual(fracao));
        Assert.Null(PercentualParaFracao(null));
        Assert.Null(FracaoParaPercentual(null));
    }

    [Fact]
    public void ValorFiscal_arredondaUmaVezA2Casas_halfEven()
    {
        Assert.Equal(N("2.00"), ArredondarValorFiscal(N("2.005")));
        Assert.Equal(N("2.02"), ArredondarValorFiscal(N("2.015")));
        Assert.Equal(N("16631.49"),
            ArredondarValorFiscal(Multiplicar(N("987654.32"), PercentualParaFracao(CbsIntegral))));
        Assert.Null(ArredondarValorFiscal(null));
    }

    [Fact]
    public void ValorFiscal_contaExataNaoSobeQuaseEmpate()
    {
        var exato = Multiplicar(Multiplicar(N("32902.73"), N("0.5")), PercentualParaFracao(N("1.3663")));
        Assert.Equal(N("224.774999995"), exato);
        Assert.Equal(N("224.77"), ArredondarValorFiscal(exato));
    }

    [Fact]
    public void AliquotaPublicada_arredondaUmaVezA4Casas_halfEven()
    {
        Assert.Equal(N("3.5249"), ArredondarAliquotaPublicada(Multiplicar(N("8.8123"), N("0.4"))));
        Assert.Equal(N("0.1234"), ArredondarAliquotaPublicada(N("0.12345")));
        Assert.Equal(N("0.1236"), ArredondarAliquotaPublicada(N("0.12355")));
        Assert.Equal(N("8.8000"), ArredondarAliquotaPublicada(N("8.8")));
        Assert.Null(ArredondarAliquotaPublicada(null));
    }

    [Fact]
    public void AliquotaDoLeiaute_arredondaNasCasasDoDocumento()
    {
        Assert.Equal(N("1.68"), ArredondarAliquota(CbsIntegral, 2));
        Assert.Equal(CbsIntegral, ArredondarAliquota(CbsIntegral, null));
        Assert.Null(ArredondarAliquota(null, 2));
    }

    [Fact]
    public void Totalizar_somaExata()
    {
        Assert.Equal(N("6.41"), Totalizar(Lista("2.00", "4.41")));
        Assert.Equal(BigDecimal.Zero, Totalizar([]));
    }

    [Fact]
    public void Dividir_usa34DigitosSignificativos()
    {
        Assert.Equal(34, Dividir(BigDecimal.One, N("3"))!.Value.Precisao);
        Assert.Equal(34, Dividir(N("0.0001"), N("3"))!.Value.Precisao);
        Assert.Null(Dividir(null, BigDecimal.One));
    }

    [Fact]
    public void Ratear_parcelasSomamOTotal_centavosAoMaiorResto()
    {
        Assert.Equal(Lista("0.55", "0.71", "0.54"), RatearValorFiscal(Trechos(N("1.80"))));
        Assert.Equal(Lista("0.06", "0.08", "0.06"), RatearValorFiscal(Trechos(N("0.20"))));
    }

    [Fact]
    public void Ratear_casosDeBorda()
    {
        Assert.Empty(RatearValorFiscal([]));
        Assert.Equal(Lista("0.00", "0.00"), RatearValorFiscal([BigDecimal.Zero, BigDecimal.Zero]));
        Assert.Equal(Lista("2.00"), RatearValorFiscal(Lista("2.005")));
        Assert.Equal(Lista("0.01", "0.00", "0.00"),
            RatearValorFiscal(Lista("0.0033333333", "0.0033333333", "0.0033333333")));
    }

    [Fact]
    public void Ratear_propriedade_somaIgualAoTotalEParcelaAMenosDeUmCentavoDaExata()
    {
        var random = new Random(20261117);
        for (var caso = 0; caso < 2000; caso++)
        {
            var exatas = Enumerable.Range(0, 1 + random.Next(12))
                .Select(_ => new BigDecimal(random.Next(5_000_000), 6))
                .ToList();
            var parcelas = RatearValorFiscal(exatas);
            Assert.Equal(ArredondarValorFiscal(Totalizar(exatas)), Totalizar(parcelas));
            Assert.All(parcelas.Zip(exatas), par => AssertAMenosDeUmCentavo(par.First, par.Second));
        }
    }

    [Fact]
    public void FormatarMoeda_naoAlteraValorFiscalJaArredondado()
    {
        var random = new Random(20261117);
        for (var caso = 0; caso < 2000; caso++)
        {
            var valor = new BigDecimal(random.NextInt64(1_000_000_000_000), 5)
                .SetScale(EscalaValorFiscal, Modo);
            Assert.Equal(0, valor.CompareTo(N(FormatarMoeda(valor))));
        }

        Assert.Equal("804.37", FormatarMoeda(N("804.37")));
        Assert.Equal("0.00", FormatarMoeda(BigDecimal.Zero));
        Assert.Equal("0.00", FormatarMoeda(N("0E-8")));
    }

    [Theory]
    [InlineData("1.6839379378389463610262954", "1.6839")]
    [InlineData("0.01867380622521988789135487", "0.0187")]
    [InlineData("2.8780", "2.878")]
    [InlineData("0", "0.00")]
    [InlineData("60.0000", "60.00")]
    public void FormatarAliquota_apresentaDe2a4Casas(string entrada, string esperado) =>
        Assert.Equal(esperado, FormatarAliquota(N(entrada)));

    [Fact]
    public void FormatarAliquota_naoAlteraAliquotaPublicada()
    {
        var random = new Random(20261117);
        for (var caso = 0; caso < 2000; caso++)
        {
            var aliquota = new BigDecimal(random.Next(100_000_000), 6).SetScale(EscalaAliquotaMax, Modo);
            Assert.Equal(0, aliquota.CompareTo(N(FormatarAliquota(aliquota))));
        }
    }

    [Theory]
    [InlineData("1000.000", "1000")]
    [InlineData("55.55", "55.5500")]
    [InlineData("0.0001", "0.0001")]
    public void FormatarQuantidade_inteiroOu4Casas(string entrada, string esperado) =>
        Assert.Equal(esperado, FormatarQuantidade(N(entrada)));

    [Theory]
    [InlineData("1234567.5", 2, 2, "1.234.567,50")]
    [InlineData("100", 2, 2, "100,00")]
    [InlineData("1.525", 2, 4, "1,525")]
    [InlineData("-1000.005", 2, 2, "-1.000,00")]
    [InlineData("-0.001", 2, 2, "-0,00")]
    public void FormatarPtBr_comoODecimalFormat(string entrada, int min, int max, string esperado) =>
        Assert.Equal(esperado, FormatarPtBr(N(entrada), min, max));

    private static void AssertAMenosDeUmCentavo(BigDecimal parcela, BigDecimal exata)
    {
        var diferenca = parcela - exata;
        Assert.Equal(EscalaValorFiscal, parcela.Escala);
        Assert.True(diferenca.CompareTo(N("0.01")) < 0 && diferenca.CompareTo(N("-0.01")) > 0);
    }
}
