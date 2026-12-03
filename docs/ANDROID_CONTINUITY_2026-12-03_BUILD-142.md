# Lyravoxen Android — continuidade do build #142

Data: 03/12/2026
Branch: `feature/android-foundation`
Commit de correção: `55f178c80b9b439bf3bd11920b02d93c499accdb`

## Objetivo
Corrigir incompatibilidade da configuração JVM target após modernização para Kotlin 2.3.0.

## Falha anterior (#141)
O CI falhou em `android/app/build.gradle.kts:25` com a mensagem: `Using 'jvmTarget: String' is an error. Please migrate to the compilerOptions DSL`.

## Correção aplicada
Substituído:

```kotlin
kotlinOptions { jvmTarget = "17" }
```

Por:

```kotlin
kotlin {
    compilerOptions {
        jvmTarget.set(org.jetbrains.kotlin.gradle.dsl.JvmTarget.JVM_17)
    }
}
```

A versão Java continua 17; nenhuma configuração de runtime ou funcionalidade do aplicativo foi alterada.

## Validação
- CI #142: https://github.com/jabesguitar/Lyravoxen/actions/runs/47126177784 — em andamento na última consulta.
- Build #140 (atalhos Ctrl+1–5): sucesso; 30 testes, 0 falhas, 0 erros, 0 ignorados.
- APK #140: artifact `15730384556`; APK interno 13.381.131 bytes; SHA-256 `2ba6e705c0c1a5cee6ca5d09522d173717e1ffde0bb29f3501f3cc66952b8f75`.
- Teste físico: não executado.

## Próximas ações
1. Aguardar resultado #142 e confirmar JUnit/assembleDebug/artifacts.
2. Se aprovado, iniciar atualização isolada de Media3 para 1.11.1 e validar áudio local/serviço em background.
3. Em seguida, instrumentar Presentation/display simulado e avaliação MediaRouter com fallback DisplayManager.
4. Manter minSdk 23 e targetSdk 35 até validar cada mudança.

## Proteção de escopo
Somente Android e documentação em `feature/android-foundation`; Windows/PC, `main` e merge não tocados.


## Resultado final #142

A correção do DSL Kotlin foi suficiente para avançar à validação de dependências, mas o build falhou em `:app:checkDebugAarMetadata`: 26 incompatibilidades reportaram exigência de compileSdk 37 e AGP 9.1.0 ou superior pelas bibliotecas Compose BOM 2026.11.01/Core 1.19.0. Não houve falha de código-fonte Kotlin identificada nesta etapa. A solução é alinhar o toolchain inteiro no build #143, não rebaixar silenciosamente dependências.
