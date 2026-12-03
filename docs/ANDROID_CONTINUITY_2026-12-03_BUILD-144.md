# Lyravoxen Android — continuidade do build #144

Data: 03/12/2026
Branch: feature/android-foundation
Base: 2d8d56a09fdf58289edae30d0e6242b36b956d2c

## Objetivo
Completar migração para Kotlin integrado do AGP 9.1.1.

## Diagnóstico
A inspeção do arquivo após a atualização mostrou que org.jetbrains.kotlin.android ainda estava aplicado no módulo Android, embora AGP 9 já registre a extensão Kotlin nativamente. Isso pode causar erro de extensão duplicada.

## Correção
- Removido id("org.jetbrains.kotlin.android") de android/app/build.gradle.kts.
- Mantido org.jetbrains.kotlin.plugin.compose na versão 2.5.0.
- Mantido kotlin compilerOptions com JVM_17.
- AGP 9.1.1 continua responsável por Kotlin integrado.
- Sem mudanças em código de runtime.

## Toolchain pretendido
AGP 9.1.1; Gradle 9.3.1; Kotlin/Compose compiler 2.5.0; compileSdk 37; Compose BOM 2026.11.01; minSdk 23; targetSdk 35; JDK17.

## Validação
- Build #144: aguardando CI.
- Build #143: run em andamento no momento da correção; classificar resultados separadamente.
- JUnit/APK/artefatos: pendentes.
- Teste físico: não executado.

## Próximas etapas
1. Verificar o resultado #143 e #144 separadamente.
2. Corrigir erros adicionais de migração com base nos logs.
3. Confirmar JUnit, assembleDebug e APK.
4. Só depois iniciar upgrade Media3 1.11.1 e testes instrumentados de Presentation.

## Proteção de escopo
Somente Android/documentação em feature/android-foundation; Windows/PC, main e merge não tocados.
