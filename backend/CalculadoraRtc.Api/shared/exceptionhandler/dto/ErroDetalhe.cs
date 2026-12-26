namespace CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;

public record ErroDetalhe(string? Type, string? Title, string? Code, string? Pointer, string? Detail);
