using System.Net;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Recusas, catálogo de erros e formato de entrada.
public partial class SimplesNacionalControllerTest
{
    [Fact]
    public async Task DeveRetornar422ParaRegimeRegular()
    {
        var json = """
                {
                  "id": "abc",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "tpRegimeIBSCBS": "1",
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
            .Valor("errors[0].code", "VSN-019");
    }

    [Fact]
    public async Task DeveRetornar422ParaTpDocNaoSuportado()
    {
        foreach (var tpDoc in new[] { "97", "83" })
        {
            var json = """
                    {
                      "id": "abc",
                      "versao": "2.0.0",
                      "data": "2027-03-15",
                      "tpDoc": "%s",
                      "CRT": "1",
                      "itens": [
                        {
                          "numero": 1,
                          "cClassTrib": "000001",
                          "baseCalculo": "1000.00",
                          "valorImpostoSeletivo": "0.00"
                        }
                      ]
                    }
                    """.Formatado(tpDoc);

            (await Post(json))
                .Status(HttpStatusCode.UnprocessableEntity)
                .Valor("errors[0].code", "VSN-015");
        }
    }

    [Fact]
    public async Task DeveRetornar422ParaTpDocSemTratamento()
    {
        foreach (var tpDoc in new[] { "77", "94", "95", "96" })
        {
            var json = """
                    {
                      "id": "abc",
                      "versao": "2.0.0",
                      "data": "2027-03-15",
                      "tpDoc": "%s",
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
                    """.Formatado(tpDoc);

            (await Post(json))
                .Status(HttpStatusCode.UnprocessableEntity)
                .Valor("errors[0].code", "VSN-015")
                .Valor("errors[0].pointer", "#/tpDoc");
        }
    }

    [Fact]
    public async Task DeveRetornar422QuandoListaDeItensVazia()
    {
        var json = """
                {
                  "id": "abc",
                  "versao": "2.0.0",
                  "data": "2027-03-15",
                  "tpDoc": "55",
                  "CRT": "1",
                  "itens": []
                }
                """;

        (await Post(json))
            .Status(HttpStatusCode.UnprocessableEntity)
            .Valor("errors[0].code", "VSN-011");
    }

    [Fact]
    public async Task DeveRetornar422ParaDataAnteriorATodaVigencia()
    {
        foreach (var data in new[] { "2025-06-01", "2025-12-31", "2026-06-01", "2026-12-31" })
        {
            var json = """
                    {
                      "id": "abc",
                      "versao": "2.0.0",
                      "data": "%s",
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
                    """.Formatado(data);

            (await Post(json))
                    .Status(HttpStatusCode.UnprocessableEntity)
                    .Valor("errors[0].code", "VSN-015")
                    .Valor("errors[0].pointer", "#/tpDoc");
        }
    }

    [Fact]
    public async Task DeveConsultarCatalogoDeErros()
    {
        (await Get("/erros?codigo=VSN-025"))
            .Status(HttpStatusCode.OK)
            .Valor("codigo", "VSN-025")
            .Valor("titulo", "Parametrização de compra governamental indisponível para a data");
    }

    [Fact]
    public async Task DeveConsultarErroDeParametrizacaoIndisponivel()
    {
        (await Get("/erros?codigo=VSN-026"))
            .Status(HttpStatusCode.OK)
            .Valor("codigo", "VSN-026")
            .Valor("titulo", "Parametrização do cálculo do Simples Nacional indisponível para a data");
    }

    [Fact]
    public async Task DeveConsultarErroDeClassificacaoNaoImplementada()
    {
        (await Get("/erros?codigo=VSN-027"))
            .Status(HttpStatusCode.OK)
            .Valor("codigo", "VSN-027")
            .Valor("titulo", "cClassTrib sem tratamento implementado no cálculo do Simples Nacional");
    }

    [Fact]
    public async Task DeveRetornar404ParaCodigoDeErroDesconhecido()
    {
        (await Get("/erros?codigo=VSN-008"))
            .Status(HttpStatusCode.NotFound);
    }

    // O documento OpenAPI declara "codigo" obrigatório: a API precisa recusar a falta dele.
    [Fact]
    public async Task DeveRecusarConsultaDeErroSemCodigo()
    {
        (await Get("/erros"))
            .Status(HttpStatusCode.BadRequest)
            .Valor("errors[0].pointer", "#/codigo");
    }

    [Fact]
    public async Task AliquotaIntegralNaEntrada_eUsadaComTodasAsCasas_eApresentadaCom4()
    {
        (await Post(Operacao("2027-04-15", Item(1, "987654.32", "0.00", "0.01867380622521988789135487",
                        "1.6839379378389463610262954"))))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].estadoItem", "CALCULADO")
            .Valor("objetos[0].tribCalc.pCBSSN", "1.6839")
            .Valor("objetos[0].tribCalc.vCBSSN", "16631.49")
            .Valor("objetos[0].tribCalc.pIBSSN", "0.0187")
            .Valor("objetos[0].tribCalc.vIBSSN", "184.43");
    }

    [Fact]
    public async Task TotaisSaoASomaDosValoresFiscaisDosItens()
    {
        (await Post(Operacao("2027-04-15", Item(1, "160.40", "0.00", "1.25", "2.75") + ","
                        + Item(2, "160.40", "0.00", "1.25", "2.75") + "," + Item(3, "100.01", "0.00", "1.25", "2.75"))))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].tribCalc.vIBSSN", "2.00")
            .Valor("objetos[0].tribCalc.vCBSSN", "4.41")
            .Valor("objetos[0].tribCalc.totalItem", "6.41")
            .Valor("objetos[2].tribCalc.totalItem", "4.00")
            .Valor("total.vIBSSNtot", "5.25")
            .Valor("total.vCBSSNtot", "11.57")
            .Valor("total.totalTributos", "16.82");
    }

    [Fact]
    public async Task EntradaForaDoFormato_eErroDeItem_semConverterNotacaoCientifica()
    {
        (await Post(Operacao("2027-04-15",
                        Item(1, "1000.00", "0.00", "1.25", "1E+100000000") + ","
                                + Item(2, "1E+100000000", "0.00", "1.25", "2.75") + ","
                                + Item(3, "1000.005", "0.00", "1.25", "2.75") + ","
                                + Item(4, "1000.00", "0.001", "1.25", "2.75") + ","
                                + Item(5, "1000.00", "0.00", "1234.5", "2.75") + ","
                                + Item(6, "1000.00", "0.00", "1.25", "-2.75") + ","
                                + Item(7, "1000.00", "0.00", "1.25", "2." + new string('1', 34)) + ","
                                + Item(8, "1000.00", "0.00", "1.25", "2." + new string('1', 35)))))
            .Status(HttpStatusCode.OK)
            .Valor("objetos[0].erros[0].code", "VSN-005")
            .Contem("objetos[0].erros[0].detail", "sem notação científica")
            .Valor("objetos[1].erros[0].code", "VSN-002")
            .Valor("objetos[2].erros[0].code", "VSN-002")
            .Valor("objetos[3].erros[0].code", "VSN-003")
            .Valor("objetos[4].erros[0].code", "VSN-007")
            .Valor("objetos[5].erros[0].code", "VSN-005")
            .Contem("objetos[5].erros[0].detail", "não pode ser negativo")
            .Valor("objetos[6].estadoItem", "CALCULADO")
            .Valor("objetos[7].erros[0].code", "VSN-005");
    }
}
