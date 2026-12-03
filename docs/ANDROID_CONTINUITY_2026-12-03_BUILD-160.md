# Continuidade — Lyravoxen Android — Build #160

Data: 03/12/2026
Commit: 8992a93d892bb963696134be8f62a0f7f5dd74a8
Branch: feature/android-foundation
Run: aguardando associação do GitHub Actions.

## Correção
- Build #159 finalmente executou connectedDebugAndroidTest no emulador API 35.
- A falha foi na inicialização do host Activity: ActivityScenario.launch(ActivityClass) criou Intent no targetContext, mas DesktopTestHostActivity pertence ao pacote de instrumentação. O Android rejeitou a troca de processo.
- Agora o teste usa ActivityScenario.launch(Intent(instrumentation.context, DesktopTestHostActivity::class.java)) para iniciar a Activity no pacote/processo correto.
- AppOp system_alert_window aplicado ao instrumentation.context.packageName, correspondente à Activity auxiliar.
- A lógica de produção ExternalDesktopController não foi alterada.

## Validação
- #160 pendente. Aguardar compile, JUnit, emulator boot e connectedDebugAndroidTest.
- Não declarar Presentation homologada até teste passar.

## Próximas etapas
1. Confirmar #160.
2. Se a Presentation abrir, validar stop/resume e remoção do display.
3. Acrescentar teste de persistência e deduplicação da inbox Pedidos.
4. Implementar download offline e validade 7/14/30 dias.
