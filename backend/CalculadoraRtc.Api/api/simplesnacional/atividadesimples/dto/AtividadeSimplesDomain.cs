using CalculadoraRtc.Api.Config;
using System.Text.Json.Serialization;

namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Dto;

/// <summary>Atividade do Simples Nacional e o(s) anexo(s) aplicável(is). Não inclui alíquotas.</summary>
public record AtividadeSimplesDomain(
    string Codigo,
    int Ordem,
    string Descricao,
    string? AnexoSemFatorR,
    string? AnexoComFatorR,
    bool SujeitaFatorR,
    string RotuloAnexo,
    string RotuloCurtoAnexo,
    bool Disponivel,
    IReadOnlyList<string> AnexosFaltantes,
    ModoFatorR ModoFatorR,
    IReadOnlyList<string> TpDocsAdmissiveis,
    bool? AdmissivelNoDocumento,
    bool? CompativelComClassTrib)
{
    /// <summary>Código oficial de Atividade do Simples Nacional do leiaute DF-e (tag cAtivSN, NT 2026.005): 2 caracteres com zero à esquerda ('01'..'14' e '90'). Único entre as linhas vigentes do catálogo</summary>
    /// <example>"09"</example>
    public string Codigo { get; init; } = Codigo;

    /// <summary>Ordem de exibição (1..15; a 15 é a linha do código 90)</summary>
    /// <example>9</example>
    public int Ordem { get; init; } = Ordem;

    /// <summary>Descrição longa da atividade</summary>
    /// <example>"Prestação de serviços — Sujeitos ao Fator \"R\""</example>
    public string Descricao { get; init; } = Descricao;

    /// <summary>Anexo (romano puro) quando o fator r é INFERIOR a 28%, ou quando a atividade não depende do fator r (é então o único anexo). Para a atividade 09 é o Anexo V (LC 123/2006, art. 18, § 5º-M). Null na linha do código 90 (Operações não Tributáveis), que não possui anexo de apuração</summary>
    /// <example>"V"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? AnexoSemFatorR { get; init; } = AnexoSemFatorR;

    /// <summary>Anexo (romano puro) quando o fator r é IGUAL OU SUPERIOR a 28% (fator r atingido). Para a atividade 09 é o Anexo III (LC 123/2006, art. 18, § 5º-J). Null quando a atividade não depende do fator r</summary>
    /// <example>"III"</example>
    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public string? AnexoComFatorR { get; init; } = AnexoComFatorR;

    /// <summary>Indica se a atividade depende do Fator R (derivado: anexoComFatorR != null)</summary>
    /// <example>true</example>
    public bool SujeitaFatorR { get; init; } = SujeitaFatorR;

    /// <summary>Rótulo informativo completo do anexo (badge), com ressalvas</summary>
    /// <example>"III ou V"</example>
    public string RotuloAnexo { get; init; } = RotuloAnexo;

    /// <summary>Rótulo curto do anexo (badge), apenas o(s) numeral(is) romano(s), sem ressalvas</summary>
    /// <example>"III ou V"</example>
    public string RotuloCurtoAnexo { get; init; } = RotuloCurtoAnexo;

    /// <summary>Indica se a atividade pode ser selecionada com os filtros informados na consulta (anexos configurados, documento fiscal e classificação tributária). A atividade sem anexo é disponível pelo eixo dos anexos.</summary>
    /// <example>true</example>
    public bool Disponivel { get; init; } = Disponivel;

    /// <summary>Anexos do conjunto possível da atividade que NÃO estão na configuração informada, ordenados por romano (I..V). Nunca null; [] quando nada falta.</summary>
    [ExemploDeItem("III")]
    public IReadOnlyList<string> AnexosFaltantes { get; init; } = AnexosFaltantes;

    /// <summary>Estado da decisão de Fator R da atividade, dada a configuração de anexos informada</summary>
    /// <example>"OBRIGATORIO"</example>
    public ModoFatorR ModoFatorR { get; init; } = ModoFatorR;

    /// <summary>Tipos de documento fiscal (TPDF_TIPO: "55", "65", "91", ...) com vínculo vigente na data na associativa da atividade (whitelist). SEMPRE presente, tenha ou não sido informado o tpDoc na consulta. Lista vazia = nenhum documento publicado para a atividade — inadmissível em todos.</summary>
    [ExemploDeItem("55")]
    public IReadOnlyList<string> TpDocsAdmissiveis { get; init; } = TpDocsAdmissiveis;

    /// <summary>Indica se a atividade é admissível no documento fiscal informado no query param tpDoc. Presente SOMENTE quando tpDoc foi informado: true se e somente se o tpDoc está em tpDocsAdmissiveis (whitelist — sem vínculo vigente, não há permissão).</summary>
    /// <example>true</example>
    public bool? AdmissivelNoDocumento { get; init; } = AdmissivelNoDocumento;

    /// <summary>Indica se a atividade é compatível com a classificação tributária informada no query param cClassTrib. Presente SOMENTE quando cClassTrib foi informado: false quando o tpRBSN da classificação declara receita vedada para atividades não tributáveis (espelho da regra UB14-90 da NT 2026.005, o mesmo erro VSN-023 do cálculo).</summary>
    /// <example>true</example>
    public bool? CompativelComClassTrib { get; init; } = CompativelComClassTrib;
}
