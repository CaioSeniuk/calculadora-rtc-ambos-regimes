using System.Net;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Atividades, estados do item e totalização.
public partial class SimplesNacionalControllerTest
{
    [Fact]
    public async Task DeveResolverTpRBSNPelaLinhaDaCbsQuandoCodigoColideComImpostoSeletivo()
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
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.tpRBSN", 1)
            .Valor("objetos[0].tribCalc.vIBSSN", "12.50")
            .Valor("objetos[0].tribCalc.vCBSSN", "27.50");
    }

    [Fact]
    public async Task DeveCalcularCAtivSN90ComTpRBSN0()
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
                      "cAtivSN": "90",
                      "cClassTrib": "410001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.vRBSNitem", "0.00")
            .Valor("objetos[0].tribCalc.tpRBSN", 0)
            .Valor("objetos[0].tribCalc.tpRBSNDescricao", "Não é receita bruta")
            .Valor("objetos[0].tribCalc.vBC", "0.00")
            .Valor("objetos[0].tribCalc.vIBSSN", "0.00")
            .Valor("objetos[0].tribCalc.vCBSSN", "0.00");
    }

    [Fact]
    public async Task DeveAcumularErroDeValidacaoNoItemEIgnorarNaTotalizacao()
    {
        var json = """
                {
                  "id": "abc",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "itens": [
                    {
                      "numero": 1,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "-10.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    },
                    {
                      "numero": 2,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    },
                    {
                      "numero": 3,
                      "cAtivSN": "99",
                      "cClassTrib": "000001",
                      "baseCalculo": "500.00",
                      "valorImpostoSeletivo": "0.00"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].nObj", 1)
            .Valor("objetos[0].estadoItem", "INCONSISTENCIA_ENTRADA")
            .Valor("objetos[0].erros[0].code", "VSN-002")
            .Ausente("objetos[0].tribCalc")
            .Valor("objetos[1].estadoItem", "CALCULADO")
            .Valor("objetos[2].estadoItem", "NAO_CALCULADO")
            .Valor("total.vRBSNtot", "1500.00")
            .Valor("total.vBC", "1000.00")
            .Valor("total.vIBSSNtot", "12.50")
            .Valor("total.totalTributos", "40.00");
    }

    [Fact]
    public async Task DeveRetornarNaoImplementadoParaCClassTribComTratamentoSemImplementacao()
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
                      "cClassTrib": "620001",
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
            .Valor("objetos[0].nObj", 1)
            .Valor("objetos[0].estadoItem", "NAO_IMPLEMENTADO")
            .Tamanho("objetos[0].erros", 1)
            .Valor("objetos[0].erros[0].code", "VSN-027")
            .Valor("objetos[0].erros[0].pointer", "#/itens/0/cClassTrib")
            .TerminaCom("objetos[0].erros[0].type", "/calculadora/observabilidade/simples-nacional/erros?codigo=VSN-027")
            .Ausente("objetos[0].tribCalc")
            .Ausente("total");
    }

    [Fact]
    public async Task NaoImplementadoTemPrioridadeSobreValidacoesDoItemENaoAfetaOsDemais()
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
                      "cClassTrib": "620001",
                      "baseCalculo": "-10.00",
                      "valorImpostoSeletivo": "0.00"
                    },
                    {
                      "numero": 2,
                      "cAtivSN": "01",
                      "cClassTrib": "000001",
                      "baseCalculo": "1000.00",
                      "valorImpostoSeletivo": "0.00",
                      "pIBSSN": "1.25",
                      "pCBSSN": "2.75"
                    },
                    {
                      "numero": 3,
                      "cAtivSN": "99",
                      "cClassTrib": "800001",
                      "baseCalculo": "500.00",
                      "valorImpostoSeletivo": "0.00"
                    }
                  ]
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "NAO_IMPLEMENTADO")
            .Tamanho("objetos[0].erros", 1)
            .Valor("objetos[0].erros[0].code", "VSN-027")
            .Ausente("objetos[0].tribCalc")
            .Valor("objetos[1].estadoItem", "CALCULADO")
            .Valor("objetos[2].estadoItem", "NAO_IMPLEMENTADO")
            .Valor("objetos[2].erros[0].code", "VSN-027")
            .Valor("objetos[2].erros[0].pointer", "#/itens/2/cClassTrib")
            .Valor("total.vRBSNtot", "1000.00")
            .Valor("total.vBC", "1000.00")
            .Valor("total.vIBSSNtot", "12.50")
            .Valor("total.vCBSSNtot", "27.50")
            .Valor("total.totalTributos", "40.00");
    }

    [Fact]
    public async Task TributacaoEmDocumentoEspecificoCalculaEmNfseSemVsn027()
    {

        var json = """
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
                      "cClassTrib": "820001",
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
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Ausente("objetos[0].erros")
            .Valor("objetos[0].tribCalc.vRBSNitem", "1000.00")
            .Valor("objetos[0].tribCalc.tpRBSN", 9)
            .Valor("objetos[0].tribCalc.tpRBSNDescricao", "Fornecimento incompatível com SN")
            .Valor("objetos[0].tribCalc.vBC", "0.00")
            .Valor("objetos[0].tribCalc.vIBSSN", "0.00")
            .Valor("objetos[0].tribCalc.vCBSSN", "0.00")
            .Valor("total.vRBSNtot", "1000.00")
            .Valor("total.vBC", "0.00")
            .Valor("total.vIBSSNtot", "0.00")
            .Valor("total.vCBSSNtot", "0.00")
            .Valor("total.totalTributos", "0.00");
    }

    [Fact]
    public async Task NaoImplementadoTambemEmNfse()
    {
        var json = """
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
                      "cClassTrib": "800001",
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
            .Valor("objetos[0].estadoItem", "NAO_IMPLEMENTADO")
            .Valor("objetos[0].erros[0].code", "VSN-027")
            .Ausente("total");
    }

    [Fact]
    public async Task CClassTribEncerradoEm2026NaoEhNaoImplementado_ehForaDeVigencia()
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
                      "cClassTrib": "220001",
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
            .Valor("objetos[0].estadoItem", "INCONSISTENCIA_ENTRADA")
            .Valor("objetos[0].erros[0].code", "VSN-021");
    }
}
