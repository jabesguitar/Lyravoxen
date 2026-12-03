# Lyravoxen Android — continuidade do build #145

Data: 03/12/2026
Branch: feature/android-foundation
Base: f5f5aac7b38bfb89942c6f2ef4b4edbfd41b1f67

## Objetivo
Preservar suporte Android 6.0 (minSdk 23) enquanto se moderniza o toolchain e as bibliotecas Compose.

## Diagnóstico #144
Compose BOM 2026.11.01 trouxe Material3 1.5.0, incluindo material3-ripple 1.5.0, que declara minSdk 24. O Manifest merger rejeitou minSdk 23. Não é seguro forçar tools:overrideLibrary; isso pode gerar chamadas de API indisponíveis em runtime.

## Correção #145
- Compose BOM: 2026.11.01 → 2026.09.00.
- Linha estável associada: Material3 1.4.0 e Compose 1.12.1.
- Mantidos AGP 9.1.1, Gradle 9.3.1, Kotlin/Compose compiler 2.5.0, compileSdk 37, targetSdk 35, minSdk 23, JDK17 e Kotlin integrado.
- Nenhuma mudança de código de runtime.

## Validação
- CI #145: aguardando.
- Build #140 permanece como APK de desenvolvimento aprovado: 30 testes, zero falhas/erros/ignorados.
- Teste físico: não executado.

## Próximas etapas
1. Confirmar #145 em CI: configuração Kotlin, AAR metadata, manifest merge, JUnit e APK.
2. Se aprovado, atualizar Media3 para 1.11.1 em commit separado e validar áudio/background.
3. Adicionar testes instrumentados com display secundário simulado.
4. Avaliar MediaRouter com fallback DisplayManager.

## Proteção de escopo
Somente Android/documentação em feature/android-foundation; Windows/PC, main e merge não tocados.
