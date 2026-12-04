## Atualização 04/12/2026 — integração da MainActivity enviada; CI #280 pendente

- Build #276 / run 47244688745 terminou SUCCESS no SHA df2d97fa797840f8db41db303228238377b2ccc6, validando DataStore 1.2.1 com minSdk23 e gerando APK/relatórios. Não valida as alterações posteriores da MainActivity.
- MainActivity migrou as sete preferências simples para AndroidSettingsRepository. A tela aguarda a primeira emissão do Flow (produceState) e só libera o workspace após hidratação/migração; gravações usam APIs suspend em coroutines. Busca final não encontrou SharedPreferences direto no arquivo.
- Commits: f58d70e, b369a9d, c13c9d9 e 80b282c2c404c7b668fa6401dd3c67a40d2cf30a.
- Build #280 / run 47246454914 testa 80b282c e estava in_progress; sem artifacts na última consulta. Resultado não aprovado até SUCCESS e inspeção dos XMLs/APK.
- O inventário e allow-list não mudaram: somente light, pc_address, offline_request_ttl_days, requests_url, requests_auto, local_audio_uris e local_audio_name. PIN/token e ciphertexts permanecem nos cofres Keystore; SAF, stores JSON e Media3 permanecem separados.
- Próxima ação: fechar #280; se verde, validar persistência pós-restart e preservar grants SAF em teste; se falhar, corrigir somente a causa observada.

---

## Atualização — auditoria SharedPreferences / DataStore

Auditoria de código realizada na branch `feature/android-foundation`. Documento detalhado: [ANDROID_PREFERENCES_DATASTORE_AUDIT_2026-12-04.md](ANDROID_PREFERENCES_DATASTORE_AUDIT_2026-12-04.md).

As sete chaves simples confirmadas em `lyravoxen_settings` são `light`, `pc_address`, `offline_request_ttl_days`, `requests_url`, `requests_auto`, `local_audio_uris` e `local_audio_name`. A migração deve usar `keysToMigrate` explícito. Excluir `pc_pin`, `pc_pin_enc_v1`, `requests_token` e `requests_token_enc_v1`, pois são responsabilidade dos cofres Android Keystore. Manter stores JSON, arquivos Offline/SAF e Media3 separados.

Preservar URIs e permissões persistentes SAF. A UI deve consumir Flow/StateFlow e gravar por DataStore.edit em coroutine, sem leituras SharedPreferences síncronas durante composição. Testar migração idempotente, defaults, TTL 7/14/30, exclusão de credenciais, concorrência e upgrade antes de remover acessos antigos.

**Status:** somente auditoria/plano; implementação pendente do CI oficial do código após #255.

---

# Lyravoxen Android / Desktop DeX — Pesquisa técnica e roteiro executivo

**Data:** 04/12/2026  
**Branch autorizada:** `feature/android-foundation`  
**Build de referência anterior:** #254 / run 47212056124 / código `75d0ba7`  
**Validação seguinte conhecida:** #255 / run 47239595317 / commit `776d6443b4609d568e43059d9978a5885ad3affa` — em execução na última consulta  
**Escopo:** Android APK, minSdk 23, sem root/Shizuku, sem serviços pagos. Não tocar Windows, `main` ou merge.

## 1. Princípios de execução

1. Não reconstruir recursos existentes nem duplicar player, fila, serviço de mídia, armazenamento ou sessão.
2. Avançar por mudanças verticais pequenas: implementação + testes + CI + documentação.
3. Não bloquear o usuário por escolhas técnicas reversíveis. Registrar a decisão e seguir.
4. Parar apenas em risco de perda/alteração irreversível de dados, segurança/privacidade, licença incompatível, mudança de escopo ou bloqueio factual que exija hardware/credencial/ação do usuário.
5. Nunca chamar CI verde de homologação física. Não inventar benchmarks.
6. Áudio e MediaSession têm prioridade; não sacrificar playback, fila, letras, ACKs, pedidos ou cópias offline para economizar recursos secundários.

## 2. Situação observada no repositório

- Build #254 validado: 50/50 unitários + 17/17 instrumentados, zero failures/errors/skipped; APK debug e relatórios publicados.
- Commit `776d6443` moveu `File(copy.localPath).isFile` em `playOfflineCopy()` para `Dispatchers.IO`; run #255 (47239595317) estava `in_progress` na consulta e sem artifacts naquele momento.
- A branch recebeu commits de documentação e, nesta continuação, uma primeira implementação de histerese térmica:
  - `4ababb9`: política térmica com histerese;
  - `90bf3e2`: testes da política e transições;
  - `d048d39`: integração com AndroidPowerMonitor;
  - `27d824c`: reavaliação de cooldown ao reiniciar monitor;
  - `194d962`: correção de EXIT_STATUS_RANGE para valor runtime (IntRange não pode ser const val).
- O conector não retornou run Actions associado a esses commits de implementação na última consulta. A mudança térmica ainda não tem validação Gradle/Android CI.
- Compilador local Kotlin 1.9.0 compilou a política pura e um harness com 10 assertions passou. Isso é verificação auxiliar, não substitui Kotlin 2.5/AGP 9.1.1, JUnit e CI Android.
- `MainActivity` ainda cria SharedPreferences `lyravoxen_settings` e lê sincronamente chaves de tema, endereço/PIN remoto, TTL, URL/auto Pedidos e URIs/nome da fila. Existem `apply()` em callbacks. A migração ainda não foi iniciada.
- `ExternalDesktopController` continua usando Presentation e fecha em Activity.ON_STOP. Manifest não declara ExternalDesktopActivity.
- `LocalAudioService` mantém ExoPlayer + MediaSession dentro de MediaSessionService; preservar como instância única.

## 3. Thermal Guardian — implementação inicial nesta etapa

### Estado implementado

- `ThermalGuardHysteresis`: entrada imediata em status MODERATE (2) ou superior; saída somente após 30 segundos contínuos em NONE/LIGHT (0–1).
- Reaquecimento reinicia cooldown.
- Status desconhecido/negativo não é considerado prova de resfriamento.
- Usa SystemClock.elapsedRealtime e um único Handler.postDelayed para reavaliar após cooldown; não cria polling contínuo nem chama Thermal Headroom repetidamente.
- Cooldown é cancelado em stop e retomado quando o monitor reinicia enquanto a guarda ainda está ativa.
- `DevicePowerSnapshot.thermalGuardActive` é nullable: preserva comportamento antigo de callers que não fornecem o estado filtrado.
- `DevicePowerPolicy.resolve` prioriza thermal guard sobre battery saver.
- Testes cobrem entrada, cooldown, reaquecimento, status desconhecido, relógio não monotônico, cooldown zero e prioridade de policy.

### Próxima melhoria baseada em APIs oficiais

- API 29+: status térmico e OnThermalStatusChangedListener.
- API 30+: getThermalHeadroom(forecastSeconds), mas amostragem conservadora, serializada e não mais frequente que 10 segundos em aparelhos antigos/implementações problemáticas. NaN significa unsupported/indisponível, nunca zero nem temperatura.
- API 35+: getThermalHeadroomThresholds() permite obter thresholds específicos do fabricante para status térmicos; usar esses valores quando presentes, não impor um número universal.
- A headroom não é temperatura física. 1.0 indica threshold de throttling severo; valores >1 podem indicar mais throttling, sem mapeamento universal.
- Histerese deve ser aplicada também à previsão: limiar de entrada e saída diferentes, cooldown e fallback para status oficial.
- Nunca mudar governor, clocks, voltagem ou thermal daemon.

## 4. ANR / Freeze Guardian

### Camadas recomendadas

1. StrictMode em debug/teste — já existe no MainActivity e detecta disk/network na main thread com penaltyLog.
2. Auditoria de callbacks: Activity, BroadcastReceiver, ContentProvider, DisplayListener, MediaController callbacks; cada callback deve ser mínimo e encaminhar I/O/CPU para dispatcher adequado.
3. Frame/jank observability:
   - JankStats para métricas de frames agregadas e baixo volume;
   - FrameMetrics/FrameTimeline quando suportado;
   - Perfetto e Compose tracing para diagnóstico dirigido, não coleta permanente pesada.
4. Startup e jornadas:
   - Macrobenchmark para startup, transição de abas, Biblioteca, Bíblia, fila e retorno ao desktop;
   - Baseline Profile para fluxos críticos depois de medição;
   - benchmarks devem registrar aparelho/API/build, cold/warm start, mediana/p95 e condições comparáveis.
5. ANR:
   - ApplicationExitInfo API 30+ para causas de encerramento;
   - traces locais sob demanda/consentimento;
   - não criar watchdog que mate, reinicie ou force stop o processo.

### SLOs de engenharia

- Frames de 60 Hz: orçamento aproximado 16,7 ms; medir no hardware e refresh real.
- Slow frame e frozen frame devem ser contados separadamente; frozen frames acima de 700 ms merecem investigação; ANR é outra classe de falha.
- Interação: manter feedback visual imediato e trabalho longo com progresso/cancelamento.
- Não declarar "zero ANR" sem testes prolongados em dispositivos representativos e telemetria confiável.

## 5. Persistência: SharedPreferences → DataStore sem perda

### Inventário conhecido em MainActivity

Preferências `lyravoxen_settings` observadas:
- `light` (boolean);
- `pc_address` (string);
- `pc_pin` (string sensível; avaliar se deve permanecer em armazenamento protegido e não migrar para DataStore sem threat review);
- `offline_request_ttl_days` (int, valores aceitos 7/14/30);
- `requests_url` (string);
- `requests_auto` (boolean);
- `local_audio_uris` (string codificada);
- `local_audio_name` (string).

Há leitura síncrona na inicialização/composição e gravação `apply()` em handlers. Confirmar inventário completo por busca em todo o módulo Android antes da migração.

### Plano seguro

1. Não misturar token do serviço de Pedidos com preferências comuns: token usa Android Keystore/RequestTokenVault.
2. Considerar Preferences DataStore estável 1.2.1 para pequenas configurações, com SharedPreferencesMigration explícita e lista de chaves.
3. O PIN de controle remoto merece análise de ameaça separada; considerar Keystore/encrypted storage em vez de migrá-lo em texto para DataStore.
4. Fazer migração idempotente; validar valores, preservar defaults e strings exatamente, só remover legado quando migration confirmou sucesso.
5. Uma única instância DataStore por arquivo/processo; repository com Flow e APIs suspend; não criar DataStore dentro de Composable.
6. Manter URIs SAF com persistable URI permissions e verificar que o grant persiste após reinício; armazenar a referência, não copiar mídia desnecessariamente.
7. Testes de upgrade a partir de SharedPreferences real/fixtures, chaves ausentes, tipos inválidos, valores antigos, migração interrompida, reinício e rollback.
8. Não alterar chave/schema até os testes cobrirem instalações existentes.

## 6. Desktop externo independente — arquitetura alvo

### Estado atual e bloqueio

`ExternalDesktopController` usa Presentation ligada ao lifecycle da MainActivity e fecha em ON_STOP. Isso não cumpre a meta de o telefone continuar utilizável enquanto o desktop externo permanece ativo.

### Arquitetura progressiva

- API 26+: feature detection `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`, DisplayManager, display público/válido/ligado, ActivityOptions.setLaunchDisplayId e Activity própria não exportada.
- API 23–25: manter Presentation como fallback; não prometer independência de lifecycle nesses dispositivos.
- Capturar SecurityException/ActivityNotFoundException e apresentar status claro; OEMs podem bloquear lançamento em certos displays.
- Android 16+ desktop windowing: aproveitar freeform/desktop mode quando fornecido pelo sistema/OEM; não assumir que todos os aparelhos têm esse recurso.
- Manifest: ExternalDesktopActivity com resizeableActivity; não escolher launchMode restritivo sem validar múltiplas tasks e hot-plug.
- Compartilhar somente estado/repository/StateFlow e ações serializadas; nunca compartilhar View, ComposeView, Window, LifecycleOwner ou objetos Activity entre displays.
- A MainActivity e ExternalDesktopActivity são dois clientes de uma única MediaSession/MediaController; LocalAudioService mantém o player.
- Controller de displays idempotente com debounce; reconexão não deve duplicar Activity, listeners, MediaController ou sessões.
- Presentation permanece como fallback e caminho de teste em devices sem feature.

### Matriz de teste

1. Iniciar desktop em display secundário; verificar displayId.
2. Colocar MainActivity em ON_STOP; verificar se ExternalDesktopActivity continua STARTED/RESUMED conforme sistema.
3. Navegar no telefone e abrir outros apps; desktop deve continuar renderizando.
4. Áudio em reprodução durante alternância de Activity; validar que Player/MediaSession não são recriados.
5. Hot unplug/replug, display desligado/ligado, mudança de resolução/densidade/rotação.
6. Teclado/mouse USB/Bluetooth, foco e atalhos.
7. Testar API 23/25 fallback, API26+ com feature, Samsung DeX e Motorola Ready For quando hardware disponível.
8. Não prometer suporte universal: DP Alt Mode, DisplayLink e desktop shell variam por SoC, kernel, dock e OEM.

## 7. Memory Guardian

- Implementar ComponentCallbacks2 no Application-level owner quando houver classe Application, ou em lifecycle controlado sem registrar observers duplicados.
- onTrimMemory: limpar thumbnails/previews/cache de WebView/bitmaps e objetos reconstruíveis; nunca apagar conteúdo offline persistido nem liberar o Player ativo.
- Limites de cache explícitos por bytes/contagem; carregamento sob demanda e eviction LRU.
- Registrar métricas agregadas (PSS/heap/GC) apenas em debug/profiling ou diagnóstico solicitado.
- LeakCanary só debug; evitar dependência em release.
- Não chamar System.gc() como estratégia.
- Testar pressão de memória com áudio tocando, monitor externo ativo e retorno da UI.

## 8. Adaptive Rendering / GPU

- Separar estado do áudio de estado visual; posição de playback não deve recompor toda a árvore Compose.
- Letras estáticas não precisam redraw contínuo; atualizar somente ao trocar bloco/linha.
- Desabilitar animações decorativas, previews e efeitos não essenciais progressivamente sob battery/thermal guard.
- Usar display modes reais e API de refresh rate somente quando suportados; não forçar 30/60 Hz sem evidência.
- Compose tracing para identificar recomposição; não aplicar derivedStateOf/snapshotFlow indiscriminadamente.
- FrameTimeline/JankStats e Macrobenchmark para medir antes/depois.
- Baseline Profiles para startup, navegação principal, Ao Vivo, Letras, Bíblia, Pedidos e Biblioteca quando módulo benchmark estiver pronto.

## 9. Rede, USB e recuperação

- ConnectivityManager.NetworkCallback; tratar perda/retorno de rede e rede validada separadamente.
- Retry exponencial com jitter e teto; dedupe/idempotência; backpressure; coalescer atualizações.
- ACK só depois de persistência confirmada e resultado real; nunca usar HTTP 200 genérico como ACK.
- USB: USB Host API e permissões por dispositivo; não usar MAC/IP como identidade permanente.
- DisplayLink depende de hardware/driver e não é substituto universal de DP Alt Mode.
- Persistir checkpoints de fila/posição/letra/estado desktop em pontos seguros; restaurar sem duplicar player ou item.
- ApplicationExitInfo API30+ para diagnóstico de encerramentos.

## 10. Repositórios e fontes técnicas examinados

### Repositórios públicos

- `android/performance-samples` — https://github.com/android/performance-samples — exemplos de Macrobenchmark, Microbenchmark, JankStats, Baseline Profiles e Compose recomposition tracing; licença Apache-2.0 conforme README/repositório. Usar como referência de integração/teste, sem importar módulo inteiro.
- `androidx/media` — https://github.com/androidx/media — código-fonte oficial Jetpack Media3/ExoPlayer/MediaSession; manter versões compatíveis e usar demos/testapps para comparar padrões de serviço e controller.

### Documentação oficial

- ANR e main thread: https://developer.android.com/topic/performance/anrs/keep-your-app-responsive
- Slow/frozen frames: https://developer.android.com/topic/performance/issues/render
- Android performance samples: https://github.com/android/performance-samples
- Macrobenchmark sample: https://github.com/android/performance-samples/tree/main/MacrobenchmarkSample
- Baseline Profiles: https://developer.android.com/topic/performance/baselineprofiles/overview
- DataStore: https://developer.android.com/topic/libraries/architecture/datastore/
- SharedPreferencesMigration: https://developer.android.com/reference/androidx/datastore/migrations/SharedPreferencesMigration
- ActivityOptions.setLaunchDisplayId: https://developer.android.com/reference/android/app/ActivityOptions#setLaunchDisplayId(int)
- Multi-window/desktop windowing: https://developer.android.com/develop/ui/views/layout/support-multi-window-mode
- Thermal API: https://developer.android.com/games/optimize/adpf/thermal
- PowerManager thermal headroom: https://developer.android.com/reference/android/os/PowerManager#getThermalHeadroom(int)
- Headroom thresholds API35: https://developer.android.com/reference/android/os/PowerManager#getThermalHeadroomThresholds()
- ComponentCallbacks2: https://developer.android.com/reference/android/content/ComponentCallbacks2
- Media3 background playback: https://developer.android.com/media/media3/session/background-playback
- MediaSessionService: https://developer.android.com/reference/androidx/media3/session/MediaSessionService

## 11. Próximas etapas — ordem executiva

1. Fechar #255: conferir jobs, XMLs unitários/instrumentados e APK artifact para commit 776d644.
2. Fazer CI específico para commits térmicos `194d962` e dependências anteriores; confirmar Kotlin/Android build e todos os testes.
3. Auditar todos os call sites de SharedPreferences no módulo Android; classificar PIN/segredos separadamente; só então implementar DataStore migration.
4. Completar Thermal Guardian com headroom e thresholds do fabricante API35+, com sampling conservador e testes.
5. Freeze Guardian: instrumentação de frame/jank e auditoria de callbacks; depois Macrobenchmark.
6. Memory Guardian e limites de cache.
7. ExternalDesktopActivity API26+ e Presentation fallback; state repository e MediaController único.
8. Media3 continuity e long-run stress.
9. Adaptive rendering, USB/rede/recovery, ApplicationExitInfo.
10. Baseline Profiles, Perfetto e homologação física em aparelhos reais representativos.

## 12. Limitações conhecidas

- CI connector não expôs, nesta sessão, workflow_dispatch nem leitura estável de job logs para o run #255. Não declarar #255 concluído enquanto o status for in_progress.
- Commits criados via integração GitHub nesta sessão não retornaram runs associados quando consultados; é necessário confirmar se o Actions foi disparado para os commits térmicos. Não usar o sucesso de #255 para validar código que foi commitado depois.
- Não há acesso físico ao Moto G32, Note 13, Moto G9 Play, Moto G7 Play, Samsung antigo, dock HDMI/USB ou monitores; homologação fica pendente.
- Nenhuma garantia de DeX independente em aparelhos que não exponham secondary-display Activity ou saída de vídeo compatível.


## 13. Freeze Guardian — primeiro monitor de frames enviado (04/12/2026)

Commits:
- `0eddd7e`: adiciona androidx.metrics:metrics-performance 1.0.0.
- `74022ad`: liga FrameHealthMonitor ao lifecycle de MainActivity.
- `f2be385`: cria FrameHealthMonitor/FrameHealthCounters.
- `bb7836c`: adiciona testes de agregação.

Comportamento:
- JankStats acompanha a Window da MainActivity quando ela está ativa.
- Callback de frame executa apenas incrementos atômicos e comparação de máximo; não grava arquivo, não faz Log por frame, não aloca listas nem retém FrameData.
- Agrega total de frames, jank frames, frames >=700ms e maior duração.
- Ao parar a Activity, desativa tracking; em builds debuggable registra apenas um resumo agregado no Logcat.
- Contadores são mantidos em memória e não contêm conteúdo pessoal.
- A Window do Presentation/desktop externo ainda não é monitorada por esta implementação; integrar monitor próprio quando o desktop tiver Activity/task independente.

Verificação auxiliar:
- Stubs locais para Window/JankStats permitiram compilar FrameHealthMonitor e executar 6 assertions de FrameHealthCounters com kotlinc 1.9.0.
- Testes JUnit foram adicionados, mas o Gradle/Android CI para estes commits ainda não foi confirmado.
- A documentação oficial alerta que o callback ocorre por frame e, em API23, na main thread; por isso o callback precisa permanecer extremamente curto. Não mover I/O para o listener.

Referências adicionais:
- JankStats API: https://developer.android.com/reference/androidx/metrics/performance/JankStats
- JankStats guide: https://developer.android.com/topic/performance/jankstats
- Android Platform Samples (Apache-2.0): https://github.com/android/platform-samples — exemplos de APIs de plataforma; são demonstrações isoladas, não código pronto para produção.
- Android Large Screen Codelabs (Apache-2.0): https://github.com/android/large-screen-codelabs — exemplos de suporte a telas grandes, teclado/mouse, resize e WindowManager.
- AOSP ActivityOptions source: https://android.googlesource.com/platform/frameworks/base/+/HEAD/core/java/android/app/ActivityOptions.java



## 14. Segurança de controle remoto — achado adicional (04/12/2026)

Auditoria do código confirmou que `pc_pin` ainda é armazenado em texto simples no SharedPreferences `lyravoxen_settings`, e `RemoteControlClient.command()` envia o PIN em query string GET (`/api?pin=...`) aceitando HTTP. O Manifest permite cleartext. Isso é uma exposição sensível classificada por CWE-598/RFC9110 §17.9; ver `docs/ANDROID_SECURITY_AUDIT_2026-12-04.md`.

Plano imediato Android-only: criar RemoteControlPinVault AES/GCM + Android Keystore, migrar a chave legada em Dispatchers.IO e apagar plaintext só após commit verificado; manter campo e UX. A exposição durante transporte não pode ser corrigida completamente sem alterar o servidor Windows para POST/header e TLS/pairing. Como Windows está fora de escopo, não alterar protocolo nem alegar correção total; registrar como pendência de interoperabilidade.


## 15. RemoteControlPinVault — proteção local implementada (CI pendente)

O código agora migra `pc_pin` para AES/GCM com Android Keystore em `RemoteControlPinVault`; o texto legado só é removido depois de commit confirmado. MainActivity carrega assincronamente e salva com debounce 600ms; operações do vault serializadas com Mutex em Dispatchers.IO. Testes instrumentados cobrem round-trip sem plaintext, migração e clear. Commits: a3432a8, d60498b, 066d557, cff2b8b, 76f80d6, 0c88c06.

**Ainda pendente de CI.** A proteção em repouso não corrige o transporte: `RemoteControlClient` ainda envia PIN em GET query e permite HTTP. Remediação integral requer servidor Windows aceitar POST/body ou Authorization header + TLS/pairing; Windows continua fora do escopo autorizado. Ver `docs/ANDROID_SECURITY_AUDIT_2026-12-04.md`.


### Evidência CI #344 e correção de teste — 04/12/2026

O código de produção passou compilação Kotlin. Falha instrumentada isolada: PackageInfo.activities era null porque o teste solicitou getPackageInfo(packageName, 0), sem PackageManager.GET_ACTIVITIES. Manifesto confirma MainActivity e ExternalDesktopActivity. Teste corrigido em 4470d19; nenhuma verificação removida. Aguardar CI #345 completa antes de considerar cache/guardian aceito. Não atribuir à CI #344 aprovação de APK: geração foi ignorada após falha.

### Gate #345 e revisão de compatibilidade — 04/12/2026

#345 SUCCESS: 132/132 testes, APK gerado e reports publicados. SHA APK 7a50f1ff5ce53e0bb4802934384c844bf46f5a284500bf868f47ba898f743b63, tamanho 17.469.631 bytes. Monitor de entrada commit 6bb3164. Revisão oficial identificou que SOURCE_TOUCHPAD existe desde API9, logo não deve ser condicionado a API26; corrigido em 2d3f470. isExternal permanece protegido por API29 e null em API23–28. #347 precisa validar a correção.