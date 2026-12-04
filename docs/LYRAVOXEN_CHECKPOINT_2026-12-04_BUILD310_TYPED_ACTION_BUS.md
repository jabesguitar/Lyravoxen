# Lyravoxen Android — Checkpoint Build #310 / Typed Action Bus

**Data:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Código validado:** `32c8e0c45338e24ca029ca967f940ae602349462`  
**HEAD documental prévio:** `22c35001389d6d9aa836aeccec5f1539291c2687`  
**Build:** [#310 / run 47254342528](https://github.com/jabesguitar/Lyravoxen/actions/runs/47254342528) — **SUCCESS**.

## Resultado CI
- Job Build Android APK completed/success.
- Kotlin/Compose compile: success.
- Android instrumentation emulator stage: success; log confirms 24 instrumented tests started and finished.
- APK `assembleDebug`: success.
- APK artifact: `15803712644`, 16,690,916 bytes; ZIP SHA-256 `d218b75aad431c8506191ff1af42da03eae8436c3a14c9b0fd968c9035c5cb61`.
- Test reports artifact: `15803752648`, 101,945 bytes; ZIP SHA-256 `04678d659c95e05df7c8bf26313c93e79fa4c19341a328fe6912e504bcd30cc1`.
- Artifacts expire 18/12/2026.
- The reports archive contains XMLs; the exact unit test total, skipped/failure count, and full aggregate are not yet extracted. Do not claim 91/91 for #310 before parsing XML.
- No D8 Kotlin metadata warning was observed in the inspected tail; the full log should be scanned before declaring absolute absence.

## Code validated in #310
- `ExternalDesktopActionBus` uses `Channel.BUFFERED` + `receiveAsFlow()`.
- Typed actions implemented: `SelectWorkspace(section)`, `StepLyricsBlock(delta)`.
- Unit test added: `typedDesktopActionsAreDeliveredWithoutRetainingUiOwners`.
- `ExternalDesktopActivity` dispatches typed events and connects MediaController to existing LocalAudioService; does not create another ExoPlayer/MediaSession.
- Current architecture still has dual mutation: external Activity updates snapshot directly and emits event, while MainActivity has its own state and collector. Remove this dual authority in next slice.
- DesktopWorkspace is only a snapshot shell; full MainPanel is not migrated.

## Existing services and policies to preserve
- Bible: `BibleRepository` with local SharedPreferences cache, version list, IO network.
- Requests: `CloudRequestsClient` and `CloudRequestStore`, bearer token, version cursor, parsing/merge/dedupe and explicit command ACK policy. Do not bypass authorization/ACK.
- Offline: `OfflineRequestStore`, app-private managed paths, HTTPS only, MIME and file signature validation, bounded downloads, SHA-256, TTL 7/14/30, SAF import, expiration cleanup. Removing offline copy must not delete inbox request.
- Audio: one existing `LocalAudioService` / MediaSession / ExoPlayer; external/main windows use MediaController.

## Next implementation sequence
1. Download and parse report artifact #310; record exact unit+instrumented totals and skipped/failures.
2. Introduce Application-scoped `DesktopRepository` (applicationContext only), immutable `DesktopUiState` StateFlow, reducer, and typed dispatcher.
3. Make both Activities observe the same state and submit commands; repository, not MainActivity collector, is the stable command consumer.
4. Port workspace/lyrics first; add tests for delivery with MainActivity STOPPED/recreated and single state authority.
5. Port Bible actions through BibleRepository with IO/busy/error state.
6. Port Requests actions while preserving bearer token, merge/version and ACK policy.
7. Port Offline actions while preserving HTTPS/MIME/hash/TTL/SAF/managed path behavior.
8. Port remote-control actions with existing auth and error reporting.
9. Migrate MainPanel shared composables to DesktopUiState + dispatcher without captured MainActivity/lambda.
10. Keep unique MediaSession and validate lifecycle, audio continuity, memory, ANR/freeze, frame health, thermal and physical hardware.

## Open risks / acceptance
- No physical device/monitor has been homologated.
- MainPanel full parity not implemented.
- External action flow must work when MainActivity is stopped/destroyed.
- Activity API26+ + Presentation API23–25 fallback must remain.
- CI green does not equal hardware approval.
- No paid API, no main/Windows changes, no merge, keep minSdk 23 where feasible.
- Group vertical implementation + tests + docs to avoid multiple unnecessary CI runs. Never lower test coverage.

## Progress
Prior documented weighted estimate: 42% global; P0 57%, P1 45%, P2 23%, P3 0%. Retain as last registered metric, but mark **not recalculated after #310** until XML count and roadmap weights are reconciled. No physical homologation.

```text
Global: 42% last recorded — not recalculated after #310
P0 Stability          57% [█████▌----]
P1 Essential flows    45% [████▌-----]
P2 Expanded parity    23% [██▎-------]
P3 Physical validation 0% [----------]
Base: 04/12/2026; branch feature/android-foundation; code 32c8e0c; run 47254342528.
```

## Required files for continuation
Read and update together:
- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/CONTINUITY_AND_QUALITY_PROTOCOL.md`
- `docs/ANDROID_ACCELERATED_DELIVERY.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
- `docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md`

**Next command:** Continue Lyravoxen Android from verified HEAD of `feature/android-foundation`. First parse #310 reports artifact 15803752648 for exact test totals. Then implement the Application-scoped DesktopRepository + DesktopUiState + reducer/dispatcher in one cohesive code-and-test batch. Fix the dual-authority state issue; make desktop commands work while MainActivity is STOPPED. Port lyrics/workspace first, then Bible, Requests, Offline, remote control. Keep one MediaSession/ExoPlayer, keep Presentation fallback, preserve all security/data policies, minSdk 23, no paid services, no main/Windows/merge. Run full CI on exact code SHA. Update all continuity files and a new checkpoint after the milestone; confirm remote HEAD and show honest weighted completion graph. Continue execution, do not stop at planning.

## Follow-up code batch — run #311 pending

- Code commit: `d999ede31039b9a75b069b0c79de952f44b7babe`.
- Change: ExternalDesktopActionBus.dispatch now applies the action to ExternalDesktopSessionStore.reduce before notifying the MainActivity collector. ExternalDesktopActivity no longer mutates snapshot directly for SelectWorkspace/StepLyricsBlock.
- Reducer persists workspace selection and lyric block navigation in process-scoped StateFlow even when MainActivity collector is stopped.
- Added two unit tests for reducer behavior without MainActivity collector.
- CI run #311: `47256417103`, currently in progress at Gradle setup; emulator SDK installation completed successfully. Compile/instrumentation/APK not yet reported.
- This is a partial reducer milestone, not full DesktopRepository/Application-scoped migration. Do not increase weighted project completion until CI passes and roadmap items are scored.


## Registro final complementar — 04/12/2026

A causa da #311 foi confirmada pelo relatório XML: o teste `typedDesktopActionsAreDeliveredWithoutRetainingUiOwners` recebeu um evento anterior `StepLyricsBlock(delta=1)` em vez do esperado `SelectWorkspace("Bíblia")`. Total da suíte unitária: 70 testes, 69 aprovados, 1 falha, 0 erros e 0 ignorados. A compilação Kotlin passou; o step agregado falhou devido ao teste, e instrumentação/APK foram pulados.

A correção subsequente removeu o Channel buffered e tornou o StateFlow compartilhado o mecanismo de observação; MainActivity agora coleta o snapshot process-scoped. Novos testes cobrem coletor tardio, observação ativa, limites de índice e navegação. Código HEAD conhecido: `18044ad9f3424f93a320228279cecc7e48b7aece`. Build #315, run `47256821876`, está em andamento.

Pesquisa de tecnologias open source, arquitetura alvo, plano de execução, comandos e progresso está em `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`. O último progresso global validado continua 42%, congelado até CI verde.


## Aditivo — build #316 aprovada

Run 47257311688, SHA f6843a2f65c2bf53028d90c7184f54638129be67, SUCCESS. 71 unitários + 24 instrumentados = 95/95; APK artifact 15804262713, reports 15805703366; APK extraído SHA256 3924c41bbea395f061da12e0737cce46cb46c0c77db8f691f3b766dff733c6f2. A correção determinística do StateFlow está validada. Próximo lote: reducer atômico/overflow e teste concorrente, depois DesktopRepository e DevicePowerRepository.


## Aditivo — build #317 aprovada

Run 47258413538, SHA 1a0bbde1b3283f79baa43b5cfe5fa98390044396, SUCCESS; 74 unitários + 24 instrumentados = 98/98. APK artifact 15804568878, reports 15804923929; APK extraído SHA256 e899b3ffbf6c6c049fda5c1a9b9ab07493c5dc5e19488980ebc4e1d894a62d5a. Reducer atômico, Long overflow-safe, concorrência e Help DisplayLink foram validados.
