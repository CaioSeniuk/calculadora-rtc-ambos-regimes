# Scripts do banco de referência

Cópia de `flyway/sql` de https://github.com/ReceitaFederal/calculadora-rtc-regime-regular
(commit 0d4b073, licença MIT em `LICENSE`). Não edite os scripts: ao atualizar, copie a pasta de novo e atualize a tabela de versões no [README](../../README.md).

Gerar o banco, a partir de `backend/` (não precisa de Java):

```sh
dotnet run --project CalculadoraRtc.Api -- gerar-banco
```

O banco sai em `CalculadoraRtc.Api/calculadora/db/calculadora-pro.db`.
