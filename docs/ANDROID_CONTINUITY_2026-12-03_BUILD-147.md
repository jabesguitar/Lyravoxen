# Continuidade — Lyravoxen Android — Build #147

Data: 03/12/2026
Branch: \`feature/android-foundation\`

## Implementado
- AndroidJUnitRunner e AndroidX Test estáveis: core 1.7.0, ext.junit 1.3.0, runner 1.7.0.
- Activity host mínima exclusiva do sourceSet androidTest.
- Teste cria display overlay simulado, verifica DisplayManager, abre Presentation via ExternalDesktopController, testa fechamento ao parar Activity, recuperação ao retomar e fechamento ao remover display.
- Probe interno do display ativo adicionado ao controller para observabilidade do teste.
- GitHub Actions executa connectedDebugAndroidTest em emulador API 35 e arquiva relatórios instrumentados.

## Validação
- CI #147 pendente. Não declarar aprovado até emulator boot, testes instrumentados, JUnit e APK concluírem.
- Display overlay é simulado; não valida HDMI, DP Alt Mode, USB-C físico, Power Delivery, docks ou SKU.

## Referências
- AndroidX Test: https://developer.android.com/jetpack/androidx/releases/test
- Simulação de display secundário: https://developer.android.com/studio/debug/dev-options
- Multi-display no emulador: https://developer.android.com/studio/run/emulator-extended-controls

## Próximas etapas
1. Corrigir falhas instrumentadas com base nos logs do emulador.
2. Confirmar build #146 Media3 1.11.1 separadamente.
3. Acrescentar cenários de teclado, mouse, foco e mudança de resolução/densidade.
4. Avaliar MediaRouter preferencial com fallback DisplayManager.
5. Homologar aparelhos, docks e cabos por modelo/SKU.

## Restrições
Não alterar Windows/PC, \`main\` ou fazer merge. Não afirmar DP Alt Mode sem evidência do SKU. Não integrar DisplayLink Direct sem autorização escrita Synaptics sobre runtime, redistribuição e custos.
