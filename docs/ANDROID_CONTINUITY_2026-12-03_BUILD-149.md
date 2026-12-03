# Continuidade — Lyravoxen Android — Build #149

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47130354546
Commit: 3b2a27cba44b10411ed72c6c7574f7e7c682b579
Branch: feature/android-foundation

## Resultado
- Compilação Kotlin e testes unitários passaram.
- O teste instrumentado não iniciou: o Android Emulator foi iniciado com -accel off, mas Emulator 37.3.10 exige aceleração hardware ou configuração TCG explícita.
- Erro final: Software CPU emulation (-accel off) is not supported. A hardware CPU accelerator is required; emulator-5554 not found; timeout no boot.
- Classificação: falha de infraestrutura do runner, não evidência de falha do controlador Presentation. Nenhum teste instrumentado foi executado.

## Correção
- Workflow ajustado posteriormente com disable-linux-hardware-acceleration: false para permitir KVM no runner Ubuntu.
- Validar a correção com os builds #154–#156; ainda não marcar homologação instrumentada até o connectedDebugAndroidTest concluir.

## Próximas etapas
1. Confirmar #154/#155/#156 e extrair relatório instrumentado.
2. Ajustar NetworkCallback para estado atualizado de configuração.
3. Testar reconexão de rede e persistência de pedidos.
4. Implementar download offline de pedidos, expiração 7/14/30 dias e fallback MP3/WAV.
5. Completar paridade WhatsApp, QR, servidor LAN e backup.


## Atualização de status — 03/12/2026
- Run #147 falhou por boot do emulador (TCG desabilitado pelo Emulator 37.3.10); compile e JUnit passaram.
- Run #149 falhou pela mesma razão; não executou testes instrumentados.
- #158 corrige o workflow com regra udev para KVM e fallback ANDROID_I_WANT_MY_TCG=yes, usando o input disable-linux-hw-accel: auto.
- #154–#157 estavam em execução no step de emulador com a configuração anterior. A validação definitiva é o #158.
