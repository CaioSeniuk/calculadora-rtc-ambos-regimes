using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.Domain.Service;

public record ItemNomenclatura(
    SiglasDFeEnum Dfe, long IdClassificacao, string CClassTrib, string? Ncm, string? Nbs, DateOnly Data, string Tributos);

public class ValidacaoNomenclaturaService(
    INomenclaturaService nomenclatura,
    NcmAplicavelService ncmAplicavel,
    NbsAplicavelService nbsAplicavel)
{
    public void Validar(ItemNomenclatura item, ModoValidacaoNomenclatura modo)
    {
        switch (nomenclatura.DeterminarNomenclatura(item.Dfe, item.CClassTrib, item.Data))
        {
            case NomenclaturaResultEnum.NCM or NomenclaturaResultEnum.EXCECAO_NCM:
                Recusar("NBS", item.Nbs, item);
                CriticarNcm(item);
                break;
            case NomenclaturaResultEnum.NBS or NomenclaturaResultEnum.EXCECAO_NBS:
                Recusar("NCM", item.Ncm, item);
                CriticarNbs(item);
                break;
            case NomenclaturaResultEnum.MISTO:
                ExigirNcmOuNbs(item);
                break;
            default:
                ValidarSemExigencia(item, modo);
                break;
        }
    }

    private static bool Informado(string? codigo) => !string.IsNullOrWhiteSpace(codigo);

    private static void Recusar(string nome, string? codigo, ItemNomenclatura item)
    {
        if (Informado(codigo))
            throw new NomenclaturaIncompativelTipoDfeException(nome, item.CClassTrib, item.Dfe.Sigla());
    }

    private void CriticarNcm(ItemNomenclatura item)
    {
        if (item.Ncm?.Length != 8)
            throw new NcmCompletoNaoInformadoException();
        ncmAplicavel.Criticar(item.Ncm, item.IdClassificacao, item.CClassTrib, item.Data, item.Tributos);
    }

    private void CriticarNbs(ItemNomenclatura item)
    {
        if (item.Nbs?.Length != 9)
            throw new NbsCompletoNaoInformadoException();
        nbsAplicavel.Criticar(item.Nbs, item.IdClassificacao, item.CClassTrib, item.Data, item.Tributos);
    }

    private void ExigirNcmOuNbs(ItemNomenclatura item)
    {
        if (Informado(item.Ncm))
            CriticarNcm(item);
        else if (Informado(item.Nbs))
            CriticarNbs(item);
        else
            throw new NomenclaturaObrigatoriaNaoInformadaException(item.CClassTrib, item.Dfe.Sigla());
    }

    private void ValidarSemExigencia(ItemNomenclatura item, ModoValidacaoNomenclatura modo)
    {
        if (!Informado(item.Ncm) && !Informado(item.Nbs))
            return;
        // NF-e, NFC-e e NFS-e aceitam a nomenclatura natural do documento mesmo sem exigência.
        if (item.Dfe is SiglasDFeEnum.NFE or SiglasDFeEnum.NFCE)
            Recusar("NBS", item.Nbs, item);
        else if (item.Dfe is SiglasDFeEnum.NFSE)
            Recusar("NCM", item.Ncm, item);
        else if (modo == ModoValidacaoNomenclatura.RIGIDO)
            throw new NomenclaturaNaoPermitidaTipoDfeException(item.CClassTrib, item.Dfe.Sigla());
        else if (Informado(item.Ncm))
            ncmAplicavel.Validar(item.Ncm, item.IdClassificacao, item.CClassTrib, item.Data, item.Tributos);
        else
            nbsAplicavel.Validar(item.Nbs, item.IdClassificacao, item.CClassTrib, item.Data, item.Tributos);
    }
}
