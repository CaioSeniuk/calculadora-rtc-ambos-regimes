namespace CalculadoraRtc.Api.SimplesNacional.AtividadeSimples.Controller;

// Textos do contrato do Java (docs/openapi-original.json); o teste de contrato os compara.
internal static class DescricoesAtividadeSimples
{
    public const string Listar =
        "Retorna TODAS as atividades do Simples Nacional vigentes na data de referência informada, cada uma " +
        "com seu(s) anexo(s) e com o código oficial de Atividade do Simples Nacional (cAtivSN, NT 2026.005) " +
        "como campo codigo. Três filtros-por-flag opcionais — nenhum deles remove atividades da listagem; as " +
        "incompatíveis vêm marcadas, com motivos distinguíveis e combináveis: 'anexos' informa os anexos " +
        "configurados pelo usuário e deriva 'disponivel'/'anexosFaltantes'/'modoFatorR'; 'tpDoc' informa o " +
        "tipo do documento fiscal e devolve 'admissivelNoDocumento' (whitelist da associativa atividade × " +
        "documento: admissível somente nos documentos com vínculo vigente — 'tpDocsAdmissiveis' é sempre " +
        "devolvido, lista vazia = nenhum documento publicado para a atividade); 'cClassTrib' informa a " +
        "classificação tributária escolhida e devolve 'compativelComClassTrib' (espelho da regra UB14-90 da " +
        "NT 2026.005: classificações que declaram receita tornam indisponíveis as atividades de operações não" +
        " tributáveis — prevenção na origem do erro VSN-023 do cálculo). Com qualquer filtro informado, " +
        "'disponivel' agrega os eixos correspondentes. Não inclui alíquotas: a relação anexo → alíquota é " +
        "configurada externamente (via serviço de terceiros, por exemplo).";

    public const string Buscar =
        "Retorna uma atividade vigente na data de referência informada, pelo seu código oficial cAtivSN (ex.:" +
        " 09, 90), ou 404 se não existir/não estar vigente. Os campos derivados de anexos vêm preenchidos " +
        "como \"sem filtro\" (disponivel=true, anexosFaltantes=[]). Os parâmetros opcionais 'tpDoc' e " +
        "'cClassTrib' recebem o mesmo tratamento da listagem: 'tpDocsAdmissiveis' é sempre devolvido e, com " +
        "os filtros informados, 'admissivelNoDocumento' e 'compativelComClassTrib' aparecem e compõem o " +
        "'disponivel'.";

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
