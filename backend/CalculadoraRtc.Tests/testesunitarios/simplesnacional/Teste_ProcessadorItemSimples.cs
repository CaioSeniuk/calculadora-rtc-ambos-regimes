using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Adapter;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;
using CalculadoraRtc.Api.SimplesNacional.Service;
using CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

public class Teste_ProcessadorItemSimples
{
    private static readonly DateOnly Data = new(2027, 3, 15);

    private static readonly ItemSimplesInput Item = new()
    {
        Numero = 7,
        CAtivSN = "01",
        CClassTrib = "000001",
        BaseCalculo = "1000.00",
        ValorImpostoSeletivo = "0",
        PIBSSN = "1.25",
        PCBSSN = "2.75",
    };

    private static ContextoItemSimples Contexto(bool calcula = true, bool geraIbs = true, bool ncmZero = false) => new(
        Data, 55,
        new RegimeApuracaoSimples
        {
            CalculaTributos = calcula,
            GeraIbs = calcula ? geraIbs : null,
            DestinoDevido = calcula ? DestinoValorSimplesEnum.DEVIDO : null,
            DestinoPendenteSuspenso = calcula ? DestinoValorSimplesEnum.PENDENTE_SUSPENSO : null,
        },
        null, null, "NFe", ncmZero);

    private static ObjetoSimplesDomain Processar(ItemSimplesInput item, ContextoItemSimples? contexto = null,
        FakeClassificacaoItem? classificacao = null, FakeAtividadeCalculo? atividade = null,
        FakeParametroReceita? receita = null, SimplesNacionalCalculoService? calculo = null,
        ILogger<ProcessadorItemSimples>? logger = null)
    {
        var ncms = new FakeNcmNbsRepository(true);
        var nomenclatura = new ValidacaoNomenclaturaAdapter(ncms, ncms,
            new ValidacaoNomenclaturaService(new FakeNomenclaturaService(NomenclaturaResultEnum.SEM),
                new NcmAplicavelService(new FakeAplicavelRepository()),
                new NbsAplicavelService(new FakeAplicavelRepository())),
            NullLogger<ValidacaoNomenclaturaAdapter>.Instance);
        var processador = new ProcessadorItemSimples(
            calculo ?? new SimplesNacionalCalculoService(),
            new ResolucaoClassificacaoItemSimples(
                classificacao ?? new FakeClassificacaoItem(), receita ?? new FakeParametroReceita()),
            new ResolucaoAtividadeItemSimples(atividade ?? new FakeAtividadeCalculo()),
            nomenclatura, logger ?? NullLogger<ProcessadorItemSimples>.Instance);
        return processador.Processar(item, 2, contexto ?? Contexto(), "");
    }

    private static string[] Ponteiros(ObjetoSimplesDomain objeto) =>
        [.. objeto.Erros!.Select(erro => erro.Pointer!)];

    [Fact]
    public void ItemValido_eCalculado()
    {
        var objeto = Processar(Item);

        Assert.Equal((7, EstadoItemSimplesEnum.CALCULADO), (objeto.NObj, objeto.EstadoItem));
        Assert.Null(objeto.Erros);
        Assert.Equal(BigDecimal.Parse("27.50"), objeto.TribCalc!.VCBSSN);
    }

    [Fact]
    public void ErrosDoItem_saoAcumuladosNaOrdemDoContrato()
    {
        var objeto = Processar(new ItemSimplesInput { CAtivSN = "01", Ncm = "1", PCBSSN = "x", PIBSSN = "-1" });

        Assert.Equal(3, objeto.NObj);
        Assert.Equal(EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA, objeto.EstadoItem);
        Assert.Null(objeto.TribCalc);
        Assert.Equal(
            ["#/itens/2/numero", "#/itens/2/baseCalculo", "#/itens/2/ncm", "#/itens/2/valorImpostoSeletivo",
                "#/itens/2/cClassTrib", "#/itens/2/pCBSSN", "#/itens/2/pIBSSN"],
            Ponteiros(objeto));
    }

    [Fact]
    public void ClassificacaoNaoImplementada_encerraSemValidarORestante()
    {
        var objeto = Processar(new ItemSimplesInput { CClassTrib = " 550023 " },
            classificacao: new() { NaoImplementados = 1 });

        Assert.Equal(EstadoItemSimplesEnum.NAO_IMPLEMENTADO, objeto.EstadoItem);
        Assert.Equal(["#/itens/2/numero", "#/itens/2/cClassTrib"], Ponteiros(objeto));
        Assert.Contains("'550023'", objeto.Erros![1].Detail);
        Assert.Contains("'2027-03-15'", objeto.Erros![1].Detail);
    }

    [Theory]
    [InlineData(false, 1, true, "não existe ou não está vigente na data '2027-03-15'")]
    [InlineData(true, 0, true, "não é admissível para o tipo de documento fiscal 55")]
    [InlineData(true, 1, false, "tpRBSN=1 na data '2027-03-15'")]
    public void ClassificacaoSemResolucao_registraOErroNoCampo(
        bool existe, int vinculos, bool temReceita, string mensagem)
    {
        var objeto = Processar(Item, classificacao: new() { Existe = existe, Vinculos = vinculos },
            receita: new() { Existe = temReceita });

        var erro = Assert.Single(objeto.Erros!);
        Assert.Equal("#/itens/2/cClassTrib", erro.Pointer);
        Assert.Contains(mensagem, erro.Detail);
    }

    [Theory]
    [InlineData(" ", true, 1, MotivoNaoCalculoSimplesEnum.CATIVSN_AUSENTE, "cAtivSN")]
    [InlineData("99", false, 1, MotivoNaoCalculoSimplesEnum.CATIVSN_DESCONHECIDO, "'99'")]
    [InlineData("01", true, 0, MotivoNaoCalculoSimplesEnum.CATIVSN_INADMISSIVEL_NO_DOCUMENTO, "NFe (tpDoc 55)")]
    public void AtividadeNaoResolvida_naoCalculaEDispensaAliquotas(
        string cAtivSN, bool existe, int vinculos, MotivoNaoCalculoSimplesEnum motivo, string trecho)
    {
        var objeto = Processar(Item with { CAtivSN = cAtivSN, PIBSSN = null, PCBSSN = null },
            atividade: new() { Existe = existe, Vinculos = vinculos });

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, objeto.EstadoItem);
        Assert.Equal(motivo, objeto.MotivoEstado!.Codigo);
        Assert.Contains(trecho, objeto.MotivoEstado.Descricao);
        Assert.Null(objeto.Erros);
    }

    [Fact]
    public void AtividadeNaoTributavel_comReceitaQueVeda_eErro()
    {
        var objeto = Processar(Item, atividade: new() { NaoTributavel = true },
            receita: new() { VedadoNaoTributavel = true });

        Assert.Equal(["#/itens/2/cAtivSN"], Ponteiros(objeto));
    }

    [Theory]
    [InlineData(true, true, new[] { "#/itens/2/pCBSSN", "#/itens/2/pIBSSN" })]
    [InlineData(true, false, new[] { "#/itens/2/pCBSSN" })]
    [InlineData(false, true, new string[0])]
    public void Aliquota_soEExigidaQuandoOCalculoUsa(bool exigeAliquota, bool geraIbs, string[] ponteiros)
    {
        var objeto = Processar(Item with { PIBSSN = null, PCBSSN = null }, Contexto(geraIbs: geraIbs),
            receita: new() { ExigeAliquota = exigeAliquota });

        Assert.Equal(ponteiros, objeto.Erros is null ? [] : Ponteiros(objeto));
    }

    [Fact]
    public void RegimeSomenteReceita_ignoraAtividadeEAliquotas()
    {
        var objeto = Processar(Item with { CAtivSN = null, PCBSSN = "x" }, Contexto(calcula: false));

        Assert.Equal(EstadoItemSimplesEnum.NAO_CALCULADO, objeto.EstadoItem);
        Assert.Equal(MotivoNaoCalculoSimplesEnum.REGIME_SOMENTE_RECEITA, objeto.MotivoEstado!.Codigo);
    }

    [Theory]
    [InlineData("00", true, false)]
    [InlineData("00000000", true, false)]
    [InlineData("00", false, true)]
    [InlineData(" 00", true, true)]
    public void NcmZero_soEDesconsideradoNoDocumentoQuePermite(string ncm, bool permite, bool erro) =>
        Assert.Equal(erro, Processar(Item with { Ncm = ncm }, Contexto(ncmZero: permite)).Erros is not null);

    [Fact]
    public void FalhaNoCalculo_viraFalhaTecnicaDoItem()
    {
        // Compra governamental de ente estadual sem fator: o cálculo recusa o insumo.
        var logger = new FakeLoggerProcessador();

        var objeto = Processar(Item, Contexto() with { TpEnteGov = 2 }, logger: logger);

        Assert.Equal((7, EstadoItemSimplesEnum.FALHA_TECNICA), (objeto.NObj, objeto.EstadoItem));
        Assert.Equal(["#/itens/2"], Ponteiros(objeto));
        // Error, não Debug: a resposta é 200 e o log é o único sinal da falha para a operação.
        var (nivel, excecao) = Assert.Single(logger.Registros);
        Assert.Equal(LogLevel.Error, nivel);
        Assert.NotNull(excecao);
    }

    private sealed class FakeLoggerProcessador : ILogger<ProcessadorItemSimples>
    {
        public List<(LogLevel Nivel, Exception? Excecao)> Registros { get; } = [];

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter) => Registros.Add((logLevel, exception));
    }
}
