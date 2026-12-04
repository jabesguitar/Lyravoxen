# LYRAVOXEN ANDROID / DESKTOP DeX — CHECKPOINT BUILD #254

Data: 03/12/2026
Repositório: https://github.com/jabesguitar/Lyravoxen
Branch: feature/android-foundation
HEAD de código aprovado pelo #254: 75d0ba7be33f867f6f7857552d58c6bda1165b3f\n\nCommit posterior ainda não validado por CI: 776d6443b4609d568e43059d9978a5885ad3affa

## Resultado fechado
- GitHub Actions #254 / run 47212056124: completed / success.
- Job 144631745452: checkout, JDK17, SDK, Gradle, compile Kotlin/layout, emulador secondary-display, instrumentação, assembleDebug, upload APK e upload reports concluídos.
- Checkout confirmou exatamente o SHA 75d0ba7be33f867f6f7857552d58c6bda1165b3f em feature/android-foundation.
- XML unitários: 50 testes, 0 failures, 0 errors, 0 skipped.
- XML instrumentados: 17 testes, 0 failures, 0 errors, 0 skipped.
- Instrumentados: AsyncPersistenceInstrumentedTest 2; ExternalDesktopController 1; OfflineRequestCleanupWorker 1; OfflineRequestStore 10; RequestTokenVault 3.
- APK artifact: Lyravoxen-Android-APK-debug ID 15777249784, ZIP 15,780,234 bytes.
- APK interno: 16,411,414 bytes; SHA-256 2643c704260df56a70e1417e56ed1da82719216ee9e45a6bee00dfa6be662977.
- Reports artifact ID 15779835043, ZIP 104,107 bytes.
- Retenção dos artifacts informada pelo GitHub: até 17/12/2026.
- Download APK: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124/artifacts/15777249784
- Download reports: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124/artifacts/15779835043

## O que foi concluído antes e está coberto pelo #254
- AndroidLibraryStore: suspend + Dispatchers.IO + Mutex, schema SharedPreferences/JSON preservado.
- CloudRequestStore: suspend + IO + Mutex, dedupe/cloudVersion preservados.
- RequestTokenVault: Keystore/AES-GCM em IO, migração plaintext só após ciphertext confirmado.
- MainActivity: carregamento e mutações assíncronas para biblioteca/pedidos/token.
- OfflineRequestStore: construção sem mkdirs; criação de diretório no caminho de gravação IO; correção do comentário/root no 75d0ba7.
- Testes de persistência concorrente, schema, dedupe, versão, offline integrity/backup/TTL e Keystore passaram.
- StrictMode em builds debuggable detecta disk/network na main thread com penaltyLog.

## Auditoria real no HEAD #254 — pendências
1. MainActivity ainda lê SharedPreferences sincronicamente na inicialização/composição (tema, PC address/PIN, TTL, URL/pedidos, flags e fila/URIs) e usa apply() em callbacks. Fazer inventário antes de migração DataStore; preservar chaves e compatibilidade.
2. StrictMode existe, mas ainda falta Freeze Guardian mensurável de frames/jank/blocked main thread. Não criar watchdog destrutivo.
3. DevicePowerPolicy ainda usa limiares diretos (thermal >= MODERATE; bateria <=20%) sem histerese/thermal headroom. Implementar política pura e testes de transição/cooldown; API30+ opcional, fallback API29.
4. ExternalDesktopController continua Presentation ligada ao lifecycle da MainActivity e fecha em ON_STOP. Manifest ainda não declara ExternalDesktopActivity.
5. LocalAudioService mantém ExoPlayer/MediaSession em MediaSessionService. Preservar esta única instância e controlar por MediaController.
6. Sem prova de homologação física DeX, thermal, memory, áudio longo ou release assinado.
7. Logs CI incluem avisos não fatais de setup-java@v4 deprecated e ações Node20 executadas com Node24; registrar manutenção futura do workflow Android.

## Próxima sequência obrigatória
A. Auditar SharedPreferences/call sites e qualquer I/O síncrono residual. Não migrar schema sem plano de leitura do legado, commit confirmado e rollback.
B. Freeze Guardian: métricas de frame/jank e diagnóstico de bloqueio, overhead baixo, StrictMode debug existente, sem reiniciar/matar processo.
C. Thermal Guardian: histerese, thermal headroom opcional, NaN/unsupported, testes de transição.
D. Memory Guardian: ComponentCallbacks2 e caches reconstruíveis, sem tocar player/arquivos essenciais.
E. ExternalDesktopActivity API26+ com ActivityOptions/feature detection; Presentation API23–25 fallback. Mover estado compartilhado para repository/StateFlow sem compartilhar Views.
F. Media3 continuity, ARR, USB/rede/recovery, profiling Macrobenchmark/Perfetto/JankStats e homologação física.

## Regras permanentes
- Somente feature/android-foundation; minSdk23.
- Não alterar main, Windows ou workflows Windows; não fazer merge.
- Sem root, Shizuku ou serviços pagos.
- Preservar áudio, MediaSession, fila, letras/sync, Bíblia, Pedidos, ACKs, Biblioteca Offline e estado desktop.
- Diferenciar CI/emulador de hardware físico.

## Próxima conversa — comando inicial
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX EXATAMENTE DO HEAD REAL DA BRANCH feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md, docs/LYRAVOXEN_EXTERNAL_DISPLAY_RESEARCH_2026-12-03.md e este checkpoint docs/LYRAVOXEN_CHECKPOINT_2026-12-03_BUILD-254.md. Build #254/run 47212056124 está aprovado: 50/50 unitários, 17/17 instrumentados, zero falhas/erros/ignorados, APK artifact 15777249784 e reports 15779835043. Código validado: 75d0ba7be33f867f6f7857552d58c6bda1165b3f. Primeiro confirme HEAD remoto e leia logs/XMLs se necessário; não recomece. Próxima ação: inventariar SharedPreferences síncronos e I/O residual no MainActivity, sem alterar schema; depois Freeze Guardian mensurável e Thermal Hysteresis; então Memory Guardian e ExternalDesktopActivity API26+ com Presentation fallback API23–25, preservando Media3/MediaSession. Somente feature/android-foundation, minSdk23, sem root/Shizuku, sem main/Windows, sem merge. Corrija falhas comprovadas, execute CI e atualize todos os MD. Não declare homologação física sem aparelhos reais.


## Atualização incremental após #254 — correção I/O da reprodução offline (03/12/2026)

- Auditoria do MainActivity.kt identificou `File(copy.localPath).isFile` em `playOfflineCopy()`, executado diretamente no callback de UI. Essa consulta ao filesystem foi movida para `withContext(Dispatchers.IO)`.
- Commit de código: `776d6443b4609d568e43059d9978a5885ad3affa` — `fix(android): move offline file check off main thread`.
- A função agora valida existência do arquivo em IO, retorna à main thread para atualizar status e controlar Media3 via MediaController; mantém mensagens e lógica de fila/reprodução. Nenhuma alteração de schema ou player/MediaSession.
- Importante: build #254 valida o commit anterior `75d0ba7`, NÃO este novo commit. Consulta ao GitHub Actions por eventos push, pull_request e workflow_dispatch não encontrou run associado a `776d644` no momento da atualização; combined status também ainda não apresenta checks. Portanto, a correção está enviada, mas ainda NÃO validada por CI.
- Próxima ação obrigatória: obter/acompanhar um Android APK build para o HEAD que contém `776d644`; conferir compile, 50 unitários, 17 instrumentados (ou novas contagens), XMLs e APK artifact. Não declarar #255 aprovado antes disso.
