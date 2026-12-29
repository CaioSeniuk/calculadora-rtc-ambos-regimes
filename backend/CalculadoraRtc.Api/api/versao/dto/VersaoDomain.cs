namespace CalculadoraRtc.Api.Versao.Dto;

public record VersaoDomain(
    string VersaoApp,
    string VersaoDb,
    string DescricaoVersaoDb,
    string DataVersaoDb,
    string ArquivoDb,
    string Ambiente)
{
    /// <summary>Versão do aplicativo</summary>
    /// <example>"0.0.0-SNAPSHOT"</example>
    public string VersaoApp { get; init; } = VersaoApp;

    /// <summary>Versão do banco de dados</summary>
    /// <example>"1.0.0"</example>
    public string VersaoDb { get; init; } = VersaoDb;

    /// <summary>Descrição da versão do banco de dados</summary>
    /// <example>"Versão de homologação"</example>
    public string DescricaoVersaoDb { get; init; } = DescricaoVersaoDb;

    /// <summary>Data da versão do banco de dados</summary>
    /// <example>"2026-01-01"</example>
    public string DataVersaoDb { get; init; } = DataVersaoDb;

    /// <summary>Arquivo do banco de dados em uso: calculadora-pro.db (vigências corretas) ou calculadora-nonpro.db (vigências retroativas)</summary>
    /// <example>"calculadora-pro.db"</example>
    public string ArquivoDb { get; init; } = ArquivoDb;

    /// <summary>Ambiente da aplicação</summary>
    /// <example>"Online"</example>
    public string Ambiente { get; init; } = Ambiente;
}
