using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;
using CalculadoraRtc.Api.SimplesNacional.Service;
using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

/// <summary>Validações da operação inteira no endpoint clássico (no Java, no serviço de observabilidade).</summary>
public class ValidacaoGlobalSimples(ParametroCalculoSimplesService parametroService)
{
    /// <summary>
    /// Lista vazia = operação aceita. Exemplo: <c>Validar(operacao, baseUrl)</c>.
    /// </summary>
    public List<ErroDetalhe> Validar(OperacaoSimplesInput operacao, string baseUrl)
    {
        var erros = new Erros(baseUrl);
        if (string.IsNullOrWhiteSpace(operacao.Id))
            erros.Add(CodigoValidacaoSimples.DADO_GLOBAL_AUSENTE, "id", "O identificador da operação (id) é obrigatório.");
        if (string.IsNullOrWhiteSpace(operacao.Versao))
            erros.Add(CodigoValidacaoSimples.DADO_GLOBAL_AUSENTE, "versao", "A versão do payload (versao) é obrigatória.");
        var data = ValidarData(operacao.Data, erros);
        ValidarTpDoc(operacao.TpDoc, data, erros);
        ValidarRegime(operacao, erros);
        ValidarTpEnteGov(operacao.TpEnteGov, erros);
        if (operacao.Itens is not { Count: > 0 })
            erros.Add(CodigoValidacaoSimples.ITENS_VAZIOS, "itens", "A lista de itens é obrigatória e não pode estar vazia.");
        return erros.Lista;
    }

    /// <summary>Regime de uma operação já validada. Exemplo: <c>ResolverRegime("1")</c> é CRT_1.</summary>
    public static RegimeCalculoSimplesEnum ResolverRegime(string crt) => Inteiro(crt) switch
    {
        1 => RegimeCalculoSimplesEnum.CRT_1,
        2 => RegimeCalculoSimplesEnum.CRT_2,
        _ => RegimeCalculoSimplesEnum.CRT_3_TPREGIME_2,
    };

    private static DateOnly? ValidarData(string? texto, Erros erros)
    {
        var data = Data(texto);
        if (string.IsNullOrWhiteSpace(texto))
            erros.Add(CodigoValidacaoSimples.DATA_INVALIDA, "data", "A data do fato gerador é obrigatória.");
        else if (data is null)
            erros.Add(CodigoValidacaoSimples.DATA_INVALIDA, "data", $"Data inválida, recebido: '{texto}' (esperado YYYY-MM-DD).");
        return data;
    }

    private void ValidarTpDoc(string? texto, DateOnly? data, Erros erros)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            erros.Add(CodigoValidacaoSimples.TPDOC_AUSENTE, "tpDoc",
                "O tipo de documento fiscal (tpDoc) é obrigatório e não foi informado.");
            return;
        }

        var tpDoc = Inteiro(texto);
        if (tpDoc is { } semTratamento && data is { } dia && parametroService.TpDocSemTratamentoCalculadora(semTratamento, dia))
            erros.Add(CodigoValidacaoSimples.TPDOC_NAO_SUPORTADO, "tpDoc",
                $"Tipo de documento fiscal (tpDoc) de código {semTratamento} ainda não possui " +
                "tratamento implementado no cálculo do Simples Nacional.");
        else if (tpDoc is null || (data is { } vigencia && !parametroService.TpDocSuportado(tpDoc.Value, vigencia)))
            erros.Add(CodigoValidacaoSimples.TPDOC_NAO_SUPORTADO, "tpDoc",
                $"Tipo de documento não suportado pelo cálculo do Simples Nacional, recebido: '{texto}'.");
    }

    private static void ValidarRegime(OperacaoSimplesInput operacao, Erros erros)
    {
        var crt = Inteiro(operacao.CRT);
        if (crt is not (>= 1 and <= 4))
        {
            erros.Add(CodigoValidacaoSimples.CRT_INVALIDO, "CRT",
                "O Código de Regime Tributário (CRT) é obrigatório e deve ser 1, 2, 3 ou 4, " +
                $"recebido: '{operacao.CRT}'.");
            return;
        }

        var informado = !string.IsNullOrWhiteSpace(operacao.TpRegimeIBSCBS);
        var tpRegime = informado ? Inteiro(operacao.TpRegimeIBSCBS) : null;
        if (informado && tpRegime is not (1 or 2))
        {
            erros.Add(CodigoValidacaoSimples.TPREGIMEIBSCBS_INVALIDO, "tpRegimeIBSCBS",
                $"Tipo de regime de apuração do IBS/CBS inválido, recebido: '{operacao.TpRegimeIBSCBS}' (esperado 1 ou 2).");
            return;
        }

        ValidarCombinacao(crt.Value, tpRegime, erros);
        ValidarEscopo(crt.Value, tpRegime, erros);
    }

    private static void ValidarCombinacao(int crt, int? tpRegime, Erros erros)
    {
        var incompatibilidade = (crt, tpRegime) switch
        {
            (4, not null) => "CRT=4 (MEI) não admite tpRegimeIBSCBS algum (regra C21a-30 da NT 2026.005).",
            (1 or 2, 2) => $"CRT={crt} não admite tpRegimeIBSCBS=2 (regra C21a-10 da NT 2026.005).",
            (3, 1) => "CRT=3 não admite tpRegimeIBSCBS=1 (regra C21a-20 da NT 2026.005).",
            _ => null,
        };
        if (incompatibilidade is not null)
            erros.Add(CodigoValidacaoSimples.TPREGIMEIBSCBS_INCOMPATIVEL, "tpRegimeIBSCBS", incompatibilidade);
    }

    private static void ValidarEscopo(int crt, int? tpRegime, Erros erros)
    {
        const string ForaDoEscopo = "Operação fora do escopo do cálculo do Simples Nacional: ";
        if (crt == 4)
            erros.Add(CodigoValidacaoSimples.OPERACAO_FORA_ESCOPO, "CRT",
                ForaDoEscopo + "MEI (CRT=4) está fora do Evento de Tributação do Simples Nacional.");
        if (tpRegime == 1)
            erros.Add(CodigoValidacaoSimples.OPERACAO_FORA_ESCOPO, "tpRegimeIBSCBS",
                ForaDoEscopo + "optante pelo regime regular do IBS/CBS (tpRegimeIBSCBS=1) tem a tributação " +
                "calculada pelo regime regular, não por este endpoint.");
        if (crt == 3 && tpRegime is null)
            erros.Add(CodigoValidacaoSimples.OPERACAO_FORA_ESCOPO, "CRT",
                ForaDoEscopo + "CRT=3 sem tpRegimeIBSCBS=2 (regime normal puro) não é Simples Nacional.");
    }

    private static void ValidarTpEnteGov(string? texto, Erros erros)
    {
        if (!string.IsNullOrWhiteSpace(texto) && Inteiro(texto) is not (>= 1 and <= 4))
            erros.Add(CodigoValidacaoSimples.TPENTEGOV_INVALIDO, "tpEnteGov",
                $"Tipo de ente governamental inválido, recebido: '{texto}' (esperado 1, 2, 3 ou 4).");
    }

    private sealed class Erros(string baseUrl)
    {
        public List<ErroDetalhe> Lista { get; } = [];

        public void Add(CodigoValidacaoSimples codigo, string campo, string detail) =>
            Lista.Add(ErroGlobalSimples.De(codigo, campo, detail, baseUrl));
    }
}
