using System.Net;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

public partial class SimplesNacionalControllerTest
{
    // Regressão: o Java (e o port) respondiam 500 para um elemento nulo em itens.
    [Fact]
    public async Task DeveApontarOsErrosDoItemQuandoItemForNulo()
    {
        var json = """
                {"id":"507f1f77bcf86cd799439011","versao":"2.0.0","data":"2027-03-15","tpDoc":"55",
                 "CRT":"1","itens":[null]}
                """;

        (await Post(json))
            .Status(HttpStatusCode.OK)
            .Tamanho("objetos", 1)
            .Valor("objetos[0].nObj", 1)
            .Contem("objetos[0].erros[0].pointer", "/itens/0");
    }
}
