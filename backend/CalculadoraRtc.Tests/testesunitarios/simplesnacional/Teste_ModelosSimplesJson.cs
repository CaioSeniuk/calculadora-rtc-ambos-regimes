using System.Text.Json;
using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional;

public class Teste_ModelosSimplesJson
{
    private static readonly JsonSerializerOptions Json = Teste_ItemSimplesJsonAliasTest.Opcoes();

    private static BigDecimal N(string texto) => BigDecimal.Parse(texto);

    private static TributosSimplesDomain Tributos() => new()
    {
        VRBSNitem = N("1000"),
        TpRBSN = 1,
        TpRBSNDescricao = "Receita",
        VBC = N("1000"),
        PIBSSN = N("0.1"),
        VIBSSN = N("1"),
        VIBSPendSusp = N("2"),
        PCBSSN = N("1.23456"),
        VCBSSN = N("3"),
        VCBSPendSusp = N("4"),
        IS = new(N("5")),
        TotalItem = N("9"),
        MemoriaCalculo = new("cbs", null),
    };

    [Fact]
    public void Observabilidade_nomesOrdemENulosComoNoJava()
    {
        var objetos = new List<ObjetoSimplesDomain>
        {
            new(1, EstadoItemSimplesEnum.CALCULADO, null, Tributos(), null),
            new(2, null, null, null, [new ErroDetalhe(null, "t", "VSN-001", null, "d")]),
        };
        var saida = new ObservabilidadeSimplesDomain(
            new OperacaoSimplesDomain { Data = "2027-01-01", CRT = "1", RegimeApuracao = CodigoRegimeApuracaoSimplesEnum.SN_PLENO },
            null, objetos, TotalSimplesDomain.Totalizar(objetos));

        Assert.Equal(
            """
            {"oper":{"data":"2027-01-01","CRT":"1","regimeApuracao":"SN_PLENO"},"objetos":[
            {"nObj":1,"estadoItem":"CALCULADO","tribCalc":{"vRBSNitem":"1000.00","tpRBSN":1,"tpRBSNDescricao":"Receita",
            "vBC":"1000.00","pIBSSN":"0.10","vIBSSN":"1.00","vIBSPendSusp":"2.00","pCBSSN":"1.2346","vCBSSN":"3.00",
            "vCBSPendSusp":"4.00","IS":{"valor":"5.00"},"totalItem":"9.00","memoriaCalculo":{"cbs":"cbs"}}},
            {"nObj":2,"erros":[{"title":"t","code":"VSN-001","detail":"d"}]}],
            "total":{"vRBSNtot":"1000.00","vBC":"1000.00","vIBSSNtot":"1.00","vIBSSNtotPendSusp":"2.00",
            "vCBSSNtot":"3.00","vCBSSNtotPendSusp":"4.00","totalIs":"5.00","totalTributos":"9.00"}}
            """.ReplaceLineEndings(""),
            JsonSerializer.Serialize(saida, Json));
    }

    [Fact]
    public void Totalizar_semTribCalcENulo_eSemValoresOmiteOTotal()
    {
        Assert.Null(TotalSimplesDomain.Totalizar([new(1, null, null, null, null)]));
        var total = TotalSimplesDomain.Totalizar(
            [new(1, null, null, new() { VRBSNitem = N("10"), TpRBSN = 1, TpRBSNDescricao = "d" }, null)])!;
        Assert.Equal(("10", null, null), (total.VRBSNtot?.ToString(), total.VBC, total.TotalTributos));
    }

    [Fact]
    public void ResolucaoNaoAssistida_pelaInterface_escreveNulosEAliquotaIntegral()
    {
        ResolucaoAliquotasDomain resolucao = new ResolucaoAliquotasNaoAssistidoDomain
        {
            Itens = [new() { Numero = 1, PIBSSN = N("0.123456789012"), Motivo = MotivoResolucaoAliquota.RESOLVIDA }],
            Avisos = null!,
        };

        Assert.Equal(
            """
            {"fatorR":null,"indSublimite":false,"itens":[{"numero":1,"cAtivSN":null,"anexoAplicado":null,
            "tipoAliquota":null,"regraAliquota":null,"pIBSSN":"0.123456789012","pCBSSN":null,"motivo":"RESOLVIDA",
            "avisos":[]}],"avisos":[]}
            """.ReplaceLineEndings(""),
            JsonSerializer.Serialize(resolucao, Json));
    }

    [Fact]
    public void ValorNegativo_recusadoPelosDoisSerializadores()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => JsonSerializer.Serialize(new ImpostoSeletivoSimplesDomain(N("-1")), Json));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => JsonSerializer.Serialize(Tributos() with { PIBSSN = N("-0.1") }, Json));
    }
}
