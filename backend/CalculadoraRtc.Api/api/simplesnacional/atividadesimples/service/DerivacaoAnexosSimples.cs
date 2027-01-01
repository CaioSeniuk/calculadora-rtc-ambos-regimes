using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;

namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;

public record Derivacao(bool Disponivel, IReadOnlyList<string> AnexosFaltantes, ModoFatorR ModoFatorR);

public static class DerivacaoAnexosSimples
{
    public static readonly IReadOnlyList<string> AnexosValidos = ["I", "II", "III", "IV", "V"];

    /// <summary>
    /// Disponibilidade da atividade para os anexos configurados (nulo = todos).
    /// Exemplo: <c>Derivar("V", "III", ["III"])</c> exige o Fator R.
    /// </summary>
    public static Derivacao Derivar(
        string? anexoSemFatorR, string? anexoComFatorR, IReadOnlyCollection<string>? anexosConfigurados)
    {
        if (anexoComFatorR is not null && anexoSemFatorR is null)
            throw new InvalidOperationException(
                $"Atividade inconsistente: anexoComFatorR ({anexoComFatorR}) preenchido sem anexoSemFatorR. " +
                "Não existe atividade \"só com Fator R\"; corrija o banco.");
        var configurados = anexosConfigurados ?? AnexosValidos;
        var possiveis = AnexosValidos.Where(anexo => anexo == anexoSemFatorR || anexo == anexoComFatorR).ToList();
        return new Derivacao(
            possiveis.Count == 0 || possiveis.Any(configurados.Contains),
            possiveis.Where(anexo => !configurados.Contains(anexo)).ToList(),
            Modo(anexoSemFatorR, anexoComFatorR, configurados));
    }

    private static ModoFatorR Modo(string? semFatorR, string? comFatorR, IReadOnlyCollection<string> configurados)
    {
        if (comFatorR is null)
            return ModoFatorR.NAO_APLICAVEL;
        if (!configurados.Contains(comFatorR))
            return ModoFatorR.INDISPONIVEL;
        return configurados.Contains(semFatorR!) ? ModoFatorR.OPCIONAL : ModoFatorR.OBRIGATORIO;
    }
}
