using CalculadoraRtc.Api.Shared.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.Entity;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.Model.Input;

using static CalculadoraRtc.Api.SimplesNacional.Validation.TextoEntradaSimples;

namespace CalculadoraRtc.Api.SimplesNacional.Service;

/// <summary>Campos de regime da operação, já validados, no vocabulário do documento.</summary>
internal sealed record RegimeInformadoSimples(VocabularioRegimeSimplesEnum Vocabulario, int? Crt, int? TpRegimeIBSCBS,
    int? OpSimpNac, int? RegApIBSCBSSN, int? RegApTribSN)
{
    public static RegimeInformadoSimples De(
        OperacaoSimplesNaoAssistidaInput operacao, VocabularioRegimeSimplesEnum vocabulario) =>
        new(vocabulario, Inteiro(operacao.CRT), Inteiro(operacao.TpRegimeIBSCBS), Inteiro(operacao.OpSimpNac),
            Inteiro(operacao.RegApIBSCBSSN), Inteiro(operacao.RegApTribSN));

    public IReadOnlyDictionary<string, int> Fatos()
    {
        var fatos = new Dictionary<string, int>();
        fatos.Colocar("CRT", Crt);
        fatos.Colocar("regApIBSCBSSN", RegApIBSCBSSN);
        fatos.Colocar("regApTribSN", RegApTribSN);
        return fatos;
    }

    public ErrosCalculoException ForaDoEscopo(DateOnly data, string baseUrl)
    {
        var nfse = Vocabulario == VocabularioRegimeSimplesEnum.NFSE;
        var motivo = nfse ? MotivoForaDoEscopoNfse(data) : MotivoForaDoEscopoCrt(data);
        return new([ErroGlobalSimples.De(CodigoValidacaoSimples.OPERACAO_FORA_ESCOPO, nfse ? "opSimpNac" : "CRT",
            $"Operação fora do escopo do cálculo do Simples Nacional: {motivo}.", baseUrl)]);
    }

    public List<string> Avisos(RegimeApuracaoSimples regime, LinhaAliquotasSimples? linha)
    {
        var avisos = new List<string>();
        if (linha is not null && (regime.GeraIbs == true) == linha.ImpedimentoSublimite)
            avisos.Add($"Regime de apuração {regime.Codigo} ({Descrever()}) diverge do indicador de impedimento por " +
                $"sublimite da linha de alíquotas ({(linha.ImpedimentoSublimite ? "true" : "false")})");
        if (RegApIBSCBSSN == 2 && RegApTribSN == 1)
            avisos.Add("regApIBSCBSSN 2 (excesso de sublimite) com regApTribSN 1: incoerente — quem excede o " +
                "sublimite tem o ISS fora do Simples Nacional");
        return avisos;
    }

    private string MotivoForaDoEscopoNfse(DateOnly data) => OpSimpNac switch
    {
        1 => "prestador não optante pelo Simples Nacional (opSimpNac=1)",
        2 => "MEI (opSimpNac=2) está fora do cálculo do IBS e da CBS pelo Simples Nacional",
        _ => $"não há enquadramento vigente na data '{data:yyyy-MM-dd}' para {Descrever()}",
    };

    private string MotivoForaDoEscopoCrt(DateOnly data) => (Crt, TpRegimeIBSCBS) switch
    {
        (4, _) => "MEI (CRT=4) está fora do Evento de Tributação do Simples Nacional",
        (3, null) => "CRT=3 sem tpRegimeIBSCBS=2 (regime normal puro) não é Simples Nacional",
        _ => $"não há enquadramento vigente na data '{data:yyyy-MM-dd}' para {Descrever()}",
    };

    private string Descrever()
    {
        if (Vocabulario == VocabularioRegimeSimplesEnum.NFSE)
            return $"opSimpNac={OpSimpNac}, regApIBSCBSSN={RegApIBSCBSSN?.ToString() ?? "null"}";
        return TpRegimeIBSCBS is null ? $"CRT={Crt}" : $"CRT={Crt}, tpRegimeIBSCBS={TpRegimeIBSCBS}";
    }
}

internal static class FatosDoItemSimples
{
    public static void Colocar(this Dictionary<string, int> fatos, string campo, int? valor)
    {
        if (valor is { } informado)
            fatos[campo] = informado;
    }
}
