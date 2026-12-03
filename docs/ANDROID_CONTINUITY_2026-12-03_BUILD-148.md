# Continuidade — Lyravoxen Android — Build #148

Data: 03/12/2026
Branch: \`feature/android-foundation\`
Base: #147 — instrumentação multi-display

## Ajustes
- Mantida a suíte de teste instrumentado que cria display overlay, verifica Presentation, lifecycle stop/resume e remoção.
- Antes de criar overlay, o teste executa \`appops set <test-package> android:system_alert_window allow\`, seguindo o padrão observado nos testes CTS/AOSP.
- O manifesto de androidTest declara tema no nível de application, para que o Application Context usado na Presentation tenha tema.
- A lógica de produção do ExternalDesktopController não foi alterada nesta correção.

## Validação
- CI #148 pendente. #147 permanece uma execução independente da versão inicial do harness.
- Não declarar teste instrumentado aprovado antes de connectedDebugAndroidTest passar no emulador.

## Próximas etapas
1. Confirmar resultados dos builds #146, #147 e #148.
2. Corrigir falhas do emulador com logs reais.
3. Adicionar cenários de teclado/mouse/foco e alteração de resolução/densidade.
4. Validar MediaRouter com fallback DisplayManager.
5. Testes físicos por modelo/SKU e dock.

## Restrições
Não alterar Windows/PC, \`main\` ou fazer merge. Não inferir DP Alt Mode. Não integrar DisplayLink Direct sem autorização escrita Synaptics sobre runtime, redistribuição e custos.
