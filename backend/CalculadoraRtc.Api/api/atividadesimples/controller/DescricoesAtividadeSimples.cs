namespace CalculadoraRtc.Api.AtividadeSimples.Controller;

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
}
