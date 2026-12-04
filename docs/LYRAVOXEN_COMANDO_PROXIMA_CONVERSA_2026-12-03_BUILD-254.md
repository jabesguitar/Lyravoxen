# COMANDO PARA NOVA CONVERSA — LYRAVOXEN ANDROID / DESKTOP DeX

Copie o comando abaixo para iniciar a próxima conversa:

> CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO HEAD REAL DA BRANCH feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md, docs/LYRAVOXEN_EXTERNAL_DISPLAY_RESEARCH_2026-12-03.md e docs/LYRAVOXEN_CHECKPOINT_2026-12-03_BUILD-254.md. Build #254/run 47212056124 está aprovado: 50/50 unitários e 17/17 instrumentados, zero falhas/erros/ignorados; APK artifact 15777249784; reports 15779835043. Código aprovado pelo #254: 75d0ba7be33f867f6f7857552d58c6bda1165b3f. Commit posterior ainda sem CI confirmado: 776d6443b4609d568e43059d9978a5885ad3affa (File.isFile em IO na reprodução offline). Primeiro confirme HEAD remoto e obtenha/acompanhe CI desse commit; confira compile, XMLs, instrumentação e APK. Só então prossiga ao inventário SharedPreferences síncronos e I/O residual no MainActivity sem alterar schema; depois Freeze Guardian mensurável, Thermal Hysteresis, Memory Guardian e ExternalDesktopActivity API26+ com Presentation fallback API23–25. Preservar LocalAudioService/Media3/MediaSession, fila, letras/sync, Bíblia, Pedidos, ACKs e Biblioteca Offline. Somente feature/android-foundation, minSdk23, sem root/Shizuku, sem main/Windows, sem merge. Não reconstruir; corrigir apenas falhas comprovadas; executar CI e atualizar os MD. Diferenciar CI/emulador de homologação física.

## Referências
- Build #254: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124
- APK: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124/artifacts/15777249784
- Reports: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124/artifacts/15779835043
- Branch: https://github.com/jabesguitar/Lyravoxen/tree/feature/android-foundation


## Atualização incremental após #254 — correção I/O da reprodução offline (03/12/2026)

- Auditoria do MainActivity.kt identificou `File(copy.localPath).isFile` em `playOfflineCopy()`, executado diretamente no callback de UI. Essa consulta ao filesystem foi movida para `withContext(Dispatchers.IO)`.
- Commit de código: `776d6443b4609d568e43059d9978a5885ad3affa` — `fix(android): move offline file check off main thread`.
- A função agora valida existência do arquivo em IO, retorna à main thread para atualizar status e controlar Media3 via MediaController; mantém mensagens e lógica de fila/reprodução. Nenhuma alteração de schema ou player/MediaSession.
- Importante: build #254 valida o commit anterior `75d0ba7`, NÃO este novo commit. Consulta ao GitHub Actions por eventos push, pull_request e workflow_dispatch não encontrou run associado a `776d644` no momento da atualização; combined status também ainda não apresenta checks. Portanto, a correção está enviada, mas ainda NÃO validada por CI.
- Próxima ação obrigatória: obter/acompanhar um Android APK build para o HEAD que contém `776d644`; conferir compile, 50 unitários, 17 instrumentados (ou novas contagens), XMLs e APK artifact. Não declarar #255 aprovado antes disso.
