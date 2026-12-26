using System.Net;
using static CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional.OperacaoNaoAssistida;

namespace CalculadoraRtc.Tests.TestesIntegracao.SimplesNacional;

// Linha de alíquotas, regras de escolha do par e valores.
public partial class SimplesNacionalNaoAssistidoControllerTest
{
    [Fact]
    public async Task Vsn040_fatorRAusenteComAtividade09()
    {
        var semFatorR = Linha();
        semFatorR.Remove("fatorR");

        var resposta = await _cliente.Enviar(Nfse("3", "1", "1", semFatorR,
            Item(("cAtivSN", "09"), ("tribISSQN", "1"), ("tpRetISSQN", "1"))));
        var outra = await _cliente.Enviar(Nfse("3", "1", "1", semFatorR, ItemNfse07()));

        Assert.Equal("VSN-040", resposta.ErroDoItem().Texto("code"));
        Assert.Equal("#/aliquotasEfetivas/fatorR", resposta.ErroDoItem().Texto("pointer"));
        Assert.Equal("FATOR_R_AUSENTE", resposta.Resolucao().Texto("motivo"));
        Assert.Equal("CALCULADO", outra.Objeto().Texto("estadoItem"));
        Assert.Equal("null", outra.Bloco.GetProperty("fatorR").GetRawText());
    }

    [Fact]
    public async Task ParQueNenhumItemUsa_podeFaltar_masSeVierTemOFormatoValidado()
    {
        var soAnexoIII = Mapa(("fatorR", false), ("anexoIII", ComIss("2.2154", "0.0257", Par("1.99", "0.0231"))));
        var invalida = Linha();
        invalida["anexoV"] = ComIss("3,25", "-0.03", null);

        var valida = await _cliente.Enviar(Nfse("3", "1", "1", soAnexoIII, ItemNfse07()));
        var recusada = await _cliente.Enviar(
            Nfse("3", "1", "1", invalida, ItemNfse07()), HttpStatusCode.UnprocessableEntity);

        Assert.Equal("CALCULADO", valida.Objeto().Texto("estadoItem"));
        Assert.Equal(["VSN-005", "VSN-007"], recusada.CodigosErro);
        Assert.Equal("#/aliquotasEfetivas/anexoV/pCBSSN", recusada.Erro().Texto("pointer"));
        Assert.Contains("negativo", recusada.Erro(1).Texto("detail"));
    }

    [Fact]
    public async Task Vsn004e006_valorDoParEscolhidoAusente_ponteiroParaDentroDeAliquotasEfetivas()
    {
        var semCbs = Linha();
        semCbs["anexoIII"] = ComIss("2.2154", "0.0257", Par(null, "0.0231"));
        var semIbs = Linha();
        semIbs["anexoIII"] = ComIss("2.2154", null, Par("1.99", "0.0231"));

        var erro = (await _cliente.Enviar(
            Nfse("3", "1", "1", semCbs, Item(("cAtivSN", "07"), ("tribISSQN", "2"))))).ErroDoItem();
        var erroIbs = (await _cliente.Enviar(Nfse("3", "1", "1", semIbs, ItemNfse07()))).ErroDoItem();
        var sublimite = await _cliente.Enviar(Nfse("3", "2", "1", semIbs, ItemNfse07()));

        Assert.Equal(("VSN-004", "#/aliquotasEfetivas/anexoIII/semRedistribuicaoISS/pCBSSN"),
            (erro.Texto("code"), erro.Texto("pointer")));
        Assert.Equal(("VSN-006", "#/aliquotasEfetivas/anexoIII/pIBSSN"),
            (erroIbs.Texto("code"), erroIbs.Texto("pointer")));
        Assert.Equal("CALCULADO", sublimite.Objeto().Texto("estadoItem"));
    }

    private static void Escolha(RespostaNaoAssistida resposta, string regra, string tipo) => Assert.Equal(
        (regra, tipo), (resposta.Resolucao().Texto("regraAliquota"), resposta.Resolucao().Texto("tipoAliquota")));

    [Fact]
    public async Task Regra1_documento_atividadeNaoAdmitidaNaNfse()
    {
        var resposta = await NfsePadrao("01");

        Assert.Equal("NAO_CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Equal("DOCUMENTO", resposta.Resolucao().Texto("regraAliquota"));
        Assert.Equal("ATIVIDADE_INADMISSIVEL_NO_DOCUMENTO", resposta.Resolucao().Texto("motivo"));
    }

    [Fact]
    public async Task Regra2_atividadeNaoTributada_nasDuasFamilias()
    {
        var nfse = await _cliente.Enviar(
            Nfse("3", "1", "1", Linha(), Item(("cAtivSN", "90"), ("cClassTrib", "200019"))));
        var nfe = await _cliente.Enviar(Crt("55", "1", null, Linha(), ItemCrt(1, "90", "410001", "100.00")));

        Escolha(nfse, "ATIVIDADE_NAO_TRIBUTADA", "SEM_ALIQUOTA");
        Assert.Equal("0", nfse.Resolucao().Texto("pCBSSN"));
        Assert.Equal("CALCULADO", nfse.Objeto().Texto("estadoItem"));
        Assert.Equal("0.00", nfse.Trib().Texto("vCBSSN"));
        Assert.Equal("SEM_ALIQUOTA", nfe.Resolucao().Texto("tipoAliquota"));
    }

    [Fact]
    public async Task Regra3_anexoSemIss_parUnico_familiaCrt()
    {
        var resposta = await _cliente.Enviar(
            Crt("55", "1", null, Linha(), Comercio(), ItemCrt(2, "03", "000001", "500.00")));

        Escolha(resposta, "ANEXO_SEM_ISS", "PAR_UNICO");
        Assert.Equal(("I", "1.1612"),
            (resposta.Resolucao().Texto("anexoAplicado"), resposta.Resolucao().Texto("pCBSSN")));
        Assert.Equal(("11.61", "0.13"), (resposta.Trib().Texto("vCBSSN"), resposta.Trib().Texto("vIBSSN")));
        Assert.Equal("II", resposta.Resolucao(1).Texto("anexoAplicado"));
    }

    [Theory]
    [InlineData("1", "2")]
    [InlineData("1", "3")]
    [InlineData("2", "2")]
    public async Task Regra4_issForaDoSimples_nfse(string regAp, string regApTrib)
    {
        var resposta = await _cliente.Enviar(Nfse("3", regAp, regApTrib, Linha(), ItemNfse07()));

        Escolha(resposta, "ISS_FORA_DO_SIMPLES", "SEM_REDISTRIBUICAO");
        Assert.Equal(("1.99", "199.00"), (resposta.Resolucao().Texto("pCBSSN"), resposta.Trib().Texto("vCBSSN")));
    }

    [Fact]
    public async Task Regra4_impedimentoPeloSublimite_daLinha()
    {
        var impedida = Linha();
        impedida["impedimentoSublimite"] = true;

        var resposta = await _cliente.Enviar(Nfse("3", "2", "2", impedida, ItemNfse07()));

        Assert.Equal("ISS_FORA_DO_SIMPLES", resposta.Resolucao().Texto("regraAliquota"));
        Assert.Equal("true", resposta.Bloco.GetProperty("indSublimite").GetRawText());
        Assert.Equal(0, resposta.Bloco.GetProperty("avisos").GetArrayLength());
    }

    [Fact]
    public async Task Regra4_familiaCrt_crt2NoCte()
    {
        var resposta = await _cliente.Enviar(Crt("57", "2", null, Linha(), ItemCrt(1, "05", "000001", "1000.00")));

        Escolha(resposta, "ISS_FORA_DO_SIMPLES", "SEM_REDISTRIBUICAO");
        Assert.Equal("19.90", resposta.Trib().Texto("vCBSSN"));
        Assert.False(resposta.Trib().Tem("vIBSSN"));
    }

    [Fact]
    public async Task Regra5_atividadeSemIss_nasDuasFamilias()
    {
        var nfse = await NfsePadrao("11");
        var nfcom = await _cliente.Enviar(Crt("62", "1", null, Linha(), ItemCrt(1, "06", "000001", "1000.00")));

        Escolha(nfse, "ATIVIDADE_SEM_ISS", "SEM_REDISTRIBUICAO");
        Assert.Equal(("ATIVIDADE_SEM_ISS", "1.99"),
            (nfcom.Resolucao().Texto("regraAliquota"), nfcom.Resolucao().Texto("pCBSSN")));
    }

    [Theory]
    [InlineData("2")]
    [InlineData("3")]
    [InlineData("4")]
    public async Task Regra6_issNaoIncide(string tribISSQN)
    {
        var resposta = await NfsePadrao("14", ("tribISSQN", tribISSQN));

        Assert.Equal("ISS_NAO_INCIDE", resposta.Resolucao().Texto("regraAliquota"));
        Assert.Equal(("IV", "1.85"),
            (resposta.Resolucao().Texto("anexoAplicado"), resposta.Resolucao().Texto("pCBSSN")));
    }

    [Fact]
    public async Task Regra7_isencaoMunicipal() => Escolha(
        await NfsePadrao("12", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("tpBM", "1")),
        "ISENCAO_MUNICIPAL", "SEM_REDISTRIBUICAO");

    [Theory]
    [InlineData("2")]
    [InlineData("3")]
    public async Task Regra8_issRetido(string tpRetISSQN) => Escolha(
        await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", tpRetISSQN)), "ISS_RETIDO", "SEM_REDISTRIBUICAO");

    [Fact]
    public async Task Regra9_padrao_comRedistribuicao()
    {
        var resposta = await NfsePadrao("13", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("tpBM", "2"));

        Escolha(resposta, "PADRAO", "COM_REDISTRIBUICAO");
        Assert.Equal(("2.0119", "RESOLVIDA"),
            (resposta.Resolucao().Texto("pCBSSN"), resposta.Resolucao().Texto("motivo")));
    }

    [Fact]
    public async Task ParSemNulo_valeOParCom_comAviso()
    {
        var linha = Linha();
        linha["fatorR"] = false;

        var resposta = await _cliente.Enviar(
            Nfse("3", "1", "1", linha, Item(("cAtivSN", "09"), ("tribISSQN", "2"))));

        Escolha(resposta, "ISS_NAO_INCIDE", "SEM_REDISTRIBUICAO");
        Assert.Equal(("V", "3.2534"),
            (resposta.Resolucao().Texto("anexoAplicado"), resposta.Resolucao().Texto("pCBSSN")));
        Assert.Contains("Par sem redistribuição do ISS ausente",
            resposta.Resolucao().GetProperty("avisos")[0].GetString());
        Assert.Equal("CALCULADO", resposta.Objeto().Texto("estadoItem"));
    }

    [Fact]
    public async Task FatorR_atividade09_anexoIII()
    {
        var resposta = await NfsePadrao("09", ("tribISSQN", "1"), ("tpRetISSQN", "1"));

        Assert.Equal("III", resposta.Resolucao().Texto("anexoAplicado"));
        Assert.Equal("true", resposta.Bloco.GetProperty("fatorR").GetRawText());
    }

    private static string? Aviso(RespostaNaoAssistida resposta) =>
        resposta.Resolucao().GetProperty("avisos")[0].GetString();

    [Fact]
    public async Task CamposDoIss_familiaCrt_desconsideradosComAviso()
    {
        var item = Comercio();
        item["tribISSQN"] = "2";
        item["tpRetISSQN"] = "2";

        var resposta = await _cliente.Enviar(Crt("55", "1", null, Linha(), item));

        Assert.Equal("CALCULADO", resposta.Objeto().Texto("estadoItem"));
        Assert.Contains("tribISSQN, tpRetISSQN", Aviso(resposta));
    }

    [Fact]
    public async Task Vsn036_037_038_camposDoIssNaNfse()
    {
        var semTrib = await NfsePadrao("07");
        var semRet = await NfsePadrao("07", ("tribISSQN", "1"));
        var bmInvalido = await NfsePadrao("12", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("tpBM", "7"));

        Assert.Equal(("VSN-036", "#/itens/0/tribISSQN"),
            (semTrib.ErroDoItem().Texto("code"), semTrib.ErroDoItem().Texto("pointer")));
        Assert.Equal("VSN-037", semRet.ErroDoItem().Texto("code"));
        Assert.Equal("VSN-038", bmInvalido.ErroDoItem().Texto("code"));
    }

    [Fact]
    public async Task CamposDoIss_desconsideradosNaNfse_comAviso()
    {
        var comImunidade = await NfsePadrao("07", ("tribISSQN", "2"), ("tpRetISSQN", "2"));
        var bmForaDas12e13 = await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("tpBM", "1"));
        var isencaoComRetencao = await NfsePadrao("12", ("tribISSQN", "1"), ("tpRetISSQN", "2"), ("tpBM", "1"));

        Assert.Equal("ISS_NAO_INCIDE", comImunidade.Resolucao().Texto("regraAliquota"));
        Assert.Contains("E0580", Aviso(comImunidade));
        Assert.Equal("PADRAO", bmForaDas12e13.Resolucao().Texto("regraAliquota"));
        Assert.Contains("E0536", Aviso(bmForaDas12e13));
        Assert.Equal("ISENCAO_MUNICIPAL", isencaoComRetencao.Resolucao().Texto("regraAliquota"));
        Assert.Contains("E0594", Aviso(isencaoComRetencao));
    }

    [Fact]
    public async Task Vsn035_impostoSeletivoNaNfse_eGrupoISForaDaResposta()
    {
        var comIs = await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("valorImpostoSeletivo", "5.00"));
        var zero = await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("valorImpostoSeletivo", "0.00"));

        Assert.Equal("VSN-035", comIs.ErroDoItem().Texto("code"));
        Assert.Equal("CALCULADO", zero.Objeto().Texto("estadoItem"));
        Assert.False(zero.Trib().Tem("IS"));
        Assert.False(zero.Raiz.GetProperty("total").Tem("totalIs"));
    }

    [Fact]
    public async Task Nfse_aliquotaDe2Casas()
    {
        var resposta = await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", "1"));
        var trib = resposta.Trib();

        Assert.Equal("2.2154", resposta.Resolucao().Texto("pCBSSN"));
        Assert.Equal(("2.22", "0.03"), (trib.Texto("pCBSSN"), trib.Texto("pIBSSN")));
        Assert.Equal(("222.00", "3.00", "225.00"),
            (trib.Texto("vCBSSN"), trib.Texto("vIBSSN"), trib.Texto("totalItem")));
        Assert.Contains("2,22%", trib.GetProperty("memoriaCalculo").Texto("cbs"));
    }

    [Fact]
    public async Task Nfse_aliquotaDe2Casas_depoisDaCompraGovernamental()
    {
        var operacao = Nfse("3", "1", "1", Linha(), ItemNfse07());
        operacao["tpEnteGov"] = "1";

        var trib = (await _cliente.Enviar(operacao)).Trib();

        Assert.Equal(("2.24", "224.00", "0.00"), (trib.Texto("pCBSSN"), trib.Texto("vCBSSN"), trib.Texto("vIBSSN")));
    }

    [Fact]
    public async Task FamiliaCrt_precisaoIntegral()
    {
        var linha = Linha();
        linha["anexoI"] = Par("1.16123456789", "0.0129");

        var resposta = await _cliente.Enviar(
            Crt("55", "1", null, linha, ItemCrt(1, "01", "000001", "10000.00")));

        Assert.Equal(("116.12", "1.1612"), (resposta.Trib().Texto("vCBSSN"), resposta.Trib().Texto("pCBSSN")));
        Assert.Equal("1.16123456789", resposta.Resolucao().Texto("pCBSSN"));
    }

    [Theory]
    [InlineData("200019", "0", "0.00")]
    [InlineData("410008", "2", "10000.00")]
    [InlineData("200001", "3", "10000.00")]
    public async Task Nfse_tpRBSNDiferenteDe1_valoresZerados(string cClassTrib, string tpRBSN, string receita)
    {
        var trib = (await NfsePadrao("07", ("tribISSQN", "1"), ("tpRetISSQN", "1"), ("cClassTrib", cClassTrib)))
            .Trib();

        Assert.Equal((tpRBSN, receita), (trib.Texto("tpRBSN"), trib.Texto("vRBSNitem")));
        Assert.Equal(("0.00", "0.00"), (trib.Texto("vCBSSN"), trib.Texto("vCBSPendSusp")));
    }

    [Fact]
    public async Task FamiliaCrt_tpRBSN4_pendenteSuspenso()
    {
        var trib = (await _cliente.Enviar(Crt("55", "1", null, Linha(), ItemCrt(1, "01", "550001", "1000.00")))).Trib();

        Assert.Equal(("4", "0.00", "11.61"),
            (trib.Texto("tpRBSN"), trib.Texto("vCBSSN"), trib.Texto("vCBSPendSusp")));
    }

    [Fact]
    public async Task Pendente_nfse_valoresPendentesSuspensos()
    {
        var resposta = await _cliente.Enviar(Nfse("4", "1", "1", Linha(), ItemNfse07()));
        var trib = resposta.Trib();

        Assert.Equal("PENDENTE", resposta.Raiz.GetProperty("oper").Texto("regimeApuracao"));
        Assert.Equal(("0.00", "222.00", "3.00", "0.00"), (trib.Texto("vCBSSN"), trib.Texto("vCBSPendSusp"),
            trib.Texto("vIBSPendSusp"), trib.Texto("totalItem")));
    }

    [Fact]
    public async Task PendenteSublimite_nfse_soACbs()
    {
        var resposta = await _cliente.Enviar(Nfse("4", "2", "2", Linha(), ItemNfse07()));

        Assert.Equal("PENDENTE_SUBLIMITE", resposta.Raiz.GetProperty("oper").Texto("regimeApuracao"));
        Assert.False(resposta.Trib().Tem("vIBSPendSusp"));
        Assert.False(resposta.Trib().Tem("pIBSSN"));
        Assert.Equal("199.00", resposta.Trib().Texto("vCBSPendSusp"));
        Assert.Equal("ISS_FORA_DO_SIMPLES", resposta.Resolucao().Texto("regraAliquota"));
    }

    [Fact]
    public async Task Avisos_regApIBSCBSSN2ComRegApTribSN1_eDivergenciaComImpedimento()
    {
        var impedida = Linha();
        impedida["impedimentoSublimite"] = true;
        impedida["anexoIII"] = ComIss("2.2154", null, Par("1.99", null));

        var incoerente = await _cliente.Enviar(Nfse("3", "2", "1", Linha(), ItemNfse07()));
        var pleno = await _cliente.Enviar(Nfse("3", "1", "1", impedida, ItemNfse07()));

        var avisos = incoerente.Bloco.GetProperty("avisos");
        Assert.Equal(2, avisos.GetArrayLength());
        Assert.Contains("SN_SUBLIMITE", avisos[0].GetString());
        Assert.Contains("incoerente", avisos[1].GetString());
        Assert.Equal("ISS_FORA_DO_SIMPLES", incoerente.Resolucao().Texto("regraAliquota"));
        Assert.Contains("SN_PLENO", pleno.Bloco.GetProperty("avisos")[0].GetString());
        Assert.Equal("VSN-006", pleno.ErroDoItem().Texto("code"));
    }
}
