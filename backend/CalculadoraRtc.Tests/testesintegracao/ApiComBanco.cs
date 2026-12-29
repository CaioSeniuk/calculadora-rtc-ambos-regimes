using CalculadoraRtc.Api.Config;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;

namespace CalculadoraRtc.Tests.TestesIntegracao;

// A API sobre um banco recém-gerado; inclui o SondaController do projeto de testes, salvo se ComSonda for falso.
public class ApiComBanco : WebApplicationFactory<Program>
{
    private readonly BancoGerado _banco = new();

    public BancoGerado Banco => _banco;

    protected virtual bool ComSonda => true;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting(InjecaoDependencias.ChaveArquivoBanco, _banco.Arquivo);
        if (ComSonda)
            builder.ConfigureTestServices(services =>
                services.AddControllers().AddApplicationPart(typeof(SondaController).Assembly));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
            _banco.Dispose();
    }
}
