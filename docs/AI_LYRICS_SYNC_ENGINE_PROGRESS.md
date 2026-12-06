# AI Lyrics Sync Engine — Progress Record

Updated: 2026-12-06
Repository: https://github.com/jabesguitar/Lyravoxen
Working branch: `feature/ai-lyrics-sync-engine`
Base: `main` (read-only)

## User-approved scope

- Windows desktop only.
- Android/APK project must not be modified.
- Add the feature without changing or removing existing working behavior.
- Recognize transposed versions (including one/two semitones and a full tone lower/higher).
- Recognize shortened arrangements and removed/repeated sections.
- Produce word-level timing, save a reusable sync file/profile immediately after successful analysis, preferably before playback.
- Apply the same engine to all Windows routes that can load, prepare, queue, or play a song.
- Update contextual Help/F1 whenever the feature is introduced.

## UI placement approved

Main AI Sync Studio: new `✨ Assistente IA` tab inside the existing right-side `SyncTabs` on `▶ Ao vivo`.
Compact status: Ao Vivo link/load area and player status.
Preparation status: `＋ Próxima música`.
Per-item status: Windows `📥 Pedidos` cards.
Remote status/actions: Windows-hosted remote-control UI only, not the Android APK.

## Verified routes from current Windows source

- Ao Vivo link: `LoadYoutube_Click` -> `LoadVideoAsync`.
- Prepared next song: `PrepareNext_Click` -> `PlayNextPrepared_Click` -> `LoadVideoAsync`.
- Requests window: `PrepareRequestAsNext` sets next song; actual play uses `PlayNextPrepared_Click`.
- Remote requests: `RequestPickForRemote` -> `PrepareNextForRemote`.
- Remote library: `LibraryPickForRemote` -> `PrepareNextForRemote`; immediate play calls `PlayNextPrepared_Click`.
- Remote pasted YouTube link: `SetNextFromUrlForRemote` -> `PrepareNextForRemote`.
- Remote queue: `QueueAddForRemote`; `PromoteQueue` promotes next; `MaybeAutoAdvance` plays automatically.
- History: `HistoryList_SelectionChanged` -> `LoadVideoAsync`.
- Library YouTube item: `LibrarySong_SelectionChanged` -> `LoadVideoAsync`.
- Offline library audio: `LibrarySong_SelectionChanged` -> `PlayLocalAudio`; must be included in profile lookup and playback-clock integration.
- Requests `OpenRequest` opens the URL but is not itself a player route.

## Changes made on working branch

1. Added `docs/AI_LYRICS_SYNC_ENGINE_SPEC.md` (approved architecture, UI placement, matching requirements, candidate technologies, persistence, non-regression and validation plan).
2. Added `Models/WordCue.cs` (word start/end timing model; legacy `LyricCue` retained).
3. Added `Models/SyncProfile.cs` (arrangement-specific profile, confidence and Prepared/NeedsReview/Validated status).
4. Added `Models/MusicFingerprint.cs` (metadata and audio fingerprint fields).
5. Added `Services/SyncProfileStore.cs` (atomic JSON profile persistence with temp-file promotion and validation).
6. Expanded the spec with history/library/offline audio, remote, queue promotion and auto-advance routes.

## Latest branch commits

- `94c5b8d7953e52f839341edf8bf91c8ee8176d30` — initial architecture specification.
- `4ca485dd3863b1d6cd769524ca52896cc89a0350` — WordCue model.
- `0d2892b8dd5e050a67da6c502938c9acf366ff79` — SyncProfile model.
- `00841c878e5222271983ac1412b0ba5627600576` — MusicFingerprint model.
- `9f74be5ee19d191342996f40d04fa10436d1105d` — atomic SyncProfileStore.
- `b75511438f1f95595b2c4d5ce4725bd53ffe3700` — expanded route map.

## Current stage and pending work

Stage: foundation models and persistence added; UI and engine orchestration are not yet integrated.

Next:
1. Inspect project test structure and current persistence conventions.
2. Add unit tests for word cue normalization, profile identity, atomic save/load and malformed files.
3. Implement a single idempotent Windows engine coordinator and profile lookup.
4. Integrate preparation into all verified entry routes without duplicate jobs.
5. Add the Assistente IA subtab and compact status surfaces.
6. Integrate word-level timeline with existing phrase cue projection, seek/pause/resume and Holyrics.
7. Add pitch/tempo/shortened-arrangement alignment pipeline and evaluate models/licenses/CPU fallbacks.
8. Update F1 Help and test every route listed above.
9. Run Windows build and test workflows on this branch; record actual results.

## Safety / integrity

- No direct changes to `main`.
- No Android/APK paths or workflows changed.
- No merges performed.
- No claim that the new engine is functional or tested yet; only the foundation files and specification have been committed.
