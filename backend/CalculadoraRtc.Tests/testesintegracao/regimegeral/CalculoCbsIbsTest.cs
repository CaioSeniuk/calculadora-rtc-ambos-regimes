using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.Util;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao.RegimeGeral;

public class CalculoCbsIbsTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private static readonly AliquotasNominaisInput Nominais2027 = new()
    {
        Cbs = Numero("8.4"),
        IbsEstadual = Numero("0.05"),
        IbsMunicipal = Numero("0.05"),
    };

    private BancoReferencia Banco => api.Services.GetRequiredService<BancoReferencia>();

    private static BigDecimal Numero(string texto) => BigDecimal.Parse(texto);

    private static void TemValor(string esperado, BigDecimal? obtido) =>
        Assert.True(obtido?.CompareTo(Numero(esperado)) == 0, $"esperado {esperado}, obtido {obtido?.ToString() ?? "null"}");

    private (long Tratamento, long Classificacao) Ids(string cClassTrib) => Banco.Consultar(
        """
        SELECT tc.TRCL_TRTR_ID, ct.CLTR_ID
        FROM CLASSIFICACAO_TRIBUTARIA ct
        JOIN TRATAMENTO_CLASSIFICACAO tc ON tc.TRCL_CLTR_ID = ct.CLTR_ID
        JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = ct.CLTR_SITR_ID
        WHERE ct.CLTR_CD = @codigo AND tst.TRST_TBTO_ID = 2
        """,
        linha => (linha.GetInt64(0), linha.GetInt64(1)), ("@codigo", cClassTrib)).Single();

    // O CST são os três primeiros dígitos do cClassTrib. Operações em Porto Alegre, RS, como nos testes do Java.
    private OperacaoCbsIbs Operacao(
        string cClassTrib, int ano, string? regular = null, bool nominais = false, string baseCalculo = "200")
    {
        var (tratamento, classificacao) = Ids(regular ?? cClassTrib);
        var item = new ItemOperacaoInput
        {
            Cst = cClassTrib[..3],
            CClassTrib = cClassTrib,
            BaseCalculo = Numero(baseCalculo),
            Quantidade = Numero("1"),
            AliquotasNominais = nominais ? Nominais2027 : null,
            TributacaoRegular = regular is null ? null : new() { Cst = regular[..3], CClassTrib = regular },
        };
        return new(item, tratamento, classificacao, new DateOnly(ano, 1, 1))
        {
            CodigoUf = 43,
            CodigoMunicipio = 4314902,
            TemTributacaoRegular = regular is not null,
        };
    }

    private CbsIbsOutput? Calcular(TributoEnum tributo, OperacaoCbsIbs operacao) =>
        api.Services.GetRequiredService<CalculoCbsIbsService>().Calcular(tributo, operacao);

    private void Confere(OperacaoCbsIbs operacao, string baseCalculo, string[] esperados, Func<CbsIbsOutput, (BigDecimal?, BigDecimal?)> numeros)
    {
        TributoEnum[] tributos = [TributoEnum.CBS, TributoEnum.IBS_ESTADUAL, TributoEnum.IBS_MUNICIPAL];
        foreach (var (tributo, indice) in tributos.Select((t, i) => (t, i)))
        {
            var resultado = Calcular(tributo, operacao)!;
            TemValor(baseCalculo, resultado.BaseCalculo);
            var (aliquota, valor) = numeros(resultado);
            TemValor(esperados[2 * indice], aliquota);
            TemValor(esperados[(2 * indice) + 1], valor);
        }
    }

    // Testes do Java: Teste_000001_{1,2,5,6}, Teste_011002_1, Teste_200002_{1,2} e Teste_200032_{1,2}.
    // Alíquota e valor de CBS, IBS estadual e IBS municipal, nesta ordem.
    [Theory]
    [InlineData("000001", 2026, false, "0", "200", "0.90 1.80 0.10 0.20 0 0")]
    [InlineData("000001", 2027, true, "47.30", "247.30", "8.40 20.77 0.05 0.12 0.05 0.12")]
    [InlineData("000001", 2028, true, "0", "200", "8.40 16.80 0.05 0.10 0.05 0.10")]
    [InlineData("000001", 2028, true, "10.54", "210.54", "8.40 17.69 0.05 0.11 0.05 0.11")]
    [InlineData("011002", 2026, false, "0", "200", "0.90 0.72 0.10 0.08 0 0")]
    [InlineData("200002", 2026, false, "0", "200", "0.90 0 0.10 0 0 0")]
    [InlineData("200002", 2027, true, "47.30", "247.30", "8.40 0 0.05 0 0.05 0")]
    [InlineData("200032", 2026, false, "0", "200", "0.90 0.72 0.10 0.08 0 0")]
    [InlineData("200032", 2027, true, "47.30", "247.30", "8.40 8.31 0.05 0.05 0.05 0.05")]
    public void CasosDoJava(string cClassTrib, int ano, bool nominais, string impostoSeletivo, string baseCalculo, string esperados) =>
        Confere(
            Operacao(cClassTrib, ano, nominais: nominais) with { ImpostoSeletivoCalculado = Numero(impostoSeletivo) },
            baseCalculo, esperados.Split(' '), r => (r.Aliquota, r.TributoDevido));

    // Testes do Java: Teste_000001_{3,4,7,8}, Teste_200002_{3,4} e Teste_200032_{3,4}, com CST 550.
    [Theory]
    [InlineData("000001", 2026, false, "0", "200", "0.90 1.80 0.10 0.20 0 0")]
    [InlineData("000001", 2027, true, "47.30", "247.30", "8.40 20.77 0.05 0.12 0.05 0.12")]
    [InlineData("000001", 2028, true, "0", "200", "8.40 16.80 0.05 0.10 0.05 0.10")]
    [InlineData("000001", 2028, true, "10.54", "210.54", "8.40 17.69 0.05 0.11 0.05 0.11")]
    [InlineData("200002", 2026, false, "0", "200", "0 0 0 0 0 0")]
    [InlineData("200002", 2027, true, "47.30", "247.30", "0 0 0 0 0 0")]
    [InlineData("200032", 2026, false, "0", "200", "0.36 0.72 0.04 0.08 0 0")]
    [InlineData("200032", 2027, true, "47.30", "247.30", "3.36 8.31 0.02 0.05 0.02 0.05")]
    public void TributacaoRegular_CasosDoJava(
        string regular, int ano, bool nominais, string impostoSeletivo, string baseCalculo, string esperados)
    {
        var operacao = Operacao("550001", ano, regular, nominais) with { ImpostoSeletivoCalculado = Numero(impostoSeletivo) };

        Confere(operacao, baseCalculo, esperados.Split(' '),
            r => (r.TributacaoRegular!.AliquotaEfetiva, r.TributacaoRegular.TributoDevido));
        Confere(operacao, baseCalculo, ["0", "0", "0", "0", "0", "0"], r => (r.Aliquota, r.TributoDevido));
        Assert.Null(Calcular(TributoEnum.CBS, operacao)!.GrupoReducao);
    }

    [Fact]
    public void Reducao_PublicaPercentualEAliquotaEfetiva()
    {
        var grupo = Calcular(TributoEnum.CBS, Operacao("200032", 2027, nominais: true))!.GrupoReducao!;

        TemValor("60", grupo.PRedAliq);
        TemValor("3.36", grupo.PAliqEfet);
        Assert.Null(Calcular(TributoEnum.CBS, Operacao("000001", 2027, nominais: true))!.GrupoReducao);
    }

    [Fact]
    public void Diferimento_DoBanco_DifereTudo()
    {
        var resultado = Calcular(TributoEnum.CBS, Operacao("510001", 2027, nominais: true))!;

        TemValor("100", resultado.GrupoDiferimento!.PDif);
        TemValor("16.80", resultado.GrupoDiferimento.VDif);
        TemValor("16.80", resultado.TributoCalculado);
        TemValor("0", resultado.TributoDevido);
    }

    // Teste_CalculoCbsIbsService_Diferimento, do Java. Em 2,90 x 1%, metade de 0,029 dá 0,01; do já arredondado, daria 0,02.
    [Theory]
    [InlineData(9101, "0.50", "1000.00", "1", "50", "5.00", "5.00")]
    [InlineData(9102, "1.00", "1234.57", "8.8123", "100", "108.79", "0")]
    [InlineData(9103, "0.50", "2.90", "1", "50", "0.01", "0.02")]
    public void Diferimento_ArredondaUmaVez(
        long id, string fracao, string baseCalculo, string cbs, string pDif, string vDif, string devido)
    {
        CopiarTratamentoDoDiferimento(id, fracao);
        var operacao = Operacao("510001", 2027, baseCalculo: baseCalculo);
        operacao = operacao with
        {
            IdTratamentoTributario = id,
            Item = operacao.Item with { AliquotasNominais = new() { Cbs = Numero(cbs) } },
        };

        var resultado = Calcular(TributoEnum.CBS, operacao)!;

        TemValor(cbs, resultado.Aliquota);
        TemValor(pDif, resultado.GrupoDiferimento!.PDif);
        TemValor(vDif, resultado.GrupoDiferimento.VDif);
        TemValor(devido, resultado.TributoDevido);
    }

    private void CopiarTratamentoDoDiferimento(long id, string fracao)
    {
        using var conexao = new SqliteConnection($"Data Source={api.Banco.Arquivo};Pooling=False");
        conexao.Open();
        using var comando = conexao.CreateCommand();
        comando.CommandText =
            $"""
            CREATE TEMP TABLE copia AS SELECT * FROM TRATAMENTO_TRIBUTARIO WHERE TRTR_ID = 20;
            UPDATE copia SET TRTR_ID = {id}, TRTR_EXPRESSAO_PERCENTUAL_DIFERIMENTO = '{fracao}',
                TRTR_EXPRESSAO_VALOR_DIFERIMENTO = 'tributoCalculado*{fracao}';
            INSERT INTO TRATAMENTO_TRIBUTARIO SELECT * FROM copia
            """;
        comando.ExecuteNonQuery();
    }

    [Theory]
    [InlineData(TributoEnum.CBS, "7.56", "15.12")]
    [InlineData(TributoEnum.IBS_ESTADUAL, "0.045", "0.09")]
    [InlineData(TributoEnum.IBS_MUNICIPAL, "0.045", "0.09")]
    public void CompraGovernamental_ReduzAAliquotaEfetiva_EPublicaSoOProprioTributo(TributoEnum tributo, string aliquota, string valor)
    {
        var operacao = Operacao("000001", 2027, nominais: true) with
        {
            TpEnteGov = TipoEnteGovernamental.ESTADO,
            PRedutorCompraGov = Numero("10"),
        };

        var resultado = Calcular(tributo, operacao)!;
        var grupo = resultado.CompraGovernamental!;

        TemValor(valor, resultado.TributoDevido);
        TemValor(aliquota, grupo.PAliqCBS + grupo.PAliqIBSUF + grupo.PAliqIBSMun);
        TemValor(valor, grupo.VTribCBS + grupo.VTribIBSUF + grupo.VTribIBSMun);
        TemValor(aliquota, tributo switch
        {
            TributoEnum.CBS => grupo.PAliqCBS,
            TributoEnum.IBS_ESTADUAL => grupo.PAliqIBSUF,
            _ => grupo.PAliqIBSMun,
        });
    }

    [Fact]
    public void CompraGovernamental_ComTributacaoRegular_MantemOsValores()
    {
        var operacao = Operacao("550001", 2027, "200032", nominais: true) with { TpEnteGov = TipoEnteGovernamental.UNIAO };

        var resultado = Calcular(TributoEnum.CBS, operacao)!;

        TemValor("0", resultado.TributoDevido);
        TemValor("6.72", resultado.CompraGovernamental!.VTribCBS);
        TemValor("3.36", resultado.GrupoReducao!.PAliqEfet);
    }

    // No tratamento da suspensão, a fórmula da alíquota é "0".
    [Theory]
    [InlineData(false, "0", "0")]
    [InlineData(true, "8.4", "16.80")]
    public void AliquotaInformada_PrevaleceSobreFormulaFixa(bool nominais, string aliquota, string valor)
    {
        var resultado = Calcular(TributoEnum.CBS, Operacao("550001", 2027, nominais: nominais))!;

        TemValor(aliquota, resultado.Aliquota);
        TemValor(valor, resultado.TributoDevido);
    }

    [Fact]
    public void BaseNegativa_ViraZero()
    {
        var operacao = Operacao("000001", 2027, nominais: true);
        operacao = operacao with { Item = operacao.Item with { ImpostoSeletivo = new() { ImpostoInformado = Numero("300") } } };

        TemValor("0", Calcular(TributoEnum.CBS, operacao)!.BaseCalculo);
    }

    [Fact]
    public void CstSemGrupo_NaoPublicaNada_ECstDesconhecidoFalha()
    {
        var operacao = Operacao("410001", 2027);

        Assert.Null(Calcular(TributoEnum.CBS, operacao));
        operacao = operacao with { Item = operacao.Item with { Cst = "999" } };
        Assert.Throws<ErroGenericoValidacaoException>(() => Calcular(TributoEnum.CBS, operacao));
    }

    [Theory]
    [InlineData("620001")]
    [InlineData("800001")]
    public void MonofasiaEAjuste_AindaNaoTemCalculo(string cClassTrib)
    {
        var erro = Assert.Throws<ErroFaltaImplementacaoException>(() => Calcular(TributoEnum.CBS, Operacao(cClassTrib, 2027)));

        Assert.StartsWith($"A classificação tributária {cClassTrib} ainda não possui", erro.Message);
    }

    [Fact]
    public void ClassificacaoInexistente_Falha()
    {
        var operacao = Operacao("000001", 2027) with { IdClassificacao = 999999 };

        var erro = Assert.Throws<ClassificacaoTributariaIdNaoEncontradaException>(() => Calcular(TributoEnum.CBS, operacao));

        Assert.Equal("Classificação tributária não encontrada para id 999999", erro.Message);
    }

    // Garante que nenhuma fórmula usa variável que o cálculo não fornece e que toda redução está cadastrada.
    [Theory]
    [InlineData(2026)]
    [InlineData(2027)]
    public void TodaClassificacaoSemAjuste_eCalculavel(int ano)
    {
        var codigos = Banco.Consultar(
            """
            SELECT ct.CLTR_CD
            FROM CLASSIFICACAO_TRIBUTARIA ct
            JOIN TRATAMENTO_CLASSIFICACAO tc ON tc.TRCL_CLTR_ID = ct.CLTR_ID
            JOIN TRATAMENTO_TRIBUTARIO t ON t.TRTR_ID = tc.TRCL_TRTR_ID
            JOIN TRIBUTO_SITUACAO_TRIBUTARIA tst ON tst.TRST_SITR_ID = ct.CLTR_SITR_ID
            WHERE tst.TRST_TBTO_ID = 2 AND t.TRTR_IN_POSSUI_AJUSTE = 0
            AND @data BETWEEN ct.CLTR_INICIO_VIGENCIA AND COALESCE(ct.CLTR_FIM_VIGENCIA, @data)
            """,
            linha => linha.GetString(0), ("@data", new DateOnly(ano, 1, 1)));

        Assert.True(codigos.Count > 100, $"só {codigos.Count} classificações");
        Assert.All(codigos, codigo => Assert.All(
            [TributoEnum.CBS, TributoEnum.IBS_ESTADUAL, TributoEnum.IBS_MUNICIPAL],
            tributo => Calcular(tributo, Operacao(codigo, ano, nominais: ano >= 2027))));
    }
}
