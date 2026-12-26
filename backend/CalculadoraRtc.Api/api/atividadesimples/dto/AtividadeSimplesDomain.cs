using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.AtividadeSimples.Dto;

public record AtividadeSimplesDomain(
    string Codigo,
    int Ordem,
    string Descricao,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] string? AnexoSemFatorR,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.Never)] string? AnexoComFatorR,
    bool SujeitaFatorR,
    string RotuloAnexo,
    string RotuloCurtoAnexo,
    bool Disponivel,
    IReadOnlyList<string> AnexosFaltantes,
    ModoFatorR ModoFatorR,
    IReadOnlyList<string> TpDocsAdmissiveis,
    bool? AdmissivelNoDocumento,
    bool? CompativelComClassTrib);
