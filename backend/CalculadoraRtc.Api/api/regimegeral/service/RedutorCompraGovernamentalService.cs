using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

public class RedutorCompraGovernamentalService(RedutorCompraGovernamentalRepository repositorio)
{
    /// <summary>Zero fora de compra governamental. Exemplo: <c>Buscar(true, data)</c>.</summary>
    public BigDecimal Buscar(bool compraGovernamental, DateOnly data) => !compraGovernamental
        ? BigDecimal.Zero
        : repositorio.Buscar(data) ?? throw new InvalidOperationException(
            $"Redutor de compra governamental não encontrada para a data {data:yyyy-MM-dd}");
}
