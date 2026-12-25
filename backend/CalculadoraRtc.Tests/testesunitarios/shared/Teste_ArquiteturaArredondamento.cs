using System.Text.RegularExpressions;

namespace CalculadoraRtc.Tests.TestesUnitarios.Shared;

// Porte de Teste_ArquiteturaArredondamento.java: em produção, só a política numérica arredonda.
public class Teste_ArquiteturaArredondamento
{
    // BigDecimal.cs é a implementação das operações que a política usa (no Java, o JDK).
    private static readonly string[] ClassesDaPolitica = ["ArredondamentoUtils.cs", "BigDecimal.cs"];

    private static readonly Regex Comentarios = new(@"/\*.*?\*/|//[^\n]*", RegexOptions.Singleline);

    private static readonly Regex[] Proibidos =
    [
        new(@"\bSetScale\s*\("),
        new(@"\bMidpointRounding\b"),
        new(@"\b(Math|MathF|decimal|Decimal|double)\.Round\s*\("),
        new(@"\.Divide\s*\("),
    ];

    [Fact]
    public void SoAClasseDaPoliticaArredonda()
    {
        var raiz = Path.Combine(RaizDoBackend(), "CalculadoraRtc.Api");
        var arquivos = Directory.EnumerateFiles(raiz, "*.cs", SearchOption.AllDirectories)
            .Where(arquivo => !Path.GetRelativePath(raiz, arquivo).Split(Path.DirectorySeparatorChar)
                .Any(pasta => pasta is "bin" or "obj"))
            .ToList();
        Assert.Contains(arquivos, arquivo => Path.GetFileName(arquivo) == ClassesDaPolitica[0]);

        var ocorrencias = arquivos
            .Where(arquivo => !ClassesDaPolitica.Contains(Path.GetFileName(arquivo)))
            .SelectMany(arquivo => Achados(File.ReadAllText(arquivo))
                .Select(trecho => $"{Path.GetRelativePath(raiz, arquivo)}: {trecho}"));

        Assert.Empty(ocorrencias);
    }

    [Fact]
    public void AsRegrasPegamOQueDevemPegar()
    {
        const string proibido = """
            valor.SetScale(2, MidpointRounding.ToZero);
            Math.Round(valor, 2);
            decimal.Round(valor, 2);
            valor.Divide(outro, 5);
            """;
        const string permitido = """
            // valor.SetScale(2, MidpointRounding.ToEven) num comentário de linha
            /* Math.Round num comentário de bloco */
            ArredondamentoUtils.ArredondarValorFiscal(valor);
            """;

        Assert.Equal(5, Achados(proibido).Count());
        Assert.Empty(Achados(permitido));
    }

    private static IEnumerable<string> Achados(string codigo)
    {
        var semComentarios = Comentarios.Replace(codigo, "");
        return Proibidos.SelectMany(regra => regra.Matches(semComentarios)).Select(achado => achado.Value);
    }

    private static string RaizDoBackend()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "CalculadoraRtc.slnx")))
            pasta = pasta.Parent;
        return pasta?.FullName ?? throw new DirectoryNotFoundException(
            $"CalculadoraRtc.slnx não encontrado acima de {AppContext.BaseDirectory}.");
    }
}
