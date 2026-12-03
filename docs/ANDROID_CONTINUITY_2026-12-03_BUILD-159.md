# Continuidade — Lyravoxen Android — Build #159

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47136795998
Commit: d6112666c2ec44039093244d7aa484df90ee248c
Branch: feature/android-foundation

## Correção
- O log do #158 comprovou boot do Android Emulator 37.3.10 e 36 testes unitários aprovados.
- A falha aconteceu antes do teste instrumentado: reactivecircus/android-emulator-runner executou cada linha do script em processo separado; "cd android" não persistiu para o comando Gradle seguinte.
- Workflow agora define working-directory: android diretamente na configuração da action.
- Script reduzido a gradle :app:connectedDebugAndroidTest --no-daemon --max-workers=2.

## Validação
- #159 em execução. Aguardar compile, boot do emulador, connectedDebugAndroidTest, APK e upload de relatórios.
- Não presumir homologação até connectedDebugAndroidTest concluir.

## Próximas etapas
1. Confirmar #159.
2. Corrigir falhas reais do teste Presentation.
3. Adicionar teste instrumentado para persistência/deduplicação de pedidos.
4. Implementar download offline e expiração configurável.


## Resultado final #159
- Emulador bootou com sucesso e connectedDebugAndroidTest executou.
- Unit tests: 36 testes, zero falhas.
- Instrumented tests: 1 teste executado e falhou ao iniciar DesktopTestHostActivity; o intent foi resolvido para o pacote de instrumentação enquanto a chamada vinha do targetContext, causando erro de processo diferente.
- Relatório AndroidTest artifact 15740546652. Erro: Intent in process com.lyravoxen resolved to different process com.lyravoxen.android.test.
- D8 emitiu warnings de parsing de Kotlin metadata com R8 9.1.31, mas conseguiu gerar APKs de teste e executar a instrumentação; não foi a causa do fail.
- Correção #160: lançar ActivityScenario com Intent(instrumentation.context, DesktopTestHostActivity::class.java) e aplicar AppOp ao package de instrumentação.
