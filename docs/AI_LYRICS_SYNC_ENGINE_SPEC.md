# Lyravoxen AI Lyrics Sync Engine — Windows Specification

Status: approved design; implementation in progress.
Scope: Windows desktop application only (`src/Lyravoxen.Desktop`). The Android/APK project and all Android paths/workflows are out of scope and must remain untouched.
Working branch: `feature/ai-lyrics-sync-engine`.
Base branch: `main` (read-only; no merge or direct commits).

## Product goal

Add an automatic, reusable word-level lyrics synchronization engine without replacing or regressing existing playback, lyrics, projection, Holyrics, requests, queue, library, or remote-control behavior.

The engine must prepare synchronization before playback whenever a lawful, accessible reference recording and lyrics are available. When no pre-play reference is available, it may prepare during first playback and persist the result for later uses. Do not claim a sync is validated merely because analysis completed.

## Placement in the Windows UI

1. Add a new `✨ Assistente IA` tab inside the existing right-side `SyncTabs` control on the `▶ Ao vivo` workspace, alongside existing synchronization/manual/history/library tabs. This is the main AI Sync Studio.
2. Add compact analysis state and result summaries to the existing `▶ Ao vivo` link/load area and player status; do not replace existing controls.
3. Add analysis state to the existing `＋ Próxima música` panel, where preparation already occurs.
4. Add per-request analysis status/actions to the existing Windows `📥 Pedidos` cards.
5. Extend the Windows-hosted remote-control web interface so every route that can prepare, queue, or immediately play a song reports/starts the same engine. Do not change the Android APK project.
6. Update contextual F1/help entries for Ao Vivo, Pedidos, Próxima música, Biblioteca, and Celular/remote-control documentation to describe only features actually implemented.

## Verified song-entry and playback routes

- Ao Vivo: `YoutubeUrlBox` -> `LoadYoutube_Click` -> `LoadVideoAsync`.
- Próxima música: embedded browser -> `PrepareNext_Click`; then `PlayNextPrepared_Click`.
- Pedidos window: `PrepareRequestAsNext` -> next-song state -> `PlayNextPrepared_Click`.
- Remote control: request selection (`RequestPickForRemote`), library selection (`LibraryPickForRemote`), pasted URL (`SetNextFromUrlForRemote`), and queue additions (`QueueAddForRemote`).
- Queue promotion: `PromoteQueue`; automatic advance: `MaybeAutoAdvance` -> `PlayNextPrepared_Click`.
- History: `HistoryList_SelectionChanged` -> `LoadVideoAsync`.
- Library: `LibrarySong_SelectionChanged` -> `LoadVideoAsync`; offline MP3/WAV uses `PlayLocalAudio` and must receive the same sync-profile lookup/clock integration.
- The main player has two direct YouTube load paths (`LoadYoutube_Click` and `PlayNextPrepared_Click`); keep both routed through the same idempotent engine coordinator.
- Remote controls are served by the Windows desktop process (`RemoteControlServer` and the `MainWindow.Remote*` handlers). Update this Windows-hosted interface only; do not modify the Android APK project.
- The Requests window's `OpenRequest` only opens a URL; `PrepareRequestAsNext` is the playback-preparation path. Do not mistake opening a link for loading it into the player.
- Route every eligible source through one idempotent engine entry point and verify that queue promotion/auto-advance do not launch duplicate analysis jobs.

## Online/offline operating modes and compact search

- The AI must have three explicit operating modes: Offline, Online, and Hybrid.
- Offline mode must not make network calls. It searches the local library, lyrics, history, cached metadata, and locally stored synchronization profiles. Local audio analysis uses installed local models.
- Online mode may use embedded web search and approved lyric/reference sources. Network-dependent results must be clearly marked as online.
- Hybrid mode checks local profiles/cache first, then offers online lookup if a connection exists; any accepted result is saved locally for later offline use.
- Add a compact floating search window opened from the `✨ IA` toolbar button, without navigating away from the current workspace or interrupting playback. It has separate `Buscar offline` and `Buscar online` actions and displays local matches from the library.
- Add a dedicated `✨ Assistente IA` subtab inside the existing `SyncTabs` area as the home/status view. It explains model readiness and opens the same compact search window.
- The current Windows implementation already contains `LiveAudioTranscriptionService`, which uses Whisper.net and downloads `ggml-base.bin` on first use into `%LOCALAPPDATA%\\Lyravoxen\\Models`. Once present, the model is used locally; it does not upload captured audio. The compact UI must show whether this model is installed.
- Important limitation: the existing Whisper.net live transcription is local speech recognition, not by itself a complete forced word-alignment solution for sung lyrics. Word-level forced alignment, pitch/tempo matching, shortened-arrangement matching, and vocal-reference transfer remain separate engine work.
- Model downloads are one-time setup requirements, not runtime online dependencies. The app must explain this before download, provide progress/cancel/retry, verify file integrity, and never attempt network access when Offline mode is explicitly selected.
- Heavy optional tools such as Demucs must be separately installable/optional and downloaded only with user consent. Keep a lightweight CPU-first profile for older PCs; do not bundle multi-gigabyte weights into the basic installer by default.

## Matching requirements

- Same composition across original pitch and transposed versions (including one/two semitones or a full tone lower/higher).
- Shortened arrangements, removed verses/choruses, different introductions/outros, tempo changes, and live edits must be handled by segment/sequence alignment rather than assuming equal duration or a fixed offset.
- Prefer a recording/arrangement fingerprint and metadata (title, composer, artist, channel, duration) together; no single identifier is authoritative.
- For instrumental playback, align against a suitable vocal reference when one exists, then transfer word timings to the instrumental using robust chroma/beat/DTW or equivalent alignment. Detect low-confidence/non-matching sections instead of inventing word timings.
- Preserve the original lyrics and existing confirmed synchronization. Store distinct profiles per arrangement/recording fingerprint; never overwrite a validated profile with a lower-confidence candidate.
- Support word start/end timestamps, while retaining legacy phrase-level `LyricCue` compatibility and current projection line/block settings.
- Configurable lead-in/anticipation (default proposal: 2 seconds), configurable words per block, and seek/pause/resume/restart handling tied to the actual player clock.

## Candidate technology stack (evaluate versions, licenses, maintenance, Windows compatibility)

- Word alignment: WhisperX forced alignment; evaluate ELYSY as an integration/reference, not as a blind dependency.
- Vocal/instrument separation: Demucs or maintained compatible fork; only when a reference audio file is legitimately available.
- Music identity: Chromaprint/AcoustID where suitable; metadata and local cache remain available when offline.
- Version/arrangement matching: chroma features + Dynamic Time Warping and beat/tempo-aware segment alignment; compare alternatives with real playback samples.
- Lyrics discovery: existing LyricsPreviewService/catalog/Vagalume flow first; add only sources with acceptable terms, reliability, and no mandatory paid API.
- Runtime: Windows C# orchestration and persistence; external Python/model workers only if packaging, CPU compatibility, lifecycle, and fallback behavior are validated.

No paid API or subscription may be required. Heavy models must be optional/lazy-loaded, with CPU fallback and a graceful path for older Intel processors. No unsupported extraction of YouTube streams; use user-provided/local audio or lawful accessible reference sources.

## Persistence and completion semantics

- Save the generated word-level synchronization immediately after a successful alignment, before playback if pre-analysis succeeds.
- Persist a profile keyed by composition identity + arrangement/audio fingerprint + lyrics revision + engine/model version.
- Store provenance, timestamps, confidence, validation state, source/reference identity, and any manual corrections.
- Atomic write (temporary file then promote), backup/rollback, schema versioning, and corruption recovery.
- Distinguish `Prepared`, `NeedsReview`, and `Validated`. Analysis complete is not synonymous with validated.
- A user-confirmed or manually corrected profile is protected from automatic overwrite.

## Non-regression constraints

- Do not remove or rewrite working existing features.
- Do not change `main`, merge, or touch Android/APK project files, workflows, package configuration, or minSdk.
- Integrate by additive adapters and shared service calls; preserve legacy phrase cues and current manual synchronization.
- Keep current YouTube player behavior and official embedded player policy.
- Update help and tests whenever user-visible behavior changes.

## Validation plan

Test at minimum: exact same recording; one semitone and two semitones transposed; one full tone lower; shortened version; removed/repeated chorus; tempo change; instrumental playback with vocal reference; no vocal reference; live/canted version; low-quality/ambiguous title; no internet; cached repeat; pause/seek/backward seek; auto-advance; requests; remote request/library/URL/queue; local MP3/WAV; existing validated phrase cues; Holyrics and local projection.
