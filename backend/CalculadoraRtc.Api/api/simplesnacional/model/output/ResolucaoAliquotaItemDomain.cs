using System.Text.Json.Serialization;
using CalculadoraRtc.Api.Config;
using CalculadoraRtc.Api.Shared.Util;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Model;
using CalculadoraRtc.Api.SimplesNacional.AliquotaSimples.Serializer;
using CalculadoraRtc.Api.SimplesNacional.Enumeration;

namespace CalculadoraRtc.Api.SimplesNacional.Model.Output;

public record ResolucaoAliquotaItemDomain
{
    /// <summary>Número do item na operação</summary>
    /// <example>1</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public int? Numero { get; init; }

    /// <summary>Código de atividade do item, normalizado (sem espaços; um único dígito ganha o zero à esquerda: "7" ⇒ "07")</summary>
    /// <example>"09"</example>
    [JsonPropertyName("cAtivSN")]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? CAtivSN { get; init; }

    /// <summary>Anexo aplicado ao item, em numeral romano (I..V); null quando a atividade não possui anexo (código 90) ou não foi resolvida</summary>
    /// <example>"III"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? AnexoAplicado { get; init; }

    /// <summary>Tipo da alíquota aplicada: SEM_ALIQUOTA (código 90, zero), PAR_UNICO (anexos I e II), SEM_REDISTRIBUICAO ou COM_REDISTRIBUICAO do ISS (anexos III, IV e V); null quando o par não foi escolhido (atividade desconhecida ou não admitida no documento)</summary>
    /// <example>"COM_REDISTRIBUICAO"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public TipoAliquotaSimplesEnum? TipoAliquota { get; init; }

    /// <summary>Regra que escolheu o par: DOCUMENTO, ATIVIDADE_NAO_TRIBUTADA, ANEXO_SEM_ISS, ISS_FORA_DO_SIMPLES, ATIVIDADE_SEM_ISS, ISS_NAO_INCIDE, ISENCAO_MUNICIPAL, ISS_RETIDO ou PADRAO; null quando a atividade não foi resolvida</summary>
    /// <example>"PADRAO"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public RegraAliquotaSimplesEnum? RegraAliquota { get; init; }

    /// <summary>Alíquota efetiva de IBS do par aplicado, com a precisão integral recebida ou lida (pontos percentuais, texto), antes da compra governamental e do arredondamento do leiaute; "0" para atividade sem anexo; null quando não resolvida ou quando a linha não traz IBS (impedimento pelo sublimite)</summary>
    /// <example>"0.01867380622521988789135487"</example>
    [JsonPropertyName("pIBSSN")]
    [JsonConverter(typeof(BigDecimalTextoIntegralSerializer))]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public BigDecimal? PIBSSN { get; init; }

    /// <summary>Alíquota efetiva de CBS do par aplicado, com a precisão integral recebida ou lida (pontos percentuais, texto), antes da compra governamental e do arredondamento do leiaute; "0" para atividade sem anexo; null quando não resolvida</summary>
    /// <example>"1.6839379378389463610262954"</example>
    [JsonPropertyName("pCBSSN")]
    [JsonConverter(typeof(BigDecimalTextoIntegralSerializer))]
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public BigDecimal? PCBSSN { get; init; }

    /// <summary>Desfecho da resolução: RESOLVIDA, ATIVIDADE_SEM_ANEXO (código 90, alíquotas zero), ATIVIDADE_DESCONHECIDA (cAtivSN nulo/desconhecido/fora de vigência: item NAO_CALCULADO), ATIVIDADE_INADMISSIVEL_NO_DOCUMENTO (item NAO_CALCULADO), ANEXO_SEM_ALIQUOTA (a linha não tem a CBS do par), FATOR_R_AUSENTE (VSN-040) ou ITEM_NAO_IMPLEMENTADO (VSN-027)</summary>
    /// <example>"RESOLVIDA"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public MotivoResolucaoAliquota? Motivo { get; init; }

    /// <summary>Avisos do item, que não bloqueiam o cálculo (ex.: campo do ISS desconsiderado; par sem redistribuição ausente na linha). Lista vazia quando não há</summary>
    [ExemploDeItem("tpBM desconsiderado: a atividade 07 não admite benefício municipal do ISS (regra E0536 da NFS-e)")]
    public IReadOnlyList<string> Avisos { get; init => field = [.. value ?? []]; } = [];
}
