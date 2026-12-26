using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

/// <summary>Cada documento tem um vocabulário de regime: CRT ou o da NFS-e.</summary>
internal static class ValidacaoRegimeUnificado
{
    public static void Validar(OperacaoSimplesNaoAssistidaInput operacao, VocabularioRegimeSimplesEnum vocabulario,
        ErrosGlobaisSimples erros)
    {
        if (vocabulario == VocabularioRegimeSimplesEnum.NFSE)
        {
            Proibir(operacao.CRT, "CRT", "NFS-e", erros);
            Proibir(operacao.TpRegimeIBSCBS, "tpRegimeIBSCBS", "NFS-e", erros);
            ValidarNfse(operacao, erros);
            return;
        }
        Proibir(operacao.OpSimpNac, "opSimpNac", "documento com CRT", erros);
        Proibir(operacao.RegApIBSCBSSN, "regApIBSCBSSN", "documento com CRT", erros);
        Proibir(operacao.RegApTribSN, "regApTribSN", "documento com CRT", erros);
        ValidarCrt(operacao, erros);
    }

    private static void Proibir(string? valor, string campo, string documento, ErrosGlobaisSimples erros)
    {
        if (!EmBranco(valor))
            erros.Add(CodigoValidacaoSimples.CAMPO_REGIME_PROIBIDO, campo,
                $"O campo {campo} não pertence ao vocabulário de regime do {documento}, recebido: '{valor}'.");
    }

    private static void ValidarCrt(OperacaoSimplesNaoAssistidaInput operacao, ErrosGlobaisSimples erros)
    {
        if (ValidacaoGlobalSimples.LerRegimeCrt(operacao.CRT, operacao.TpRegimeIBSCBS, erros) is not var (crt, tpRegime))
            return;
        // Só aqui o CRT=4 com tpRegimeIBSCBS=2 cita as duas regras.
        if (crt == 4 && tpRegime == 2)
            erros.Add(CodigoValidacaoSimples.TPREGIMEIBSCBS_INCOMPATIVEL, "tpRegimeIBSCBS",
                "CRT=4 (MEI) não admite tpRegimeIBSCBS algum (regras C21a-10 e C21a-30 da NT 2026.005).");
        else
            ValidacaoGlobalSimples.ValidarCombinacao(crt, tpRegime, erros);
    }

    private static void ValidarNfse(OperacaoSimplesNaoAssistidaInput operacao, ErrosGlobaisSimples erros)
    {
        if (Inteiro(operacao.OpSimpNac) is not ((>= 1 and <= 4) and var opSimpNac))
        {
            erros.Add(CodigoValidacaoSimples.OPSIMPNAC_INVALIDO, "opSimpNac",
                "A situação perante o Simples Nacional (opSimpNac) é obrigatória na NFS-e e deve ser " +
                $"1, 2, 3 ou 4, recebido: '{operacao.OpSimpNac ?? "null"}'.");
            return;
        }
        ValidarCampoNfse(operacao.RegApIBSCBSSN, opSimpNac, new("regApIBSCBSSN",
            CodigoValidacaoSimples.REGAPIBSCBSSN_INVALIDO, "regra 313 da NFS-e", ""), erros);
        ValidarCampoNfse(operacao.RegApTribSN, opSimpNac, new("regApTribSN",
            CodigoValidacaoSimples.REGAPTRIBSN_INVALIDO, "regra E0166 da NFS-e, estendida pela NT 009",
            " (regra E0162 da NFS-e)"), erros);
    }

    private sealed record CampoRegimeNfse(
        string Nome, CodigoValidacaoSimples Codigo, string RegraObrigatorio, string SufixoProibido);

    private static void ValidarCampoNfse(string? valor, int opSimpNac, CampoRegimeNfse campo, ErrosGlobaisSimples erros)
    {
        var optante = opSimpNac is 3 or 4;
        string? problema = null;
        if (EmBranco(valor))
            problema = optante ? $"é obrigatório com opSimpNac={opSimpNac} ({campo.RegraObrigatorio})." : null;
        else if (Inteiro(valor) is not (>= 1 and <= 3))
            problema = $"deve ser 1, 2 ou 3, recebido: '{valor}'.";
        else if (!optante)
            problema = $"não pode ser informado com opSimpNac={opSimpNac} (não optante ou MEI){campo.SufixoProibido}.";
        if (problema is not null)
            erros.Add(campo.Codigo, campo.Nome, $"O {campo.Nome} {problema}");
    }
}
