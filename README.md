# Calculadora RTC

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![License](https://img.shields.io/github/license/caioseniuk/calculadora-rtc-ambos-regimes)

Sistema web que calcula **CBS**, **IBS** e **Imposto Seletivo (IS)** da Reforma Tributária do Consumo ([LC 214/2025](https://www.planalto.gov.br/ccivil_03/leis/lcp/Lcp214.htm)), tanto no **Regime Regular** quanto no **Simples Nacional**.

## Sobre o projeto

Este projeto é uma reescrita (*port*) para **.NET 10** das calculadoras oficiais da Receita Federal do Brasil:

- [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular)
- [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional)

Além do cálculo, traz uma **interface web interativa** e **banco de dados local** para persistir os resultados.

## Versão de referência da Receita

**Versão deste projeto: 0.1.0** (em desenvolvimento; definida em `backend/CalculadoraRtc.Api/CalculadoraRtc.Api.csproj`). Ela acompanha as versões abaixo; se a Receita publicar algo mais novo, este projeto está desatualizado.

| Repositório da Receita | Versão | Commit | Data | O que usamos | Situação do port |
|---|---|---|---|---|---|
| [calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/releases) | 1.0.2 | [`a926d5a`](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional/commit/a926d5a) | 19/11/2026 | código do cálculo | portado: cálculo assistido e não assistido, atividades e versão |
| [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/releases) | 1.7.3 | [`0d4b073`](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/commit/0d4b073) | 26/11/2026 | scripts do banco (até a `V0074`) | em andamento ([etapas 1 a 3](docs/arquitetura-regime-regular.md)); ainda sem endpoint |

Ao atualizar para uma versão nova da Receita, atualize esta tabela e a versão do projeto no mesmo PR.

O que o port faz de forma diferente do Java está em [docs/diferencas-para-a-receita.md](docs/diferencas-para-a-receita.md).

## Funcionalidades

- Cálculo de CBS, IBS e Imposto Seletivo
- Suporte aos regimes **Regular** e **Simples Nacional**
- Interface web interativa
- Persistência local dos cálculos

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Back-end | .NET 10 (ASP.NET Core Web API) |
| Front-end | Em definição |
| Banco de dados | Local, com persistência |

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
