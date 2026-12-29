namespace CalculadoraRtc.Api.SimplesNacional.Controller;

// Exemplos de corpo do contrato do Java (docs/openapi-original.json).
internal static class ExemplosDoNaoAssistido
{
    public const string NotaDeServico = """
        {
          "id": "op-1",
          "versao": "3.0.0",
          "data": "2027-03-15",
          "tpDoc": "91",
          "opSimpNac": "3",
          "regApIBSCBSSN": "1",
          "regApTribSN": "1",
          "aliquotasEfetivas": {
            "fatorR": false,
            "impedimentoSublimite": false,
            "anexoIII": {
              "pCBSSN": "2.3874",
              "pIBSSN": "0.0263",
              "semRedistribuicaoISS": {
                "pCBSSN": "2.3591",
                "pIBSSN": "0.0260"
              }
            }
          },
          "itens": [
            {
              "numero": 1,
              "cAtivSN": "12",
              "cClassTrib": "000001",
              "nbs": "114051000",
              "baseCalculo": "10000.00",
              "tribISSQN": "1",
              "tpRetISSQN": "1",
              "tpBM": "1"
            }
          ]
        }
        """;

    public const string NotaFiscal = """
        {
          "id": "op-2",
          "versao": "3.0.0",
          "data": "2027-03-15",
          "tpDoc": "55",
          "CRT": "1",
          "aliquotasEfetivas": {
            "fatorR": true,
            "impedimentoSublimite": false,
            "anexoI": {
              "pCBSSN": "1.1612",
              "pIBSSN": "0.0129"
            }
          },
          "itens": [
            {
              "numero": 1,
              "cAtivSN": "01",
              "cClassTrib": "000001",
              "baseCalculo": "1000.00",
              "valorImpostoSeletivo": "0.00"
            }
          ]
        }
        """;
}
