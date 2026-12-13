# CI checkpoint ledger — Lyravoxen Principal — 13/12/2026

Branch: `feature/ai-sync-original-left`
HEAD documental após #3961: `b013283a943b3ec06b97e3ad620189c804716860`; SHA de código validado em #3961: `b2f35a54b13854a8a560bb13430a49c43df6f13c`
Issue de engenharia: https://github.com/jabesguitar/Lyravoxen/issues/162

## Runs reconciliados

| Build | Run ID | SHA | Resultado | Nota |
|---:|---|---|---|---|
| #3955 | `49060795623` | `c0273c546020571cf3698e7eb8219bc5284e6fab` | FAILURE | `cloud-worker-tests`, passo `Test WhisperX evaluator diagnostics`: `TypeError: a bytes-like object is required, not 'str'`. Os demais testes Playwright e Sync Engine (Windows/Ubuntu) passaram; build e FlaUI foram skipped. |
| #3956 | `49060912417` | `d9eb6e843e9f026086fc842ebddfd153f838765b` | SUCCESS 6/6 | Normaliza bytes XML antes da verificação de declarações DTD/ENTITY; corrigiu o TypeError no caminho de inspeção XML. |
| #3957 | `49062081644` | `34c0d74623381306e581b6f6ce35452d2cb8821d` | SUCCESS 6/6 | Cobertura UTF-16 BOM, LE/BE sem BOM, DTD/ENTITY rejection e UTF-16 válido. |
| #3958 | `49064896259` | `1bf9151f33c08e8e3a18f7d2bacda8607a2b3513` | SUCCESS 6/6 | JaCRC public-pair indexer, corpus intake, Playwright, Sync Engine Ubuntu/Windows, build Windows Principal e FlaUI. |
| #3959 | `49066455511` | `f5597983c246bc9f8c7af9adc3f9570793d35f94` | SUCCESS 6/6 | Corrige contrato upstream do job/result mVocalToolkit. |
| #3960 | `49067005223` | `3497e98bcd2c6224526c83f4a3155493aa69e38c` | SUCCESS 7/7 | Inclui Problem-solver checkpoint, artefato JSON e FlaUI. |
| #3961 | `49068278205` | `b2f35a54b13854a8a560bb13430a49c43df6f13c` | SUCCESS 7/7 | Hardening do Solution Scout; 10/10 testes unitários do reporter; Playwright, cloud-worker, Sync Engine Windows/Ubuntu, build Windows Principal, FlaUI e checkpoint reporter passaram. |

## Artefatos publicados

### #3958
- Windows x64: id `16655945973`, 88,383,950 bytes.
- Installer: id `16655532696`, 62,805,059 bytes.
- Portable: id `16655129711`, 88,379,448 bytes.

### #3959
- Windows x64: id `16656520196`, 88,383,965 bytes.
- Installer: id `16655764692`, 62,803,175 bytes.
- Portable: id `16656565208`, 88,379,417 bytes.

### #3960
- Windows x64: id `16656830300`, 88,383,972 bytes.
- Installer: id `16657210040`, 62,807,487 bytes.
- Portable: id `16656088051`, 88,379,680 bytes.
- Problem-solver JSON: id `16657065119`, 1,053 bytes.

## Regra de leitura

- #3960 é o último run terminal confirmado SUCCESS 7/7 antes do hardening #3961.
- HEAD documental `ca815389` e HEAD atual `b2f35a54` não são equivalentes ao SHA validado #3960; #3961 é a validação do hardening em andamento.
- Commits exclusivamente Markdown são ignorados pelo workflow por `paths-ignore`; não iniciar CI apenas para documentação.
- Builds verdes não provam alinhamento acústico, calibração, hardware físico nem aceite Holyrics.
- Estado funcional permanece **5/9**; percentuais/score legados sem critério reproduzível não são métricas oficiais.
- Não repetir testes verdes sem mudança de código ou causa justificada.

## Fontes

- #3955: https://github.com/jabesguitar/Lyravoxen/actions/runs/49060795623
- #3956: https://github.com/jabesguitar/Lyravoxen/actions/runs/49060912417
- #3957: https://github.com/jabesguitar/Lyravoxen/actions/runs/49062081644
- #3958: https://github.com/jabesguitar/Lyravoxen/actions/runs/49064896259
- #3959: https://github.com/jabesguitar/Lyravoxen/actions/runs/49066455511
- #3960: https://github.com/jabesguitar/Lyravoxen/actions/runs/49067005223
- #3961: https://github.com/jabesguitar/Lyravoxen/actions/runs/49068278205


## Agenda da equipe Railway
- Automation: `Lyravoxen — Equipe Autônoma de Solução Principal`, FULL, enabled.
- Triggers UTC: `0 5-14 * * *` e `30 5-13 * * *`, equivalentes a cada 30 minutos entre 02:00 e 11:00 BRT.
- IDs: `708e76d5-7c8d-4e3b-832a-a75ad358d221` e `2cab42f8-ba41-4205-89be-5948c64d9d5a`.
- A automação verifica execuções ativas antes de agir; não abre escrita ou compilação concorrente. Commits de documentação não iniciam build.


### #3961 artefatos
- Windows x64: id \`16657087549\`, 88,383,945 bytes.
- Installer: id \`16657351564\`, 62,806,258 bytes.
- Portable: id \`16656943128\`, 88,379,352 bytes.
- Checkpoint JSON: id \`16656124999\`, 1,077 bytes.

| Build | Run ID | SHA | Resultado | Nota |
|---:|---|---|---|---|
| #3962 | \`49068817765\` | \`c490676e86d8e7e7cb74e3c72e319c4884557538\` | QUEUED no snapshot | Implementa avaliador 14B.3; aguardar compilação/testes e resultado terminal. |

## 14B.3 em validação
- Commit: \`c490676e86d8e7e7cb74e3c72e319c4884557538\`.
- Novo serviço: \`src/Lyravoxen.Desktop/Services/VocalInstrumentalTransferEvaluator.cs\`.
- Novos testes: \`tests/Lyravoxen.OfflineTests/VocalInstrumentalTransferEvaluatorTests.cs\`.
- Métricas: cobertura, omissões/extras, P50/P95/máximo e drift ms/min, por ocorrência e global.
- Resultado marcado sempre como diagnóstico, revisão humana obrigatória, sem promoção ou evidência de aceite.
- Fixtures sintéticas não representam execução acústica real.

## #3961 reconciliado — terminal SUCCESS 7/7
- Run `49068278205`, SHA `b2f35a54b13854a8a560bb13430a49c43df6f13c`.
- Playwright, cloud-worker-tests, Sync Engine Windows/Ubuntu, build Windows Principal, FlaUI e Problem-Solver checkpoint: todos SUCCESS.
- Artefatos: x64 `16657087549` 88.383.945 B; portable `16656943128` 88.379.352 B; installer `16657351564` 62.806.258 B; checkpoint JSON `16656124999` 1.077 B.
- Comentário terminal #162: `7666245634`. JSON foi capturado antes do término do próprio checkpoint; API posterior confirmou sucesso.
- Não prova alinhamento acústico, holdout, hardware físico ou Holyrics.
- HEAD documental atual antes deste update: `b013283a943b3ec06b97e3ad620189c804716860`; SHA de código validado neste run permanece b2f35a54.