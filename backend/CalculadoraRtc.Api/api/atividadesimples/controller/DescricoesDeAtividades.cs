namespace CalculadoraRtc.Api.AtividadeSimples.Controller;

// Textos do contrato do Java (docs/openapi-original.json).
internal static class DescricoesDeAtividades
{
    public const string Anexos =
        "Anexos configurados pelo usuário, em numerais romanos maiúsculos (I..V). Aceita CSV (anexos=I,II) ou parâmetro repetido (anexos=I&anexos=II). Ausente = sem filtro (todos configurados); presente porém vazio (anexos=) = nenhum configurado.";
    public const string Codigo =
        "Código oficial cAtivSN da atividade (ex.: 09)";
    public const string Data =
        "Data de referência da consulta (YYYY-MM-DD); os lookups de vigência usam esta data, nunca a data corrente do servidor";
    public const string TpDoc =
        "Tipo do documento fiscal (valor da coluna TPDF_TIPO da TIPO_DFE: 55, 65, 91, ...). Opcional; mal-formado ou inexistente = 400.";
    public const string TpDocDaLista =
        "Tipo do documento fiscal (valor da coluna TPDF_TIPO da TIPO_DFE: 55, 65, 91, ...). Opcional; ausente = admissibilidade não avaliada. Valor mal-formado ou sem linha correspondente na TIPO_DFE = 400. Não é exigido que o documento esteja habilitado para o cálculo (whitelist TIPO_DFE_CALCULO_SIMPLES_NACIONAL): essa rejeição (VSN-015) é papel do endpoint de cálculo.";
    public const string CClassTrib =
        "Código de classificação tributária (cClassTrib, 6 dígitos). Opcional; inexistente ou fora de vigência na data (no grupo da CBS) = 400.";
    public const string CClassTribDaLista =
        "Código de classificação tributária (cClassTrib, 6 dígitos) escolhido pelo consumidor. Opcional; ausente = compatibilidade não avaliada. O tpRBSN do código é resolvido como no cálculo: restrito ao grupo da CBS (tributo 2) e pela vigência da data. Código inexistente ou fora de vigência = 400 (o filtro nunca é ignorado silenciosamente).";
    public const string ListaVigente =
        "Lista de atividades vigentes na data";
    public const string ConsultaDaListaInvalida =
        "Data de referência ausente ou inválida, anexo fora do domínio I..V, tpDoc mal-formado/inexistente na TIPO_DFE, ou cClassTrib inexistente/fora de vigência na data (no grupo da CBS)";
    public const string Encontrada =
        "Atividade encontrada";
    public const string ConsultaInvalida =
        "Data de referência ausente ou inválida, tpDoc mal-formado/inexistente na TIPO_DFE, ou cClassTrib inexistente/fora de vigência na data (no grupo da CBS)";
    public const string NaoEncontrada =
        "Atividade não encontrada";
}
