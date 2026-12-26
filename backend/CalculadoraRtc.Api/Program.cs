using CalculadoraRtc.Api.Shared.Db;

// O dotnet run executa na pasta do projeto; o destino é o mesmo caminho relativo do Java.
if (args is ["gerar-banco"])
{
    MigracaoBancoDados.Gerar("../flyway/sql", "calculadora/db/calculadora-pro.db");
    return;
}

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
