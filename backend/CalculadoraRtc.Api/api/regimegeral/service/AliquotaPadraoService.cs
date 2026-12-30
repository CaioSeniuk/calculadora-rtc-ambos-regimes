using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service;

/// <summary><see cref="ValorPadrao"/> já vem com a forma de aplicação resolvida sobre a referência.</summary>
public record AliquotaResultado(BigDecimal ValorReferencia, BigDecimal? ValorPadrao, FormaAplicacaoEnum? FormaAplicacao)
{
    public BigDecimal ValorAplicavel => ValorPadrao ?? ValorReferencia;
}

public class AliquotaPadraoService(AliquotaPadraoRepository repositorio)
{
    /// <summary>Alíquota própria do ente sobre a de referência. Exemplo: <c>Buscar(3, 35, null, data)</c>.</summary>
    public AliquotaResultado Buscar(long idTributo, long? codigoUf, long? municipio, DateOnly data) => Resolver(
        repositorio.Buscar(idTributo, codigoUf, municipio, data)
            ?? throw new AliquotaNaoEncontradaException(idTributo, codigoUf, municipio, data));

    /// <summary>Exemplo: referência 10 com ACRESCIMO de 2 resulta em 12.</summary>
    public static AliquotaResultado Resolver(LinhaAliquotaPadrao linha)
    {
        var (referencia, propria, forma) = linha;
        ExigirNaoNegativa(referencia, "de referência");
        if (propria is not { } valor)
            return forma is null
                ? new(referencia, null, null)
                : throw new AliquotaPadraoNaoEncontradaException();
        ExigirNaoNegativa(valor, "padrão");
        var aplicavel = forma switch
        {
            FormaAplicacaoEnum.ACRESCIMO => referencia + valor,
            FormaAplicacaoEnum.DECRESCIMO => referencia - valor,
            FormaAplicacaoEnum.SUBSTITUICAO => valor,
            _ => throw new InvalidOperationException("Forma de aplicação da alíquota própria não definida"),
        };
        ExigirNaoNegativa(aplicavel, "aplicável resultante");
        return new(referencia, aplicavel, forma);
    }

    private static void ExigirNaoNegativa(BigDecimal valor, string qual)
    {
        if (valor.CompareTo(BigDecimal.Zero) < 0)
            throw new AliquotaNegativaException($"Alíquota {qual} não pode ter valor negativo");
    }
}
