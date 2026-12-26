using System.Text.RegularExpressions;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.Collector;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Validation;

public record CampoDecimalSimples(
    string Nome, CodigoValidacaoSimples? CodigoAusente, CodigoValidacaoSimples CodigoInvalido);

/// <summary>Converte os números recebidos como texto; o erro fica no coletor do item.</summary>
public static partial class ValidacaoDecimalSimples
{
    public static readonly string DescricaoFormatoAliquota =
        $"até {ArredondamentoUtils.DigitosInteirosAliquotaEntrada} dígitos inteiros e até " +
        $"{ArredondamentoUtils.CasasAliquotaEntrada} casas decimais, sem notação científica (ex.: 1.6839)";

    private static readonly string DescricaoFormatoValor =
        $"até {ArredondamentoUtils.DigitosInteirosValorEntrada} dígitos inteiros e até " +
        $"{ArredondamentoUtils.EscalaValorFiscal} casas decimais, sem notação científica (ex.: 1000.00)";

    /// <summary>
    /// Alíquota em pontos percentuais; ausente só é erro se exigida.
    /// Exemplo: <c>ValidarAliquota(item.PCBSSN, true, campo, collector)</c>.
    /// </summary>
    public static BigDecimal? ValidarAliquota(
        string? valor, bool exigida, CampoDecimalSimples campo, ItemCollectorSimples collector)
    {
        if (!TextoEntradaSimples.EmBranco(valor))
            return Converter(valor, FormatoAliquota(), DescricaoFormatoAliquota, campo, collector);
        if (exigida)
            collector.AddErroValidacao(campo.CodigoAusente!, campo.Nome,
                "A alíquota é exigida para o cálculo do item e não foi informada.");
        return null;
    }

    /// <summary>Valor monetário obrigatório. Exemplo: <c>ValidarDecimal(item.BaseCalculo, campo, collector)</c>.</summary>
    public static BigDecimal? ValidarDecimal(string? valor, CampoDecimalSimples campo, ItemCollectorSimples collector)
    {
        if (!TextoEntradaSimples.EmBranco(valor))
            return Converter(valor, FormatoValor(), DescricaoFormatoValor, campo, collector);
        collector.AddErroValidacao(campo.CodigoAusente!, campo.Nome, "O campo é obrigatório e não foi informado.");
        return null;
    }

    /// <summary>
    /// Documento sem Imposto Seletivo (NFS-e): aceita ausente ou zero. O IS não entra no cálculo.
    /// Exemplo: <c>ValidarImpostoSeletivoNaoAdmitido("1.00", collector)</c>.
    /// </summary>
    public static void ValidarImpostoSeletivoNaoAdmitido(string? valor, ItemCollectorSimples collector)
    {
        if (TextoEntradaSimples.EmBranco(valor))
            return;
        var campo = new CampoDecimalSimples("valorImpostoSeletivo", null, CodigoValidacaoSimples.IS_INVALIDO);
        if (Converter(valor, FormatoValor(), DescricaoFormatoValor, campo, collector) is { ValorSemEscala.IsZero: false })
            collector.AddErroValidacao(CodigoValidacaoSimples.IS_NAO_ADMITIDO, campo.Nome,
                "O documento não tem Imposto Seletivo: o valor deve ser zero ou não ser " +
                $"informado, recebido: '{valor}'.");
    }

    /// <summary>
    /// Alíquota já preenchida, sem coletor: o valor ou a mensagem de erro.
    /// Exemplo: <c>LerAliquota("-1")</c> devolve a mensagem de valor negativo.
    /// </summary>
    public static (BigDecimal? Valor, string? Erro) LerAliquota(string valor) =>
        Ler(valor, FormatoAliquota(), DescricaoFormatoAliquota);

    private static BigDecimal? Converter(string valor, Regex formato, string descricaoFormato,
        CampoDecimalSimples campo, ItemCollectorSimples collector)
    {
        var (lido, erro) = Ler(valor, formato, descricaoFormato);
        if (erro is not null)
            collector.AddErroValidacao(campo.CodigoInvalido, campo.Nome, erro);
        return lido;
    }

    // O formato é conferido antes do Parse: um expoente como 1E+100000000 esgotaria a memória no cálculo.
    private static (BigDecimal?, string?) Ler(string valor, Regex formato, string descricaoFormato)
    {
        var texto = TextoEntradaSimples.Aparar(valor);
        if (formato.IsMatch(texto))
            return (BigDecimal.Parse(texto), null);
        var negativo = texto.StartsWith('-') && formato.IsMatch(texto[1..]);
        return (null, negativo
            ? $"O valor não pode ser negativo, recebido: '{valor}'."
            : $"O valor não é um número decimal válido, recebido: '{valor}'. Informe {descricaoFormato}.");
    }

    // Os limites são os de ArredondamentoUtils; [0-9] e \z porque \d e $ do .NET aceitam mais que o Java.
    [GeneratedRegex(@"\A[0-9]{1,3}(\.[0-9]{1,34})?\z")]
    private static partial Regex FormatoAliquota();

    [GeneratedRegex(@"\A[0-9]{1,13}(\.[0-9]{1,2})?\z")]
    private static partial Regex FormatoValor();
}
