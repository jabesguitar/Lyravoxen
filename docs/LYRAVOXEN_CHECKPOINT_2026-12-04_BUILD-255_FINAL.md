# LYRAVOXEN ANDROID / DESKTOP DeX — CHECKPOINT FINAL 04/12/2026

## 1. Estado exato do repositório
- Repositório: https://github.com/jabesguitar/Lyravoxen
- Branch autorizada: `feature/android-foundation`
- HEAD remoto: confirmar no início da próxima sessão; último commit de código desta sequência: `82ec01c62de8381028100c0368403157d047d1ae`.
- Último commit de código Android nesta sequência: `82ec01c62de8381028100c0368403157d047d1ae` (teste concorrente do RemoteControlPinVault).
- Não alterar `main`, não alterar Windows, não fazer merge. minSdk 23. Sem root/Shizuku/serviços pagos.

## 2. Build #254 — aprovado
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124
- Commit: `75d0ba7be33f867f6f7857552d58c6bda1165b3f`
- Unitários 50/50; instrumentados 17/17; zero falhas/erros/ignorados.
- APK artifact 15777249784; reports 15779835043.

## 3. Build #255 — aprovado e analisado
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317
- Commit testado: `776d6443b4609d568e43059d9978a5885ad3affa`.
- Job 144727453447: completed / success.
- Unitários: 50 testes, 0 failures, 0 errors, 0 skipped.
- Instrumentados: 17 testes, 0 failures, 0 errors, 0 skipped; exit code 0.
- APK artifact ID 15790687453; ZIP 15.780.599 bytes; APK interno 16.411.410 bytes.
- APK SHA-256: `5c1e2c290de83cc915189ec3c22d02038dea2466f37537c2c635c5e0654b3acb`.
- Reports artifact ID 15790527592; ZIP 81.953 bytes.
- Retenção informada: até 18/12/2026.
- [APK #255](https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790687453)
- [XML/relatórios #255](https://github.com/jabesguitar/Lyravoxen/actions/runs/47239595317/artifacts/15790527592)

**Importante:** #255 valida apenas o commit 776d644. Não valida o código adicionado depois.

## 4. Implementações posteriores ao #255 — CI pendente

### 4.1 Thermal Guardian / histerese
- Commits: 4ababb9 policy; 90bf3e2 testes; d048d39 integração AndroidPowerMonitor; 27d824c cooldown após restart; 194d962 IntRange corrigido.
- Entrada imediata status >= MODERATE; saída após 30s contínuos NONE/LIGHT; reaquecimento reinicia cooldown; status desconhecido não limpa proteção.
- Handler delayed único; sem polling contínuo.
- Harness local Kotlin 1.9.0 passou 10 assertions.
- CI Android/Gradle ainda não localizado.

### 4.2 Freeze Guardian / JankStats
- Commits: 0eddd7e dependency; 74022ad MainActivity lifecycle; f2be385 FrameHealthMonitor; bb7836c testes.
- Dependência androidx.metrics:metrics-performance:1.0.0.
- Métricas em memória: total frames, jank frames, frozen >=700ms, max frame duration.
- Callback por frame O(1), AtomicLong, sem I/O, logs por frame, alocações de listas ou retenção do FrameData.
- Tracking ativo apenas enquanto MainActivity está ativa; resumo agregado apenas em debug ao parar.
- Monitor ainda não acompanha Presentation externa.
- Harness local com stubs/Kotlin 1.9.0 passou 6 assertions.
- CI Android/Gradle ainda pendente.

### 4.3 PIN remoto protegido localmente
- Commits: a3432a8 vault; d60498b testes; 066d557 integração inicial; cff2b8b callbacks; 76f80d6 Mutex; 0c88c06 debounce; 1e5a376 teste concorrente; 82ec01c correção de imports do teste.
- RemoteControlPinVault usa AES/GCM e Android Keystore com alias dedicado.
- Migra `pc_pin` legado para `pc_pin_enc_v1`; remove plaintext somente após ciphertext commit confirmado.
- Operações load/save/clear/hasLegacy serializadas por Mutex em Dispatchers.IO.
- MainActivity não lê nem grava mais PIN em texto simples; load assíncrono e persistência com debounce de 600ms.
- Testes instrumentados: round-trip sem plaintext, migração, clear e concorrência.
- CI Android/Gradle ainda pendente.

### 4.4 Risco de transporte ainda aberto
- RemoteControlClient ainda envia PIN em GET query string e permite HTTP.
- Keystore protege o PIN em repouso, não durante transporte.
- Correção completa requer servidor Windows aceitar POST/body ou Authorization header + TLS/pairing.
- Windows está fora do escopo; não alterar nesta etapa. Ver `docs/ANDROID_SECURITY_AUDIT_2026-12-04.md`.

## 5. Auditorias e descobertas

### SharedPreferences
MainActivity ainda lê sincronamente outras preferências: `light`, `pc_address`, `offline_request_ttl_days`, `requests_url`, `requests_auto`, `local_audio_uris`, `local_audio_name`. PIN já foi retirado da leitura síncrona. Próxima etapa: inventário de todos os call sites no módulo Android e migração Preferences DataStore estável, preservando chaves, defaults, SAF URI grants e rollback. Não migrar sem testes de upgrade.

### Desktop externo
- ExternalDesktopController ainda usa Presentation e fecha em Activity.ON_STOP.
- Manifest não declara ExternalDesktopActivity.
- API26+: ActivityOptions.setLaunchDisplayId + FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS; capturar SecurityException/OEM limitations.
- API23–25: Presentation fallback, sem prometer independência total.
- Compartilhar estado por repository/StateFlow, nunca Views/Window/LifecycleOwner.
- Player/MediaSession únicos continuam no LocalAudioService; Activities controlam via MediaController.

### Áudio
- LocalAudioService usa ExoPlayer + MediaSession em MediaSessionService. Não duplicar Player. Stress tests com alternância de app/monitor pendentes.

## 6. Pesquisa tecnológica gravada
- `docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md`
- `android/performance-samples`: JankStats, Macrobenchmark, Microbenchmark, Baseline Profiles, Compose tracing.
- `android/platform-samples`: amostras de APIs Android, não código pronto para produção.
- `android/large-screen-codelabs`: keyboard/mouse, resize e large screens.
- `androidx/media`: Media3/ExoPlayer/MediaSession.
- Thermal API: headroom API30 e thresholds OEM API35; respeitar NaN e sampling conservador.
- ComponentCallbacks2 para cache; Preferences DataStore com migração explícita.

## 7. Estado do CI para HEAD atual
- O workflow `.github/workflows/android-build.yml` aceita push, pull_request e workflow_dispatch.
- A integração GitHub desta sessão não expôs uma ação de workflow_dispatch e commits criados via API não retornaram runs associados.
- Foi criado um PR DRAFT #14 somente para tentar disparar validação; nenhum run apareceu e o PR foi fechado sem merge. Não há PR aberto criado nesta continuação.
- Portanto, o HEAD atual da branch deve ser confirmado no início da próxima sessão; o último commit de código conhecido é `82ec01c` e as implementações Thermal/JankStats/RemotePinVault ainda precisam de CI oficial.
- O usuário pode disparar manualmente Actions → Android APK build → Run workflow → branch `feature/android-foundation`. Não considerar aprovado até revisar build, XML e APK.

## 8. Próximas etapas executivas
1. Disparar/obter CI para HEAD atual; corrigir compile, lint/test, instrumentação ou falhas do APK.
2. Fechar qualquer regressão de RemoteControlPinVault/JankStats/Thermal antes de mais dependências.
3. Preferences DataStore: inventário completo e migração idempotente, PIN já isolado em Keystore.
4. Completar Thermal Headroom API30+ e OEM thresholds API35.
5. Freeze Guardian: UI state em JankStats, perfetto/FrameTimeline, Macrobenchmark e Baseline Profiles.
6. Memory Guardian com ComponentCallbacks2 e cache registry real, sem tocar player/arquivos persistidos.
7. ExternalDesktopActivity API26+ com fallback Presentation API23–25; testes de lifecycle e hotplug.
8. Media3 long-run stress 30–120min, Adaptive Rendering, USB/rede/recovery, ApplicationExitInfo.
9. Homologação física em Moto G32, Redmi Note 13, Moto G9 Play, Moto G7 Play e Samsung antigo + docks/monitores reais.

## 9. Protocolo de execução contínua do usuário
Não parar por pequenas incertezas ou tarefas rotineiras. Decisões técnicas reversíveis devem ser tomadas, documentadas e testadas sem pedir aprovação a cada passo. Interromper apenas por risco de perda de dados, segurança/privacidade, licença, decisão irreversível ou dependência real de hardware/credencial/ação do usuário. Sempre atualizar RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md e docs de etapa; gerar checkpoint e comando para próxima conversa antes do limite.

## 10. Comando para próxima conversa
CONTINUE O PROJETO LYRAVOXEN ANDROID / DESKTOP DeX DO HEAD REAL ATUAL (CONFIRME O SHA REMOTO ANTES DE EDITAR) NA BRANCH feature/android-foundation. Leia RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/LYRAVOXEN_CHECKPOINT_2026-12-04_BUILD-255_FINAL.md, docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md, docs/ANDROID_SECURITY_AUDIT_2026-12-04.md, docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md, docs/ANDROID_IO_MAIN_THREAD_AUDIT_2026-12-03.md e docs/ANDROID_BUILD_INDEX.md. Build #255/run 47239595317 está aprovado somente para 776d644: 50/50 unitários, 17/17 instrumentados, zero falhas/erros/ignorados, APK artifact 15790687453, reports 15790527592, SHA256 APK 5c1e2c290de83cc915189ec3c22d02038dea2466f37537c2c635c5e0654b3acb. HEAD atual inclui ThermalGuardHysteresis, JankStats/FrameHealthMonitor e RemoteControlPinVault; todos posteriores a #255 e ainda sem CI. Primeiro obter CI oficial para HEAD e corrigir falhas; workflow .github/workflows/android-build.yml tem workflow_dispatch, mas integração atual não expõe dispatch. Depois DataStore, Thermal Headroom/OEM thresholds, Memory Guardian, ExternalDesktopActivity API26+ com Presentation fallback API23–25, Media3 continuidade, Adaptive Rendering, USB/rede/recovery, profiling e homologação física. Não reconstruir. Preservar minSdk23, áudio/MediaSession, fila, letras/sync, Bíblia, Pedidos/ACKs, Biblioteca Offline. Somente feature/android-foundation; não alterar main/Windows; não fazer merge. Avançar com autonomia; parar só por risco factual, destrutivo, privacidade/segurança, licença ou decisão irreversível.
