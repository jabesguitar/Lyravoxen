# Lyravoxen Android / Desktop DeX — checkpoint 03/12/2026

**Branch autorizada:** `feature/android-foundation`  
**HEAD de código da correção:** `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`  
**HEAD documental posterior:** consultar branch remoto; os commits seguintes atualizaram apenas arquivos Markdown.  
**Estado:** correção Java enviada; build #243 em execução na última verificação. APK ainda não aprovado.

## Decisões fixas
- Somente Android APK nesta etapa.
- Não alterar `main`, não fazer merge, não tocar código/workflows Windows.
- minSdk23; sem root/Shizuku; evitar APIs/serviços pagos.
- Prioridade: áudio/MediaSession, fila, letras/sincronização, pedidos/ACKs, arquivos e sessão externa.
- Desktop externo deve permanecer ativo enquanto o telefone usa outros apps, quando suportado pelo Android/hardware.
- Não declarar APK aprovado sem CI success, XMLs de teste verificados e artifact APK separado.

## Builds auditados
- #234 / run 47176017977 / commit 03d3a4e: instrumentação falhou em OfflineRequestStoreInstrumentedTest por Kotlin Intrinsics ausente no pacote androidTest.
- #235 / run 47176126748 / commit 80091ce: falhas instrumentadas incluíram fixture do provider e Intrinsics.
- #236 / run 47176149012 / commit 5adc500: mesma falha da fixture/Intrinsics.
- #237 / run 47176164613 / commit 6898d7a: mesma falha da fixture/Intrinsics.
- #238 / run 47176187225 / commit cec1dd2: 1/15 instrumentados falhou; OfflineTestAudioProvider.call não carregou kotlin.jvm.internal.Intrinsics. APK não gerado.
- #239 / commit 4a9996f: provider Kotlin removido, mas CI ainda falhou na validação da fixture.
- #240 / run 47177962612 / commit 9fa3e47: compilação principal e setup emulador passaram; compilação Java androidTest falhou porque OfflineTestAudioProvider.openFile declarava throws IOException. Reports artifact 15762551221; APK pulado.
- #241 / run 47178238188 / commit 906a346: StrictMode incluído, mas mesma falha Java.
- #242 / run 47178295451 / commit 6db6e72: gate StrictMode corrigido para ApplicationInfo.FLAG_DEBUGGABLE; mesma falha Java. Reports artifact 15760688091; APK pulado.
- #243 / run 47201830287 / commit f3db4a1: correção da assinatura openFile; execução estava em andamento na última consulta. Verificar status final, instrumentação, XMLs, relatório e APK artifact.

## Correção no código
Arquivo: `android/app/src/androidTest/java/com/lyravoxen/android/data/OfflineTestAudioProvider.java`.

Commit: `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`.

- openFile agora declara FileNotFoundException, compatível com ContentProvider.
- IOException de ParcelFileDescriptor.createPipe() é capturada e convertida em FileNotFoundException com causa preservada.
- Writer continua em thread dedicada usando AutoCloseOutputStream.
- A instrumentação ainda precisa executar com sucesso para provar o fluxo end-to-end e confirmar a ausência de Kotlin Intrinsics em runtime.

## StrictMode
- Commit 906a346 adicionou detectDiskReads, detectDiskWrites, detectNetwork e penaltyLog em debug.
- Commit 6db6e72 substituiu BuildConfig.DEBUG por ApplicationInfo.FLAG_DEBUGGABLE.
- #241 e #242 chegaram ao CI, mas foram bloqueados antes da execução dos instrumentados pela falha Java. StrictMode ainda não está validado por CI verde.

## Auditoria de arquitetura
- `LocalAudioService` mantém ExoPlayer + MediaSession em MediaSessionService. Preservar player no serviço e controle via MediaController.
- `ExternalDesktopController` fecha Presentation em Activity.ON_STOP. Requisito de desktop persistente com telefone livre segue pendente.
- ActivityOptions.setLaunchDisplayId existe desde API26 e depende de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS. Criar Activity/task no display externo com feature detection e fallback Presentation; não assumir suporte universal em API23–25.
- AndroidPowerMonitor observa bateria, Battery Saver e thermal status API29+, mas não implementa thermal headroom/histerese.
- DevicePowerPolicy usa thresholds sem histerese; implementar transições puras testáveis.
- MainActivity chama OfflineRequestStore.all() em UI; método lê index.json e parseia JSON sob lock. Também chama AndroidLibraryStore.all(), que lê SharedPreferences e parseia JSON. Mover I/O comprovado para Dispatchers.IO com cache e serialização de mutações.
- Não alterar player ou parar playback em resposta a economia térmica/bateria.

## Pesquisa técnica oficial
- ContentProvider.openFile aceita FileNotFoundException e pipes para streaming: https://developer.android.com/reference/android/content/ContentProvider#openFile(android.net.Uri,java.lang.String)
- ANR/main thread: https://developer.android.com/topic/performance/anrs/keep-your-app-responsive
- Frozen frames e FrameTimeline: https://developer.android.com/topic/performance/issues/render
- Macrobenchmark Compose e traces: https://developer.android.com/topic/performance/benchmarking/macrobenchmark-overview
- Media3 background playback: https://developer.android.com/media/media3/session/background-playback
- Connected Displays Android 16 QPR3: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- ActivityOptions launchDisplayId: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)

## Próximas ações
1. Verificar #243 e obter log final. Confirmar instrumentação completa e relatório XML.
2. Confirmar ausência de Kotlin Intrinsics e sucesso dos testes OfflineRequestStore.
3. Verificar APK artifact separado; não confundir reports artifact com APK.
4. Rodar CI no HEAD documental atual se mudanças de documentação não acionarem workflow; o CI do commit f3db4a1 valida código, não commits documentais posteriores.
5. Refatorar I/O síncrono da UI com testes de ordem/concurrency.
6. Implementar histerese térmica/bateria, sem afetar áudio/ACK.
7. Medir Compose/jank com Macrobenchmark, Perfetto e FrameTimeline.
8. Projetar Activity externa independente; testar displays simulados e hardware real.
9. Memory Guardian, storage/rede/USB, recovery, profiling e benchmarks.
10. Homologação física 30–120 minutos nos aparelhos/acessórios representativos.

## Comando para a próxima conversa
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO HEAD REAL DE feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_BUILD_INDEX.md e docs/LYRAVOXEN_CHECKPOINT_2026-12-03_BUILD-243.md. Verifique o resultado final do build #243 (run 47201830287) do commit f3db4a1, confirme instrumentação/ausência de Kotlin Intrinsics, XMLs, reports e APK artifact separado. O StrictMode dos commits 906a346 e 6db6e72 ainda não teve CI verde devido à falha Java da fixture nos #241/#242. Não declarar APK aprovado sem CI success + XMLs + artifact APK. Depois continue auditoria/refactor de I/O da MainActivity, ANR/main-thread, Compose/jank, continuidade Media3, DeX externo independente, memória, histerese térmica/bateria, GPU/ARR, storage/rede/USB e profiling. Preservar áudio, fila, letras, pedidos/ACKs e sessão desktop; telefone livre quando suportado. minSdk23, sem root/Shizuku, sem alterar Windows/main e sem merge. Atualize todos os MDs e gere novo checkpoint.


### Correção da auditoria estática de I/O — revisão de call sites
Após inspecionar o contexto completo de cada chamada em MainActivity, a anotação anterior sobre `OfflineRequestStore.all()` foi refinada: os call sites observados para a Biblioteca Offline estão dentro de `withContext(Dispatchers.IO)`/LaunchedEffect IO. Portanto, não classificar essas chamadas como I/O comprovado na main thread. O risco confirmado está em `AndroidLibraryStore.all()/save()/delete()` e `CloudRequestStore.all()/merge()/remove()/cloudVersion()`, chamados diretamente durante inicialização/handlers e após retorno da rede. Ambos usam SharedPreferences e parse JSON; o sync de Pedidos atualmente retorna ao contexto chamador após fetch IO e executa merge/all no contexto da UI. Próxima auditoria deve mover essas operações para IO com serialização/mutex e manter ACK/estado durável. `OfflineRequestStore` continua exigindo IO, mas seus call sites inspecionados já usam dispatcher IO.


## Atualização de andamento — build #243

Consulta posterior ao checkpoint confirmou que o passo `1 - Compile Android layout and Kotlin sources` concluiu com sucesso e que o setup do emulador/KVM também passou. A etapa `1b - Run Android instrumentation tests on a secondary-display emulator` estava em execução; geração APK e upload permaneciam pendentes. Portanto, a correção Java passou pela compilação principal, mas a fixture ainda não tem confirmação funcional até os instrumentados concluírem.


## Atualização de estado do build #243 — última consulta
- Branch remota atual: `feature/android-foundation`, HEAD `ea0e86683360e9de3cf5c29bcc3ca009862d0c05` (último commit apenas documental).
- Código da correção validado pelo run #243: `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`.
- Run #243 (47201830287) permanece `in_progress`; compilação Kotlin/layout e preparação do emulador/KVM concluídas com sucesso; instrumentação secundária em execução; geração e upload do APK ainda pendentes; nenhum artifact publicado até esta consulta.
- O run #243 não valida os commits documentais posteriores, mas estes não alteraram código Android.
