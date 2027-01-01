namespace CalculadoraRtc.Api.RegimeGeral.Model.Input.Calculadora;

/// <summary>Tipos de operação com ente governamental; o número é o código do leiaute.</summary>
public enum TipoOperacaoGovernamental
{
    FORNECIMENTO_PAGAMENTO_POSTERIOR = 1,
    RECEBIMENTO_PAGAMENTO_FORNECIMENTO_REALIZADO = 2,
    FORNECIMENTO_PAGAMENTO_REALIZADO = 3,
    RECEBIMENTO_PAGAMENTO_FORNECIMENTO_POSTERIOR = 4,
    FORNECIMENTO_RECEBIMENTO_CONCOMITANTES = 5,
}
