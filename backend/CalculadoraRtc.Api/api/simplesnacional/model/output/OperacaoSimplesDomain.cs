using System.Text.Json.Serialization;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record OperacaoSimplesDomain
{
    /// <summary>Data do fato gerador</summary>
    public string? Data { get; init; }

    /// <summary>Tipo de documento fiscal eletrônico da operação</summary>
    public string? TpDoc { get; init; }

    /// <summary>Código de Regime Tributário do emitente (documentos com CRT)</summary>
    [JsonPropertyName("CRT")]
    public string? CRT { get; init; }

    /// <summary>Tipo de regime de apuração do IBS/CBS, quando informado (documentos com CRT)</summary>
    public string? TpRegimeIBSCBS { get; init; }

    /// <summary>Situação do prestador perante o Simples Nacional (NFS-e)</summary>
    public string? OpSimpNac { get; init; }

    /// <summary>Regime de apuração do IBS e da CBS pelo Simples Nacional (NFS-e)</summary>
    public string? RegApIBSCBSSN { get; init; }

    /// <summary>Regime de apuração dos tributos federais e do ISS pelo Simples Nacional (NFS-e)</summary>
    public string? RegApTribSN { get; init; }

    /// <summary>Tipo de ente governamental adquirente (compra governamental), quando informado</summary>
    public string? TpEnteGov { get; init; }

    /// <summary>Regime de apuração (código neutro) a que os campos de regime do documento levam: SN_PLENO, SN_SUBLIMITE, PENDENTE, PENDENTE_SUBLIMITE ou SOMENTE_RECEITA (optante pelo regime regular do IBS e da CBS: os itens saem NAO_CALCULADO, só com a receita bruta). Ausente no endpoint clássico</summary>
    /// <example>"SN_PLENO"</example>
    public CodigoRegimeApuracaoSimplesEnum? RegimeApuracao { get; init; }
}
