using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Estado do item, motivo (só no NAO_CALCULADO) e tributos.</summary>
public record ResultadoCalculoSimples(
    EstadoItemSimplesEnum EstadoItem, MotivoEstadoSimplesDomain? MotivoEstado, TributosSimplesDomain TribCalc);
