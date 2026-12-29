namespace CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;

// Forma do corpo de erro no documento OpenAPI; o que trafega é o ProblemDetails do ASP.NET.
// Sem comentário XML: ele viraria a descrição do schema, que o contrato do Java não tem.
public record ProblemDetail
{
    public Uri? Type { get; init; }
    public string? Title { get; init; }
    public int Status { get; init; }
    public string? Detail { get; init; }
    public Uri? Instance { get; init; }
    public DateTimeOffset? Timestamp { get; init; }
    public IReadOnlyList<ErroDetalhe>? Errors { get; init; }
}
