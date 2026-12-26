using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.Domain.Enumeration;

public enum SiglasDFeEnum
{
    NFEABI,
    NFE,
    NFCE,
    CTE,
    CTEOS,
    CTESIMPLIFICADO,
    BPE,
    BPETA,
    BPETM,
    NF3E,
    NFSE,
    NFSEVIA,
    NFCOM,
    DERE,
    DIR,
    DUIMP,
    NFAG,
    NFGAS,
}

public static class SiglasDFe
{
    private static readonly string[] Grafias =
    [
        "NFe ABI", "NFe", "NFCe", "CTe", "CTe OS", "CT-e Simplificado", "BPe", "BPe TA", "BPe TM", "NF3e", "NFSe",
        "NFSe Via", "NFCom", "DERE", "DIR", "Duimp", "NFAg", "NFGas",
    ];

    public static string Sigla(this SiglasDFeEnum dfe) => Grafias[(int)dfe];

    /// <summary>Compara sem caixa, espaço, hífen ou sublinhado: "CT-e OS" é CTEOS.</summary>
    public static SiglasDFeEnum PorSiglaNormalizada(string sigla)
    {
        var chave = string.Concat(sigla.Where(c => !char.IsWhiteSpace(c) && c is not ('-' or '_'))).ToUpperInvariant();
        var indice = Array.IndexOf(Enum.GetNames<SiglasDFeEnum>(), chave);
        return indice >= 0 ? (SiglasDFeEnum)indice : throw new SiglaDFeNaoEncontradaException(sigla);
    }
}
