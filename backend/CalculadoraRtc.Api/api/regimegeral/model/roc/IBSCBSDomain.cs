using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Shared.Serializer;

namespace CalculadoraRtc.Api.RegimeGeral.Model.Roc;

/// <summary>Reúne a apuração de IBS e CBS do item no ROC. Contém códigos tributários, grupos de cálculo regular e monofásico, transferências, ajustes, estornos e créditos presumidos relacionados à operação.</summary>
public record IBSCBSDomain
{
    /// <summary>Código de Situação Tributária do IBS e CBS</summary>
    [JsonPropertyName("CST")]
    [JsonConverter(typeof(StringTCSTSerializer))]
    public string? CST { get; init; }

    /// <summary>Código de Classificação Tributária do IBS e CBS</summary>
    [JsonPropertyName("cClassTrib")]
    [JsonConverter(typeof(StringTcClassTribSerializer))]
    public string? CClassTrib { get; init; }

    /// <summary>Indica a natureza da operação de doação, orientando a apuração e a geração de débitos ou estornos conforme o cenário</summary>
    [JsonPropertyName("indDoacao")]
    public int? IndDoacao { get; init; }

    /// <summary>Grupo de Informações do IBS e da CBS</summary>
    [JsonPropertyName("gIBSCBS")]
    public GrupoIBSCBSDomain? GIBSCBS { get; init; }

    /// <summary>Grupo de Informações do IBS e CBS em operações com imposto monofásico</summary>
    [JsonPropertyName("gIBSCBSMono")]
    public MonofasiaDomain? GIBSCBSMono { get; init; }

    /// <summary>Transferências de Crédito</summary>
    [JsonPropertyName("gTransfCred")]
    public TransferenciaCreditoDomain? GTransfCred { get; init; }

    /// <summary>Ajuste de competência</summary>
    [JsonPropertyName("gAjusteCompet")]
    public AjusteCompetenciaDomain? GAjusteCompet { get; init; }

    /// <summary>Estorno de crédito</summary>
    [JsonPropertyName("gEstornoCred")]
    public EstornoCreditoDomain? GEstornoCred { get; init; }

    /// <summary>Crédito presumido da Operação</summary>
    [JsonPropertyName("gCredPresOper")]
    public CreditoPresumidoOperacaoDomain? GCredPresOper { get; init; }

    /// <summary>Informações do crédito presumido de IBS para fornecimentos a partir da ZFM</summary>
    [JsonPropertyName("gCredPresIBSZFM")]
    public CreditoPresumidoIBSZFMDomain? GCredPresIBSZFM { get; init; }

    /// <summary>Memória de cálculo da CBS, do IBS estadual e do IBS municipal</summary>
    [JsonPropertyName("memoriaCalculo")]
    public MemoriaCalculoDomain? MemoriaCalculo { get; init; }
}
