# Lyravoxen Android / Desktop DeX — checkpoint final 03/12/2026

**Branch:** `feature/android-foundation`
**HEAD documental consultado:** `20be16a757b404314dec8a39ed203be68b14304b`
**Commit de código validado pelo build:** `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`
**Build #243:** https://github.com/jabesguitar/Lyravoxen/actions/runs/47201830287
**Estado:** CI completed/success; XMLs verificados; APK debug artifact separado publicado. Homologação física e release assinado pendentes.

## Evidências de CI
- Job Build Android APK ID 144595301111: sucesso.
- Passaram compile Kotlin/layout, setup KVM/TCG, instrumentação em emulador com display secundário, geração APK, upload APK e upload de relatórios.
- Unitários: 50 testes, 0 falhas, 0 erros, 0 ignorados.
- Instrumentados: 15 testes, 0 falhas, 0 erros, 0 ignorados.
  - ExternalDesktopControllerInstrumentedTest: 1/1.
  - OfflineRequestCleanupWorkerInstrumentedTest: 1/1.
  - OfflineRequestStoreInstrumentedTest: 10/10.
  - RequestTokenVaultInstrumentedTest: 3/3.
- O teste replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot passou.
- test-result.textproto sem kotlin.jvm.internal.Intrinsics, NoClassDefFoundError, failure ou error.
- APK artifact `Lyravoxen-Android-APK-debug`: ID 15772843097, 15.765.688 bytes no ZIP.
- Reports artifact `Lyravoxen-Android-Test-Reports`: ID 15772323424, 85.805 bytes no ZIP.
- Expiração dos artifacts indicada: 17/12/2026.
- APK interno app-debug.apk: 16.395.027 bytes; SHA-256 `1af4ae4751921b4ae0cccc38fd964588dc85482dfaf5b92eb3805acc5e7418aa`.
- É APK debug, não release assinado e não representa homologação física.

## Correção validada
OfflineTestAudioProvider.openFile declara FileNotFoundException, compatível com ContentProvider; IOException de createPipe é convertida preservando a causa; writer segue em thread dedicada. Os testes instrumentados do #243 validaram a fixture Java e o teste antes problemático passou.

## Auditoria de arquitetura
- Media3: ExoPlayer + MediaSession continuam no LocalAudioService/MediaSessionService. Não recriar o player no lifecycle da Activity.
- AndroidLibraryStore: SharedPreferences + JSON; all/save/delete síncronos, chamados durante composição/handlers. Risco confirmado de I/O/parse na main thread.
- CloudRequestStore: SharedPreferences + JSON; all/merge/remove/cloudVersion/setCloudVersion síncronos. A chamada de rede fetch já usa Dispatchers.IO, mas merge/version/reload pós-fetch executam no contexto chamador; remove também persiste sincronamente. Corrigir sem alterar semântica de pedidos/ACK/dedupe.
- OfflineRequestStore: call sites de biblioteca examinados estão em Dispatchers.IO; não o classificar como bloqueio main-thread comprovado sem nova evidência.
- StrictMode: debug only via FLAG_DEBUGGABLE, detectDiskReads/Writes/Network e penaltyLog. O CI compilou e executou; ainda é necessário conferir logs StrictMode em fluxos reais de UI.
- ExternalDesktopController fecha Presentation no host Activity.ON_STOP. O requisito do desktop persistir enquanto o telefone usa outros apps não está atendido. Teste 1/1 no emulador não comprova independência real do host lifecycle.
- AndroidPowerMonitor lê bateria/saver e thermal status API29+, sem thermal headroom. DevicePowerPolicy não tem histerese; 5 testes da policy passaram.
- minSdk23; USB Host opcional; display Activity requer feature detection.

## Pesquisa técnica
- DataStore fornece Flow e updateData transacional; apropriado a estados pequenos. Room deve ser avaliado para fila/catálogo com consultas e atualizações estruturadas: https://developer.android.com/topic/libraries/architecture/datastore
- Connected displays: https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays
- ActivityOptions.setLaunchDisplayId API26+: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- PowerManager.getThermalHeadroom API30+, estimativa de sensor lento; evitar frequência maior que aproximadamente 1 Hz e tratar NaN/indisponibilidade: https://developer.android.com/reference/android/os/PowerManager#getThermalHeadroom(int)
- ANR: https://developer.android.com/topic/performance/anrs/keep-your-app-responsive
- FrameTimeline/frozen frames: https://developer.android.com/topic/performance/issues/render
- Macrobenchmark: https://developer.android.com/topic/performance/benchmarking/macrobenchmark-overview
- Media3 background playback: https://developer.android.com/media/media3/session/background-playback
- DisplayLink Direct Android guide (ARM64/API21+, USB Host non-root; licença de produção deve ser confirmada antes de integrar): https://displaylink.github.io/displaylink-direct/getting-started/installation-android/

## Próximas ações
1. Refatorar AndroidLibraryStore e CloudRequestStore para repositório suspend/IO, cache/coalescing e escrita serializada.
2. Criar testes de compatibilidade JSON legado, migração, ordem save/delete/merge, concorrência, dedupe, versionamento, ACK e operação offline.
3. Avaliar DataStore para estado pequeno e Room para fila/catálogo se justificável. Migração não destrutiva e idempotente.
4. Auditar StrictMode logs em jornadas completas; Macrobenchmark, Perfetto, FrameTimeline, Compose tracing diagnóstico, JankStats e Baseline Profiles.
5. Separar Activity/task externa do lifecycle da MainActivity em dispositivos suportados; Presentation como fallback honesto.
6. Histerese térmica/bateria e thermal headroom API30+; Memory Guardian; ARR/GPU; storage/rede/USB/recovery.
7. Homologação física 30–120 minutos com aparelhos, docks, cabos, monitor, teclado/mouse, áudio contínuo, troca de apps, rede e offline.

## Restrições
Somente feature/android-foundation; não tocar main, não fazer merge, não modificar Windows/workflows Windows; minSdk23; sem root/Shizuku/serviços pagos; preservar áudio/MediaSession/fila/letras/sync/Pedidos/ACKs/Biblioteca Offline/desktop. Diferenciar CI, emulador e homologação física.

## Comando de retomada
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO HEAD REAL DE feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_BUILD_INDEX.md e este checkpoint. Build #243 (run 47201830287) passou; XMLs: 50/50 unitários e 15/15 instrumentados, zero falhas/erros/ignorados; APK debug artifact 15772843097; reports artifact 15772323424; SHA-256 do APK 1af4ae4751921b4ae0cccc38fd964588dc85482dfaf5b92eb3805acc5e7418aa. CI/emulador aprovados; homologação física/release assinado pendentes. Próxima etapa: corrigir I/O síncrono de AndroidLibraryStore e CloudRequestStore com repositório suspend/IO, escrita serializada e testes de compatibilidade/migração/concorrência/dedupe/ACK; avaliar DataStore/Room sem migração destrutiva. OfflineRequestStore library call sites estão em IO. Depois ANR/StrictMode/Perfetto/Macrobenchmark/FrameTimeline, Media3, desktop externo independente (Presentation fecha em Activity.ON_STOP), histerese térmica/bateria, Memory Guardian, GPU/ARR, storage/rede/USB e homologação. Preservar todas as funções. minSdk23, sem root/Shizuku, sem serviços pagos, sem main/merge/Windows. Atualizar MDs e sempre entregar cópia e comando de retomada.

## Atualização de continuidade pós-build #243


## Atualização pós-build #243 — 03/12/2026

- Run 47201830287 concluiu `completed/success`, commit f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76, job 144595301111.
- XMLs: 50/50 unitários e 15/15 instrumentados; zero falhas, erros ou ignorados. Instrumentação secondary-display, geração APK e uploads concluídos.
- APK debug artifact 15772843097; reports artifact 15772323424; SHA-256 do APK interno: 1af4ae4751921b4ae0cccc38fd964588dc85482dfaf5b92eb3805acc5e7418aa. CI/emulador aprovados; release assinado e homologação física pendentes.
- Auditoria confirmou AndroidLibraryStore.kt com SharedPreferences + JSON síncrono em all/save/delete; MainActivity chama all() durante inicialização do estado da interface. Próximo: suspending repository, IO dispatcher, carregamento de UI assíncrono e escrita serializada.
- CloudRequestStore também está registrado como síncrono no checkpoint mestre; localizar seu caminho real no checkout antes de modificar. Preservar dedupe, cloudVersion, operação offline, ACK confirmado e ordem das mutações.
- Não classificar OfflineRequestStore como bloqueio main-thread: os call sites examinados estavam em Dispatchers.IO.
- ExternalDesktopController fecha Presentation em Activity.ON_STOP; Activity/task externa independente segue pendente. O teste 1/1 no emulador não comprova independência em hardware OEM.
- AndroidPowerMonitor/DevicePowerPolicy têm base de bateria/térmico; histerese e thermal headroom ainda incompletos. Thermal headroom API30+ requer cadência conservadora e tratamento de NaN.
- Pesquisa: DataStore para estado pequeno e Room para dados estruturados somente após testes/migração não destrutiva. Repositório oficial android/performance-samples (Apache-2.0): Macrobenchmark, Microbenchmark, JankStats e Compose Recomposition Tracing.
- Links: https://github.com/android/performance-samples ; https://developer.android.com/topic/libraries/architecture/datastore/ ; https://developer.android.com/topic/performance/anrs/keep-your-app-responsive ; https://developer.android.com/topic/performance/issues/render ; https://developer.android.com/develop/adaptive-apps/guides/support-connected-displays ; https://developer.android.com/reference/android/os/PowerManager#getThermalHeadroom(int)
- Restrições mantidas: somente feature/android-foundation; minSdk23; sem root/Shizuku/serviços pagos; sem alterar main/Windows; sem merge; preservar áudio/MediaSession/fila/letras/sync/Pedidos/ACKs/Biblioteca Offline/desktop.
- Próxima etapa: mapear paths e call sites reais, refatorar os stores com compatibilidade JSON e testes de ordem/concorrência/migração/dedupe/ACK/offline; executar CI e verificar XMLs/APK; atualizar documentos.


## Continuidade — refatoração assíncrona e auditoria (03/12/2026)

- HEAD de código atual desta etapa: `944a2d5d82fa65bc65e243b5db4f7f151c5fe480` (OfflineRequestStore construtor sem mkdirs). HEAD documental subsequente contém os relatórios desta auditoria.
- Commits de implementação: `3820b25` AndroidLibraryStore IO; `ab1e72f` CloudRequestStore suspend/IO; `5b5a7c4` UI assíncrona; `bc7f413` exclusões da biblioteca; `4333549` testes concorrentes; `debc5b0` RequestTokenVault IO; `c5be4de` MainActivity token async; `1a1bb87` testes de migração Keystore; `944a2d5` adiar criação da pasta offline para a gravação.
- Commits intermediários com CI vermelho são conhecidos e documentados: #244/#245 chamadas antigas para API suspend; #246 chamadas antigas de delete; #247 extensão Mutex.withLock e lambda de delete restante; #250 chamadas antigas ao RequestTokenVault. As alterações subsequentes corrigiram esses pontos. Não declarar todo o conjunto aprovado até o run do HEAD final ficar verde.
- Build #249 / run 47211117192 / commit `4333549`: compilação Kotlin/layout passou; instrumentação secondary-display ainda em execução na última consulta.
- Build #251 / run 47211456065 / commit `c5be4de`, #252 / run 47211472031 / commit `1a1bb87` e #253 / run 47211676249 / commit `944a2d5`: execuções observadas em andamento; #253 é o gate mais recente que inclui todas as alterações de código desta etapa.
- Teste novo `AsyncPersistenceInstrumentedTest`: 24 gravações concorrentes, exclusão isolada, JSON preservado, dedupe e cloudVersion. `RequestTokenVaultInstrumentedTest` passou a usar runBlocking com API suspend.
- `RequestTokenVault` usa Dispatchers.IO para AES/GCM, Android Keystore e SharedPreferences; token legado somente removido após commit do ciphertext.
- `OfflineRequestStore` não cria mais diretório no construtor/composição; gravação cria diretório no fluxo IO.
- Pesquisa DeX em `docs/LYRAVOXEN_EXTERNAL_DISPLAY_RESEARCH_2026-12-03.md`; auditoria I/O em `docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md`.
- Pendência: fechar run #253, examinar XMLs e artifact APK; se falhar, corrigir a causa do último HEAD, não os commits intermediários já superados.
- Próxima prioridade após CI: revisar qualquer I/O residual de preferências; em seguida Activity externa nativa com ActivityOptions API26+, fallback Presentation API23–25, testes de lifecycle e áudio; depois Macrobenchmark/Perfetto/JankStats, histerese térmica, memória, ARR e homologação física.


## Atualização de continuidade — build #253 e correção #254 (03/12/2026)

- Build #253 / run 47211676249 / commit `944a2d5` falhou na compilação porque a edição do OfflineRequestStore deixou `\\n` literal dentro de um comentário, ocultando a declaração `root` e causando erros derivados. O problema foi localizado nos logs, não inferido.
- Commit `75d0ba7be33f867f6f7857552d58c6bda1165b3f` corrigiu a quebra de linha e restaurou a declaração `root` em linha separada; o conteúdo foi relido no GitHub.
- Build #254 / run 47212056124 / commit `75d0ba7` é a validação ativa da correção. Até a última consulta, setup concluído e compilação Kotlin/layout em andamento; instrumentação e APK ainda não aprovados.
- Não declarar APK novo nem testes instrumentados verdes até run #254 concluir, relatórios XML serem verificados e artifact APK existir.
