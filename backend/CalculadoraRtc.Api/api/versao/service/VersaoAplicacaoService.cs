using CalculadoraRtc.Api.Versao.Repository;

namespace CalculadoraRtc.Api.Versao.Service;

public class VersaoAplicacaoService(VersaoBaseDadosRepository repository)
{
    // Fonte única: <Version> no csproj da API.
    public static string VersaoAplicacao { get; } = typeof(Program).Assembly.GetName().Version!.ToString(3);

    /// <summary>Headers de versão das respostas. Exemplo: <c>service.AdicionarHeaders(Response.Headers)</c>.</summary>
    public void AdicionarHeaders(IHeaderDictionary headers)
    {
        headers["X-CALC-APP-VERSION"] = VersaoAplicacao;
        headers["X-CALC-DB-VERSION"] = repository.BuscarUltimaVersao().NumeroVersao;
    }
}
