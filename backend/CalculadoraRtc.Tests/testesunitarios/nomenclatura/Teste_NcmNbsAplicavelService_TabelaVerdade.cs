using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;

public class Teste_NcmNbsAplicavelService_TabelaVerdade
{
    private static readonly DateOnly Data = new(2026, 1, 1);

    public static TheoryData<bool, bool, bool> Casos => new()
    {
        { false, false, false }, { false, true, false }, { true, false, false },
        { true, false, true }, { true, true, false }, { true, true, true },
    };

    [Theory, MemberData(nameof(Casos))]
    public void TabelaVerdadeNcm(bool aplicavel, bool excecao, bool semExcecao)
    {
        var service = new NcmAplicavelService(Repositorio(aplicavel, excecao, semExcecao));
        var erro = Record.Exception(() => service.Criticar("12345678", 9, "200044", Data, "CBS e IBS"));

        AssertResultado<NcmNaoVinculadaException>(!aplicavel || (excecao && !semExcecao), erro);
    }

    [Theory, MemberData(nameof(Casos))]
    public void TabelaVerdadeNbs(bool aplicavel, bool excecao, bool semExcecao)
    {
        var service = new NbsAplicavelService(Repositorio(aplicavel, excecao, semExcecao));
        var erro = Record.Exception(() => service.Criticar("123456789", 9, "200044", Data, "CBS e IBS"));

        AssertResultado<NbsNaoVinculadaException>(!aplicavel || (excecao && !semExcecao), erro);
    }

    [Fact]
    public void CodigoIncompletoComAnexoFalhaSemConsultarVinculoEspecifico()
    {
        var repositorio = new FakeAplicavelRepository();

        Assert.Throws<NcmCompletoNaoInformadoException>(
            () => new NcmAplicavelService(repositorio).Validar("123", 9, "200044", Data, "CBS e IBS"));
        Assert.Throws<NbsCompletoNaoInformadoException>(
            () => new NbsAplicavelService(repositorio).Validar("123", 9, "200044", Data, "CBS e IBS"));
        Assert.Empty(repositorio.Consultados);
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("123456789")]
    [InlineData("123")]
    public void SemAnexoAceitaCodigoCompletoSemCriticaEIncompleto(string codigo)
    {
        var repositorio = new FakeAplicavelRepository { TemAnexo = false, Aplicavel = false };

        new NcmAplicavelService(repositorio).Validar(codigo, 9, "200044", Data, "CBS e IBS");
        new NbsAplicavelService(repositorio).Validar(codigo, 9, "200044", Data, "CBS e IBS");

        Assert.Empty(repositorio.Consultados);
    }

    private static FakeAplicavelRepository Repositorio(bool aplicavel, bool excecao, bool semExcecao) =>
        new() { Aplicavel = aplicavel, Excecao = excecao, SemExcecao = semExcecao };

    private static void AssertResultado<TErro>(bool rejeita, System.Exception? erro)
    {
        if (rejeita)
            Assert.IsType<TErro>(erro);
        else
            Assert.Null(erro);
    }
}
