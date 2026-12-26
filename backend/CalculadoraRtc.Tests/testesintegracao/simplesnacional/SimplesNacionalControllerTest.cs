using System.Net;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Porte de SimplesNacionalControllerTest.java, com as mesmas entradas e valores.
public partial class SimplesNacionalControllerTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private readonly ClienteSimples _cliente = new(api.CreateClient());

    private Task<RespostaJson> Post(string json) => _cliente.Calcular(json);

    private Task<RespostaJson> Get(string caminho) => _cliente.Obter(caminho);

    private static string Operacao(string data, string itens) => """
        {
          "id": "507f1f77bcf86cd799439011",
          "versao": "2.0.0",
          "data": "%s",
          "tpDoc": "55",
          "CRT": "1",
          "itens": [ %s ]
        }
        """.Formatado(data, itens);

    private static string Item(int numero, string @base, string vIs, string pIbs, string pCbs) => """
        { "numero": %d, "cAtivSN": "01", "cClassTrib": "000001", "baseCalculo": "%s",
          "valorImpostoSeletivo": "%s", "pIBSSN": "%s", "pCBSSN": "%s" }
        """.Formatado(numero, @base, vIs, pIbs, pCbs);

    [Fact]
    public async Task DeveCalcularCaminhoFelizCrt1ComImpostoSeletivoForaDaReceitaBruta()
    {
        var json = """
                {
                  "id": "507f1f77bcf86cd799439011",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "950.00",
                      "valorImpostoSeletivo": "50.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("oper.data", "2027-03-15")
            .Valor("oper.tpDoc", "55")
            .Valor("oper.CRT", "1")
            .Ausente("oper.tpRegimeIBSCBS")
            .Valor("objetos[0].nObj", 1)
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.vRBSNitem", "950.00")
            .Valor("objetos[0].tribCalc.tpRBSN", 1)
            .Valor("objetos[0].tribCalc.tpRBSNDescricao", "Receita bruta - interna")
            .Valor("objetos[0].tribCalc.vBC", "950.00")
            .Valor("objetos[0].tribCalc.pIBSSN", "1.25")
            .Valor("objetos[0].tribCalc.vIBSSN", "11.88")
            .Valor("objetos[0].tribCalc.vIBSPendSusp", "0.00")
            .Valor("objetos[0].tribCalc.pCBSSN", "2.75")
            .Valor("objetos[0].tribCalc.vCBSSN", "26.12")
            .Valor("objetos[0].tribCalc.vCBSPendSusp", "0.00")
            .Valor("objetos[0].tribCalc.IS.valor", "50.00")
            .Valor("objetos[0].tribCalc.totalItem", "88.00")
            .Valor("total.vRBSNtot", "950.00")
            .Valor("total.vBC", "950.00")
            .Valor("total.vIBSSNtot", "11.88")
            .Valor("total.vIBSSNtotPendSusp", "0.00")
            .Valor("total.vCBSSNtot", "26.12")
            .Valor("total.vCBSSNtotPendSusp", "0.00")
            .Valor("total.totalIs", "50.00")
            .Valor("total.totalTributos", "88.00");
    }

    [Fact]
    public async Task DeveManterImpostoSeletivoForaDaReceitaBrutaTambemAPartirDe2028()
    {
        var json = """
                {
                  "id": "507f1f77bcf86cd799439011",
                  "versao": "2.0.0",
                  "data": "2028-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "950.00",
                      "valorImpostoSeletivo": "50.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("oper.data", "2028-03-15")
            .Valor("objetos[0].nObj", 1)
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.vRBSNitem", "950.00")
            .Valor("objetos[0].tribCalc.tpRBSN", 1)
            .Valor("objetos[0].tribCalc.tpRBSNDescricao", "Receita bruta - interna")
            .Valor("objetos[0].tribCalc.vBC", "950.00")
            .Valor("objetos[0].tribCalc.pIBSSN", "1.25")
            .Valor("objetos[0].tribCalc.vIBSSN", "11.88")
            .Valor("objetos[0].tribCalc.vIBSPendSusp", "0.00")
            .Valor("objetos[0].tribCalc.pCBSSN", "2.75")
            .Valor("objetos[0].tribCalc.vCBSSN", "26.12")
            .Valor("objetos[0].tribCalc.vCBSPendSusp", "0.00")
            .Valor("objetos[0].tribCalc.IS.valor", "50.00")
            .Valor("objetos[0].tribCalc.totalItem", "88.00")
            .Valor("total.vRBSNtot", "950.00")
            .Valor("total.vBC", "950.00")
            .Valor("total.vIBSSNtot", "11.88")
            .Valor("total.vIBSSNtotPendSusp", "0.00")
            .Valor("total.vCBSSNtot", "26.12")
            .Valor("total.vCBSSNtotPendSusp", "0.00")
            .Valor("total.totalIs", "50.00")
            .Valor("total.totalTributos", "88.00");
    }

    [Fact]
    public async Task DeveIgnorarCampoDesconhecidoPRedutorEAplicarApenasODeslocamento()
    {
        var json = """
                {
                  "id": "507f1f77bcf86cd799439011",
                  "versao": "2.0.0",
                  "data": "2029-06-01",
                  "tpDoc": "55",
                  "CRT": "1",
                  "tpEnteGov": "2",
                  "pRedutor": "0.50",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("oper.tpEnteGov", "2")
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.pIBSSN", "1.525")
            .Valor("objetos[0].tribCalc.vIBSSN", "15.25")
            .Valor("objetos[0].tribCalc.pCBSSN", "2.475")
            .Valor("objetos[0].tribCalc.vCBSSN", "24.75");
    }

    [Fact]
    public async Task DeveRetornar422ParaTpEnteGovInvalido()
    {
        var json = """
                {
                  "id": "abc",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "tpEnteGov": "7",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.UnprocessableEntity)
            .Valor("errors[0].code", "VSN-024");
    }

    [Fact]
    public async Task DeveRetornarNaoCalculadoParaCAtivSNSemLinhaNoCatalogo()
    {
        var json = """
                {
                  "id": "507f1f77bcf86cd799439011",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "99",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "NAO_CALCULADO")
            .Valor("objetos[0].tribCalc.vRBSNitem", "1000.00")
            .Valor("objetos[0].tribCalc.tpRBSN", 1)
            .Valor("objetos[0].tribCalc.tpRBSNDescricao", "Receita bruta - interna")
            .Ausente("objetos[0].tribCalc.vBC")
            .Ausente("objetos[0].tribCalc.vIBSSN")
            .Ausente("objetos[0].tribCalc.vCBSSN")
            .Ausente("objetos[0].tribCalc.IS")
            .Valor("total.vRBSNtot", "1000.00")
            .Ausente("total.vBC")
            .Ausente("total.vIBSSNtot")
            .Ausente("total.totalTributos");
    }

    [Fact]
    public async Task AtividadeSemVinculoAlgum_naoCalculadaEmNenhumDocumentoHabilitado()
    {
        foreach (var cAtivSN in new[] { "05", "06" })
        {
            foreach (var tpDoc in new[] { "55", "65", "91" })
            {
                var json = """
                        {
                          "id": "507f1f77bcf86cd799439011",
                          "versao": "2.0.0",
                          "data": "2027-03-15",
                          "tpDoc": "%s",
                          "CRT": "1",
                          "itens": [
                            {
                              "numero": 1,
                              "cAtivSN": "%s",
                              "cClassTrib": "000001",
                              "baseCalculo": "1000.00",
                              "valorImpostoSeletivo": "0.00",
                              "pIBSSN": "1.25",
                              "pCBSSN": "2.75"
                            }
                          ]
                        }
                        """.Formatado(tpDoc, cAtivSN);

                (await Post(json))
                    .Status(HttpStatusCode.OK)
                    .Valor("objetos[0].estadoItem", "NAO_CALCULADO")
                    .Valor("objetos[0].tribCalc.vRBSNitem", "1000.00")
                    .Ausente("objetos[0].tribCalc.vIBSSN")
                    .Ausente("objetos[0].erros");
            }
        }
    }

    [Fact]
    public async Task AtividadeVinculadaCalculaNoDocumentoCertoENaoCalculaNoErrado()
    {
        var operacaoNfse = """
                {
                  "id": "507f1f77bcf86cd799439011",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "91",
                  "CRT": "1",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "07",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    }
                  ]
                }
                """;

        (await Post(operacaoNfse))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.vIBSSN", "12.50")
            .Valor("objetos[0].tribCalc.vCBSSN", "27.50");

        (await Post(operacaoNfse.Replace("\"tpDoc\": \"91\"", "\"tpDoc\": \"55\"")))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "NAO_CALCULADO")
            .Ausente("objetos[0].erros");
    }

    [Fact]
    public async Task Codigo90CalculaEmNfeNfceENfse()
    {
        foreach (var tpDoc in new[] { "55", "65", "91" })
        {
            var json = """
                    {
                      "id": "507f1f77bcf86cd799439011",
                      "versao": "2.0.0",
                      "data": "2027-03-15",
                      "tpDoc": "%s",
                      "CRT": "1",
                      "itens": [
                        {
                          "numero": 1,
                          "cAtivSN": "90",
                          "cClassTrib": "410001",
                          "baseCalculo": "1000.00",
                          "valorImpostoSeletivo": "0.00"
                        }
                      ]
                    }
                    """.Formatado(tpDoc);

            (await Post(json))
                .Status(HttpStatusCode.OK)
                .Valor("objetos[0].estadoItem", "CALCULADO")
                .Valor("objetos[0].tribCalc.vRBSNitem", "0.00")
                .Valor("objetos[0].tribCalc.tpRBSN", 0);
        }
    }
}
