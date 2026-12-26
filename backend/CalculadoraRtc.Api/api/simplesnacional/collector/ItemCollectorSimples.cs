using CalculadoraRtc.Api.Shared.ExceptionHandler.Dto;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler;
using CalculadoraRtc.Api.SimplesNacional.ExceptionHandler.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Collector;

/// <summary>Acumula os erros e o estado de um item. Exemplo: <c>new ItemCollectorSimples(0, baseUrl)</c>.</summary>
public class ItemCollectorSimples(int index, string baseUrl)
{
    private readonly List<ErroDetalhe> _erros = [];

    public int Index { get; } = index;

    public EstadoItemSimplesEnum Estado { get; private set; } = EstadoItemSimplesEnum.CALCULADO;

    public IReadOnlyList<ErroDetalhe> Erros => _erros;

    public bool HasErros => _erros.Count > 0;

    /// <summary>Exemplo: <c>AddErroValidacao(CodigoValidacaoSimples.BASE_AUSENTE, "baseCalculo", "…")</c>.</summary>
    public void AddErroValidacao(CodigoValidacaoSimples codigo, string? campo, string detail) =>
        AddErroValidacaoNoPonteiro(codigo, Ponteiro(campo), detail);

    /// <summary>Exemplo: <c>AddErroValidacaoNoPonteiro(codigo, "#/itens/0/cAtivSN", "…")</c>.</summary>
    public void AddErroValidacaoNoPonteiro(CodigoValidacaoSimples codigo, string ponteiro, string detail)
    {
        // NAO_IMPLEMENTADO e FALHA_TECNICA prevalecem sobre a inconsistência de entrada.
        if (Estado == EstadoItemSimplesEnum.CALCULADO)
            Estado = EstadoItemSimplesEnum.INCONSISTENCIA_ENTRADA;
        Registrar(codigo, ponteiro, detail);
    }

    /// <summary>Exemplo: <c>AddNaoImplementado(codigo, "cClassTrib", "…")</c>.</summary>
    public void AddNaoImplementado(CodigoValidacaoSimples codigo, string? campo, string detail)
    {
        Estado = EstadoItemSimplesEnum.NAO_IMPLEMENTADO;
        Registrar(codigo, Ponteiro(campo), detail);
    }

    /// <summary>Exemplo: <c>AddFalhaTecnica(ex)</c>.</summary>
    public void AddFalhaTecnica(Exception ex)
    {
        Estado = EstadoItemSimplesEnum.FALHA_TECNICA;
        Registrar(CodigoValidacaoSimples.FALHA_TECNICA, Ponteiro(null), ex.Message);
    }

    private string Ponteiro(string? campo) => campo is null ? $"#/itens/{Index}" : $"#/itens/{Index}/{campo}";

    private void Registrar(CodigoValidacaoSimples codigo, string ponteiro, string detail) =>
        _erros.Add(ErroGlobalSimples.NoPonteiro(codigo, ponteiro, detail, baseUrl));
}
