using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

/// <summary>Código estável e descrição já resolvida do item NAO_CALCULADO.</summary>
public record MotivoEstadoSimplesDomain(MotivoNaoCalculoSimplesEnum Codigo, string Descricao);
