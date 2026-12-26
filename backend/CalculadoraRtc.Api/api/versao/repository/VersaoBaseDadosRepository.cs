using CalculadoraRtc.Api.Shared.Db;
using CalculadoraRtc.Api.Versao.Entity;

namespace CalculadoraRtc.Api.Versao.Repository;

public class VersaoBaseDadosRepository(BancoReferencia banco)
{
    /// <summary>A versão de maior id. Exemplo: <c>repository.BuscarUltimaVersao().NumeroVersao</c>.</summary>
    public VersaoBaseDados BuscarUltimaVersao() => banco.Consultar(
        // Parte das linhas grava hora junto da data.
        """
        SELECT SUBSTR(VRBD_DATA, 1, 10), VRBD_DESCRICAO, VRBD_VERSAO_BASE_DADO
        FROM VERSAO_BASE_DADO ORDER BY VRBD_ID DESC LIMIT 1
        """,
        linha => new VersaoBaseDados(linha.Data(0), linha.GetString(1), linha.GetString(2))).SingleOrDefault()
        ?? throw new InvalidOperationException("Nenhuma versão de base de dados encontrada");
}
