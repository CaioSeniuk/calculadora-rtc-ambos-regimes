using System.Text.RegularExpressions;
using CalculadoraRtc.Api.RegimeGeral.Enumeration;
using CalculadoraRtc.Api.RegimeGeral.Model.Output;
using CalculadoraRtc.Api.RegimeGeral.Model.Roc;
using CalculadoraRtc.Api.RegimeGeral.Repository;
using CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;
using CalculadoraRtc.Api.Shared.Util;

namespace CalculadoraRtc.Api.RegimeGeral.Service.CalculoTributo;

/// <summary>
/// Calcula a CBS, o IBS estadual ou o IBS municipal de um item com as fórmulas do tratamento tributário.
/// Exemplo: <c>servico.Calcular(TributoEnum.CBS, operacao)</c>.
/// </summary>
// Cada número publicado é arredondado uma vez e é ele que entra na conta seguinte: a base com 2 casas, as
// alíquotas com 4 (em pontos percentuais) e o valor com 2. Dentro da conta, alíquota e redução são frações.
public partial class CalculoCbsIbsService(
    TratamentoTributarioService tratamentos,
    ClassificacaoCbsIbsRepository classificacoes,
    PercentualReducaoService reducoes,
    AliquotaCbsIbsService aliquotas,
    AvaliadorExpressaoAritmetica avaliador)
{
    private record Conta(
        BigDecimal? Reducao, BigDecimal Aliquota, BigDecimal AliquotaEfetiva, BigDecimal BaseCalculo,
        BigDecimal TributoCalculado, BigDecimal TributoDevido, DiferimentoDomain? Diferimento);

    [GeneratedRegex(@"\baliquota\b")]
    private static partial Regex VariavelAliquota();

    /// <summary><c>null</c> quando o CST do item não publica o grupo da CBS e do IBS.</summary>
    public CbsIbsOutput? Calcular(TributoEnum tributo, OperacaoCbsIbs operacao)
    {
        var tratamento = tratamentos.Buscar(operacao.IdTratamentoTributario);
        var classificacao = classificacoes.Buscar(operacao.IdClassificacao)
            ?? throw new ClassificacaoTributariaIdNaoEncontradaException(operacao.IdClassificacao);
        // O Java também tem a conta da monofasia, mas para aqui em todos os tratamentos monofásicos do banco.
        if (tratamento.InPossuiAjuste || tratamento.InPossuiMonofasia)
            throw new ErroFaltaImplementacaoException(classificacao.Codigo);

        var conta = Calcular(tributo, operacao, tratamento, classificacao);
        var cst = operacao.Item.Cst;
        var temGrupo = classificacoes.TemGrupoIbsCbs(cst ?? "", (long)tributo, operacao.Data)
            ?? throw new ErroGenericoValidacaoException($"CST {cst} não encontrado para {tributo} em {operacao.Data:yyyy-MM-dd}");
        return temGrupo ? Publicar(tributo, operacao, classificacao, conta) : null;
    }

    private Conta Calcular(
        TributoEnum tributo, OperacaoCbsIbs operacao, TratamentoTributario tratamento, ClassificacaoCbsIbs classificacao)
    {
        BigDecimal? reducao = tratamento.InPossuiPercentualReducao
            ? reducoes.Buscar(classificacao.Id, (long)tributo, operacao.Data).MovePointLeft(2)
            : null;
        var variaveis = Variaveis(operacao, reducao);
        var aliquota = ResolverAliquota(tributo, operacao, tratamento, classificacao, variaveis);
        variaveis["aliquota"] = aliquota;
        var efetiva = ArredondarFracao(avaliador.Avaliar(tratamento.ExpressaoAliquotaEfetiva ?? "", variaveis));
        variaveis["aliquotaEfetiva"] = efetiva;
        var baseCalculo = NaoNegativo(Fiscal(avaliador.Avaliar(tratamento.ExpressaoBaseCalculo, variaveis)));
        variaveis["baseCalculo"] = baseCalculo;
        var exato = avaliador.Avaliar(tratamento.ExpressaoTributoCalculado, variaveis);
        var calculado = Fiscal(exato);
        variaveis["tributoCalculado"] = calculado;

        var diferimento = Diferir(tratamento, variaveis, exato);
        // O diferimento é descontado uma única vez, do tributo já arredondado: devido + diferido fecham com ele.
        var devido = diferimento is null
            ? Fiscal(avaliador.Avaliar(tratamento.ExpressaoTributoDevido, variaveis))
            : NaoNegativo(calculado - diferimento.VDif!.Value);
        return new(reducao, aliquota, efetiva, baseCalculo, calculado, devido, diferimento);
    }

    // O que não foi informado vale zero na conta, como no Java. Uma variável fora desta lista faz a fórmula falhar.
    private static Dictionary<string, BigDecimal?> Variaveis(OperacaoCbsIbs operacao, BigDecimal? reducao) => new()
    {
        ["quantidade"] = operacao.Item.Quantidade ?? BigDecimal.Zero,
        ["baseCalculoInformada"] = operacao.Item.BaseCalculo ?? BigDecimal.Zero,
        ["impostoSeletivoInformado"] = operacao.Item.ImpostoSeletivo?.ValorImpostoSeletivoInformado ?? BigDecimal.Zero,
        ["impostoSeletivoCalculado"] = operacao.ImpostoSeletivoCalculado,
        ["percentualReducao"] = reducao ?? BigDecimal.Zero,
        // Em pontos percentuais: a própria fórmula divide por 100.
        ["pRedutorCompraGov"] = operacao.PRedutorCompraGov,
    };

    private BigDecimal ResolverAliquota(
        TributoEnum tributo, OperacaoCbsIbs operacao, TratamentoTributario tratamento, ClassificacaoCbsIbs classificacao,
        Dictionary<string, BigDecimal?> variaveis)
    {
        var expressao = tratamento.ExpressaoAliquota ?? "";
        var informada = AliquotaCbsIbsService.Informada(tributo, operacao.Item);
        var aliquota = (informada ?? aliquotas.Buscar(tributo, classificacao, operacao)).MovePointLeft(2);
        // A alíquota informada prevalece até sobre uma fórmula fixa, como "0".
        if (informada is not null && !VariavelAliquota().IsMatch(expressao))
            return ArredondarFracao(aliquota);
        variaveis["aliquota"] = aliquota;
        return ArredondarFracao(avaliador.Avaliar(expressao, variaveis));
    }

    private DiferimentoDomain? Diferir(
        TratamentoTributario tratamento, Dictionary<string, BigDecimal?> variaveis, BigDecimal tributoExato)
    {
        if (string.IsNullOrWhiteSpace(tratamento.ExpressaoPercentualDiferimento)
            || string.IsNullOrWhiteSpace(tratamento.ExpressaoValorDiferimento))
            return null;
        var percentual = ArredondarFracao(avaliador.Avaliar(tratamento.ExpressaoPercentualDiferimento, variaveis));
        // O valor diferido sai do tributo exato; sair do já arredondado seria arredondar duas vezes.
        var comTributoExato = new Dictionary<string, BigDecimal?>(variaveis)
        {
            ["percentualDiferimento"] = percentual,
            ["tributoCalculado"] = tributoExato,
        };
        var valor = Fiscal(avaliador.Avaliar(tratamento.ExpressaoValorDiferimento, comTributoExato));
        return new() { PDif = percentual.MovePointRight(2), VDif = valor };
    }

    // Com tributação regular, o tributo do item sai zerado e o valor que seria devido vai para o grupo dela.
    private static CbsIbsOutput Publicar(
        TributoEnum tributo, OperacaoCbsIbs operacao, ClassificacaoCbsIbs classificacao, Conta conta)
    {
        var regular = operacao.TemTributacaoRegular;
        var publicaReducao = classificacao.InGrupoReducao && (!regular || operacao.TpEnteGov is not null);
        return new()
        {
            Aliquota = regular ? BigDecimal.Zero : conta.Aliquota.MovePointRight(2),
            BaseCalculo = conta.BaseCalculo,
            Quantidade = operacao.Item.Quantidade,
            TributoCalculado = regular ? BigDecimal.Zero : conta.TributoCalculado,
            TributoDevido = regular ? BigDecimal.Zero : conta.TributoDevido,
            GrupoReducao = publicaReducao && conta.Reducao is { } reducao
                ? new() { PRedAliq = reducao.MovePointRight(2), PAliqEfet = conta.AliquotaEfetiva.MovePointRight(2) }
                : null,
            TributacaoRegular = regular ? PublicarRegular(operacao, conta) : null,
            CompraGovernamental = operacao.TpEnteGov is null ? null : PublicarCompraGovernamental(tributo, conta),
            GrupoDiferimento = conta.Diferimento,
        };
    }

    // O redutor de compra governamental não entra na alíquota da tributação regular, como no Java.
    private static TributacaoRegularOutput PublicarRegular(OperacaoCbsIbs operacao, Conta conta)
    {
        var efetiva = ArredondarFracao(conta.Aliquota * (BigDecimal.One - (conta.Reducao ?? BigDecimal.Zero)));
        return new()
        {
            Cst = operacao.Item.TributacaoRegular?.Cst,
            CClassTrib = operacao.Item.TributacaoRegular?.CClassTrib,
            BaseCalculo = conta.BaseCalculo,
            AliquotaEfetiva = efetiva.MovePointRight(2),
            TributoDevido = Fiscal(conta.BaseCalculo * efetiva),
        };
    }

    private static TributacaoCompraGovernamentalDomain PublicarCompraGovernamental(TributoEnum tributo, Conta conta)
    {
        var (aliquota, valor) = (conta.AliquotaEfetiva.MovePointRight(2), conta.TributoDevido);
        return tributo switch
        {
            TributoEnum.CBS => new() { PAliqCBS = aliquota, VTribCBS = valor },
            TributoEnum.IBS_ESTADUAL => new() { PAliqIBSUF = aliquota, VTribIBSUF = valor },
            TributoEnum.IBS_MUNICIPAL => new() { PAliqIBSMun = aliquota, VTribIBSMun = valor },
            _ => throw new InvalidOperationException($"Tributo {tributo} não possui compra governamental"),
        };
    }

    private static BigDecimal Fiscal(BigDecimal valor) => ArredondamentoUtils.ArredondarValorFiscal(valor)!.Value;

    private static BigDecimal ArredondarFracao(BigDecimal fracao) =>
        ArredondamentoUtils.ArredondarAliquotaPublicada(fracao.MovePointRight(2))!.Value.MovePointLeft(2);

    private static BigDecimal NaoNegativo(BigDecimal valor) =>
        valor.CompareTo(BigDecimal.Zero) < 0 ? BigDecimal.Zero : valor;
}
