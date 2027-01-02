using CalculadoraRtc.Api.Domain.Service.Exceptions;

namespace CalculadoraRtc.Api.RegimeGeral.Service.Exceptions;

public sealed class ImpostoSeletivoNaoInformadoException(string nomenclatura, string? codigo, DateOnly data)
    : ValidacaoException($"Dados do Imposto Seletivo devem ser informados para {nomenclatura} {codigo} e data {data:yyyy-MM-dd}");

public sealed class AliquotaImpostoSeletivoNaoInformadaException(string nomenclatura, string? codigo, DateOnly data)
    : ValidacaoException(
        "A alíquota do Imposto Seletivo deve ser informada em aliquotasNominais.impostoSeletivo para " +
        $"{nomenclatura} {codigo} e data {data:yyyy-MM-dd}, pois ainda não foi definida em lei");
