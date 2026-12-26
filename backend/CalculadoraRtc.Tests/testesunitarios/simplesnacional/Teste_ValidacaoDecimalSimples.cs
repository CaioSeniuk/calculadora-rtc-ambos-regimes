using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Validation;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

public class Teste_ValidacaoDecimalSimples
{
    private static readonly CampoDecimalSimples Base =
        new("baseCalculo", CodigoValidacaoSimples.BASE_AUSENTE, CodigoValidacaoSimples.BASE_INVALIDA);

    private readonly ItemCollectorSimples _collector = new(2, "http://x/api");

    [Theory]
    [InlineData("0", "0")]
    [InlineData(" 9999999999999.99\n", "9999999999999.99")]
    public void ValorNoFormato13v2_converte(string texto, string esperado)
    {
        Assert.Equal(BigDecimal.Parse(esperado), ValidacaoDecimalSimples.ValidarDecimal(texto, Base, _collector));
        Assert.False(_collector.HasErros);
    }

    [Theory]
    [InlineData("10000000000000", "não é um número decimal válido")]
    [InlineData("1.001", "não é um número decimal válido")]
    [InlineData("1E+100000000", "não é um número decimal válido")]
    [InlineData("1\n2", "não é um número decimal válido")]
    [InlineData("١", "não é um número decimal válido")]
    [InlineData("\u00a01", "não é um número decimal válido")]
    [InlineData("-1.00", "não pode ser negativo")]
    public void ValorForaDoFormato_viraErroSemExcecao(string texto, string mensagem)
    {
        Assert.Null(ValidacaoDecimalSimples.ValidarDecimal(texto, Base, _collector));

        var erro = Assert.Single(_collector.Erros);
        Assert.Equal(("VSN-002", "#/itens/2/baseCalculo"), (erro.Code, erro.Pointer));
        Assert.Contains(mensagem, erro.Detail);
        Assert.Equal("http://x/api/calculadora/observabilidade/simples-nacional/erros?codigo=VSN-002", erro.Type);
    }

    [Fact]
    public void Aliquota_aceitaAte34Casas_eRecusaA35a()
    {
        var limite = "100." + new string('1', 34);

        Assert.Equal(BigDecimal.Parse(limite), ValidacaoDecimalSimples.ValidarAliquota(limite, true, Base, _collector));
        Assert.Null(ValidacaoDecimalSimples.ValidarAliquota(limite + "1", true, Base, _collector));
        Assert.Single(_collector.Erros);
    }

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    public void AliquotaAusente_soEhErroQuandoExigida(bool exigida, int erros)
    {
        Assert.Null(ValidacaoDecimalSimples.ValidarAliquota(" ", exigida, Base, _collector));
        Assert.Equal(erros, _collector.Erros.Count);
    }

    [Fact]
    public void Nbsp_naoEhBranco_comoNoJava()
    {
        Assert.Null(ValidacaoDecimalSimples.ValidarAliquota("\u00a0", false, Base, _collector));
        Assert.Single(_collector.Erros);
    }

    [Fact]
    public void ValorObrigatorioAusente()
    {
        Assert.Null(ValidacaoDecimalSimples.ValidarDecimal(null, Base, _collector));
        Assert.Equal("VSN-001", Assert.Single(_collector.Erros).Code);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("0.00", null)]
    [InlineData("1.00", "VSN-035")]
    [InlineData("abc", "VSN-003")]
    public void ImpostoSeletivoNaoAdmitido(string? texto, string? codigo)
    {
        ValidacaoDecimalSimples.ValidarImpostoSeletivoNaoAdmitido(texto, _collector);

        Assert.Equal(codigo, _collector.Erros.SingleOrDefault()?.Code);
    }

    [Fact]
    public void Coletor_estadoEPonteiro()
    {
        _collector.AddErroValidacao(CodigoValidacaoSimples.BASE_AUSENTE, null, "a");
        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, _collector.Estado);
        Assert.Equal("#/itens/2", _collector.Erros[0].Pointer);

        _collector.AddNaoImplementado(CodigoValidacaoSimples.BASE_AUSENTE, "cClassTrib", "b");
        _collector.AddErroValidacao(CodigoValidacaoSimples.BASE_AUSENTE, "x", "c");
        Assert.Equal(EstadoItemSimplesEnum.NAO_IMPLEMENTADO, _collector.Estado);

        _collector.AddFalhaTecnica(new InvalidOperationException("boom"));
        Assert.Equal(EstadoItemSimplesEnum.FALHA_TECNICA, _collector.Estado);
        Assert.Equal(("#/itens/2", "boom"), (_collector.Erros[^1].Pointer, _collector.Erros[^1].Detail));
    }

    [Fact]
    public void CatalogoDeErros_temOs51CodigosDoJava()
    {
        Assert.Equal(51, CodigoValidacaoSimples.Todos.Count);
        Assert.Same(CodigoValidacaoSimples.BASE_AUSENTE, CodigoValidacaoSimples.BuscarPorCodigo("VSN-001"));
        Assert.Null(CodigoValidacaoSimples.BuscarPorCodigo("VSN-008"));
    }
}
