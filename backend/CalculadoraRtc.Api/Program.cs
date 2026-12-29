using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Shared.ExceptionHandler;

// O dotnet run executa na pasta do projeto; o destino é o mesmo caminho relativo do Java.
if (args is ["gerar-banco"])
{
    MigracaoBancoDados.Gerar("../flyway/sql", "calculadora/db/calculadora-pro.db");
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApiDaCalculadora();
builder.Services.AddApiHttp().AddServicosCalculo();

var app = builder.Build();

// Sem o banco a API não sobe, em vez de falhar na primeira requisição.
app.Services.GetRequiredService<BancoReferencia>();

app.UseExceptionHandler(_ => { });
app.UseStatusCodePages(ApiExceptionHandler.RotaRecusada);

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// context-path do Java.
app.MapGroup("/api").MapControllers();

app.Run();
