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


## Resultado final #158
- Run #158: falhou na etapa de instrumentação, mas a infraestrutura de emulador foi corrigida: a etapa KVM/TCG passou, Android Emulator 37.3.10 iniciou e ADB confirmou boot em aproximadamente 30 s.
- O relatório JUnit do run #158 contém 36 testes, 0 falhas, 0 erros e 0 ignorados (artifact 15739647991).
- A execução connectedDebugAndroidTest falhou antes de executar testes: o script do action executou "cd android" e "gradle ..." em shells separados; o segundo comando foi executado no diretório raiz e informou que não havia Gradle build.
- Correção aplicada no #159: action recebe working-directory: android e script contém apenas gradle :app:connectedDebugAndroidTest ...
- Classificação: #158 não homologou Presentation; comprovou boot do emulador e JUnit aprovado. O #159 valida o comando corrigido.
