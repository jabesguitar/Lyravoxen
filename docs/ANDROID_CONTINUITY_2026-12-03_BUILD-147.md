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
- CI #147 falhou antes dos testes instrumentados por boot do emulador: o runner lançou -accel off, e o Android Emulator 37.3.10 recusou software CPU emulation. Não foi uma falha assertiva do teste Presentation.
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


## Resultado real #147
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47130041843 — falhou em boot do emulador; compile e JUnit passaram.
- Log: Software CPU emulation (-accel off) is not supported. A hardware CPU accelerator is required; ADB não encontrou emulator-5554.
- Correção aplicada no workflow em commit posterior: disable-linux-hardware-acceleration: false.


## Atualização de status — 03/12/2026
- Run #147 falhou por boot do emulador (TCG desabilitado pelo Emulator 37.3.10); compile e JUnit passaram.
- Run #149 falhou pela mesma razão; não executou testes instrumentados.
- #158 corrige o workflow com regra udev para KVM e fallback ANDROID_I_WANT_MY_TCG=yes, usando o input disable-linux-hw-accel: auto.
- #154–#157 estavam em execução no step de emulador com a configuração anterior. A validação definitiva é o #158.
