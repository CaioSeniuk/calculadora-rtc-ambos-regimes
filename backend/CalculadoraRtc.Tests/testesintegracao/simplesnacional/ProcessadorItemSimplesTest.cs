using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Service;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

public class ProcessadorItemSimplesTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    [Fact]
    public void ItemClassico_eCalculadoComOBancoGerado()
    {
        var data = new DateOnly(2027, 3, 15);
        var parametros = api.Services.GetRequiredService<ParametroCalculoSimplesService>();
        var regime = parametros.BuscarRegimeApuracao(RegimeCalculoSimplesEnum.CRT_1, data)!;
        var contexto = new ContextoItemSimples(data, 55, regime, null, null, "NFe", false);
        var item = new ItemSimplesInput
        {
            Numero = 1,
            CAtivSN = "01",
            CClassTrib = "000001",
            BaseCalculo = "1000.00",
            ValorImpostoSeletivo = "0",
            PIBSSN = "1.25",
            PCBSSN = "2.75",
        };

        var objeto = api.Services.GetRequiredService<ProcessadorItemSimples>().Processar(item, 0, contexto, "");

        Assert.Null(objeto.Erros);
        Assert.Equal(EstadoItemSimplesEnum.CALCULADO, objeto.EstadoItem);
    }
}
