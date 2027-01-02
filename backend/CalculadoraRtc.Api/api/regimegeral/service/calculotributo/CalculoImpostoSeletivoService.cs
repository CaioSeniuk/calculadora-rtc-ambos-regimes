using CalculadoraRtc.Api.RegimeGeral.Model.Input;
using CalculadoraRtc.Api.RegimeGeral.Model.Roc;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;

/// <summary>
/// Calcula o Imposto Seletivo de um item com as fórmulas do tratamento tributário.
/// Exemplo: <c>servico.Calcular(item.ImpostoSeletivo, idTratamentoTributario, aliquota)</c>.
/// </summary>
// A base (2 casas) e as alíquotas (4) são arredondadas antes da conta, e o valor, uma vez depois dela: o
// resultado sempre fecha com os números publicados. É o vIS publicado que entra na base da CBS e do IBS.
public class CalculoImpostoSeletivoService(TratamentoTributarioService tratamentos, AvaliadorExpressaoAritmetica avaliador)
{
    public ImpostoSeletivoDomain Calcular(
        ImpostoSeletivoInput informado, long idTratamentoTributario, AliquotaImpostoSeletivoModel aliquota)
    {
        var tratamento = tratamentos.Buscar(idTratamentoTributario);
        var adValorem = ArredondamentoUtils.ArredondarAliquotaPublicada(aliquota.AdValorem);
        var adRem = ArredondamentoUtils.ArredondarAliquotaPublicada(aliquota.AdRem);
        var variaveis = Variaveis(informado, adValorem, adRem);

        var baseCalculo = Avaliar(tratamento.ExpressaoBaseCalculo, variaveis);
        variaveis["baseCalculo"] = baseCalculo;
        variaveis["tributoCalculado"] = Avaliar(tratamento.ExpressaoTributoCalculado, variaveis);

        return new()
        {
            CSTIS = informado.Cst,
            CClassTribIS = informado.CClassTrib,
            VBCIS = baseCalculo,
            PIS = adValorem,
            // pISEspec está depreciado no leiaute, mas continua saindo igual ao adRemIS.
            PISEspec = adRem,
            AdRemIS = adRem,
            UTrib = informado.Unidade,
            QTrib = informado.Quantidade,
            VIS = string.IsNullOrWhiteSpace(tratamento.ExpressaoTributoDevido)
                ? null
                : Avaliar(tratamento.ExpressaoTributoDevido, variaveis),
        };
    }

    // O que não foi informado vale zero na conta, como no Java. Ele também passa zero para variáveis que o IS não
    // tem (redutor, aliquotaEfetiva); aqui uma fórmula que as use falha, em vez de zerar o imposto em silêncio.
    private static Dictionary<string, BigDecimal?> Variaveis(
        ImpostoSeletivoInput informado, BigDecimal? adValorem, BigDecimal? adRem) => new()
        {
            ["baseCalculoInformada"] = informado.BaseCalculo ?? BigDecimal.Zero,
            ["impostoSeletivoInformado"] = informado.ValorImpostoSeletivoInformado,
            ["quantidade"] = informado.Quantidade ?? BigDecimal.Zero,
            ["aliquotaAdValorem"] = ArredondamentoUtils.PercentualParaFracao(adValorem) ?? BigDecimal.Zero,
            ["aliquotaAdRem"] = adRem ?? BigDecimal.Zero,
        };

    private BigDecimal? Avaliar(string expressao, Dictionary<string, BigDecimal?> variaveis) =>
        ArredondamentoUtils.ArredondarValorFiscal(avaliador.Avaliar(expressao, variaveis));
}
