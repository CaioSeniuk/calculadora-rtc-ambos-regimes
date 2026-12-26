using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Repository;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

public class ValidacaoSimplesTest(BancoGerado gerado) : IClassFixture<BancoGerado>
{
    private static readonly OperacaoSimplesInput Valida = new()
    {
        Id = "1",
        Versao = "1.0",
        Data = "2027-03-15",
        TpDoc = "55",
        CRT = "1",
        Itens = [new ItemSimplesInput { Numero = 1 }],
    };

    private List<string> Validar(OperacaoSimplesInput operacao) =>
        Validador().Validar(operacao, "").Select(erro => $"{erro.Code} {erro.Pointer}").ToList();

    private ValidacaoGlobalSimples Validador()
    {
        var banco = new BancoReferencia(gerado.Arquivo);
        var parametros = new ParametroCalculoSimplesService(
            new TipoDfeCalculoSimplesRepository(banco),
            new TipoReceitaBrutaSimplesRepository(banco),
            new EnquadramentoRegimeSimplesRepository(banco),
            new TransicaoAliquotaCompraGovSimplesRepository(banco),
            new SituacaoIssParAliquotaSimplesRepository(banco));
        return new ValidacaoGlobalSimples(parametros);
    }

    [Fact]
    public void CrtAusente_mensagemIgualADoJava() => Assert.Equal(
        "O Código de Regime Tributário (CRT) é obrigatório e deve ser 1, 2, 3 ou 4, recebido: 'null'.",
        Assert.Single(Validador().Validar(Valida with { CRT = null }, "")).Detail);

    [Fact]
    public void OperacaoValida_semErros() => Assert.Empty(Validar(Valida));

    [Fact]
    public void OperacaoVazia_acumulaOsErrosGlobais() => Assert.Equal(
        ["VSN-013 #/id", "VSN-013 #/versao", "VSN-012 #/data", "VSN-014 #/tpDoc", Codigo("CRT_INVALIDO") + " #/CRT", "VSN-011 #/itens"],
        Validar(new OperacaoSimplesInput()));

    [Theory]
    [InlineData("1", null, "")]
    [InlineData("2", null, "")]
    [InlineData("3", "2", "")]
    [InlineData("5", null, "CRT_INVALIDO CRT")]
    [InlineData("1", "3", "TPREGIMEIBSCBS_INVALIDO tpRegimeIBSCBS")]
    [InlineData("4", null, "OPERACAO_FORA_ESCOPO CRT")]
    [InlineData("4", "2", "TPREGIMEIBSCBS_INCOMPATIVEL tpRegimeIBSCBS,OPERACAO_FORA_ESCOPO CRT")]
    [InlineData("1", "2", "TPREGIMEIBSCBS_INCOMPATIVEL tpRegimeIBSCBS")]
    [InlineData("3", "1", "TPREGIMEIBSCBS_INCOMPATIVEL tpRegimeIBSCBS,OPERACAO_FORA_ESCOPO tpRegimeIBSCBS")]
    [InlineData("1", "1", "OPERACAO_FORA_ESCOPO tpRegimeIBSCBS")]
    [InlineData("3", null, "OPERACAO_FORA_ESCOPO CRT")]
    public void RegimePorCrtETpRegime(string crt, string? tpRegime, string esperado)
    {
        var codigos = esperado.Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(par => par.Split(' '))
            .Select(par => $"{Codigo(par[0])} #/{par[1]}");

        Assert.Equal(codigos, Validar(Valida with { CRT = crt, TpRegimeIBSCBS = tpRegime }));
    }

    [Theory]
    [InlineData("15/03/2027", "55", null, "VSN-012 #/data")]
    [InlineData("2027-03-15", "abc", null, "VSN-015 #/tpDoc")]
    [InlineData("2027-03-15", "999", null, "VSN-015 #/tpDoc")]
    [InlineData("2027-03-15", "55", "5", "TPENTEGOV_INVALIDO #/tpEnteGov")]
    public void DataTpDocETpEnteGov(string data, string tpDoc, string? tpEnteGov, string esperado)
    {
        var erro = esperado.Replace("TPENTEGOV_INVALIDO", Codigo("TPENTEGOV_INVALIDO"));

        Assert.Equal([erro], Validar(Valida with { Data = data, TpDoc = tpDoc, TpEnteGov = tpEnteGov }));
    }

    [Theory]
    [InlineData("1", RegimeCalculoSimplesEnum.CRT_1)]
    [InlineData(" 2 ", RegimeCalculoSimplesEnum.CRT_2)]
    [InlineData("3", RegimeCalculoSimplesEnum.CRT_3_TPREGIME_2)]
    public void ResolverRegime(string crt, RegimeCalculoSimplesEnum esperado) =>
        Assert.Equal(esperado, ValidacaoGlobalSimples.ResolverRegime(crt));

    [Fact]
    public void NcmENbs_existemSoDentroDaVigencia()
    {
        var repositorio = new NomenclaturaRepository(new BancoReferencia(gerado.Arquivo));
        var data = new DateOnly(2027, 3, 15);

        Assert.True(repositorio.ExisteNcm("87100000", data));
        Assert.True(repositorio.ExisteNbs("115012000", data));
        Assert.False(repositorio.ExisteNcm("00000000", data));
        Assert.False(repositorio.ExisteNbs("115012000", new DateOnly(2025, 12, 31)));
    }

    private static string Codigo(string nome) =>
        ((CodigoValidacaoSimples)typeof(CodigoValidacaoSimples).GetField(nome)!.GetValue(null)!).Code;
}
