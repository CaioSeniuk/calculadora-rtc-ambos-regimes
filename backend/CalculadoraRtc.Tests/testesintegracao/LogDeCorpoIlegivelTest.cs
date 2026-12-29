using System.Collections.Concurrent;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace CalculadoraRtc.Tests.TestesIntegracao;

public class LogDeCorpoIlegivelTest(ApiComBanco api) : IClassFixture<ApiComBanco>
{
    private const string Rota = "/api/calculadora/observabilidade/simples-nacional/nao-assistido";

    // A resposta é genérica de propósito; sem o log ninguém descobre qual campo falhou.
    [Fact]
    public async Task CorpoIlegivelDeveRegistrarOCampoSemOValorEnviado()
    {
        var registros = new RegistrosDeLogFalsos();
        using var comRegistros = api.WithWebHostBuilder(builder =>
            builder.ConfigureLogging(logs => logs.AddProvider(registros)));
        var corpo = new StringContent("""{"itens":[{"numero":"segredo"}]}""", Encoding.UTF8, "application/json");

        var resposta = await comRegistros.CreateClient().PostAsync(Rota, corpo);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var aviso = Assert.Single(registros.Avisos, texto => texto.Contains(Rota));
        Assert.Contains("$.itens[0].numero", aviso);
        Assert.DoesNotContain("segredo", aviso);
    }

    private sealed class RegistrosDeLogFalsos : ILoggerProvider, ILogger
    {
        public ConcurrentQueue<string> Avisos { get; } = new();

        public ILogger CreateLogger(string categoryName) => this;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception,
            Func<TState, Exception?, string> formatter)
        {
            if (logLevel == LogLevel.Warning) Avisos.Enqueue(formatter(state, exception));
        }

        public void Dispose()
        {
        }
    }
}
