# Lyravoxen Android — continuidade do build #143

Data: 03/12/2026
Branch: `feature/android-foundation`
Base: `a1f3a8620f99c0f64841b610c710fb6e4e06829f`

## Objetivo
Alinhar a toolchain com as exigências verificadas por AAR metadata das bibliotecas Compose atuais.

## Diagnóstico #142
O build chegou a `:app:checkDebugAarMetadata` e falhou com 26 incompatibilidades. Compose Material3 1.5.0, Compose UI/Foundation 1.13.0 e androidx.core 1.19.0 exigem compileSdk 37 e AGP 9.1.0+. AGP8.13.2/compileSdk36 não satisfazem essas exigências.

## Implementação #143
- AGP 9.1.1.
- Gradle 9.3.1.
- Kotlin/Compose compiler 2.5.0.
- compileSdk 37.
- Compose BOM 2026.11.01.
- Migração para Kotlin integrado do AGP9: removido `org.jetbrains.kotlin.android` do root e módulo; mantido `org.jetbrains.kotlin.plugin.compose` na versão Kotlin.
- minSdk 23 e targetSdk 35 mantidos.
- JDK 17 mantido.

## Validação
- CI #143: aguardando GitHub Actions.
- JUnit, APK e relatórios: pendentes.
- Build #140 continua sendo a versão de desenvolvimento aprovada: 30 testes, zero falhas/erros/ignorados.
- Teste físico: não executado.

## Próximas etapas
1. Validar #143 em CI e corrigir erros reais de migração AGP9/Kotlin integrado.
2. Se aprovado, atualizar Media3 para 1.11.1 em etapa separada e validar áudio local/background.
3. Adicionar instrumentação Android para display secundário simulado.
4. Avaliar MediaRouter como preferência de rota com fallback DisplayManager.

## Proteção de escopo
Somente Android e documentação em `feature/android-foundation`; Windows/PC, `main` e merge não tocados.


## 03/12/2026 — Build #143/#144: Kotlin integrado AGP 9

- Auditoria pós-commit #143 identificou que id("org.jetbrains.kotlin.android") ainda permanecia no módulo android/app/build.gradle.kts, apesar do Kotlin integrado do AGP 9.1.1. O plugin antigo conflita com a extensão Kotlin já registrada pelo AGP.
- Correção commitada em #144: removida a aplicação do plugin org.jetbrains.kotlin.android do módulo. O plugin Compose 2.5.0 permanece, e AGP 9.1.1 fornece Kotlin integrado.
- Build #143 estava em execução sobre o commit anterior; resultado final deve ser registrado separadamente. Build #144 valida a remoção do plugin legado.
- Nenhum código de runtime foi alterado. minSdk 23 e targetSdk 35 mantidos.


## Resultado final #143

CI #143 falhou porque o módulo ainda aplicava org.jetbrains.kotlin.android junto com o Kotlin integrado do AGP 9.1.1. Log explícito: remover org.jetbrains.kotlin.android de app/build.gradle.kts. Correção enviada em #144.
