namespace CalculadoraRtc.Api.Versao.Dto;

public record VersaoDomain(
    string VersaoApp,
    string VersaoDb,
    string DescricaoVersaoDb,
    string DataVersaoDb,
    string ArquivoDb,
    string Ambiente);
