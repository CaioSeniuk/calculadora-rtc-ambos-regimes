namespace CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;

/// <summary>Tipos de ente governamental aceitos nas compras governamentais; o número é o código do leiaute.</summary>
public enum TipoEnteGovernamental
{
    UNIAO = 1,
    ESTADO = 2,
    DISTRITO_FEDERAL = 3,
    MUNICIPIO = 4,
    CONSORCIO_PUBLICO = 5,
    COMITE_GESTOR_IBS = 6,
}

public static class TipoEnteGovernamentalExtensions
{
    /// <summary>Ente que vale no cálculo do IBS e da CBS. Exemplo: <c>DISTRITO_FEDERAL.EnteEquivalente()</c> é <c>ESTADO</c>.</summary>
    public static TipoEnteGovernamental EnteEquivalente(this TipoEnteGovernamental ente) => ente switch
    {
        TipoEnteGovernamental.DISTRITO_FEDERAL => TipoEnteGovernamental.ESTADO,
        TipoEnteGovernamental.CONSORCIO_PUBLICO or TipoEnteGovernamental.COMITE_GESTOR_IBS =>
            TipoEnteGovernamental.MUNICIPIO,
        _ => ente,
    };
}
