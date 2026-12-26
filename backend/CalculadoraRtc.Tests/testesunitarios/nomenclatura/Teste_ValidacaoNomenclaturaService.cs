using CalculadoraRtc.Api.Domain.Enumeration;
using CalculadoraRtc.Api.Domain.Service;
using CalculadoraRtc.Api.Domain.Service.Exceptions;
using static CalculadoraRtc.Api.Domain.Enumeration.ModoValidacaoNomenclatura;
using static CalculadoraRtc.Api.Domain.Enumeration.SiglasDFeEnum;

namespace CalculadoraRtc.Tests.TestesUnitarios.Nomenclatura;

public class Teste_ValidacaoNomenclaturaService
{
    private const string Ncm = "87100000";
    private const string Nbs = "115012000";

    private readonly FakeAplicavelRepository _ncm = new();
    private readonly FakeAplicavelRepository _nbs = new();

    private void Validar(NomenclaturaResultEnum resultado, SiglasDFeEnum dfe, string? ncm, string? nbs,
        ModoValidacaoNomenclatura modo = PERMISSIVO) =>
        new ValidacaoNomenclaturaService(
                new FakeNomenclaturaService(resultado), new NcmAplicavelService(_ncm), new NbsAplicavelService(_nbs))
            .Validar(new ItemNomenclatura(dfe, 7, "200044", ncm, nbs, new DateOnly(2026, 1, 1), "CBS e IBS"), modo);

    [Fact]
    public void NcmObrigatorioEValidaContraAnexo()
    {
        Validar(NomenclaturaResultEnum.NCM, NFCOM, Ncm, null);

        Assert.Equal([Ncm], _ncm.Consultados);
        Assert.Empty(_nbs.Consultados);
    }

    [Fact]
    public void NomenclaturaNcmRejeitaAusenciaOuNbsIncompativel()
    {
        Assert.Throws<NcmCompletoNaoInformadoException>(() => Validar(NomenclaturaResultEnum.NCM, NFCOM, null, null));
        Assert.Throws<NomenclaturaIncompativelTipoDfeException>(
            () => Validar(NomenclaturaResultEnum.NCM, NFCOM, Ncm, Nbs));
    }

    [Fact]
    public void NbsObrigatorioERejeitaNcmOuCodigoIncompleto()
    {
        Assert.Throws<NbsCompletoNaoInformadoException>(() => Validar(NomenclaturaResultEnum.NBS, NFCOM, null, null));
        Assert.Throws<NomenclaturaIncompativelTipoDfeException>(
            () => Validar(NomenclaturaResultEnum.NBS, NFCOM, Ncm, Nbs));
        Assert.Throws<NbsCompletoNaoInformadoException>(() => Validar(NomenclaturaResultEnum.NBS, NFCOM, null, "123"));
    }

    [Fact]
    public void MistoAceitaUmaDasNomenclaturasEExigeUmaQuandoAmbasVazias()
    {
        Validar(NomenclaturaResultEnum.MISTO, NFCOM, Ncm, null);
        Validar(NomenclaturaResultEnum.MISTO, NFCOM, null, Nbs);

        Assert.Throws<NomenclaturaObrigatoriaNaoInformadaException>(
            () => Validar(NomenclaturaResultEnum.MISTO, NFCOM, "", " "));
        Assert.Equal([Ncm], _ncm.Consultados);
        Assert.Equal([Nbs], _nbs.Consultados);
    }

    [Fact]
    public void SemNoTrioAceitaAusenciaENomenclaturaNaturalMasRejeitaContraria()
    {
        Validar(NomenclaturaResultEnum.SEM, NFE, null, null, RIGIDO);
        Validar(NomenclaturaResultEnum.SEM, NFE, Ncm, null, RIGIDO);
        Validar(NomenclaturaResultEnum.SEM, NFSE, null, Nbs, RIGIDO);

        Assert.Throws<NomenclaturaIncompativelTipoDfeException>(
            () => Validar(NomenclaturaResultEnum.SEM, NFE, null, Nbs));
        Assert.Throws<NomenclaturaIncompativelTipoDfeException>(
            () => Validar(NomenclaturaResultEnum.SEM, NFSE, Ncm, null));
    }

    [Fact]
    public void SemForaDoTrioDistingueModoRigidoEPermissivo()
    {
        Assert.Throws<NomenclaturaNaoPermitidaTipoDfeException>(
            () => Validar(NomenclaturaResultEnum.SEM, NFCOM, Ncm, null, RIGIDO));

        Validar(NomenclaturaResultEnum.SEM, NFCOM, Ncm, null);

        Assert.Equal([Ncm], _ncm.Consultados);
    }
}
