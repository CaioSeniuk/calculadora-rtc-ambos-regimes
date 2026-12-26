namespace CalculadoraRtc.Tests;

internal static class RaizDoBackend
{
    public static string Caminho()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null && !File.Exists(Path.Combine(pasta.FullName, "CalculadoraRtc.slnx")))
            pasta = pasta.Parent;
        return pasta?.FullName ?? throw new DirectoryNotFoundException(
            $"CalculadoraRtc.slnx não encontrado acima de {AppContext.BaseDirectory}.");
    }
}
