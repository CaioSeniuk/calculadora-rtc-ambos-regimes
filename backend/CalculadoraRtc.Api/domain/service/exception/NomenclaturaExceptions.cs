using CalculadoraRtc.Api.Domain.Enumeration;

namespace CalculadoraRtc.Api.Domain.Service.Exceptions;

public abstract class ValidacaoException(string mensagem) : System.Exception(mensagem);

public abstract class EntidadeNaoEncontradaException(string mensagem) : System.Exception(mensagem);

public sealed class ClassificacaoTributariaNaoEncontradaException(string codigo, string tributo, DateOnly data)
    : EntidadeNaoEncontradaException($"Classificação tributária não encontrada para código {codigo} e data {data:yyyy-MM-dd} ({tributo})");

public sealed class NcmNaoEncontradaException(string ncm, DateOnly data)
    : EntidadeNaoEncontradaException($"NCM de código {ncm} não encontrada para a data {data:yyyy-MM-dd}");

public sealed class NbsNaoEncontradaException(string nbs, DateOnly data)
    : EntidadeNaoEncontradaException($"NBS de código {nbs} não encontrada para a data {data:yyyy-MM-dd}");

public sealed class NcmCompletoNaoInformadoException()
    : ValidacaoException("NCM completo não informado");

public sealed class NbsCompletoNaoInformadoException()
    : ValidacaoException("NBS completo não informado");

public sealed class NcmNaoVinculadaException(string ncm, string cClassTrib, string tributo)
    : ValidacaoException($"NCM de código {ncm} não vinculada à Classificação Tributária de código {cClassTrib} ({tributo})");

public sealed class NbsNaoVinculadaException(string nbs, string cClassTrib, string tributo)
    : ValidacaoException($"NBS de código {nbs} não vinculada à Classificação Tributária de código {cClassTrib} ({tributo})");

public sealed class NcmNbsSimultaneasException()
    : ValidacaoException("Não é permitido informar NCM e NBS simultaneamente para um item");

public sealed class NomenclaturaIncompativelTipoDfeException(string nomenclatura, string cClassTrib, string siglaDfe)
    : ValidacaoException($"{nomenclatura} não permitida para a Classificação Tributária de código {cClassTrib} no tipo de documento {siglaDfe}");

public sealed class NomenclaturaNaoPermitidaTipoDfeException(string cClassTrib, string siglaDfe)
    : ValidacaoException($"NCM/NBS não permitido para a Classificação Tributária de código {cClassTrib} no tipo de documento {siglaDfe}");

public sealed class NomenclaturaObrigatoriaNaoInformadaException(string cClassTrib, string siglaDfe)
    : ValidacaoException($"A Classificação Tributária de código {cClassTrib} exige NCM ou NBS completo para o tipo de documento {siglaDfe}");

public sealed class SiglaDFeNaoEncontradaException(string sigla)
    : ValidacaoException($"Sigla DFe inválida: {sigla}");
