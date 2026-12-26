using CalculadoraRtc.Api.Shared.Db;

namespace CalculadoraRtc.Api.Domain.Repository;

public interface INcmRepository
{
    bool ExisteNcm(string ncm, DateOnly data);
}

public interface INbsRepository
{
    bool ExisteNbs(string nbs, DateOnly data);
}

public class NomenclaturaRepository(BancoReferencia banco) : INcmRepository, INbsRepository
{
    public bool ExisteNcm(string ncm, DateOnly data) => Existe("NCM", ncm, data);

    public bool ExisteNbs(string nbs, DateOnly data) => Existe("NBS", nbs, data);

    private bool Existe(string tabela, string codigo, DateOnly data) => banco.Consultar(
        $"SELECT EXISTS (SELECT 1 FROM {tabela} WHERE {tabela}_CD = @codigo " +
        $"AND @data BETWEEN {tabela}_INICIO_VIGENCIA AND COALESCE({tabela}_FIM_VIGENCIA, @data))",
        linha => linha.GetBoolean(0), ("@codigo", codigo), ("@data", data))[0];
}
