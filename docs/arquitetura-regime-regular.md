# Port do Regime Regular

Referência: [calculadora-rtc-regime-regular](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular) 1.7.3,
commit [`0d4b073`](https://github.com/ReceitaFederal/calculadora-rtc-regime-regular/commit/0d4b073).
Valem as mesmas convenções de [arquitetura-simples-nacional.md](arquitetura-simples-nacional.md).

## Etapas

O código fica em `backend/CalculadoraRtc.Api/api/regimegeral/`, separado do Simples Nacional. "Regime geral" e
"regime regular" são a mesma coisa aqui: o repositório da Receita usa um nome, e o código dela, o outro. Só o que os dois
usam, como a validação de NCM e NBS, fica em `domain/` e `shared/`.

As etapas seguem as dependências do Java: os serviços de cálculo usam o avaliador e os dados de referência.

| Etapa | Responsabilidade | Classes de origem | Situação |
|---|---|---|---|
| 1 | avaliar as expressões de cálculo guardadas no banco | `AvaliadorExpressaoAritmetica` | feita |
| 2 | dados de referência do cálculo, com vigência | `TratamentoTributarioService`, `PercentualReducaoService`, `AliquotaReferenciaService`, `AliquotaPadraoService`, `AliquotaAdValoremServicoService`, `RedutorCompraGovernamentalService` | feita |
| 3 | modelos de entrada e saída | `OperacaoInput`, `ItemOperacaoInput`, `model/roc` | feita |
| 4 | Imposto Seletivo: alíquota, incidência e valor por item | `CalculoImpostoSeletivoService`, `AliquotaAdValoremProdutoService`, `AliquotaAdRemProdutoService` e a parte do imposto no `ProcessamentoItemService` | feita |
| 5 | CBS e IBS por item: alíquota, redução, diferimento, tributação regular e compra governamental | `CalculoCbsIbsService`, `VariavelExpressao` | feita, sem a monofasia ([motivo](diferencas-para-a-receita.md#regime-regular)) |
| 6 | orquestração da operação, com UF, município, CST e tipo de DF-e | `CalculadoraService`, `CalculoTributoService`, `ProcessamentoItemService`, `MemoriaCalculoService` | |
| 7 | `POST /calculadora` e testes de contrato | `CalculadoraTributoController` | |
| 8 | dados abertos, base de cálculo, pedágio, NFS-e e XML | demais controllers | |
