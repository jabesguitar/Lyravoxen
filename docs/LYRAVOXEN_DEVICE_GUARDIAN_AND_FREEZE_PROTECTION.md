# Lyravoxen — Device Guardian + Freeze Guardian
**Atualizado:** 03/12/2026  
**Projeto:** Lyravoxen Android / Desktop DeX  
**Branch autorizada:** `feature/android-foundation`  
**Estado:** APROVADO PELO USUÁRIO PARA IMPLEMENTAÇÃO PROGRESSIVA  
**Compatibilidade mínima:** Android API 23; recursos avançados sempre condicionados à API e ao hardware.

> Este documento consolida os requisitos do usuário, a proposta Device Guardian anterior e a nova frente Freeze Guardian. Ele separa claramente requisitos aprovados, código já existente, propostas técnicas e validações ainda pendentes.

## 1. Objetivo e regra de prioridade

O Lyravoxen precisa permanecer estável em duas situações simultâneas:

1. **Desktop externo / DeX:** interface projetada no monitor continua funcional mesmo quando o usuário usa o telefone para chamadas, WhatsApp ou outros aplicativos, dentro das capacidades reais do Android e do fabricante.
2. **Telefone + áudio:** a tela do celular permanece responsiva enquanto a música toca, a fila e as letras são atualizadas e os módulos de Pedidos/Biblioteca continuam operando.

A ordem de prioridade de recursos é:
1. manter o áudio solicitado pelo usuário e a MediaSession;
2. preservar fila, posição, letras/sincronização e estado do desktop;
3. preservar pedidos recebidos, ACKs e dados locais;
4. manter controles essenciais e reconexão;
5. reduzir ou adiar animações, previews, polling e tarefas secundárias.

**Nunca economizar recursos interrompendo arbitrariamente a música, descartando ACKs, apagando downloads válidos ou fechando a sessão externa que deveria continuar ativa.**

## 2. Requisitos permanentes fornecidos pelo usuário

- Projeto Android APK nesta etapa; não voltar à versão Windows/PC.
- Desktop Android externo real, sem paliativos como objetivo principal.
- Telefone livre para outros aplicativos enquanto o monitor externo continua com o desktop, quando o sistema/dispositivo suportar.
- minSdk 23; sem root e sem Shizuku.
- Não alterar `main`, não fazer merge sem autorização e trabalhar na branch `feature/android-foundation`.
- Não modificar código nem workflows Windows.
- Compatibilidade ampla, inclusive aparelhos modestos; evitar serviços pagos e APIs pagas.
- Preservar as funcionalidades do Lyravoxen: Ao Vivo, Letras e sincronização, Próxima Música/fila, Bíblia, Pedidos, Biblioteca Offline, áudio local/online e reconexão.
- Pedidos devem sobreviver a quedas de rede; ACK somente após confirmação real.
- Biblioteca offline deve preservar arquivos, validar importação e cumprir TTL solicitado.
- O áudio deve continuar em segundo plano por serviço de mídia legítimo, não por serviço genérico artificial.
- Não confundir compilação, testes unitários, instrumentação/emulador e homologação física.

## 3. Estado técnico já existente (não confundir com plano futuro)

- Aplicativo Android Kotlin + Jetpack Compose.
- Media3 ExoPlayer + MediaSessionService para áudio.
- SAF para importação de áudio.
- WorkManager para limpeza offline programada.
- Android Keystore AES/GCM para token de Pedidos.
- ACK explícito de pedidos; HTTP 200 genérico não basta.
- OfflineRequestStore com armazenamento privado, validação de caminhos e recuperação de índice.
- DisplayManager / Presentation para display secundário; estado compartilhado parcialmente com a interface.
- AndroidPowerMonitor e DevicePowerPolicy já implementados como primeira camada:
  - bateria e estado de carga;
  - Battery Saver;
  - status térmico em API29+;
  - polling de Pedidos NORMAL 20s, BATTERY_SAVER 60s, THERMAL_GUARD 90s.
- Esta primeira camada não é ainda um Device Guardian completo: o modo de redução visual e adiamento de trabalho ainda precisa ser conectado de forma ampla e mensurável.

### Limitação DeX crítica ainda aberta
O `ExternalDesktopController` fecha a `Presentation` em `Activity.ON_STOP`. Isso conflita com o requisito de manter o desktop externo enquanto o usuário usa outros apps no telefone. Investigar Activity/task dedicada no display externo e capacidades Android 16 QPR3/Connected Displays/Desktop Windowing, com fallback Presentation quando necessário. Não remover guardas de lifecycle sem arquitetura e testes próprios.

## 4. Device Guardian — proteção de aparelho aprovada

### 4.1 Thermal Guard
- PowerManager thermal status API29+; thermal headroom API30+ apenas se suportado.
- Histerese para não alternar perfis repetidamente.
- Estados NORMAL, WARM, HOT e CRITICAL derivados dos estados oficiais.
- Reduzir animações, previews, polling e tarefas adiáveis gradualmente.
- Em estado crítico preservar áudio, fila, dados e reconexão essencial.
- Nunca tentar alterar clock, governor, thermal daemon ou desabilitar proteção do fabricante.
- Não interpretar thermal headroom como temperatura física.

### 4.2 Battery & Charging Guardian
- Monitorar bateria, carregamento e Battery Saver.
- Perfis Automático, Economia e Normal.
- Evitar wake locks permanentes e polling redundante.
- WorkManager somente para trabalho adiável/persistente; não usar para sincronização em tempo real.
- Manter a reprodução e o desktop de acordo com o estado real da sessão.
- Orientação de hardware: carregador USB-C PD compatível, cabo/dock confiáveis, ventilação e evitar calor externo. O app não controla corrente/tensão.

### 4.3 Adaptive Rendering & GPU
- Detectar suporte a Adaptive Refresh Rate (ARR); Android 15 QPR1+ e HAL compatível, sem presumir disponibilidade.
- Letras estáticas não devem provocar redraw contínuo.
- Separar clock do áudio de animações visuais.
- Reduzir transições, efeitos e visualizadores em economia/térmico.
- Resolução e taxa de atualização externas só podem ser ajustadas quando o display/pipeline realmente expuser suporte e após medição.
- Não forçar 720p/1080p ou 30/60 Hz sem verificar modos aceitos.

### 4.4 Memory Guardian
- ComponentCallbacks2.onTrimMemory para liberar caches reconstruíveis.
- Limites para imagens, miniaturas, WebView, previews e buffers auxiliares.
- Carregamento sob demanda; evitar manter árvores Compose/superfícies duplicadas.
- Persistir estado essencial antes de liberar UI.
- Não usar System.gc() como rotina de gerenciamento.

### 4.5 CPU & Workload Guardian
- PerformanceHintManager API31+ para workloads medidos, se útil.
- SystemHealthManager CPU/GPU headroom API36+ somente quando suportado.
- Concorrência limitada; parsing, hashing, I/O e rede fora da main thread.
- Evitar loops de polling, timers redundantes e recomposição contínua.
- Sem controle de clocks/prioridades globais.

### 4.6 Storage & Data Integrity Guardian
- Verificar espaço antes de importações/downloads.
- Gravar em arquivo temporário, validar tamanho/hash e renomear atomicamente.
- Nunca apagar cópia antiga antes de validar a nova e confirmar o índice.
- Operações de catálogo transacionais e migrações versionadas.
- TTL pelo WorkManager; evitar varreduras repetidas em recomposição.
- Nunca registrar tokens ou URLs privadas em logs.

### 4.7 Connectivity & USB Guardian
- ConnectivityManager.NetworkCallback; retries exponenciais com jitter.
- Distinguir falta de internet, timeout, servidor indisponível, autenticação e rede local.
- Não usar MAC/IP como identidade permanente.
- DisplayManager para hot-plug; USB attach/detach e permissões sob demanda.
- USB-C não garante saída de vídeo. DisplayLink somente com hardware, driver, licença e consumo validados.

### 4.8 Session Continuity & Crash Recovery
- Persistir posição, fila, seção, bloco de letra e estado de conexão em pontos seguros.
- Reconexão idempotente; não duplicar Player, MediaSession, receivers ou observers.
- MediaSessionService ativo somente enquanto playback ou operação de mídia legítima exigir.
- ApplicationExitInfo API30+ para diagnosticar encerramentos.
- ProfilingManager API35+/36+ somente quando suportado e com dados mínimos/privacidade.
- Não manter serviço foreground genérico para impedir o sistema de encerrar a interface.

## 5. Freeze Guardian — prevenção de travamentos e engasgos

### 5.1 Main Thread / ANR Guard
- Regra absoluta: nada de rede, leitura/escrita de arquivos, hashing, parsing pesado, consultas demoradas ou espera de locks na main thread.
- Kotlin Coroutines com Dispatchers.IO para I/O e Dispatchers.Default para CPU; escopo estruturado, cancelamento e timeouts.
- Não bloquear a main thread com runBlocking, Thread.sleep, Future.get ou Mutex.wait.
- StrictMode habilitado em debug/testes para detectar disk/network access acidental na main thread.
- Serviços, BroadcastReceivers e callbacks devem fazer trabalho mínimo e delegar o restante.
- Operações canceláveis devem ser interrompidas ao perder relevância; não cancelar o player por mudança de Activity.
- Não criar watchdog que mate o processo ou force restart automaticamente.

### 5.2 Compose/UI Freeze Guard
- Investigar recomposições excessivas com Compose tracing.
- Estabilizar parâmetros/state; usar derivedStateOf/snapshotFlow apenas onde medição demonstrar benefício.
- Não atualizar relógios/estado visual a cada frame sem necessidade.
- Listas longas com LazyColumn/LazyRow e keys estáveis.
- Separar estado de player de estado visual; mudanças de posição do áudio não devem recompor toda a tela.
- Evitar parsing de letras, carregamento de imagens e WebView na composição.
- Manter placeholders/progressos responsivos para tarefas demoradas.
- Não trocar automaticamente para renderização por software como suposta correção de GPU.

### 5.3 Frame / Jank Guardian
- Usar FrameTimeline/Perfetto e Android Studio jank detection para localizar slow/frozen frames.
- Metas de referência: frame de 60 Hz em torno de 16,7 ms; tratar frames acima de 700 ms como congelamento visual grave; ANR é problema distinto e prioritário.
- Medir p50/p95/p99 de navegação, troca de seção, abertura de Bíblia, fila e retorno do desktop.
- Reduzir animações e superfícies pesadas em thermal/economy, mas apenas após identificar gargalo.
- JankStats/FrameMetrics podem ser avaliados para telemetria local de baixo custo, respeitando API e overhead.

### 5.4 Audio Continuity Guard
- Player e MediaSession permanecem dentro do MediaSessionService; Activity/Compose só controlam por MediaController.
- Não recriar ExoPlayer ao girar tela, trocar aba, perder foco de janela ou alternar display.
- Não fazer prepare/release, acesso a arquivo, rede ou decodificação manual na main thread.
- Preservar AudioFocus, AudioAttributes, tratamento de ACTION_AUDIO_BECOMING_NOISY e troca de saída (Bluetooth/USB/HDMI).
- Tratar callbacks de underrun/erro/estado do Media3 com diagnóstico; não reduzir buffers agressivamente sem prova.
- Testar áudio por pelo menos 30 minutos com telefone em uso, monitor externo conectado e alternância de apps.
- Mudanças de UI, thermal mode e hot-plug não devem reiniciar a sessão de áudio.
- Quando o sistema/fabricante retirar recursos, recuperar de forma segura e reportar claramente; não prometer continuidade impossível.

### 5.5 DeX / External Display Freeze Guard
- Separar ciclo de vida do player, desktop externo e tela do telefone.
- A tela do telefone pode parar/recriar sem destruir a sessão externa quando o sistema suportar Activity/task independente.
- Não compartilhar objetos View/Compose entre displays; compartilhar somente estado/modelos/serviços.
- Debounce de eventos de hot-plug; impedir reconexões duplicadas e tempestade de recriação.
- Não executar operações de rede ou persistência dentro de callbacks de display.
- Testar troca de resolução, rotação, monitor removido/reconectado, sleep/wake, troca de janela e app em segundo plano.
- Limitar animações e superfícies simultâneas quando GPU/thermal headroom cair.
- Presentation é fallback para dispositivos sem desktop windowing real, não prova de independência de lifecycle.

### 5.6 Concurrency / Backpressure Guard
- Limitar simultaneidade de downloads, thumbnails, sincronização e parsing.
- Uma única fonte de verdade para fila e player; serializar mutações da fila.
- Coalescer atualizações de estado e cancelar consultas antigas quando nova busca substituir a anterior.
- Usar retry exponencial com jitter, circuit-breaker simples para endpoints indisponíveis e cache local.
- Evitar tempestade de requests ao reconectar rede/monitor.
- WorkManager para limpeza e manutenção adiável; rede de pedidos em tempo real permanece em mecanismo próprio com backoff.

### 5.7 Memory / Resource Leak Guard
- Detectar Activities, Presentations, WebViews, receivers, listeners e MediaControllers retidos indevidamente.
- Liberar recursos vinculados à UI no lifecycle correto, sem liberar recursos pertencentes ao serviço de áudio.
- LeakCanary somente em debug.
- Monitorar PSS/heap/GC e estabilidade de memória em sessões longas.
- Não usar System.gc() nem matar outros apps.

### 5.8 Crash / ANR Recovery
- Coletar ApplicationExitInfo quando disponível; agrupar causa e versão, sem conteúdo pessoal.
- Capturar relatórios de instrumentação e traces locais com consentimento.
- Não reiniciar em loop; restaurar estado persistido e informar quando a sessão foi interrompida pelo sistema.
- ProfilingManager/Perfetto para diagnóstico direcionado; sem upload automático de letras, pedidos, tokens ou URLs privadas.

## 6. Plano de qualidade e testes

### Cenários obrigatórios
1. Celular em tela normal + áudio local + navegação entre abas.
2. Celular em tela normal + áudio online + chamadas/alternância de apps.
3. Monitor externo + desktop ativo + telefone navegando em WhatsApp/outros apps.
4. Monitor externo + áudio ativo + fila/Next/lyrics + teclado e mouse.
5. Monitor removido/reconectado durante áudio.
6. Rede cai/retorna durante pedidos e reprodução.
7. Battery Saver, bateria baixa, thermal status moderado/severo e memória sob pressão.
8. Importação/limpeza offline durante áudio e navegação.
9. Sessão longa de 30–120 minutos em hardware real.

### Ferramentas
- StrictMode em debug/testes.
- Macrobenchmark para startup, troca de telas, scroll e reconexão.
- Baseline Profiles para fluxos frequentes; medir em dispositivo real.
- Perfetto + FrameTimeline + Compose tracing para jank/frozen frames.
- Android Studio CPU/Memory/Energy Profiler.
- LeakCanary apenas debug.
- ApplicationExitInfo e ProfilingManager quando disponíveis.
- Testes de unidade para políticas e backoff; instrumentados para lifecycle, ContentResolver, MediaSession e displays.
- Relatórios JUnit/XML publicados por workflow.

### Critérios de aceite
- Nenhum ANR reproduzível nos cenários cobertos.
- Nenhum frozen frame recorrente acima de 700 ms nos fluxos críticos sem causa conhecida e mitigação registrada.
- Sem underruns audíveis em teste de 30 segundos de referência e sem interrupções em sessão longa de homologação.
- Player/MediaSession não recriados por rotação, troca de aba ou lifecycle da Activity.
- Sem crescimento de memória sem limite em sessão longa.
- Sem perda de fila, letra, posição, ACK, pedido ou arquivo em falha de rede/display.
- Reconexão idempotente e sem tempestade de tarefas.
- Sem crash por API ausente em API23–28.
- Toda melhoria de desempenho deve ter medição comparável; não divulgar percentual sem dados.

## 7. Sequência de implementação autorizada

1. **Estabilizar CI atual e a fixture de áudio de androidTest.**
2. Revisar o AndroidPowerMonitor/DevicePowerPolicy: histerese, thermal headroom opcional e testes.
3. Implementar Freeze Guard básico: StrictMode debug, auditoria de main thread, dispatchers/timeout/backpressure.
4. Isolar estado de UI e player; validar MediaSessionService e áudio sob troca de Activity.
5. Implementar Memory Guardian e limites de caches.
6. Corrigir lifecycle do desktop externo para independência real; não quebrar fallback Presentation.
7. Implementar redução visual adaptativa e ARR somente com feature detection.
8. Storage Integrity, Connectivity/USB e recuperação.
9. ApplicationExitInfo/profiling local.
10. Macrobenchmark, Baseline Profiles, Perfetto e testes físicos prolongados.

Cada etapa deve ter commits pequenos, testes, CI e atualização de `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, `docs/ANDROID_IMPLEMENTATION_LOG.md` e `docs/ANDROID_BUILD_INDEX.md`.

## 8. CI auditada em 03/12/2026 — build #238

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47176187225
- Commit testado: `cec1dd2cf130e8541aced9f5823ff386acdec16e`.
- Compilação Kotlin/layout: passou.
- Setup do emulador: passou.
- Instrumentação: falhou em 1 de 15 testes.
- Falha: `OfflineRequestStoreInstrumentedTest.replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot`, assertion “Test provider did not accept audio fixture”.
- Logcat: `NoClassDefFoundError: kotlin.jvm.internal.Intrinsics` ao carregar `OfflineTestAudioProvider.call` no processo `com.lyravoxen.android.test`.
- APK e upload do APK foram pulados; relatórios foram publicados como artifact ID `15760053153`.
- Correção subsequente já iniciada: provider Kotlin foi substituído por implementação Java sem dependência do runtime Kotlin:
  - remoção Kotlin: commit `4a9996fb6e63d43d8856f9338211c67ad488095d`;
  - provider Java: commit `9fa3e478fc7242c7b90040ee3958dce0de6f2335`.
- A correção ainda precisa de CI verde; não declarar APK validado antes da execução.

## 9. Fontes oficiais de tecnologia

- ANR / main thread: https://developer.android.com/topic/performance/anrs/keep-your-app-responsive
- Slow/frozen frames: https://developer.android.com/topic/performance/vitals/render
- FrameTimeline/jank detection: https://developer.android.com/studio/profile/jank-detection
- Medição de performance: https://developer.android.com/topic/performance/measuring-performance
- Macrobenchmark/Baseline Profiles: https://developer.android.com/codelabs/android-baseline-profiles-improve
- Media3 playback app: https://developer.android.com/media/androidx/media3
- Media3 background playback: https://developer.android.com/media/media3/session/background-playback
- PowerManager: https://developer.android.com/reference/android/os/PowerManager
- PerformanceHintManager: https://developer.android.com/reference/android/os/PerformanceHintManager
- ComponentCallbacks2: https://developer.android.com/reference/android/content/ComponentCallbacks2
- Adaptive Refresh Rate: https://developer.android.com/develop/ui/views/animations/adaptive-refresh-rate
- ProfilingManager: https://developer.android.com/reference/android/os/ProfilingManager
- SystemHealthManager: https://developer.android.com/reference/android/os/SystemHealthManager

## 10. Limites e honestidade técnica

O Lyravoxen pode reduzir o trabalho que ele próprio executa e melhorar sua recuperação, mas não pode garantir que qualquer Android nunca trave. O sistema operacional, o fabricante, a RAM, o SoC, o driver de vídeo, o dock, o monitor, a temperatura ambiente e outros aplicativos influenciam o resultado. Não há API pública universal para controlar clocks ou corrente de carga. A homologação final exige aparelhos e acessórios físicos representativos.

---
**Regra de continuidade:** sempre consultar este documento e `RETOMADA_ATUAL.md` antes de iniciar nova etapa; continuar do HEAD real, nunca reconstruir o projeto do zero.


## Atualização de implementação — StrictMode (03/12/2026)

- Freeze Guard inicial implementado em MainActivity: StrictMode detecta disk reads, disk writes e network na main thread, somente quando ApplicationInfo.FLAG_DEBUGGABLE está ativo; violações são registradas via penaltyLog, sem penalidade fatal.
- Commits: 906a346ebb62600090866504cc2f039877fd140b e 6db6e72405ca4e9d8dea706de5efc791370b5ca5.
- O run #240 (47177962612) testa o commit 9fa3e478, portanto não contém esta camada StrictMode. Na última consulta, compilação passou e instrumentação estava em andamento.
- A validação CI do HEAD 6db6e72 ainda precisa ser confirmada.


## 12. Auditoria de implementação e CI — 03/12/2026

### 12.1 Resultado real dos builds #240–#242

- #240, run 47177962612, commit 9fa3e478: compilação principal e setup do emulador passaram; falha ao compilar androidTest em `OfflineTestAudioProvider.openFile` porque a sobrescrita declarava `throws IOException`. APK e upload foram pulados. Reports artifact 15762551221 não é APK.
- #241, run 47178238188, commit 906a346: StrictMode incluído, mas a mesma falha Java bloqueou a instrumentação.
- #242, run 47178295451, commit 6db6e72: gate corrigido para `ApplicationInfo.FLAG_DEBUGGABLE`, mas mesma falha Java. Reports artifact 15760688091 não é APK.
- A falha Kotlin Intrinsics observada em #238 não voltou como causa final nos logs #240–#242; como os instrumentados não executaram, ainda não se pode declarar a fixture funcionalmente validada.

### 12.2 Correção enviada

Commit `f3db4a1e8ec424c8d54d77f1fa210ece8ad47e76`: assinatura de `OfflineTestAudioProvider.openFile` ajustada para `FileNotFoundException`. A exceção IOException da criação do pipe é convertida mantendo a causa. A escrita continua em thread dedicada e tolera fechamento antecipado pelo consumidor. Build #243, run 47201830287, foi acionado; aguardar resultado, XMLs e artifacts.

### 12.3 Auditoria de arquitetura

- `LocalAudioService` já mantém ExoPlayer e MediaSession dentro de `MediaSessionService`; a interface deve continuar controlando via MediaController. Não recriar Player por rotação, aba ou lifecycle da Activity.
- `ExternalDesktopController` ainda fecha Presentation em `Activity.ON_STOP`. Requisito de independência do telefone continua pendente. Investigar Activity/task própria no display secundário, feature detection e permissão de lançamento; Presentation permanece fallback.
- `AndroidPowerMonitor` observa bateria, Battery Saver e thermal status API29+, mas não usa thermal headroom e não implementa histerese.
- `DevicePowerPolicy` usa limiar térmico e bateria baixa sem histerese. Próxima implementação deve ser política pura testável, sem desligar áudio ou adiar ACKs confirmados.
- `MainActivity` contém inicialização e leituras de stores/preferências em caminhos de UI; auditar StrictMode e mover I/O comprovado para dispatchers apropriados, mantendo UI toolkit na main thread.

### 12.4 Pesquisa técnica oficial atualizada

- `ContentProvider.openFile`: contrato usa FileNotFoundException e suporta pipe/socket para streaming; referência: https://developer.android.com/reference/android/content/ContentProvider#openFile(android.net.Uri,java.lang.String).
- ANR: evitar I/O e cálculos bloqueantes na main thread; StrictMode é ferramenta de detecção, não prova de ausência de ANRs: https://developer.android.com/topic/performance/anrs/keep-your-app-responsive.
- Renderização: slow frames >16ms, frozen frames >700ms; ANR é condição distinta. FrameTimeline/Perfetto ajudam a investigar: https://developer.android.com/topic/performance/issues/render.
- Macrobenchmark é recomendado para Compose e fornece métricas, JSON e traces: https://developer.android.com/topic/performance/benchmarking/macrobenchmark-overview.
- Media3: Player e MediaSession no MediaSessionService permitem playback enquanto Activity não está em primeiro plano: https://developer.android.com/media/media3/session/background-playback.
- Connected Displays: Android 16 QPR3 está disponível em aparelhos compatíveis; ActivityOptions.setLaunchDisplayId requer API26+ e FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays e https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int).

### 12.5 Estado e sequência

Não declarar APK aprovado até workflow success, XMLs de testes verificados e artifact APK separado publicado. Próximo: concluir #243; confirmar a fixture sem Kotlin Intrinsics em instrumentação real; confirmar StrictMode em build verde; depois ANR/main-thread, Compose/jank, continuidade Media3, lifecycle DeX independente, memória, térmico/bateria com histerese, GPU/ARR, storage/rede/USB e profiling/benchmarks.


### 12.6 Achado concreto de I/O na main thread
A inspeção de `MainActivity.kt` encontrou chamadas diretas a `OfflineRequestStore.all()` durante composição e handlers. Esse método lê `index.json` pelo caminho `readRecords()`, parseia JSON e opera sob lock; portanto pode gerar disk-read na main thread e precisa ser carregado em dispatcher IO, com cache/coalescência. `AndroidLibraryStore.all()` lê SharedPreferences e faz parsing JSON, também chamado diretamente na UI. A correção futura deve serializar mutações e preservar atomicidade/ordem de save/delete. Não bloquear ou recriar o Media3 player como parte desse refactor.


### Correção da auditoria estática de I/O — revisão de call sites
Após inspecionar o contexto completo de cada chamada em MainActivity, a anotação anterior sobre `OfflineRequestStore.all()` foi refinada: os call sites observados para a Biblioteca Offline estão dentro de `withContext(Dispatchers.IO)`/LaunchedEffect IO. Portanto, não classificar essas chamadas como I/O comprovado na main thread. O risco confirmado está em `AndroidLibraryStore.all()/save()/delete()` e `CloudRequestStore.all()/merge()/remove()/cloudVersion()`, chamados diretamente durante inicialização/handlers e após retorno da rede. Ambos usam SharedPreferences e parse JSON; o sync de Pedidos atualmente retorna ao contexto chamador após fetch IO e executa merge/all no contexto da UI. Próxima auditoria deve mover essas operações para IO com serialização/mutex e manter ACK/estado durável. `OfflineRequestStore` continua exigindo IO, mas seus call sites inspecionados já usam dispatcher IO.


## 12.7 Tecnologias complementares pesquisadas — instrumentação e diagnóstico

- **JankStats** (`androidx.metrics:metrics-performance`): coleta duração por frame, classificação heurística de jank e contexto de UI. Funciona desde API16, com qualidade crescente: API24+ usa timing mais confiável e API31+ tem mais informação de plataforma. Candidato para telemetria local de baixo volume, condicionado a teste de overhead e sem registrar conteúdo privado. Referência: https://developer.android.com/reference/androidx/metrics/performance/JankStats.
- **Compose Runtime Tracing**: inserir nomes de composables nos system traces para correlacionar composição com FrameTimeline/Perfetto. Recomposition tracing tem overhead maior e deve ser ferramenta de diagnóstico, não permanecer ligada em produção. A documentação informa requisito de API29+ para captura de recomposição. Referência: https://developer.android.com/develop/ui/compose/tooling/tracing.
- **Baseline Profiles**: incluir startup e jornadas frequentes (Ao Vivo, Letras, Próxima, Bíblia, Pedidos e retorno ao desktop). Não substitui benchmarks; API23 continua suportada com comportamento de compilação AOT diferente, enquanto a instalação de perfis é aplicada em versões posteriores. Referência: https://developer.android.com/topic/performance/baselineprofiles/overview.
- **PerformanceHintManager / ADPF** (API31+): sinalizar workloads medidos ao sistema para gestão dinâmica de CPU; não controlar clocks, afinidade ou governors manualmente. Só integrar se um workload repetível demonstrar benefício. Referência: https://source.android.com/docs/core/perf/performance-hint-api.
- **ApplicationExitInfo** (API30+): classificar encerramentos (ANR, low memory, crash, excessive resource usage) e obter trace quando disponível. Traces podem não existir ou ser sobrescritos pelo buffer circular; registrar diagnóstico mínimo sem conteúdo de pedidos/letras/tokens. Referência: https://developer.android.com/reference/android/app/ApplicationExitInfo.
- **ProfilingManager** (API35+): permite solicitar system trace, heap profile/dump e stack sampling. Requests são rate-limited e não garantidos; usar sob consentimento/diagnóstico local, com executor/listener corretos, sem upload automático. Referência: https://developer.android.com/reference/android/os/ProfilingManager.

**Decisão de integração:** manter API23 como baseline. Recursos acima entram por feature detection e módulos opcionais; nunca tornar API avançada requisito de inicialização. Instrumentação deve ser opt-in/debug ou amostrada e medir o próprio overhead.


## 12.8 Resultado final build #243 e atualização das prioridades (03/12/2026)

Build #243 (run 47201830287, commit f3db4a1) terminou completed/success. Job 144595301111 passou compile, setup do emulador, instrumentação, geração e upload APK e reports. Relatórios XML: 50/50 unitários e 15/15 instrumentados, zero falhas/erros/ignorados. OfflineRequestStore instrumentado 10/10, incluindo replacingCopyNeverDeletesAnIndexedFileOutsidePrivateRoot; RequestTokenVault 3/3; CleanupWorker 1/1; ExternalDesktopController 1/1. Test-result.textproto sem Kotlin Intrinsics/NoClassDefFoundError/failure/error. APK debug artifact ID 15772843097; reports ID 15772323424; SHA-256 do APK extraído 1af4ae4751921b4ae0cccc38fd964588dc85482dfaf5b92eb3805acc5e7418aa. CI/emulador aprovados; não substitui homologação física ou release assinado.

### Atualização da prioridade de main thread
- AndroidLibraryStore permanece SharedPreferences + JSON síncrono e all/save/delete são usados na UI.
- CloudRequestStore tem all/merge/remove/cloudVersion/setCloudVersion síncronos; fetch de rede está em IO, mas merge/persist/reload pós-fetch executam no contexto chamador.
- OfflineRequestStore calls observados da Biblioteca Offline já estão em Dispatchers.IO; não relatar como violação confirmada.
- Implementar repository suspending + dispatcher IO + cache/coalescing + serialização de writes. Antes, testes de compatibilidade/migração; DataStore para dados simples, Room para fila/catalogo quando estrutura/consulta justificar. Preservar formato legado e semântica ACK.
- StrictMode continua detector em debug; conferir logs em fluxos completos, sem interpretar sucesso CI como prova de zero leituras lentas em qualquer aparelho.


## Atualização de evidências pós-build #243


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


## Atualização — Build #254 aprovado e auditoria pós-CI (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124 — build #254 — `completed / success`.
- Commit de código validado: `75d0ba7be33f867f6f7857552d58c6bda1165b3f`; checkout do job confirmou a branch `feature/android-foundation` e exatamente esse SHA.
- Job Build Android APK ID `144631745452`: compile Kotlin/layout, emulador secondary-display, instrumentação, assembleDebug e uploads concluídos.
- XMLs inspecionados diretamente no artifact de relatórios: 50/50 unitários e 17/17 instrumentados; zero failures, errors ou skipped. Os 17 instrumentados incluem AsyncPersistenceInstrumentedTest (2), ExternalDesktopController (1), OfflineRequestCleanupWorker (1), OfflineRequestStore (10) e RequestTokenVault (3).
- Testes novos de persistência confirmam concorrência de gravações, schema preservado, dedupe/cloudVersion; os testes offline cobrem integridade, recuperação de índice, confinamento de paths e TTL; Keystore cobre migração e ausência de plaintext.
- APK artifact: `Lyravoxen-Android-APK-debug`, ID `15777249784`, ZIP 15.780.234 bytes. APK interno extraído: 16.411.414 bytes; SHA-256 `2643c704260df56a70e1417e56ed1da82719216ee9e45a6bee00dfa6be662977`. Reports artifact: ID `15779835043`, ZIP 104.107 bytes. Ambos com retenção informada até 17/12/2026.
- Aprovação válida para CI/emulador. Não equivale a release assinado, inspeção de instalação em aparelhos físicos ou homologação DeX real.
- O log tem avisos não bloqueantes: setup-java@v4 deprecated e actions ainda direcionadas a Node 20 sendo executadas com Node 24. Registrar como manutenção futura do workflow Android; não alterar workflow nesta etapa.
- Nenhuma alteração de código após `75d0ba7` foi feita nesta continuação; nenhuma alteração em main/Windows e nenhum merge.


## 11. Auditoria de implementação no HEAD #254

- StrictMode debug já está ativo em MainActivity (FLAG_DEBUGGABLE; disk/network detect; penaltyLog). Não há watchdog de ANR/freeze em produção e não deve ser adicionado watchdog que mate/reinicie processo.
- SharedPreferences ainda é lido sincronicamente durante inicialização de LyravoxenWorkspace e escrito via apply() em handlers de UI. Próxima auditoria deve mapear cada chave/call site e priorizar operações que possam causar I/O perceptível; DataStore requer migração compatível, não substituição em massa.
- AndroidPowerMonitor é lifecycle-bound à MainActivity; coleta bateria/saver e thermal status API29+. DevicePowerPolicy ainda não tem histerese nem thermal headroom. Próximo: criar política pura com limiares de entrada/saída e testes, mantendo perfis estáveis.
- ExternalDesktopController continua baseado em Presentation e fecha em Activity.ON_STOP. O manifesto ainda não declara ExternalDesktopActivity. Não remover o fechamento atual antes de implementar Activity própria, validar ActivityOptions API26+, feature flags, fallback Presentation API23–25 e teste de lifecycle/hot-plug.
- LocalAudioService já isola ExoPlayer/MediaSession no MediaSessionService. Toda nova Activity deve controlar o player via MediaController/repository; não criar outro ExoPlayer.
- Build #254 instrumenta Presentation/lifecycle e persistência; não prova Activity externa independente, estabilidade térmica, ANR-free em aparelho físico ou DeX OEM.

## 12. Próxima sequência técnica refinada
1. Auditar SharedPreferences restantes e qualquer acesso síncrono a arquivo/rede/JSON na MainActivity; criar inventário chave → owner → call sites → risco → migração/teste.
2. Freeze Guardian mensurável: StrictMode em debug já existe; adicionar métricas locais de frame/jank e diagnóstico de bloqueios com overhead controlado, sem watchdog destrutivo. Testes para callbacks e cancelamento/backpressure.
3. Thermal Guardian: política com histerese, thermal headroom opcional API30+ e fallback API29, NaN/unsupported tratado; testes de transição e cooldown.
4. Memory Guardian: ComponentCallbacks2 e limites apenas para caches reconstruíveis; nunca tocar buffers/player ou dados persistidos.
5. ExternalDesktopActivity: Activity/task nativa em display secundário API26+, checagem de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e ActivityOptions; Presentation API23–25 e fallback para aparelhos que bloqueiem lançamento.
6. Separar estado compartilhado (StateFlow/repository) de objetos View/Compose; lifecycle telefone/desktop/MediaSession independente.
7. Media3 continuidade, ARR/rendering, USB/rede/recovery e profiling conforme matriz do documento.


## 13. Atualização 04/12/2026 — Thermal Guard com histerese

- `ThermalGuardHysteresis` entrou no DevicePowerPolicy: status >= MODERATE (2) ativa imediatamente; saída exige status NONE/LIGHT (0–1) contínuo por 30s; reaquecimento reinicia janela; status desconhecido não limpa guarda.
- `AndroidPowerMonitor` agenda uma única reavaliação delayed ao receber estado de resfriamento; não executa polling contínuo. Cooldown é removido no stop e retomado após restart se guarda permanecer ativa.
- Commits: 4ababb9 policy; 90bf3e2 testes; d048d39 integração; 27d824c restart cooldown; 194d962 correção IntRange.
- Harness local Kotlin 1.9.0: 10 assertions passaram. Ainda falta CI Android/Gradle e JUnit do HEAD térmico; #255 testa somente commit 776d644 e não valida estes commits posteriores.
- Próximo: API30 getThermalHeadroom com sampling conservador e NaN como unsupported; API35 getThermalHeadroomThresholds para thresholds específicos do fabricante; manter fallback status API29 e minSdk23.

## 14. Referência de arquitetura
Ver `docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md` para plano de ANR/Freeze, DataStore, Memory Guardian, ExternalDesktopActivity, Media3, Adaptive Rendering, USB/rede e profiling.


## 15. Atualização 04/12/2026 — JankStats / FrameHealthMonitor

- Adicionada dependência `androidx.metrics:metrics-performance:1.0.0`.
- `FrameHealthMonitor` inicia no onStart da MainActivity, desativa tracking em onStop e libera referência em onDestroy.
- `FrameHealthCounters` agrega frames totais, jank, frozen >=700ms e maior duração usando AtomicLong. Listener não executa I/O, Log por frame, rede, listas ou retenção de FrameData. Resumo só é escrito no Logcat em build debuggable ao parar a Activity.
- Commits: 0eddd7e, 74022ad, f2be385, bb7836c.
- Testes JUnit adicionados; harness local com stubs/Kotlin 1.9.0 passou 6 assertions. CI Android ainda pendente.
- Em API23 o callback pode ocorrer na main thread; preservar callback O(1). JankStats só acompanha a Window da Activity telefone; criar instância por Window para desktop quando Activity externa independente estiver pronta.
