namespace CalculadoraRtc.Tests.TestesIntegracao.OpenApi;

public class ComentariosXmlTest
{
    // Regressão de fdf8c3a: o script que gerou os comentários anotou duas vezes os records
    // aninhados. O documento OpenAPI não muda com a repetição, então só o fonte a mostra.
    [Fact]
    public void NenhumDtoDeveRepetirOMesmoComentarioXml()
    {
        var api = Path.Combine(RaizDoBackend.Caminho(), "CalculadoraRtc.Api", "api");

        Assert.Empty(Directory.EnumerateFiles(api, "*.cs", SearchOption.AllDirectories).SelectMany(Repetidos));
    }

    // Cada bloco de linhas /// pertence a um membro; a mesma tag duas vezes nele é cópia.
    private static IEnumerable<string> Repetidos(string arquivo)
    {
        var vistas = new HashSet<string>();
        foreach (var (linha, numero) in File.ReadLines(arquivo).Select((linha, i) => (linha.Trim(), i + 1)))
        {
            if (!linha.StartsWith("///", StringComparison.Ordinal)) vistas.Clear();
            else if ((linha.StartsWith("/// <summary>", StringComparison.Ordinal)
                    || linha.StartsWith("/// <example>", StringComparison.Ordinal)) && !vistas.Add(linha))
                yield return $"{Path.GetFileName(arquivo)}:{numero}";
        }
    }
}
