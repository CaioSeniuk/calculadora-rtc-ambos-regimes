# Calculadora do Simples Nacional: arquitetura de referência

Base para reescrever em .NET o projeto Java/Spring
[calculadora-rtc-simples-nacional](https://github.com/ReceitaFederal/calculadora-rtc-simples-nacional),
lido no commit `a926d5a`. Feito a partir da leitura do código, sem compilar nem executar.

Calcula IBS e CBS de cada item de NF-e (55), NFC-e (65) e NFS-e (91), a partir de 2027.
**Não** calcula DAS, RBT12 nem alíquota efetiva: as alíquotas chegam na requisição.

## Nomenclatura

A versão .NET mantém os mesmos nomes do Java. **Os campos (propriedades dos DTOs e records) ficam
idênticos, inclusive maiúsculas e minúsculas**, para não quebrar quem consome a API. O restante segue
o padrão do C#.

| Elemento | Padrão C# | Exemplo |
|---|---|---|
| Classes, records, enums | PascalCase, nome idêntico | `SimplesNacionalCalculoService` |
| Campos de DTOs e records | **iguais ao Java** | `pIBSSN`, `tpRegimeIBSCBS`, `CRT` |
| Métodos e demais propriedades | PascalCase | `calcularItem` → `CalcularItem` |
| Variáveis e parâmetros | camelCase, idênticos | `vRBSNitem`, `fatorReceita` |
| Campos privados | `_camelCase` | `parametroService` → `_parametroService` |
| Constantes | PascalCase | `CAMPO_CRT` → `CampoCrt` |
| Interfaces | prefixo `I` | `FonteLinhaAliquotasSimples` → `IFonteLinhaAliquotasSimples` |

**Atenção no ASP.NET Core:** por padrão ele converte os nomes do JSON para camelCase (`CRT` vira
`crt`). Desligue com `PropertyNamingPolicy = null`. Onde o Java usa `@JsonProperty` com outro nome,
o JSON segue a anotação (`[JsonPropertyName]`).

## Componentes

```mermaid
flowchart TB
    cliente([Cliente / emissor do documento])

    subgraph api["API (controllers)"]
        cSN["SimplesNacionalController<br/>POST / · POST /nao-assistido · GET /erros"]
        cAtv["AtividadeSimplesController<br/>GET atividades · GET atividades/{codigo}"]
        cVer["VersaoController / VersaoOfflineController"]
        exc["ApiExceptionHandler"]
    end

    subgraph app["Serviços de aplicação"]
        sClassico["SimplesNacionalObservabilidadeService<br/>alíquotas por item"]
        sNaoAss["SimplesNacionalNaoAssistidoService<br/>alíquotas por anexo"]
        sUnif["CalculoSimplesUnificadoService"]
        sAtv["AtividadeSimplesService"]
        sErro["SimplesNacionalErroService"]
        sVer["Serviços de versão"]
    end

    subgraph dominio["Regra de negócio"]
        proc["ProcessadorItemSimples"]
        calc["SimplesNacionalCalculoService"]
        par["EscolhaParAliquotasService"]
        deriv["DerivacaoAnexosSimples"]
        valid["ValidacaoNomenclaturaAdapter<br/>NCM / NBS"]
        arred["ArredondamentoUtils"]
    end

    subgraph dados["Acesso a dados"]
        param["ParametroCalculoSimplesService"]
        repos["Repositories (JPA)"]
        db[("SQLite somente leitura<br/>gerado por backend/flyway/, cópia do regime-regular")]
    end

    cliente --> cSN & cAtv & cVer
    cSN --> sClassico & sNaoAss & sErro
    cSN -. erros .-> exc
    sNaoAss --> sUnif
    cAtv --> sAtv
    cVer --> sVer

    sClassico --> proc
    sUnif --> proc
    sUnif --> par
    proc --> calc
    proc --> valid
    calc --> arred
    sAtv -.-> deriv

    sClassico --> param
    sUnif --> param
    proc --> param
    sAtv --> param
    proc --> repos
    sAtv --> repos
    sVer --> repos
    valid --> repos
    param --> repos
    repos --> db
```

As setas para `DerivacaoAnexosSimples` e `ArredondamentoUtils` indicam uso de utilitário, não injeção.

## Fluxo do cálculo

```mermaid
flowchart TD
    req[Requisição] --> global{"Validação global<br/>tpDoc · regime · tpEnteGov"}
    global -- inválida --> e422[HTTP 422 com código VSN]
    global --> regime["Define o regime de apuração"]
    regime --> item["Para cada item:<br/>cClassTrib, cAtivSN, tpRBSN, NCM/NBS"]
    item --> fonte{Endpoint}
    fonte -- "clássico" --> aliqItem["Par pIBSSN/pCBSSN do próprio item"]
    fonte -- "nao-assistido" --> aliqAnexo["Escolhe anexo e par<br/>na linha de alíquotas"]
    aliqItem & aliqAnexo --> gov["Compra governamental:<br/>desloca CBS para IBS"]
    gov --> casas["Arredonda as alíquotas<br/>às casas do leiaute"]
    casas --> valores["vBC = receita do item × fator<br/>tributo = receita × fator × alíquota"]
    valores --> destino["Regime define IBS/CBS gerados<br/>e devido ou pendente/suspenso"]
    destino --> total[Totais e resposta]
```

### Escolha do par de alíquotas (`nao-assistido`)

A primeira regra que se aplica vence.

```mermaid
flowchart TD
    r1{"Atividade admitida no tpDoc?"} -- não --> x1[NAO_CALCULADO, sem par]
    r1 -- sim --> r2{"Atividade tem anexo?"}
    r2 -- "não (código 90)" --> x2[SEM_ALIQUOTA, zero]
    r2 -- sim --> r3{"Anexo I ou II?"}
    r3 -- sim --> x3[PAR_UNICO]
    r3 -- não --> r4{"ISS fora do Simples (sublimite),<br/>atividade sem ISS, ISS não incide,<br/>isenção municipal ou ISS retido?"}
    r4 -- sim --> x4[Par definido pela regra ou<br/>pela tabela de situações do ISS]
    r4 -- não --> x5[COM_REDISTRIBUICAO]
```

## Parâmetros de negócio

| Regime de apuração | Efeito |
|---|---|
| `SN_PLENO` | gera IBS e CBS |
| `SN_SUBLIMITE` | só CBS |
| `PENDENTE` | valores pendentes/suspensos |
| `PENDENTE_SUBLIMITE` | só CBS, pendente/suspensa |
| `SOMENTE_RECEITA` | só a receita bruta, sem tributos |

- **Compra governamental:** União concentra tudo na CBS. Demais entes passam para o IBS uma fração
  da CBS: 0 (2027-28), 10% (2029), 20% (2030), 30% (2031), 40% (2032), 100% (2033+).
- **Arredondamento:** *half-even*; valores com 2 casas. Em .NET: `ArredondamentoUtils` sobre um
  `BigDecimal` próprio (`System.Numerics.BigInteger` + escala), porque `decimal` tem só 28-29 dígitos
  e a alíquota chega com até 34 casas.
- **Tabelas:** `TIPO_DFE_CALCULO_`, `REGIME_APURACAO_`, `ENQUADRAMENTO_REGIME_`,
  `TIPO_RECEITA_BRUTA_`, `ATIVIDADE_` e `TRANSICAO_ALIQUOTA_COMPRA_GOV_` (sufixo `SIMPLES_NACIONAL`).

## Pontos a confirmar antes de codar

- Ordem exata e resultado de cada regra de ISS (`EscolhaParAliquotasService`).
- Regras específicas de `tpRBSN` para NFS-e.

## Diretórios e testes

A versão .NET usa o mesmo padrão de diretórios do Java, com os mesmos nomes de pasta e de classe.
`src/main/java/br/gov/serpro/rtc/` vira o projeto da API, e `src/test/java/br/gov/serpro/rtc/` o de testes.

```
backend/
├── CalculadoraRtc.Api/
│   ├── api/
│   │   ├── simplesnacional/     adapter, collector, controller, entity, enumeration,
│   │   │   │                    exceptionhandler, model, repository, service, validation
│   │   │   ├── aliquotasimples/   model, serializer
│   │   │   └── atividadesimples/  controller, dto, entity, repository, service
│   │   ├── regimegeral/         ver arquitetura-regime-regular.md
│   │   └── versao/              controller, dto, entity, repository, service
│   ├── config/                  cache, cors, security
│   ├── domain/                  comum aos dois regimes: enumeration, repository, service
│   └── shared/                  exceptionhandler, serializer, util
└── CalculadoraRtc.Tests/
    ├── testesunitarios/         nomenclatura, regimegeral, shared,
    │                            simplesnacional (com atividadesimples)
    └── testesintegracao/        openapi, regimegeral,
                                 simplesnacional (com atividadesimples), versao
```

Implementamos **os mesmos testes unitários e de integração** do Java, com os mesmos nomes e valores
esperados. Cada etapa só termina quando os testes correspondentes passam.

| Grupo | Classes de teste |
|---|---|
| unitários / shared | `Teste_ArredondamentoUtils`, `Teste_ArquiteturaArredondamento`, `Teste_BigDecimal` (só no .NET) |
| unitários / simplesnacional | `Teste_SimplesNacionalCalculoService`, `Teste_EfeitosPorFamiliaSimples`, `Teste_EscolhaParAliquotasService`, `Teste_SimplesNacionalObservabilidadeService`, `Teste_ItemSimplesJsonAliasTest` |
| unitários / simplesnacional / atividadesimples | `Teste_AtividadeSimplesService`, `Teste_DerivacaoAnexosSimples` |
| unitários / nomenclatura | `Teste_NcmNbsAplicavelService_TabelaVerdade`, `Teste_ValidacaoNomenclaturaService` |
| unitários / versao | `Teste_VersaoOfflineService` |
| unitários / arquitetura | `Teste_DependenciasNucleo` (apoio: `FontesJava`) |
| integração / simplesnacional | `SimplesNacionalControllerTest`, `SimplesNacionalNaoAssistidoControllerTest`, `ParametrizacaoSimplesNacionalTest`, `MotivoEstadoSimplesControllerTest` |
| integração / demais | `AtividadeSimplesControllerTest`, `VersaoControllerTest`, `ValidacaoNomenclaturaSimplesTest` |

Ferramentas: xUnit nos unitários e `WebApplicationFactory<Program>` nos de integração. Os testes de
arquitetura leem o código-fonte Java e precisam ser adaptados para o C#.
`Teste_ArredondamentoUtilsCopiaUnica` não foi portado: ele garante que as cópias da classe em dois
projetos Java são iguais, e aqui há uma só.

## Contratos OpenAPI

Os contratos das APIs devem ser **iguais aos do repositório original**: rotas, métodos, parâmetros,
schemas (nomes, tipos, obrigatoriedade), códigos HTTP, corpos de erro, descrições e exemplos.

A fonte no Java são as interfaces `*ControllerOpenApi` (`SimplesNacional`, `AtividadeSimples`, `Versao`,
`VersaoOffline`) e as anotações `@Schema` dos DTOs. O repositório não traz um arquivo de especificação:
o springdoc o gera em tempo de execução, em `/api-docs`.

1. Rodar o original e salvar o `/api-docs` em `docs/openapi-original.json`.
2. A cada endpoint implementado, um teste de integração compara o documento gerado pelo .NET com essa referência.
