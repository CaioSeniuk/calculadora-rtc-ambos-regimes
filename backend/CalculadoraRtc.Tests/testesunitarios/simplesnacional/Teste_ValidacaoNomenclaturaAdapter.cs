using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;
using Microsoft.Extensions.Logging.Abstractions;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

internal sealed class FakeNcmNbsRepository(bool existe) : INcmRepository, INbsRepository
{
    public bool ExisteNcm(string ncm, DateOnly data) => existe;

    public bool ExisteNbs(string nbs, DateOnly data) => existe;
}

public class Teste_ValidacaoNomenclaturaAdapter
{
    private static readonly DateOnly Data = new(2027, 3, 15);
    private static readonly ClassificacaoTributariaSimples Classificacao =
        new() { Id = 1, Codigo = "000001", TpRBSN = 1, InicioVigencia = Data };

    private readonly ItemCollectorSimples _collector = new(0, "");

    private static ValidacaoNomenclaturaAdapter Adapter(
        bool existe = true, NomenclaturaResultEnum resultado = NomenclaturaResultEnum.NCM)
    {
        var repositorio = new FakeNcmNbsRepository(existe);
        var service = new ValidacaoNomenclaturaService(new FakeNomenclaturaService(resultado),
            new NcmAplicavelService(new FakeAplicavelRepository()), new NbsAplicavelService(new FakeAplicavelRepository()));
        return new ValidacaoNomenclaturaAdapter(
            repositorio, repositorio, service, NullLogger<ValidacaoNomenclaturaAdapter>.Instance);
    }

    [Theory]
    [InlineData("87100000", "115012000", true, "#/itens/0/ncm")]
    [InlineData("8710000", null, true, "#/itens/0/ncm")]
    [InlineData("87100000\n", null, true, "#/itens/0/ncm")]
    [InlineData(null, "11501200A", true, "#/itens/0/nbs")]
    [InlineData("87100000", null, false, "#/itens/0/ncm")]
    [InlineData(null, "115012000", false, "#/itens/0/nbs")]
    public void Estrutural_registraOErroNoCampo(string? ncm, string? nbs, bool existe, string ponteiro)
    {
        Assert.False(Adapter(existe).ValidarEstrutural(new(ncm, nbs, Data), _collector));
        Assert.Equal(ponteiro, Assert.Single(_collector.Erros).Pointer);
        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, _collector.Estado);
    }

    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("87100000", null)]
    public void Estrutural_aceita(string? ncm, string? nbs)
    {
        Assert.True(Adapter().ValidarEstrutural(new(ncm, nbs, Data), _collector));
        Assert.False(_collector.HasErros);
    }

    [Fact]
    public void Classificacao_exigenciaViraErroDeValidacao()
    {
        Adapter().ValidarPorClassificacao(new(null, "115012000", Data), "NFe", Classificacao, _collector);

        Assert.Equal("#/itens/0/nbs", Assert.Single(_collector.Erros).Pointer);
        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, _collector.Estado);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("XYZ")]
    public void Classificacao_erroDesconhecidoViraFalhaTecnica(string? sigla)
    {
        Adapter().ValidarPorClassificacao(new("87100000", null, Data), sigla, Classificacao, _collector);

        Assert.Equal(EstadoItemSimplesEnum.FALHA_TECNICA, _collector.Estado);
    }

    [Fact]
    public void Classificacao_ignoraItemSemClassificacao()
    {
        Adapter().ValidarPorClassificacao(new(null, null, Data), null, null, _collector);

        Assert.False(_collector.HasErros);
    }
}
