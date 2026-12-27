using CalculadoraRtc.Api.Domain.Service.CalculoTributo;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeRegular;

public class ExpressoesDoBancoTest(BancoGerado gerado) : IClassFixture<BancoGerado>
{
    private static readonly string[] Variaveis =
    [
        "baseCalculo", "impostoSeletivoCalculado", "baseCalculoInformada", "impostoSeletivoInformado",
        "aliquotaEfetiva", "redutor", "ajuste", "aliquotaAdRem", "aliquotaAdValorem", "aliquotaReferencia",
        "aliquotaPadraoOuReferencia", "percentualReducao", "pRedutorCompraGov", "aliquota", "quantidade",
        "tributoCalculado", "percentualDiferimento", "aliquotaAdRemPrincipal", "aliquotaAdRemSecundaria",
        "variacaoPontoPercentual", "pBio",
    ];

    [Fact]
    public void TodaExpressaoDoBanco_eAvaliavel()
    {
        var colunas = new[]
        {
            "ALIQUOTA", "ALIQUOTA_EFETIVA", "BASE_CALCULO", "TRIBUTO_CALCULADO", "TRIBUTO_DEVIDO",
            "PERCENTUAL_DIFERIMENTO", "VALOR_DIFERIMENTO",
        };
        var sql = string.Join(" UNION ", colunas.Select(c =>
            $"SELECT TRTR_EXPRESSAO_{c} FROM TRATAMENTO_TRIBUTARIO WHERE TRTR_EXPRESSAO_{c} IS NOT NULL"));
        var expressoes = gerado.Banco.Consultar(sql, linha => linha.GetString(0));
        // 0.5 em todas evita o zero em "1-pBio".
        var valores = Variaveis.ToDictionary(v => v, _ => (BigDecimal?)BigDecimal.Parse("0.5"));
        var avaliador = new AvaliadorExpressaoAritmetica();

        Assert.NotEmpty(expressoes);
        Assert.All(expressoes, e => avaliador.Avaliar(e, valores));
    }
}
