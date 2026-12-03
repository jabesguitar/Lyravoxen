# Lyravoxen Android — continuidade do build #141

Data: 03/12/2026
Branch: `feature/android-foundation`
Base: `fcdd14336c09ac896bfcdae19d2873e656dc70cd`

## Objetivo
Modernizar a cadeia de compilação Android de forma coordenada, sem mudar o comportamento de runtime nem reduzir a compatibilidade declarada do app.

## Alterações
- Android Gradle Plugin: 8.7.3 → 8.13.2.
- Kotlin Android + Compose compiler plugin: 2.0.21 → 2.3.0.
- Gradle do GitHub Actions: 8.9 → 8.13.
- compileSdk: 35 → 36.
- Compose BOM: 2024.12.01 → 2026.11.01.
- minSdk 23 e targetSdk 35 mantidos.

## Justificativa técnica
A matriz anterior combinava Kotlin 2.0.21 com Gradle 8.9 e AGP 8.7.3, acima do limite plenamente suportado da versão Kotlin. A matriz nova foi escolhida por compatibilidade documentada: Kotlin 2.3.0 suporta Gradle até 9.0 e AGP até 8.13.0; AGP 8.13.2 inclui R8 com suporte Kotlin 2.3 e requer Gradle 8.13; AGP 8.13 suporta API 36.1. O patch 8.13.2 deve ser validado no CI antes de considerar a migração concluída.

## Validação
- Build #141: aguardando GitHub Actions.
- JUnit, APK e relatórios: pendentes.
- Teste físico: não executado.

## Rollback
Se a compilação ou os testes falharem por incompatibilidade do toolchain, reverter somente os três arquivos de build/workflow deste commit. O código funcional #139 e os atalhos #140 permanecem em commits anteriores.

## Próximas etapas
1. Concluir build #140 e registrar APK/relatórios.
2. Concluir build #141 e investigar logs caso falhe.
3. Inspecionar JUnit XML e instalar APK em emulador Android API 23 e 36, se o ambiente CI permitir.
4. Só então avaliar targetSdk 36, MediaRouter preferencial com fallback DisplayManager e instrumentação multi-display.
5. Manter homologação USB-C/DP por SKU separada de teste simulado.

## Segurança de escopo
Somente toolchain Android, workflow Android e documentação em `feature/android-foundation`. Windows/PC, `main` e merge não tocados.


## Resultado e correção

Build #141 falhou antes da compilação Kotlin por erro de DSL: `Using 'jvmTarget: String' is an error. Please migrate to the compilerOptions DSL` em `android/app/build.gradle.kts:25`. A configuração antiga `kotlinOptions { jvmTarget = "17" }` foi substituída por:

```kotlin
kotlin {
    compilerOptions {
        jvmTarget.set(org.jetbrains.kotlin.gradle.dsl.JvmTarget.JVM_17)
    }
}
```

Correção commitada em `55f178c80b9b439bf3bd11920b02d93c499accdb`. Build #142 valida a correção. Nenhuma mudança em runtime/funcionalidade; Java target permanece 17.


## Falha subsequente #142 e decisão

A primeira correção `compilerOptions.jvmTarget` resolveu o erro de configuração Kotlin. A build #142 avançou até `:app:checkDebugAarMetadata` e falhou porque Compose Material3 1.5.0, Compose UI/Foundation 1.13.0 e Core 1.19.0 exigem compileSdk 37 e AGP 9.1.0+. A correção da matriz foi separada para #143.
