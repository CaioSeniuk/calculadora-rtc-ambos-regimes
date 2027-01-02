# Calculadora RTC

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/github/license/caioseniuk/calculadora-rtc-ambos-regimes)

Sistema web que calcula **CBS**, **IBS** e **Imposto Seletivo (IS)** da Reforma Tributária do Consumo ([LC 214/2025](https://www.planalto.gov.br/ccivil_03/leis/lcp/Lcp214.htm)), tanto no **Regime Regular** quanto no **Simples Nacional**.

## Sobre o projeto

Este projeto é uma reescrita (*port*) para **.NET 10** das calculadoras oficiais da Receita Federal do Brasil:

- [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular)
- [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional)

O objetivo é ter, além do cálculo, uma **interface web interativa** e **banco de dados local** para persistir os resultados. O que já está pronto está em [Funcionalidades](#funcionalidades).

## Versão de referência da Receita

**Versão deste projeto: 0.2.0** (em desenvolvimento; definida em `backend/CalculadoraRtc.Api/CalculadoraRtc.Api.csproj`). Ela acompanha as versões abaixo; se a Receita publicar algo mais novo, este projeto está desatualizado.

| Repositório da Receita | Versão | Commit | Data | O que usamos | Situação do port |
|---|---|---|---|---|---|
| [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/releases) | 1.0.2 | [`a926d5a`](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/commit/a926d5a) | 19/11/2026 | código do cálculo | portado: cálculo assistido e não assistido, atividades e versão |
| [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/releases) | 1.7.3 | [`0d4b073`](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/commit/0d4b073) | 26/11/2026 | scripts do banco (até a `V0074`) | em andamento ([etapas 1 a 5](docs/arquitetura-regime-regular.md)); ainda sem endpoint |

Ao atualizar para uma versão nova da Receita, atualize esta tabela e a versão do projeto no mesmo PR.

O que o port faz de forma diferente do Java está em [docs/diferencas-para-a-receita.md](docs/diferencas-para-a-receita.md).

## Funcionalidades

| Funcionalidade | Situação |
|---|---|
| Cálculo de CBS e IBS no **Simples Nacional**, com o Imposto Seletivo informado | pronto |
| Catálogo de atividades do Simples e consulta de erros | pronto |
| Cálculo no **Regime Geral** (Regular) | em andamento: avaliador de expressões, dados de referência, modelos e cálculo por item do Imposto Seletivo, da CBS e do IBS prontos ([etapas](docs/arquitetura-regime-regular.md)) |
| Interface web interativa | planejada |
| Persistência local dos cálculos | planejada |

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Back-end | .NET 10 (ASP.NET Core Web API) |
| Front-end | Angular 22 (só a estrutura inicial) |
| Banco de dados | SQLite local, com os dados de referência da Receita |

## Estrutura

```
.
├── backend/
│   ├── CalculadoraRtc.Api/     # API em .NET
│   │   ├── api/regimegeral/      # só do Regime Geral (Regular)
│   │   ├── api/simplesnacional/  # só do Simples Nacional, com atividades e alíquotas
│   │   ├── api/versao/           # versão da aplicação
│   │   ├── domain/               # comum aos dois regimes (NCM e NBS)
│   │   └── shared/               # banco, erros, serialização e decimais
│   ├── CalculadoraRtc.Tests/   # testes unitários e de integração
│   └── flyway/                 # scripts que geram o banco de referência
└── frontend/   # Interface web
```

## Endpoints disponíveis

| Método | Caminho | O que faz |
|---|---|---|
| `POST` | `/api/calculadora/observabilidade/simples-nacional` | **obsoleto**, use o `/nao-assistido`: cálculo com as alíquotas informadas em cada item |
| `POST` | `/api/calculadora/observabilidade/simples-nacional/nao-assistido` | cálculo a partir da atividade; exige `aliquotasEfetivas`, salvo no regime `SOMENTE_RECEITA` |
| `GET` | `/api/calculadora/observabilidade/simples-nacional/erros` | consulta dos códigos de erro |
| `GET` | `/api/calculadora/simples-nacional/atividades` e `/{codigo}` | catálogo de atividades |
| `GET` | `/api/versao` | versão da aplicação e do banco |

Todos são do Simples Nacional, menos o de versão. O Regime Geral (Regular) ainda não tem endpoint.
Há uma mensagem de exemplo para cada um em [Exemplos de uso](#exemplos-de-uso).

## Exemplos de uso

Mensagens com dados fictícios, para a API iniciada como em [Como executar](#como-executar) (`http://localhost:5024`).
As respostas foram obtidas rodando a API; as marcadas como *trecho* mostram só os campos principais.

### Cálculo não assistido (`POST /api/calculadora/observabilidade/simples-nacional/nao-assistido`)

NF-e de R$ 1.000,00 com a linha de alíquotas do contribuinte. A API escolhe o anexo e a alíquota pela atividade.

```bash
curl -X POST http://localhost:5024/api/calculadora/observabilidade/simples-nacional/nao-assistido \
  -H 'Content-Type: application/json' \
  -d '{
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
}'
```

Resposta `200` (trecho):

```json
{
  "resolucaoAliquotas": {
    "itens": [
      {
        "numero": 1,
        "anexoAplicado": "I",
        "tipoAliquota": "PAR_UNICO",
        "pIBSSN": "0.0129",
        "pCBSSN": "1.1612"
      }
    ]
  },
  "objetos": [
    {
      "nObj": 1,
      "estadoItem": "CALCULADO",
      "tribCalc": {
        "vBC": "1000.00",
        "pIBSSN": "0.0129",
        "vIBSSN": "0.13",
        "pCBSSN": "1.1612",
        "vCBSSN": "11.61",
        "totalItem": "11.74"
      }
    }
  ],
  "total": {
    "vBC": "1000.00",
    "vIBSSNtot": "0.13",
    "vCBSSNtot": "11.61",
    "totalTributos": "11.74"
  }
}
```

Se a operação tiver erro, a resposta é `422` em `application/problem+json`. Enviando `{}`, ela traz 5 erros (trecho, com o primeiro):

```json
{
  "type": "about:blank",
  "title": "Erros no processamento do cálculo do Simples Nacional",
  "status": 422,
  "detail": "O cálculo contém 5 erro(s).",
  "errors": [
    {
      "type": "http://localhost/calculadora/observabilidade/simples-nacional/erros?codigo=VSN-013",
      "title": "Dado global obrigatório ausente",
      "code": "VSN-013",
      "pointer": "#/id",
      "detail": "O identificador da operação (id) é obrigatório."
    }
  ]
}
```

Para NFS-e, há um exemplo completo no documento OpenAPI (`/openapi/v1.json`).

### Cálculo com alíquotas por item (`POST /api/calculadora/observabilidade/simples-nacional`)

**Obsoleto**, mantido por compatibilidade: as alíquotas vão em cada item.

```bash
curl -X POST http://localhost:5024/api/calculadora/observabilidade/simples-nacional \
  -H 'Content-Type: application/json' \
  -d '{
  "id": "exemplo-1",
  "versao": "2.0.0",
  "data": "2027-03-15",
  "tpDoc": "55",
  "CRT": "1",
  "itens": [
    {
      "numero": 1,
      "cAtivSN": "01",
      "cClassTrib": "000001",
      "baseCalculo": "1000.00",
      "valorImpostoSeletivo": "0.00",
      "pIBSSN": "1.25",
      "pCBSSN": "2.75"
    }
  ]
}'
```

Resposta `200` (trecho):

```json
{
  "objetos": [
    {
      "nObj": 1,
      "estadoItem": "CALCULADO",
      "tribCalc": {
        "vBC": "1000.00",
        "pIBSSN": "1.25",
        "vIBSSN": "12.50",
        "pCBSSN": "2.75",
        "vCBSSN": "27.50",
        "totalItem": "40.00"
      }
    }
  ],
  "total": {
    "vBC": "1000.00",
    "vIBSSNtot": "12.50",
    "vCBSSNtot": "27.50",
    "totalTributos": "40.00"
  }
}
```

### Descrição de um erro (`GET /api/calculadora/observabilidade/simples-nacional/erros`)

```bash
curl "http://localhost:5024/api/calculadora/observabilidade/simples-nacional/erros?codigo=VSN-013"
```

Resposta `200`:

```json
{
  "codigo": "VSN-013",
  "titulo": "Dado global obrigatório ausente",
  "descricao": "Um campo global obrigatório da operação (id ou versao) não foi informado."
}
```

### Lista de atividades (`GET /api/calculadora/simples-nacional/atividades`)

`data` é obrigatória; `anexos` e `tpDoc` são filtros opcionais.

```bash
curl "http://localhost:5024/api/calculadora/simples-nacional/atividades?data=2027-03-15&anexos=III&tpDoc=91"
```

Resposta `200` (trecho, com a primeira de 15 atividades):

```json
[
  {
    "codigo": "01",
    "descricao": "Revenda de mercadorias, venda de mercadorias industrializadas pelo contribuinte",
    "rotuloAnexo": "I",
    "disponivel": false,
    "admissivelNoDocumento": false
  }
]
```

### Uma atividade (`GET /api/calculadora/simples-nacional/atividades/{codigo}`)

```bash
curl "http://localhost:5024/api/calculadora/simples-nacional/atividades/09?data=2027-03-15"
```

Resposta `200` (código que não existe responde `404` sem corpo):

```json
{
  "codigo": "09",
  "ordem": 9,
  "descricao": "Prestação de serviços — Sujeitos ao Fator \"R\"",
  "anexoSemFatorR": "V",
  "anexoComFatorR": "III",
  "sujeitaFatorR": true,
  "rotuloAnexo": "III ou V",
  "rotuloCurtoAnexo": "III ou V",
  "disponivel": true,
  "anexosFaltantes": [],
  "modoFatorR": "OPCIONAL",
  "tpDocsAdmissiveis": [
    "91"
  ]
}
```

### Versão (`GET /api/versao`)

```bash
curl "http://localhost:5024/api/versao"
```

Resposta `200`:

```json
{
  "versaoApp": "0.2.0",
  "versaoDb": "V0074",
  "descricaoVersaoDb": "Ajusta as vigências das tabelas CLASSIF_NBS_INDOP_LC e INDICADOR_OPERACAO_IBS_CBS.",
  "dataVersaoDb": "2026-11-26",
  "arquivoDb": "calculadora-pro.db",
  "ambiente": "offline"
}
```

## Contrato da API (OpenAPI)

O documento OpenAPI (`/openapi/v1.json`, no ambiente Development) segue o do Java. Há testes que comparam os dois em
`backend/CalculadoraRtc.Tests/testesintegracao/openapi/`, contra [docs/openapi-original.json](docs/openapi-original.json).

**Mudanças no documento**

- Título `OpenAPI definition` e versão `v0`, como no Java.
- Operações com as mesmas tags, `operationId`, resumos e descrições.
- Parâmetros, corpos de requisição, respostas, schemas, campos, enums e exemplos descritos como no contrato do Java.
- Erros documentados como `application/problem+json`, com o schema `ProblemDetail`.

**Mudanças nas respostas da API**

| Situação | Antes | Agora |
|---|---|---|
| Rota inexistente sob `/api` | 404 sem corpo | 404 em `application/problem+json` |
| Método não suportado | 405 sem corpo | 405 em `application/problem+json` |
| JSON ilegível (400) | `detail` com o texto do leitor de JSON, que expunha classes internas | `detail` fixo: `Estrutura e/ou dados informados em formato não reconhecido.` |

O 404 de `/atividades/{codigo}` e de `/erros` continua sem corpo, e o 415 (`Content-Type` não aceito) também.
Os pontos em que o documento do port difere do Java de propósito estão em
[docs/diferencas-para-a-receita.md](docs/diferencas-para-a-receita.md#contrato-openapi).

## Como executar

Pré-requisito: [SDK do .NET 10](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/caioseniuk/calculadora-rtc-ambos-regimes.git
cd calculadora-rtc-ambos-regimes/backend
dotnet run --project CalculadoraRtc.Api -- gerar-banco
dotnet run --project CalculadoraRtc.Api
```

A API só sobe depois de o banco de referência ser gerado (`gerar-banco`).

O `dotnet publish CalculadoraRtc.Api -c Release -o <pasta>` já gera o banco e o leva junto. Como o caminho
do banco é relativo, inicie a API de dentro da pasta publicada: `dotnet CalculadoraRtc.Api.dll`.

Para rodar os testes, na pasta `backend/`:

```bash
dotnet test
```

O CI também exige 80% de cobertura de linhas e sobe a API publicada para fazer um cálculo. Para repetir as duas
verificações, na pasta `backend/` e com Python 3.10 ou mais novo (a pasta dos resultados precisa estar vazia):

```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory /tmp/testes-rtc
python3 ../.github/scripts/cobertura_minima.py /tmp/testes-rtc 80

dotnet publish CalculadoraRtc.Api -c Release -o /tmp/api-rtc
python3 ../.github/scripts/api_publicada.py /tmp/api-rtc
```

## Licença

Distribuído sob a licença descrita em [LICENSE](LICENSE).
