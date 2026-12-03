# Continuidade Android — build #129 interrompida por rate limit externo

Data: 03/12/2026  
Branch: `feature/android-foundation`  
Commit: `14b826f86d43e0255e233c5dfb2c8b8418bb080d`

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47028286193
- Resultado: falha na resolução de dependências, antes de compilar o APK.
- Causa: Maven Central respondeu HTTP 429 (Too Many Requests) para dependências como `javax.activation`, `httpclient`, `jna-platform`, `dagger`, `slf4j`, `jdom2` e outras.
- Não foi erro de Kotlin/Compose nem falha do código de lifecycle.
- Builds #130 e #131, executadas em paralelo, passaram e geraram APKs, confirmando que o bloqueio #129 foi transitório/de infraestrutura.
- Mitigação aplicada no commit `8e07b3e`: Gradle sem paralelismo de projeto, no máximo dois workers por execução; grupo de concorrência por run_id preservado para não cancelar validações anteriores.
