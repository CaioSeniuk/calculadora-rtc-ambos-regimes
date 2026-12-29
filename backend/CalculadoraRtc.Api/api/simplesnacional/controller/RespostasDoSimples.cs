namespace CalculadoraRtc.Api.SimplesNacional.Controller;

// Textos do contrato do Java (docs/openapi-original.json).
internal static class RespostasDoSimples
{
    public const string Processado =
        "Processamento realizado (itens podem ter erros individuais)";
    public const string FormatoNaoReconhecido =
        "Estrutura e/ou dados informados em formato não reconhecido";
    public const string ValidacaoGlobal =
        "Erro de validação global (data, itens, dados obrigatórios da operação, tpEnteGov inválido, parametrização de compra governamental indisponível) ou operação fora do escopo do cálculo (tpDoc não suportado, MEI, regime regular, regime normal puro, incoerências CRT × tpRegimeIBSCBS)";
    public const string ValidacaoGlobalNaoAssistida =
        "Erro de validação global: dados obrigatórios da operação, tpDoc não habilitado, campos de regime inválidos, incoerentes ou do outro vocabulário (VSN-016 a 018, VSN-030 a 033), operação fora do escopo (VSN-019), número de itens (VSN-034), aliquotasEfetivas ausente (VSN-039) ou fora do formato (VSN-005/007), compra governamental (VSN-024/025)";
    public const string ErroInterno =
        "Erro interno na API";
    public const string ErroEncontrado =
        "Descrição do erro encontrada";
    public const string ErroNaoEncontrado =
        "Código de erro não encontrado";
    public const string Operacao =
        "Dados de uma operação do Simples Nacional";
    public const string OperacaoNaoAssistida =
        "Dados de uma operação do Simples Nacional, com a linha de alíquotas do contribuinte";
}
