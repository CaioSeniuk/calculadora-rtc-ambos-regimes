using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Service;
using CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Tests.TestesUnitarios.RegimeGeral;

// Casos de validarQuantidadeEUnidade em ProcessamentoItemServiceTest, do Java.
public class Teste_AliquotaImpostoSeletivoService
{
    private static readonly AliquotaImpostoSeletivoModel AdRem = new(null, BigDecimal.Parse("1"));

    private static BigDecimal? Numero(string? texto) => texto is null ? null : BigDecimal.Parse(texto);

    [Theory]
    [InlineData(null, "UN", "A quantidade do Imposto Seletivo deve ser informada para alíquota ad rem")]
    [InlineData("0", "UN", "A quantidade do Imposto Seletivo deve ser maior do que zero para alíquota ad rem")]
    [InlineData("1", null, "A unidade de medida do Imposto Seletivo deve ser informada para alíquota ad rem")]
    public void AdRem_ExigeQuantidadeEUnidadeDoGrupo(string? quantidade, string? unidade, string mensagem)
    {
        var item = new ItemOperacaoInput
        {
            ImpostoSeletivo = new() { Quantidade = Numero(quantidade), Unidade = unidade },
        };

        var erro = Assert.Throws<ErroGenericoValidacaoException>(
            () => AliquotaImpostoSeletivoService.ValidarQuantidadeEUnidade(item, AdRem));

        Assert.Equal(mensagem, erro.Message);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    public void QuantidadeDoItem_DeveSerMaiorDoQueZero(string quantidade)
    {
        var item = new ItemOperacaoInput { Quantidade = Numero(quantidade), Unidade = "UN" };

        var erro = Assert.Throws<ErroGenericoValidacaoException>(
            () => AliquotaImpostoSeletivoService.ValidarQuantidadeEUnidade(item, AdRem));

        Assert.Equal("A quantidade do item deve ser maior do que zero", erro.Message);
    }

    [Fact]
    public void Aceita_SemAdRem_SemGrupoEComUnidadeDiferenteDaCadastrada()
    {
        var semAdRem = new AliquotaImpostoSeletivoModel(BigDecimal.Parse("1"), null);
        var grupoVazio = new ItemOperacaoInput { ImpostoSeletivo = new() };
        var semGrupo = new ItemOperacaoInput { Quantidade = Numero("10"), Unidade = "UN" };
        var outraUnidade = new ItemOperacaoInput
        {
            Quantidade = Numero("1"),
            ImpostoSeletivo = new() { Quantidade = Numero("1"), Unidade = "KG" },
        };

        AliquotaImpostoSeletivoService.ValidarQuantidadeEUnidade(grupoVazio, semAdRem);
        AliquotaImpostoSeletivoService.ValidarQuantidadeEUnidade(semGrupo, AdRem);
        AliquotaImpostoSeletivoService.ValidarQuantidadeEUnidade(outraUnidade, AdRem);
    }
}
