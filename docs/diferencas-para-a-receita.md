# Diferenças para o código da Receita

Referência: [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional)
1.0.2, commit [`a926d5a`](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/commit/a926d5a).

A comparação do lado Java foi feita **lendo o código**; o Java não foi executado. O lado .NET foi conferido no
código, nos testes e, para as entradas e rotas abaixo, contra a API publicada.

**Regra:** toda mudança que afaste o port do Java entra neste arquivo no mesmo PR.

## Correções que o Java não tem

| Assunto | No Java | No port | Por quê | Muda a resposta? |
|---|---|---|---|---|
| `"itens":[null]` no cálculo com alíquotas informadas | o item é lido sem checar `null`; pela leitura, responde 500 | o item é tratado como vazio e volta com os erros dele, como o `/nao-assistido` já faz nos dois lados | o cliente precisa saber qual item está errado | sim, 200 em vez de 500 |
| Falha técnica no cálculo de um item | `log.debug` | `LogError` | o item volta com HTTP 200; sem o log, o erro some | não |
| Publicação | a pasta `calculadora/db` acompanha a aplicação, ou o banco é baixado na subida | o `dotnet publish` gera o banco e o inclui na saída | a pasta publicada não tem os scripts SQL | não |

## Entradas que o port trata de outra forma

| Entrada | No port | No Java (pelos padrões do Jackson, não verificado em execução) |
|---|---|---|
| `""` ou `1.5` em campo inteiro (`numero`) | 400, mensagem incompreensível | tende a aceitar |
| `"true"` ou `1` em campo booleano (`impedimentoSublimite`) | 400, mensagem incompreensível | tende a aceitar |
| Corpo acima de cerca de 30 MB | recusado pelo limite padrão do servidor | não achei limite configurado |

No 400 de corpo ilegível, o `detail` do Java é o texto do parser, e o do port é uma mensagem fixa, para não expor
nomes de classes internas.

## Contrato OpenAPI

Comparado com o documento gerado pelo Java em execução ([openapi-original.json](openapi-original.json)). O documento
do port segue esse contrato, salvo nos pontos abaixo, em que o do Java não descreve o que a API responde:

| Documento do Java | Documento do port |
|---|---|
| valores decimais das respostas como `number` | `string`, como trafegam nos dois lados |
| 400 de `/atividades` e de `/atividades/{codigo}` com o schema de sucesso | `application/problem+json` com `ProblemDetail` |
| 404 de `/atividades/{codigo}` e de `/erros` com o schema de sucesso | sem corpo, como respondem os dois lados |
| `type: null` junto do `$ref` nos campos anuláveis que apontam para outro schema, o que não aceita valor algum | `oneOf` entre `null` e o `$ref` |
| `ProblemDetail` com um objeto `properties`, que não trafega | `errors` e `timestamp` na raiz, como chegam nas respostas |
| `GET /versao/status` e `VersaoOfflineDomain` | ausentes: a rota não foi portada |
| atividade sem vínculo com tipo de DFE é admissível em qualquer `tpDoc` | não é admissível em nenhum: o item sai `NAO_CALCULADO`, como manda o script `V0050` |
| exemplos com o NBS `114051000`, que não existe no banco: o de NFS-e volta com `VSN-050` | NBS `114051200`, que existe; todo exemplo de requisição calcula sem erro |

A versão em `/api/versao` é a do port (`0.1.0`), não a do Java (`1.0.2`). O documento é OpenAPI `3.1.1`, a versão
que o gerador do .NET emite; o do Java é `3.1.0`.

Com um `Content-Type` não aceito, o port responde 415 sem corpo. O Java provavelmente responde em `problem+json`,
como no 404 e no 405: o handler dele estende `ResponseEntityExceptionHandler`. Isso foi deduzido do código, não
observado em execução.

## Não portado

| O que o Java tem | Situação no port |
|---|---|
| `GET /versao/status` (perfil offline, compara com a versão publicada) | não existe (404) |
| Download do banco na subida (`DB_DOWNLOAD_URL`) | não existe; o banco é gerado com `gerar-banco` |
| CORS (libera `http://localhost:4200`) | não existe; um front em outra origem será bloqueado pelo navegador |
| Spring Security (cabeçalho `X-Frame-Options: SAMEORIGIN`) | não existe |
| Health check e métricas Prometheus na porta 9103 | não existem |
| Swagger UI e `/api-docs` | só o documento OpenAPI em `/openapi/v1.json`, no ambiente Development |
| Compressão gzip das respostas | não existe |
| Cache das consultas ao banco (`@Cacheable`) | não existe; cada consulta vai ao SQLite |
| Testes `Teste_ArredondamentoUtilsCopiaUnica`, `Teste_DependenciasNucleo`, `Teste_VersaoOfflineService` e o utilitário `FontesJava` | não portados; o último teste depende do `/versao/status` |

## Escolhas de implementação

| Assunto | No Java | No port | Muda a resposta? |
|---|---|---|---|
| Itens da operação | processados em paralelo (virtual threads) | um por vez, na ordem | não; o desempenho não foi comparado |
| Decimal exato | `java.math.BigDecimal` | `BigDecimal` próprio sobre `BigInteger`, porque o `decimal` do .NET tem precisão limitada | não esperado; coberto por testes, sem comparação lado a lado |
| Banco de referência | recebido pronto | gerado dos scripts SQL do [regime regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) 1.7.3, copiados em `backend/flyway` | o banco não foi comparado com o da Receita |
| Acesso ao banco | JPA/Hibernate | SQL direto, somente leitura | não esperado |
| HTTPS | não achei redirecionamento | redireciona para HTTPS quando há porta HTTPS configurada | só nesse caso |

## Regime Regular

Referência: versão 1.7.3, commit `0d4b073`. Por enquanto só o avaliador, os dados de referência e o cálculo por item do Imposto Seletivo, da CBS e do IBS.

| Ponto | Java | .NET | Efeito |
|---|---|---|---|
| Avaliador de expressões | JEXL | parser próprio com `+ - * /`, parênteses, números e variáveis | uma fórmula nova com outro operador falha; há teste com todas as do banco |
| Número escrito na fórmula | `1.00` vira `double` (`1.0`) | mantém as casas (`1.00`) | mesmo valor, escala diferente antes do arredondamento |
| Variável que o tributo não tem (`redutor`, `ajuste` e outras) | vale zero na fórmula | a fórmula falha | nenhum hoje: as fórmulas em uso não têm essas variáveis, e há teste com todas as classificações sem ajuste |
| Conta da monofasia na CBS e no IBS | existe, com alíquotas fixas no código, mas todo tratamento monofásico do banco para antes em "ainda não possui tratamento tributário implementado" | não existe; para no mesmo erro | nenhum hoje; se a Receita liberar a monofasia, a conta precisa ser portada |
| CST inexistente no cálculo da CBS e do IBS | `NullPointerException` | erro de validação com o CST e a data | só a mensagem; o CST é validado antes do cálculo |
