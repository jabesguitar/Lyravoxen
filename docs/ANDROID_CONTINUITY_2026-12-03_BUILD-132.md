# Continuidade Android — build #132 aprovada

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `8e07b3e1235fd25ea4ab712a9c03ad0ec58bf030`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028835434
- Resultado: success em Kotlin/recursos + JUnit, assembleDebug e upload.
- Artifact: `15682117667`, 12.816.316 bytes.
- SHA-256: `4bcf387dc4725aad8810a0e6ca15bfc127ceb90b0bb9569184ce57c0855174ba`.
- Expira: 17/12/2026.
- Download: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028835434/artifacts/15682117667

## Mudanças
- `org.gradle.parallel=false`.
- `org.gradle.workers.max=2`.
- Workflow usa `--max-workers=2` na compilação e geração de APK.
- Objetivo: reduzir solicitações concorrentes ao Maven Central depois do HTTP 429 observado na #129, preservando builds por run_id para não cancelar validações.

## Resultado
A configuração limitada compilou, executou testes, gerou e publicou o APK com sucesso. Não alterou funcionalidades do app.
