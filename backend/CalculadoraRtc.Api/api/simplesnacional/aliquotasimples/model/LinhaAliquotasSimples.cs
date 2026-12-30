using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;

public enum OrigemLinhaAliquotasEnum
{
    REQUISICAO,
    TABELA_ALIQUOTAS_EFETIVAS,
}

public record ParAliquotasSimples(BigDecimal? PCBSSN, BigDecimal? PIBSSN)
{
    public static readonly ParAliquotasSimples Zero = new(BigDecimal.Zero, BigDecimal.Zero);
}

public record AliquotasAnexoSimples(ParAliquotasSimples Par, ParAliquotasSimples? SemRedistribuicaoISS);

/// <summary>Alíquotas efetivas do contribuinte no período, por anexo.</summary>
public record LinhaAliquotasSimples(bool? FatorR, bool ImpedimentoSublimite, AliquotasAnexoSimples? AnexoI,
    AliquotasAnexoSimples? AnexoII, AliquotasAnexoSimples? AnexoIII, AliquotasAnexoSimples? AnexoIV,
    AliquotasAnexoSimples? AnexoV, OrigemLinhaAliquotasEnum Origem)
{
    /// <summary>Exemplo: <c>linha.Anexo("III")</c>.</summary>
    public AliquotasAnexoSimples? Anexo(string anexo) => anexo switch
    {
        "I" => AnexoI,
        "II" => AnexoII,
        "III" => AnexoIII,
        "IV" => AnexoIV,
        "V" => AnexoV,
        _ => throw new ArgumentOutOfRangeException(nameof(anexo), anexo, "Anexo inválido (esperado I a V)."),
    };

    /// <summary>Exemplo: <c>AnexoComIss("III")</c> é verdadeiro.</summary>
    public static bool AnexoComIss(string anexo) => anexo is "III" or "IV" or "V";
}
