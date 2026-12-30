using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Repository;
using CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Service;

namespace CalculadoraRtc.Tests.TestesUnitarios.SimplesNacional.AtividadeSimples;

public class Teste_AtividadeSimplesService
{
    private static readonly DateOnly Data = new(2027, 3, 15);

    private readonly FakeAtividadeSimplesRepository _atividades = new();
    private readonly FakeClassificacaoVigenteSimples _classificacoes = new();
    private readonly FakeParametroReceitaBruta _parametros = new();

    private List<AtividadeSimplesDomain> Listar(
        string? tpDoc = null, string? cClassTrib = null, string[]? anexos = null) =>
        Servico().Listar(new FiltroAtividades(Data, anexos, tpDoc, cClassTrib));

    private AtividadeSimplesService Servico() => new(_atividades, _classificacoes, _parametros);

    private void Vincular(params (long Atividade, int TpDoc)[] vinculos) =>
        _atividades.Vinculos = vinculos.Select(v => new VinculoTpDocAtividade(v.Atividade, v.TpDoc)).ToList();

    private void ClassTrib(string codigo, int tpRBSN, bool vedado)
    {
        _classificacoes.TpRBSNPorCodigo[codigo] = tpRBSN;
        _parametros.VedadoPorTpRBSN[tpRBSN] = vedado;
    }

    [Fact]
    public void SemTpDoc_naoValidaNaTipoDfeENaoDevolveAdmissivelNoDocumento()
    {
        Vincular((1, 65), (1, 55));

        var atividades = Listar();

        Assert.Equal(["55", "65"], atividades[0].TpDocsAdmissiveis);
        Assert.Null(atividades[0].AdmissivelNoDocumento);
        Assert.True(atividades[0].Disponivel);
        Assert.Empty(atividades[1].TpDocsAdmissiveis);
        Assert.Equal(0, _atividades.TiposDfeConsultados);
    }

    [Fact]
    public void TpDocEmBrancoEquivaleAAusente()
    {
        Assert.Null(Listar("  ")[0].AdmissivelNoDocumento);
        Assert.Equal(0, _atividades.TiposDfeConsultados);
    }

    [Theory]
    [InlineData("55", true)]
    [InlineData("055", true)]
    [InlineData("91", false)]
    public void AdmissibilidadeSegueAWhitelist(string tpDoc, bool admissivel)
    {
        Vincular((1, 55), (1, 65));

        var atividade = Listar(tpDoc)[0];

        Assert.Equal(admissivel, atividade.AdmissivelNoDocumento);
        Assert.Equal(admissivel, atividade.Disponivel);
        Assert.Empty(atividade.AnexosFaltantes);
        Assert.Equal(ModoFatorR.NAO_APLICAVEL, atividade.ModoFatorR);
        Assert.Equal(["55", "65"], atividade.TpDocsAdmissiveis);
    }

    [Theory]
    [InlineData("57")]
    [InlineData("91")]
    public void SemVinculoAlgum_inadmissivel(string tpDoc)
    {
        Vincular((15, 55));

        var atividade = Listar(tpDoc)[0];

        Assert.Empty(atividade.TpDocsAdmissiveis);
        Assert.False(atividade.AdmissivelNoDocumento);
        Assert.False(atividade.Disponivel);
    }

    [Fact]
    public void DoisMotivosSimultaneos_inadmissivelEComAnexosFaltantes()
    {
        Vincular((1, 55));

        var atividade = Listar("91", anexos: ["II"])[0];

        Assert.False(atividade.AdmissivelNoDocumento);
        Assert.Equal(["I"], atividade.AnexosFaltantes);
        Assert.False(atividade.Disponivel);
    }

    [Theory]
    [InlineData("abc", null)]
    [InlineData("99", null)]
    [InlineData("-55", null)]
    [InlineData(null, "999999")]
    [InlineData(null, "semEfeito")]
    public void ParametroInvalido_retorna400(string? tpDoc, string? cClassTrib)
    {
        _classificacoes.TpRBSNPorCodigo["semEfeito"] = 1;

        Assert.Throws<ResponseStatusException>(() => Listar(tpDoc, cClassTrib));
    }

    [Fact]
    public void SemCClassTrib_naoResolveTpRBSNENaoDevolveCompativel()
    {
        Assert.All(Listar(), atividade => Assert.Null(atividade.CompativelComClassTrib));
        Assert.Equal(0, _classificacoes.Consultas);
    }

    [Fact]
    public void CClassTribVedadoParaNaoTributavel_marcaSomenteANaoTributavel()
    {
        ClassTrib("000001", 1, vedado: true);

        var atividades = Listar(cClassTrib: "000001");

        Assert.True(atividades[0].CompativelComClassTrib);
        Assert.True(atividades[0].Disponivel);
        Assert.False(atividades[1].CompativelComClassTrib);
        Assert.False(atividades[1].Disponivel);
        Assert.Empty(atividades[1].AnexosFaltantes);
    }

    [Fact]
    public void CClassTribNaoVedado_naoMarcaAtividadeAlguma()
    {
        ClassTrib("410001", 0, vedado: false);

        Assert.All(Listar(cClassTrib: "410001"), atividade => Assert.True(atividade.CompativelComClassTrib));
    }

    [Fact]
    public void MotivosDeDocumentoEDeClassificacaoCombinados()
    {
        Vincular((1, 55));
        ClassTrib("000001", 1, vedado: true);

        var naoTributavel = Listar("55", "000001")[1];

        Assert.False(naoTributavel.AdmissivelNoDocumento);
        Assert.False(naoTributavel.CompativelComClassTrib);
        Assert.False(naoTributavel.Disponivel);
    }

    [Fact]
    public void BuscarPorCodigoRecebeOMesmoTratamentoDosFiltros()
    {
        Vincular((1, 55), (1, 65));

        var atividade = Servico().BuscarPorCodigo("01", new FiltroAtividades(Data, TpDoc: "91"))!;

        Assert.False(atividade.AdmissivelNoDocumento);
        Assert.False(atividade.Disponivel);
        Assert.Equal(["55", "65"], atividade.TpDocsAdmissiveis);
    }
}
