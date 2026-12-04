# LYRAVOXEN ANDROID / DESKTOP DeX — CHECKPOINT 04/12/2026

## Ponto exato
- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- Não alterar `main`, Windows ou workflows Windows; não fazer merge.
- minSdk 23; sem root, Shizuku ou serviços pagos.
- Último build verde comprovado: #254 / run 47212056124 / código `75d0ba7be33f867f6f7857552d58c6bda1165b3f`.
- #254: 50/50 testes unitários + 17/17 instrumentados; 0 failures, 0 errors, 0 skipped; APK artifact 15777249784; reports artifact 15779835043.

## Build #255 — pendente na última consulta
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317
- Commit: `776d6443b4609d568e43059d9978a5885ad3affa`
- Mudança: em `playOfflineCopy()`, `File(copy.localPath).isFile` foi movido para `withContext(Dispatchers.IO)`; o MediaController continua sendo usado na coroutine de UI depois da verificação.
- Última resposta Actions: status `in_progress`, sem artifacts publicados.
- Próximo gate: conferir jobs/steps, XMLs unitários e instrumentados, APK artifact, instalar/inspecionar APK se possível. Não declarar build verde antes do fim.

## Código novo enviado nesta continuação — Thermal Guardian
- `4ababb954d582be555e0cab8c27cda8f7eaf261d`: DevicePowerPolicy + ThermalGuardHysteresis.
- `90bf3e244746404068976d9e40f1b3b084861ba8`: testes JUnit para política e histerese.
- `d048d39955e1c4efa18d63b9faab0699d2bd3200`: integração com AndroidPowerMonitor.
- `27d824c43afbd4555abcbbb5859f4a6b478a22c8`: retomar reavaliação de cooldown após restart do monitor.
- `194d96289fb5a1a397fd9b143063c83d32855748`: corrigir EXIT_STATUS_RANGE para val, porque IntRange não pode ser const val.
- Comportamento: entra imediatamente em status térmico >= MODERATE; só sai após 30 segundos contínuos em NONE/LIGHT; reaquecimento reinicia cooldown; estado desconhecido não remove proteção. Um único Handler delayed, sem polling contínuo.
- Testes escritos: entrada, cooldown, reaquecimento, unknown, relógio não monotônico, cooldown zero e policy explicit state.
- Verificação auxiliar local: kotlinc 1.9.0 compilou política pura e harness manual passou 10 assertions. Isso NÃO substitui Gradle, Kotlin 2.5, JUnit ou Android CI.
- CI específico desses commits ainda não apareceu no endpoint de runs. #255 valida apenas 776d644, não os commits térmicos. Exigir CI no HEAD com 194d962 antes de considerar a camada validada.

## Achados de auditoria
### SharedPreferences em MainActivity
Arquivo: `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt`.
Preferências identificadas:
- `light` boolean
- `pc_address` string
- `pc_pin` string — sensível; threat review antes de migrar
- `offline_request_ttl_days` int (7/14/30)
- `requests_url` string
- `requests_auto` boolean
- `local_audio_uris` string
- `local_audio_name` string

Reads são síncronos na inicialização/composição; gravações usam apply() em callbacks. Token de Pedidos continua no Android Keystore/RequestTokenVault, separado das preferências. Antes de DataStore, buscar call sites no módulo inteiro, preservar grants SAF e criar testes de migração/upgrade/rollback.

### Desktop externo
- ExternalDesktopController ainda é Presentation vinculada ao lifecycle da MainActivity e fecha em Activity.ON_STOP.
- Manifest ainda não declara ExternalDesktopActivity.
- API26+: usar feature detection FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e ActivityOptions.setLaunchDisplayId; capturar rejeição do sistema/OEM.
- API23–25: Presentation como fallback, sem prometer independência total do lifecycle.
- Separar estado via repository/StateFlow; nunca compartilhar View/ComposeView/Window/LifecycleOwner entre Activities.
- Único ExoPlayer/MediaSession continua em LocalAudioService/MediaSessionService; cada Activity conecta via MediaController.

### Áudio
- LocalAudioService mantém ExoPlayer e MediaSession em MediaSessionService. Preservar esse desenho e testar alternância telefone/desktop sem recriar player.
- Documentação oficial: https://developer.android.com/media/media3/session/background-playback

## Pesquisa técnica registrada
Documento: [ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md](ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md)
- android/performance-samples (Apache-2.0): JankStats, Macrobenchmark, Microbenchmark, Baseline Profiles, Compose recomposition tracing.
- androidx/media: código-fonte oficial Media3.
- Preferences DataStore 1.2.1 estável e SharedPreferencesMigration.
- ActivityOptions.setLaunchDisplayId API26; multi-window/desktop windowing depende do sistema/OEM.
- Thermal headroom API30; getThermalHeadroomThresholds API35, preferir thresholds OEM; NaN = unsupported.
- ComponentCallbacks2 para liberar somente caches reconstruíveis.

## Próximas etapas em sequência
1. Fechar #255 e verificar XML + APK.
2. Disparar/obter CI do HEAD térmico e corrigir falhas concretas.
3. Completar Thermal Guardian: headroom API30+ e thresholds OEM API35, sampling conservador (não exceder uma chamada por 10s em implementações antigas; NaN como unsupported).
4. Freeze Guardian: StrictMode já existe; adicionar observabilidade JankStats/FrameTimeline e diagnóstico Perfetto; Macrobenchmark para startup e fluxos principais.
5. Preferences DataStore migration com testes de compatibilidade, preservando PIN e URIs SAF.
6. Memory Guardian: ComponentCallbacks2 e limites de cache, sem tocar player nem arquivos persistidos.
7. ExternalDesktopActivity API26+ com fallback Presentation API23–25 e teste de lifecycle/hotplug.
8. Media3 stress test 30–120 min, Adaptive Rendering, USB/rede/recovery, ApplicationExitInfo e Baseline Profiles.
9. Homologação física em Moto G32, Redmi Note 13, Moto G9 Play, Moto G7 Play e Samsung antigo quando disponíveis; HDMI/dock/USB real.

## Critério de autonomia
Não parar por pequenas incertezas ou etapas rotineiras. Tomar decisões técnicas reversíveis e documentar. Pausar só por risco de perda de dados, segurança/privacidade, licença, decisão irreversível, ou dependência real de hardware/credencial/ação do usuário.

## Comando para próxima conversa
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX A PARTIR DO HEAD REAL DE feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md, docs/ANDROID_BUILD_INDEX.md e docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md e este checkpoint. Primeiro feche build #255/run 47239595317 para 776d6443b4609d568e43059d9978a5885ad3affa: verificar conclusão, XMLs e APK artifact. Depois obter CI para commits Thermal Guardian até 194d96289fb5a1a397fd9b143063c83d32855748 (o #255 não valida esses commits). ThermalGuardHysteresis foi implementado com entrada imediata >=MODERATE, saída após 30s NONE/LIGHT, reaquecimento reinicia cooldown, unknown mantém proteção; harness local Kotlin 1.9.0 passou 10 assertions, mas CI Android/JUnit ainda pendente. Em seguida continuar DataStore audit/migration, Freeze Guardian com JankStats/Perfetto/Macrobenchmark, Memory Guardian, ExternalDesktopActivity API26+ com Presentation fallback API23–25, Media3 continuidade, Adaptive Rendering, USB/rede/recovery e profiling. Preservar minSdk23, áudio/MediaSession, fila, letras/sync, Bíblia, Pedidos/ACKs, Biblioteca Offline. Não tocar main/Windows, não fazer merge, sem root/Shizuku/serviços pagos. Não reconstruir; avançar com autonomia e atualizar MDs a cada etapa; parar só por risco factual, destrutivo ou decisão irreversível.


## Atualização posterior — Freeze Guardian / JankStats (04/12/2026)

### Implementado na branch
- Dependency: `androidx.metrics:metrics-performance:1.0.0`.
- `FrameHealthMonitor` acompanha a Window da MainActivity entre onStart/onStop; fecha referência em onDestroy.
- `FrameHealthCounters` agrega totalFrames, jankFrames, frozenFrames >=700ms e maxFrameDurationNanos com AtomicLong.
- Callback não faz I/O, rede, log por frame, alocação de listas ou retenção do FrameData.
- Ao parar Activity, resumo agregado vai para Logcat somente em builds debuggable.
- Testes JUnit: agregação, duração negativa e reset.
- Commits: 0eddd7e, 74022ad, f2be385, bb7836c.
- Harness auxiliar local com stubs/Kotlin 1.9.0 passou 6 assertions. Não substitui Gradle/Android CI.
- JankStats monitora só a Window do telefone; a Presentation externa ainda não é medida. Criar tracker por Window quando Activity externa independente estiver implementada.

### Pesquisa ampliada
- android/platform-samples: https://github.com/android/platform-samples (Apache-2.0; amostras isoladas de APIs OS, não código pronto para produção).
- android/large-screen-codelabs: https://github.com/android/large-screen-codelabs (Apache-2.0; teclado/mouse, resize, WindowManager e telas grandes).
- JankStats API: https://developer.android.com/reference/androidx/metrics/performance/JankStats
- JankStats guide: https://developer.android.com/topic/performance/jankstats
- AOSP ActivityOptions: https://android.googlesource.com/platform/frameworks/base/+/HEAD/core/java/android/app/ActivityOptions.java

### CI e bloqueios
- Build #255/run 47239595317 para commit 776d644 estava `in_progress`, sem artifacts na última consulta.
- Não foi localizado run associado aos commits térmicos e JankStats nesta sessão. Nenhum desses commits deve ser chamado de CI aprovado.
- Próximo gate: validar o HEAD atual com Gradle, JUnit, instrumentação, XML e APK artifact. Se o Actions não iniciar automaticamente por commit criado via integração, usar a ação de execução disponível no GitHub UI ou aguardar o próximo push autorizado; não declarar sucesso sem evidência.

### Próxima ação
1. Fechar #255.
2. Obter CI para o HEAD contendo Thermal Guardian + JankStats; corrigir falhas reais.
3. Depois seguir DataStore migration, Thermal Headroom/OEM thresholds, Memory Guardian e ExternalDesktopActivity.


## Atualização posterior — RemoteControlPinVault (04/12/2026)

- `RemoteControlPinVault` AES/GCM + Android Keystore, chave dedicada; migra `pc_pin` legado para `pc_pin_enc_v1` e só remove plaintext após commit confirmado.
- Todas as operações do vault são serializadas com Mutex e executadas em Dispatchers.IO.
- MainActivity removeu leitura síncrona e escrita plaintext; carrega via LaunchedEffect e salva com debounce 600ms, preservando edição do usuário durante a migração.
- Testes instrumentados cobrem round-trip sem plaintext, migração, clear e concorrência.
- Commits: a3432a8, d60498b, 066d557, cff2b8b, 76f80d6, 0c88c06, 1e5a376, 82ec01c.
- CI ainda pendente. O run #255 não valida esses commits.
- Transporte ainda envia PIN em GET query e aceita HTTP; correção completa requer mudança do servidor Windows (fora do escopo atual). Ver docs/ANDROID_SECURITY_AUDIT_2026-12-04.md.


## Fechamento Build #255 — 04/12/2026
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317
- Commit testado: `776d6443b4609d568e43059d9978a5885ad3affa` na branch `feature/android-foundation`.
- Estado final consultado: `completed / success`; job Build Android APK ID `144727453447`, conclusão success.
- XML unitários: 50 testes, 0 failures, 0 errors, 0 skipped.
- XML instrumentados: 17 testes, 0 failures, 0 errors, 0 skipped; exit code 0.
- APK artifact ID `15790687453`; ZIP 15.780.599 bytes; APK extraído 16.411.410 bytes; SHA-256 `5c1e2c290de83cc915189ec3c22d02038dea2466f37537c2c635c5e0654b3acb`.
- Reports artifact ID `15790527592`; ZIP 81.953 bytes.
- Artifacts com expiração informada em 18/12/2026.
- APK: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790687453
- Reports: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790527592
- Esse build valida apenas o SHA `776d644`; não valida Thermal Guardian, JankStats ou RemoteControlPinVault que foram adicionados depois.
