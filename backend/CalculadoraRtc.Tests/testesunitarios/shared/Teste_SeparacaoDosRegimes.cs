namespace CalculadoraRtc.Tests.TestesUnitarios.Shared;

public class Teste_SeparacaoDosRegimes
{
    // Cada regime tem a sua pasta; o que os dois usam fica em domain/ e shared/, que não conhecem nenhum.
    [Theory]
    [InlineData("api/simplesnacional", "RegimeGeral")]
    [InlineData("api/regimegeral", "SimplesNacional")]
    [InlineData("domain", "RegimeGeral")]
    [InlineData("domain", "SimplesNacional")]
    [InlineData("shared", "RegimeGeral")]
    [InlineData("shared", "SimplesNacional")]
    public void PastaNaoDependeDoRegime(string pasta, string regime)
    {
        var arquivos = Directory.GetFiles(
            Path.Combine(RaizDoBackend.Caminho(), "CalculadoraRtc.Api", pasta), "*.cs", SearchOption.AllDirectories);

        Assert.NotEmpty(arquivos);
        Assert.DoesNotContain(arquivos, arquivo =>
            File.ReadAllText(arquivo).Contains($"CalculadoraRtc.Api.{regime}", StringComparison.Ordinal));
    }
}
