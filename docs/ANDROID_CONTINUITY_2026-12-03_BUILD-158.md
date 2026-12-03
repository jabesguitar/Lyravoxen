# Continuidade — Lyravoxen Android — Build #158

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47135949753
Commit: 59211a25daba1f433a26189fb83a75737a0ceeae
Branch: feature/android-foundation

## Diagnóstico
- Input anterior tinha nome incorreto. O action.yml oficial aceita disable-linux-hw-accel, com true/false/auto.
- A ação detecta KVM verificando leitura/escrita de /dev/kvm. Sem permissão, seleciona -accel off.
- Android Emulator 37.3.10 não aceita TCG com -accel off sem ANDROID_I_WANT_MY_TCG=yes.

## Correção
- Etapa anterior ao emulator-runner cria regra udev para liberar /dev/kvm e recarrega regras.
- Se /dev/kvm não existir ou não ficar acessível, exporta ANDROID_I_WANT_MY_TCG=yes em GITHUB_ENV.
- Configurado disable-linux-hw-accel: auto e emulator-boot-timeout: 600.

## Validação
- Compilação Kotlin e JUnit passaram; etapa de emulador está em execução.
- Não presumir que o emulador iniciou nem que os testes instrumentados passaram antes da conclusão do run.

## Próximas etapas
1. Confirmar boot e connectedDebugAndroidTest.
2. Corrigir falhas reais de Presentation com logs do emulador.
3. Testar persistência de Pedidos e recuperação da rede.
4. Implementar download offline, expiração 7/14/30 dias e fallback MP3/WAV.
5. Completar paridade WhatsApp, formulário LAN, QR, biblioteca, letras, Bíblia, player, backup e Holyrics.
