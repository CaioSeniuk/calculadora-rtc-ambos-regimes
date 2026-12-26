using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Output;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

public record ResultadoCalculoSimples(
    EstadoItemSimplesEnum EstadoItem, MotivoEstadoSimplesDomain? MotivoEstado, TributosSimplesDomain TribCalc);
