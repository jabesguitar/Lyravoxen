# Continuidade — Lyravoxen Android — Build #158

Data: 03/12/2026
Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47135949753
Commit: 59211a25daba1f433a26189fb83a75737a0ceeae
Branch: feature/android-foundation

## Diagnóstico
- Input usado antes tinha nome incorreto. O action.yml oficial aceita disable-linux-hw-accel, com true/false/auto.
- O action auto detecta KVM pela leitura/escrita de /dev/kvm. Sem permissão, passa -accel off.
- Android Emulator 37.3.10 não aceita TCG com -accel off sem ANDROID_I_WANT_MY_TCG=yes.

## Correção
- Etapa anterior ao emulator-runner cria regra udev para liberar /dev/kvm e recarrega as regras.
- Se /dev/kvm não existir ou não ficar acessível, exporta ANDROID_I_WANT_MY_TCG=yes em GITHUB_ENV.
- Configurado disable-linux-hw-accel: auto e emulator-boot-timeout: 600.

## Validação
- Build #158 pendente; não presumir que o emulador iniciou ou que os testes instrumentados passaram.
- Builds #154–#157 estavam na etapa de emulador com o workflow anterior.

## Próximas etapas
1. Confirmar boot do emulador e connectedDebugAndroidTest no #158.
2. Corrigir falhas reais de Presentation com logs do emulador.
3. Testar reconexão de rede, persistência de Pedidos e restauração da fila.
4. Implementar download offline dos pedidos, expiração 7/14/30 dias e fallback MP3/WAV.
5. Completar WhatsApp, formulário LAN, QR, biblioteca, letras, Bíblia, player, backup e Holyrics.

## Restrições
Não alterar Windows/PC, main ou fazer merge. Não afirmar DP Alt Mode sem evidência do SKU. Não integrar DisplayLink Direct sem autorização escrita Synaptics.
