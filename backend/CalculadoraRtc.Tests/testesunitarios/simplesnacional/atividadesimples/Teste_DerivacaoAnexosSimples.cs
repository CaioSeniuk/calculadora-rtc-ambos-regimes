using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.AtividadeSimples;

public class Teste_DerivacaoAnexosSimples
{
    [Theory]
    [InlineData("V", "III", "I,II", false, "III,V", ModoFatorR.INDISPONIVEL)]
    [InlineData("V", "III", "I,V", true, "III", ModoFatorR.INDISPONIVEL)]
    [InlineData("V", "III", "I,III", true, "V", ModoFatorR.OBRIGATORIO)]
    [InlineData("V", "III", "III,V", true, "", ModoFatorR.OPCIONAL)]
    [InlineData("V", "III", null, true, "", ModoFatorR.OPCIONAL)]
    [InlineData("V", "III", "", false, "III,V", ModoFatorR.INDISPONIVEL)]
    [InlineData("V", "III", "IV", false, "III,V", ModoFatorR.INDISPONIVEL)]
    [InlineData("I", null, "I,II", true, "", ModoFatorR.NAO_APLICAVEL)]
    [InlineData("I", null, "II,III", false, "I", ModoFatorR.NAO_APLICAVEL)]
    [InlineData("I", null, null, true, "", ModoFatorR.NAO_APLICAVEL)]
    [InlineData(null, null, null, true, "", ModoFatorR.NAO_APLICAVEL)]
    [InlineData(null, null, "", true, "", ModoFatorR.NAO_APLICAVEL)]
    [InlineData(null, null, "I,V", true, "", ModoFatorR.NAO_APLICAVEL)]
    public void Derivar(string? semFatorR, string? comFatorR, string? anexos, bool disponivel, string faltantes,
        ModoFatorR modo)
    {
        var derivacao = DerivacaoAnexosSimples.Derivar(
            semFatorR, comFatorR, anexos?.Split(',', StringSplitOptions.RemoveEmptyEntries));

        Assert.Equal(disponivel, derivacao.Disponivel);
        Assert.Equal(faltantes, string.Join(",", derivacao.AnexosFaltantes));
        Assert.Equal(modo, derivacao.ModoFatorR);
    }

    [Fact]
    public void AnexoComFatorRSemAnexoSemFatorR_lancaExcecao() =>
        Assert.Throws<InvalidOperationException>(() => DerivacaoAnexosSimples.Derivar(null, "III", null));
}
