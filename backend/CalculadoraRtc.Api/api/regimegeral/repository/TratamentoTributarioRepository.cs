using CalculadoraRtc.Api.Shared.Db;
using Microsoft.Data.Sqlite;

namespace CalculadoraRtc.Api.RegimeGeral.Repository;

public record TratamentoTributario(
    long Id,
    string Descricao,
    string? ExpressaoAliquota,
    string? ExpressaoAliquotaEfetiva,
    string ExpressaoBaseCalculo,
    string ExpressaoTributoCalculado,
    string ExpressaoTributoDevido,
    string? ExpressaoPercentualDiferimento,
    string? ExpressaoValorDiferimento,
    bool InIncompativelComSuspensao,
    bool InExigeGrupoDesoneracao,
    bool InPossuiPercentualReducao,
    bool InPossuiAjuste,
    bool InPossuiRedutor,
    bool InPossuiMonofasia);

public class TratamentoTributarioRepository(BancoReferencia banco)
{
    // Sem filtro de vigência, como o findById do Java.
    public TratamentoTributario? Buscar(long id) => banco.Consultar(
        """
        SELECT TRTR_ID, TRTR_DESCRICAO, TRTR_EXPRESSAO_ALIQUOTA, TRTR_EXPRESSAO_ALIQUOTA_EFETIVA,
            TRTR_EXPRESSAO_BASE_CALCULO, TRTR_EXPRESSAO_TRIBUTO_CALCULADO, TRTR_EXPRESSAO_TRIBUTO_DEVIDO,
            TRTR_EXPRESSAO_PERCENTUAL_DIFERIMENTO, TRTR_EXPRESSAO_VALOR_DIFERIMENTO,
            TRTR_IN_INCOMPATIVEL_COM_SUSPENSAO, TRTR_IN_EXIGE_GRUPO_DESONERACAO,
            TRTR_IN_POSSUI_PERCENTUAL_REDUCAO, TRTR_IN_POSSUI_AJUSTE, TRTR_IN_POSSUI_REDUTOR,
            TRTR_IN_POSSUI_MONOFASIA
        FROM TRATAMENTO_TRIBUTARIO
        WHERE TRTR_ID = @id
        """,
        Mapear, ("@id", id)).SingleOrDefault();

    private static TratamentoTributario Mapear(SqliteDataReader l) => new(
        l.GetInt64(0), l.GetString(1), Texto(l, 2), Texto(l, 3), l.GetString(4), l.GetString(5), l.GetString(6),
        Texto(l, 7), Texto(l, 8), l.GetBoolean(9), l.GetBoolean(10), l.GetBoolean(11), l.GetBoolean(12),
        l.GetBoolean(13), l.GetBoolean(14));

    private static string? Texto(SqliteDataReader linha, int coluna) =>
        linha.IsDBNull(coluna) ? null : linha.GetString(coluna);
}
