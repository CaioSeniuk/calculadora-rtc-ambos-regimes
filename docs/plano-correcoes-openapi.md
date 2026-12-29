# Correções do contrato OpenAPI do Simples Nacional

Comparação do port com o Java `a926d5a` (1.0.2), com os dois em execução. O contrato do Java está em
[openapi-original.json](openapi-original.json); o campo `servers` é o endereço local usado para extraí-lo.
Nada daqui foi corrigido ainda.

## O que bate

Cálculo não assistido de NF-e idêntico (fora a URL base), cálculo clássico, casas decimais em texto, respostas 422,
atividades, `/erros` e cabeçalhos `X-CALC-*`.

## Commits planejados

Cada correção leva um teste de contrato contra o JSON original.

1. **Registrar as diferenças** em [diferencas-para-a-receita.md](diferencas-para-a-receita.md).
2. **Parâmetros:** incluir `anexos` em `/atividades`; marcar `data` e `codigo` (em `/erros`) como obrigatórios;
   `pCBSSN`, `pIBSSN` e `semRedistribuicaoISS` dos anexos não são obrigatórios; descrições.
3. **Schemas:** obrigatoriedade a mais nas respostas; tipo dos itens em `tpDocsAdmissiveis`, `anexosFaltantes` e
   `avisos`; `null` em textos opcionais (causa provável: `Ajustar`, em `config/OpenApiConfig.cs`, sobrescreve
   `schema.Type`); inteiros como `integer|string`.
4. **Erros:** respostas 400, 404, 422 e 500, schema `ProblemDetail`; tirar `text/plain` e `text/json`.
5. **Operações:** tags, `operationId`, `summary` e descrições; título e versão do documento; nomes de schemas.
6. **Campos:** descrições (119) e exemplos (73) dos schemas.
7. **404 de rota inexistente e 405:** o Java devolve `problem+json`, o .NET devolve vazio. O 404 de
   `/atividades/{codigo}` é vazio nos dois e continua assim.

## Decidir antes de mexer

- O `detail` do 400 de JSON inválido traz o texto do parser; o do .NET expõe nomes de classes internas.
- `/api/versao` devolve `0.1.0` e ambiente "desconhecido"; o Java, `1.0.2` e "offline".
- O documento do Java erra em dois pontos (não copiar sem decisão): valores de resposta aparecem como `number` mas
  trafegam como texto; o 400 de `/atividades` aponta para o schema de sucesso.

## Não verificado

Nenhum caso de NFS-e chegou a `CALCULADO`. O Java rodou no perfil `offline` com o banco gerado pelo port, então o
banco da Receita não foi validado.
