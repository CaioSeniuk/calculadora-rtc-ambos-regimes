using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Repository;
using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.Domain.Service;

public interface INomenclaturaService
{
    NomenclaturaResultEnum DeterminarNomenclatura(SiglasDFeEnum dfe, string cClassTrib, DateOnly data);
}

public class NomenclaturaService(
    IClassificacaoNomenclaturaRepository classificacoes,
    NcmAplicavelRepository ncm,
    NbsAplicavelRepository nbs) : INomenclaturaService
{
    private const string ClassificacaoDeExcecao = "200038";

    public NomenclaturaResultEnum DeterminarNomenclatura(SiglasDFeEnum dfe, string cClassTrib, DateOnly data)
    {
        var ids = classificacoes.BuscarIdsCbsIbs(cClassTrib, data);
        if (ids.Count == 0)
            throw new ClassificacaoTributariaNaoEncontradaException(cClassTrib, "CBS e IBS", data);
        var id = ids.Single();
        var compativel = classificacoes.BuscarSiglasDfe(id, data)
            .Any(sigla => Normalizar(sigla) == dfe);
        if (!compativel)
            return NomenclaturaResultEnum.SEM;
        return cClassTrib == ClassificacaoDeExcecao
            ? Excecao(dfe)
            : Resultado(dfe, ncm.Tem(id, data), nbs.Tem(id, data));
    }

    // Sigla do banco fora do enum simplesmente não corresponde a nenhum documento.
    private static SiglasDFeEnum? Normalizar(string sigla)
    {
        var chave = string.Concat(sigla.Where(c => !char.IsWhiteSpace(c) && c is not ('-' or '_')));
        return Enum.TryParse<SiglasDFeEnum>(chave, ignoreCase: true, out var dfe) ? dfe : null;
    }

    private static NomenclaturaResultEnum Excecao(SiglasDFeEnum dfe) => dfe switch
    {
        SiglasDFeEnum.NFE or SiglasDFeEnum.NFCE => NomenclaturaResultEnum.EXCECAO_NCM,
        SiglasDFeEnum.NFSE => NomenclaturaResultEnum.EXCECAO_NBS,
        _ => NomenclaturaResultEnum.SEM,
    };

    // Só NF-e e NFC-e admitem apenas NCM; só a NFS-e admite NBS (e também NCM).
    private static NomenclaturaResultEnum Resultado(SiglasDFeEnum dfe, bool temNcm, bool temNbs) => dfe switch
    {
        SiglasDFeEnum.NFE or SiglasDFeEnum.NFCE => temNcm ? NomenclaturaResultEnum.NCM : NomenclaturaResultEnum.SEM,
        SiglasDFeEnum.NFSE when temNcm && temNbs => NomenclaturaResultEnum.MISTO,
        SiglasDFeEnum.NFSE when temNcm => NomenclaturaResultEnum.NCM,
        SiglasDFeEnum.NFSE when temNbs => NomenclaturaResultEnum.NBS,
        _ => NomenclaturaResultEnum.SEM,
    };
}
