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


## Automatic preparation workflow — approved product direction (2026-12-06)

The normal song workflow must not require the operator to open the AI assistant, search by title/artist, choose a search result, or press a separate load-selected-song action. Automatic preparation is a background capability attached to existing song-entry events.

### One shared preparation coordinator

Every eligible Windows route submits a normalized song candidate to one idempotent coordinator. Its identity key should combine a stable YouTube video ID or local media identity, normalized metadata, lyrics revision when known, and arrangement fingerprint when available. Duplicate submissions from queue promotion, auto-advance, request preparation, or the player must join/reuse the same in-flight job instead of starting another analysis.

The coordinator should expose observable stages: Received/queued; identifying recording and arrangement; looking up a saved sync profile; finding/loading lyrics; aligning words/matching arrangement; saving profile; Ready, NeedsReview, or Failed.

Prioritize current live track first, explicitly prepared next track second, received requests third, and background library enrichment last. Detailed diagnostics belong in AI Sync Studio.

### Entry behavior

- Ao Vivo: when the user submits a YouTube URL, start playback loading immediately and submit the candidate to preparation in parallel. Do not wait for AI before the player starts.
- Próxima música: when the operator chooses the existing Prepare action, start/reuse preparation immediately while the current song continues. Play Next consumes prepared state and must not restart completed work.
- Pedidos: when a new request is imported from cloud/form/clipboard, enqueue background preparation automatically. Preparing it as next promotes priority and reuses the same job.
- Biblioteca/Histórico/Controle remoto/Fila: use the same coordinator and profile lookup. Local MP3/WAV uses a local-media identity and the same playback-clock adapter.
- If a matching validated profile exists, apply it immediately. If the recording differs, keep a separate arrangement profile. If confidence is low, mark NeedsReview and preserve the previous validated profile.

### Live-event guarantees

Preparation must never block player startup, projection, Holyrics updates, pause, seek, or playback. Cancellation is reference-counted: removing a request must not cancel a job still referenced by another queue item or active track. Apply only results belonging to the current player/session identity; late results from an old song must not alter the current projection. Use bounded concurrency and CPU-aware scheduling. Heavy optional models must not run automatically on an older PC during a live event unless explicitly enabled. Network lookup is best-effort and must time out/fall back to local cache. Explicit Offline mode makes no network requests. A prepared profile is not automatically Validated. Preserve manual edits and user-confirmed profiles. Never obtain or extract YouTube media streams through unsupported methods; analyze local/user-provided audio or lawful accessible references.

### No forced result selection in the normal path

Normal path: paste/load/receive → automatic identity and cache lookup → automatic lyrics lookup → automatic preparation → persist → ready for playback. Ask the operator only when identity is genuinely ambiguous, multiple plausible lyric versions conflict, a source requires an explicit choice, or confidence falls below the safe threshold. If the system cannot finish before playback, play normally and continue preparation in the background.

### Distinction from the separate AI assistant

The AI assistant search panel is an optional operator tool for research and productivity. It must not be a required dependency of automatic song preparation. The automatic coordinator works invisibly from existing tabs and buttons; the assistant panel can help search, explain, summarize, and offer actions without controlling the normal playback path.

## Bible assistant — proposed capability set (not yet implemented)

The Bible tab can have a contextual assistant that works from the Bible text/version already selected by the user, respecting that version's license and source. Proposed actions: find passages by reference/topic/phrase with exact references and source/version labels; compare passages and show cross-references while distinguishing biblical text from AI explanation; draft sermon/study outlines, devotionals, worship-service reading sequences, or thematic verse sets with references; summarize a selected chapter and explain historical/literary context with uncertainty marked; prepare projection-ready verse sequences; suggest connections between service theme, readings, and songs already in the Lyravoxen library; operate offline over locally installed Bible text and local indexes, with online research as a separate opt-in action. Never silently change the selected version, invent a verse, present paraphrase as quotation, or bypass Holyrics/local source licensing.

Suggested UI: a Bíblia com IA side panel with Encontrar passagens, Preparar estudo, Montar sequência de projeção, and Conectar tema às músicas. Keep existing Bible search, version selector, verse selection, and projection controls intact. This is a proposal for the next implementation stage, not an implemented feature.


## Implementation note — first automatic precheck batch (2026-12-06)

The first shared coordinator now exists in `Services/AiPreparationCoordinator.cs`. It deduplicates concurrent lyric-discovery calls by YouTube video ID, limits active lookups to two, and releases completed jobs from its in-flight registry. It is called from the Windows live `LoadVideoAsync` route, next-song preview, and request precheck. The live route does not await the coordinator, so player initialization is not intentionally blocked by the lookup. Existing request import already invokes `PrecheckRequestLyrics`, which routes into the shared coordinator.

This is deliberately a first-stage coordinator for the existing `LyricsPreviewService`; it is not yet the complete AI preparation engine. It does not generate forced word-level timings for sung lyrics, expose a priority scheduler, show progress stages in the live UI, persist an AI sync profile automatically, or integrate every remote/queue/local-audio path. Existing preview/catalog lookup may use network access; explicit offline-mode enforcement is still pending. The next implementation must add explicit mode policy before claiming that this precheck is offline-safe.


## Implemented scheduler and local profile discovery — 2026-12-06

The shared coordinator now has bounded priority scheduling (maximum two workers): CurrentPlayback, NextTrack, Request, Background. Duplicate submissions join one task. A queued task can be promoted by a higher-priority caller; a running task is not duplicated. Each task receives a library snapshot so workers do not enumerate live mutable UI collections.

Before the existing lyric lookup, the coordinator searches local saved sync-profile candidates by normalized composition identity. Candidate discovery is best-effort and cannot block normal lyric lookup if local storage is unavailable. A separate strict store query requires exact arrangement fingerprint and lyrics revision before returning a profile as an exact match.

Important: profile candidates are currently surfaced as candidates only. No profile is auto-applied until the engine can calculate/verify the current arrangement fingerprint. The scheduler orders lyric-discovery jobs; it is not yet the sung-audio word-alignment engine.

Deterministic regression tests were added to the existing console test project for priority order, queued-job promotion, duplicate coalescing, damaged profile-file tolerance, exact arrangement/revision matching, and composition-key normalization. They have not yet been executed because no .NET build/test run was available during this implementation session.


## Additional route/status implementation note — 2026-12-06

The coordinator exposes queued/running state and effective priority by video ID. Windows request cards and remote queue items use that state to distinguish waiting from active preparation. Local MP3/WAV playback performs an offline lookup of saved composition profiles and reports candidates in the live workspace. The local audio lookup is guarded against stale completion when another file becomes current. As with YouTube profile candidates, local profiles are not applied without exact arrangement identity; local audio fingerprint extraction and automatic word-cue application remain future work.


## Explicit preparation mode implementation — 2026-12-06

The Assistente IA tab now has a persisted mode selector: Offline, Hybrid, Online. Offline uses `LyricsPreviewService.CheckLocal` and does not invoke either network-capable lookup delegate, including when the operator forces a refresh. Hybrid uses the local-first lookup with online fallback. Online uses `CheckOnlineAsync`, which queries external metadata/catalog sources directly. The mode is persisted atomically under the current Windows user's LocalAppData. Job identity includes the selected mode, so Offline work cannot join a network-enabled job for the same video. An OfflineNotFound cache result is ignored by Hybrid's cache gate so a later Hybrid attempt can still use the network.

The offline guarantee applies to the automatic preparation coordinator. The separate compact panel's explicit `Buscar online` action remains online by design; users choose that action intentionally. The initial Whisper model download is still a one-time setup requiring internet, and the UI explains that separately.


Offline guard: when Offline is selected and the Whisper model is missing, automatic recognition now stops before `EnsureModelAsync` and does not start a download. The operator is told to install the model once under Hybrid/Online with internet, then return to Offline. A consent-driven model manager with progress, cancellation, retry and integrity verification remains required.


Validated profile protection: `SyncProfileStore.SaveAsync` now reads any existing profile with the same profile ID before writing. It rejects replacing a `Validated` profile with a non-validated state or lower confidence. The store also exposes overloads using the default Windows LocalAppData profile directory. Atomic temp-file replacement remains in place. Runtime alignment and fingerprint generation are still required before this persistence protection can be exercised by the full automatic engine.


## Word-to-phrase projection adapter

`Models/WordCueProjectionAdapter` now converts valid word-level start/end cues into legacy `LyricCue` phrase entries. It groups by configurable maximum words, terminal punctuation, and inter-word gap; each phrase cue starts at the first word's real timestamp. It is a deterministic projection compatibility adapter only and never invents word timings. Actual sung-audio alignment, arrangement fingerprint verification, and safe application of a validated profile remain separate implementation work.


The first Whisper model download now requires explicit operator confirmation; refusing leaves playback available and does not start recognition. After successful installation, the local-model readiness indicator updates immediately. Percentage progress, dedicated cancel/retry controls, and integrity/hash verification are still pending.


## Preparation status feed and result cache (2026-12-06)

The coordinator exposes a thread-safe `AiPreparationStatusFeed` and `StatusChanged` event so WPF surfaces can show per-track lifecycle information. Current emitted stages reflect completed operations only: Queued, Identifying, FindingLyrics, Ready, NeedsReview and Failed. LookingUpProfile, Aligning and Saving are reserved stage values, not assertions of implementation.

A disk cache under the Windows user's LocalAppData stores positive lyric discovery results atomically. Its key binds video ID, preparation mode and engine version. Entries include source provenance, schema version, timestamps, expiry, text and legacy cue timings. Offline results cannot read Hybrid/Online entries. Transient NotFound/Error outcomes are never cached.

The cache is deliberately not a sync-profile store and does not change a profile's validation status. It must not be used as proof of an exact audio recording or arrangement.


## Local audio identity and strict profile reuse (2026-12-06)

The Windows local MP3/WAV path may calculate a deterministic SHA-256 fingerprint from decoded mono audio, normalized for gain. This is an exact-content signal for a local recording. It must not be described as a tempo- or pitch-invariant arrangement fingerprint and must not be used to match alternate performances.

A local profile may be reused only when composition key, audio-content fingerprint and deterministic lyrics revision all match, profile status is Validated, confidence is at least 0.90, and no existing/manual cue set would be overwritten. This currently protects the local-audio path; broader recording/arrangement matching remains pending.

Weighted implementation tracking is maintained in `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`.


## ASR token timing draft pipeline

Whisper.net 1.9.1 exposes experimental token-level timestamps through `WithTokenTimestamps()`. Lyravoxen now groups these tokens into recognized words and aligns them in order against the supplied lyric line. Missing words receive no estimated timestamps. A partial alignment carries a proportional confidence score.

These results are saved only as `NeedsReview` profiles with lyrics revision and no arrangement fingerprint. They must not be automatically applied or promoted to Validated. This pipeline is a useful first word-timing draft, but is not a forced aligner and may be less reliable on sung vocals, choir, backing tracks or dense instrumentation.


## Whisper model lifecycle manager

The base model is downloaded from the versioned Whisper.net Hugging Face v4 artifact used by the pinned Whisper.net 1.9.1 downloader. The installer streams to a temporary file, reports percentage/bytes, accepts cancellation, cleans partial downloads, validates exact expected size and SHA-256, then atomically promotes the verified file. Existing model files are verified before reuse. UI exposes retry after a failed or cancelled download.

Do not silently switch the model revision or accept a file whose size/hash differs from the pinned manifest.


## Cache correctness and shared cancellation

- A cached local audio fingerprint is valid only while the source file's size and last-write timestamp match the recorded metadata. Recompute when either changes.
- Fingerprint generation is serialized to one worker to avoid multiple full-file decodes competing on older Windows PCs.
- For Offline and Hybrid discovery, current lyrics already saved in the local library take precedence over an older preparation-cache entry. Offline library items are included.
- A preparation job has waiter references. Cancelling one waiter leaves shared work active for other consumers. If the final waiter cancels while the job is still queued, remove it from the in-flight registry and publish Cancelled. Running shared jobs are allowed to finish rather than disrupting playback.
- Status feed retains at most 200 recent track states.

## Actual emitted status semantics

- `LookingUpProfile`: local saved profile lookup is running.
- `Saving`: positive lyric discovery result is being written to the persistent cache; this does not mean a sync profile was saved.
- `Aligning`: Whisper-recognized token words are being matched to the current lyric line.
- `SavingProfile`: a word-timing draft is being saved with status `NeedsReview`.
- `NeedsReview`: the draft requires human review and an exact arrangement fingerprint before any safe reuse.
- `Aligning` does not assert a music-aware forced alignment. It is the experimental ASR-assisted matcher.


## Weighted progress calculation

Use `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md` as the single percentage source. Its category weights must total exactly 100. The superseded 82% value came from a 108-point table; the corrected current value is 76% complete and 24% remaining.

## Safe local profile review and word playback

New WordCue drafts can include the normalized local audio-content hash. They remain NeedsReview until explicit operator approval. Approval gates: exact composition, exact local audio hash, exact non-empty lyrics revision, minimum 0.90 confidence, valid word cues and confirmation after a timestamped sample preview. No approval is automatic.

A missing lyrics revision causes exact-profile lookup to fail closed. For exact Validated local profiles, a stateless playback clock highlights the current word in the local projection and naturally supports pause and seeks. This feature does not yet provide word-level highlighting to Holyrics or remote playback.


## Whisper model integrity regression

The console suite verifies that a sparse, nominal-size but invalid-hash model is moved to a `.corrupt.*` quarantine path and rejected before any download attempt. The test is offline and deterministic.

## Shared local-audio preparation route

Local MP3/WAV preparation now uses the shared coordinator to compute/refresh fingerprint, retrieve composition candidates, calculate lyrics revision and find an exact Validated profile. No candidate is applied unless all strict identity gates pass.

## Local audio preparation route

MP3/WAV fingerprinting and exact local profile lookup are now routed through the shared preparation coordinator. The local fingerprint is streamed through a temporary spool with incremental SHA-256 and constant memory; its versioned prefix invalidates older caches. File metadata is checked before and after decoding to reject files modified during fingerprinting. This remains an exact local-content identity, not a tempo/key-invariant arrangement fingerprint.


## Latest Windows CI evidence

- CI #1706: full success — Windows build/publish, tests, portable package, Inno Setup installer and artifact uploads.
- CI #1707: build, full tests (including silent/invalid audio temporary-spool cleanup) and portable package passed; installer build/upload was still running at last check.
- Manual Windows playback, physical audio capture and Holyrics projection acceptance remain unverified.


## Final CI evidence

CI #1707 completed Windows publish, tests, portable package, installer build and artifact uploads successfully. The remaining manual acceptance criteria require real Windows playback, physical audio capture and Holyrics/projection.


## Transposition-invariant chroma candidate signature

Local fingerprint generation also computes a coarse 12-bin pitch-class energy profile from overlapping FFT windows. The profile is normalized and canonicalized across all 12 semitone rotations, then persisted as `chroma-v1` on the library item and in WordCue drafts. Same-composition profiles with matching chroma signature but different exact audio hash can be surfaced as possible alternate-key candidates.

This signature is not a complete arrangement fingerprint: it does not preserve chord order, rhythm, tempo or temporal structure. It is candidate discovery only. It cannot validate or apply a profile; exact audio SHA-256 and exact lyrics revision remain mandatory. Regression uses synthetic transposed major chords and a minor chord control, plus a fail-closed test for exact-hash mismatch.

## Per-word confidence

Each WordCue retains its own confidence. Manual validation requires global profile confidence >=90% and every valid word confidence >=82%. The UI confirmation preview displays individual confidence values. This reduces unsafe acceptance but does not replace a true forced aligner.

Weighted checklist: 83/100; remaining 17/100.


## Safe automatic catalog match policy

The normal path may save a synchronized lyric without manual result selection only when the match is unambiguous: artist matches, internal title/artist score >=6, there is a single comparable candidate or score margin >=1, at least two timed cues exist and lyric text is nontrivial. Match score is an internal ranking heuristic, not a statistical probability.

Metrics are persisted with cache schema 2 and engine version 3. Live application additionally checks that the current song/session is still the same and no manual/full lyrics/cues exist. Next and request routes save only safe results. Missing, non-finite or ambiguous metrics fail closed.

Weighted checklist: 84/100. This does not solve true sung-word forced alignment or exact YouTube arrangement identity.


## Confidence terminology and route audit

The WordCueAligner score is lexical similarity between expected lyric words and Whisper-recognized token text. It is not an acoustic probability, Whisper confidence or timing-accuracy estimate. `WordCueAlignmentResult.LexicalSimilarity` exposes the precise meaning; the legacy `Confidence` alias remains for compatibility. WordCue.Confidence and SyncProfile.Confidence retain stored values but are documented as lexical similarity for ASR-assisted drafts. The 82% per-word / 90% average thresholds are conservative text-match gates only.

Route audit confirms Live, NextTrack, Requests, Remote req/lib/url queue, History and local MP3/WAV library playback all use the shared coordinator. Physical route acceptance remains manual.

Weighted checklist: 85/100. The missing 15 points include real acoustic forced alignment, full temporal/tempo arrangement identity, remaining exact YouTube profile application, Holyrics word-level output and physical Windows acceptance.


## Temporal chroma v2

The local candidate signature now stores 12 relative-duration segments of 12-bin chroma energy. A single canonical pitch-class rotation is applied across all segments, preserving relative chord order while tolerating global transposition. Relative segment boundaries provide tolerance for uniform global duration/tempo scaling, not local tempo fluctuations or structural edits. The prefix `chroma-temporal-v2:` invalidates earlier v1 signatures.

Synthetic tests verify transposed C→F / G→C progressions match, reversed F→C differs, and a uniform per-chord duration change from 6 to 7 seconds preserves the signature. This is still candidate discovery only; exact SHA-256 remains mandatory for applying a validated profile.


## Word timeline integrity

A WordCue must have strictly positive duration. Before a draft can be validated or a profile applied, the timeline must be ordered and material overlaps must not exceed 80 ms. A small overlap is tolerated for ASR token boundaries. Invalid words are preserved during profile loading and cause a fail-closed rejection rather than being silently dropped. This is a structural timing check, not forced alignment or acoustic confidence.


## Forced-alignment backend evaluation — 2026-12-06

Candidate research only; no dependency selected:
- WhisperX: phoneme-level forced alignment via dynamic programming; candidate optional backend, but Python/PyTorch/model download and Windows CPU packaging must be validated.
- ELYSY: MIT reference workflow using Demucs vocal separation + WhisperX + lyric matching + manual tap refinement; inspect maturity and Portuguese quality before reuse.
- Ax-Easy Lyricist Sync Desktop: singing-oriented pipeline using Demucs, MMS_FA, vocal activity and Whisper timing cross-checks; audit licensing/model terms and pt-BR support.
- Lyrics-to-Audio-Alignment: HMM + structural segmentation research reference; legacy prerequisites make it unsuitable as a direct dependency without modernization.
- Xingyu Lyrics Aligner: local-first CTC worker reference; current focus appears CJK, so do not assume pt-BR quality.

Any implementation must be an optional isolated backend with a versioned JSON contract, cancellation, timeouts, CPU/RAM limits, model consent/integrity verification, offline behavior, and fail-closed fallback to NeedsReview. Validate on licensed Brazilian Portuguese singing samples, repeated choruses, ad-libs, instrumental tracks and tempo/structure edits. Never award completion points for research or an unvalidated prototype.


## Fine temporal chroma features v1 and bounded DTW

The local audio fingerprint now keeps the existing normalized decoded-audio SHA-256 as the only exact recording identity and the coarse chroma-temporal-v2 hash for backward compatibility. It additionally stores a 48-segment, 12-pitch-class normalized chroma sequence in LibraryVideo.ArrangementFeatures and SyncProfile.ArrangementSignature.

Candidate comparison uses bounded dynamic time warping with a single global pitch-class rotation. This tolerates local tempo changes and tested section removal while rejecting a reversed chord progression as a strong match. The similarity threshold (0.75) is intentionally permissive only for candidate discovery; results are surfaced for manual review and never authorize profile application.

Legacy profiles whose old arrangement signature exactly equals the coarse chroma-temporal-v2 hash remain discoverable. New review profiles persist the fine feature sequence. Exact Validated application remains unchanged: exact normalized audio SHA-256, exact non-empty lyrics revision, composition key, lexical gates and operator approval are still required. This feature is not forced alignment and does not transfer word timings between recordings automatically.


## Exact YouTube source identity fallback

When a local audio file is unavailable, a profile may be manually reviewed and bound to the exact YouTube video ID plus the player-reported duration. Validation and reuse require all of the following: exact source ID, duration difference no greater than 0.5 seconds, exact composition key, exact lyrics revision, Validated status, confidence gate and a valid word timeline. The profile must have no local ArrangementFingerprint; if a local fingerprint exists, the SHA-256 path remains authoritative.

The source-ID route never falls back to title, artist, similar arrangement or another video ID. Reuse is allowed only for the same source ID and duration after operator approval. A YouTube video ID is a stable source identifier, not a cryptographic audio-content hash; this route does not claim to detect an in-place media replacement that preserves the ID and duration. Alternate video IDs continue to require manual review/candidate handling.


## Holyrics word-level projection

Validated WordCue timelines can be projected through the Holyrics API Server Local Quick Presentation. The adapter builds one slide per word; each slide retains the current phrase and highlights only the active word using Holyrics StyledText. Playback time updates the current slide through ActionGoToIndex for both local audio and YouTube player time events.

Requirements and fallback:
- Holyrics API Server Local v2.23+ for the QuickPresentation slides array.
- ActionGoToIndex permission is optional and checked independently; phrase-level projection remains available without it.
- If the permission is denied, the installed Holyrics version does not accept slides, or navigation fails, Lyravoxen falls back to the existing phrase-level Quick Presentation.
- Word timing is not inferred by this adapter. It only consumes already validated word cues; all profile approval gates remain unchanged.
- Playback end closes the Quick Presentation. Manual projection can override the automatic word-slide sequence.

## Telemetria persistente do alinhamento local

O worker WhisperX pode devolver `resources.cpu_percent`, `resources.ram_mb` e `resources.elapsed_seconds`. O cliente C# valida e preserva esses dados em `WhisperXAlignmentResult.Resources`. Ao salvar um perfil `NeedsReview`, os valores são persistidos em `SyncProfile.AlignmentCpuPercent`, `AlignmentRamMb` e `AlignmentElapsedSeconds`. CPU é média aproximada do processo; RAM é RSS observado após alinhamento, não pico. Campo null significa não medido. A telemetria não altera o gate de aprovação humana.

## Lotes 46–50 — preparação reproduzível e execução em lote (2026-12-06)

- Modelo de alinhamento pt fixado explicitamente em worker e verificador: `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; não depende mais apenas do mapeamento padrão do WhisperX.
- `verify_model.py` agora grava manifesto de ambiente com data UTC, Python, PyTorch, WhisperX, modelo, caminho e idioma; opção `--hash-model-files` calcula SHA-256 consolidado da pasta, quantidade de arquivos e bytes.
- PowerShell `prepare_whisperx_pt.ps1` grava o manifesto durante `-OfflineVerify` e aceita `-HashModelFiles`; `-PreparePortugueseModel` remove temporariamente flags offline herdadas para permitir o download explícito e restaura as flags ao terminar.
- Novo `run_validation_batch.py`: exige pelo menos três gravações autorizadas, roda cada faixa de 1 a 5 vezes, usa worker offline, salva resposta bruta/CSV e summary; registra SHA-256 de áudio e letra, duração, recursos e detecta alteração de arquivos entre repetições.
- CSV de previsão fica com layer=lead inicial; anotador humano deve preencher section_id/occurrence_id e separar backing/ad-libs. Nenhuma classificação automática é inferida.
- Testes C# usam worker Python simulado para executar o batch runner com três casos e duas repetições, sem alegar validação acústica.
- CI #2030 / Run `47693066041` completed/success: build, Test cue timeline (inclui batch runner com worker fake), ZIP e installer upload.
- CI #2037 / Run `47693291416`: Build/Test cue timeline passaram com regra de três gravações; instalador/upload estava em andamento na última consulta.
- CI #2038 / `47693326691`, #2039 / `47693331343` e #2041 / `47693349412`: Build/Test cue timeline passaram com modelo pt fixado; empacotamento/installer em andamento.
- CI #2050 / `47693476928` valida a última atualização de CLI do manifesto do modelo; confirmar conclusão.
- O avaliador sintético, o worker fake e o CI não substituem gravações autorizadas. Pontuação ponderada permanece 92/100.

## Lote 51 — identidade do modelo preservada por perfil (2026-12-06)

- Worker inclui `alignment_model` no protocolo com o ID exato `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Cliente C# lê o ID e rejeita um modelo não aprovado; respostas antigas sem o campo continuam compatíveis com string vazia, mas não são consideradas evidência de modelo fixado.
- `SyncProfile.AlignmentModel` persiste o identificador exato junto de CPU/RSS/duração e palavras; MainWindow preenche ao salvar NeedsReview e registra no log.
- Testes verificam parse do ID, rejeição de modelo inesperado e persistência round-trip no perfil.
- CI #2069 / Run `47693779897` foi iniciado para o commit de validação do modelo; aguardar Build/Test cue timeline e installer.
- Sem execução de áudio cantado real; checklist continua 92/100.

## Lote 52 — vínculo entre batch e manifesto offline (2026-12-06)

- `run_validation_batch.py` agora exige manifesto de ambiente gerado por `verify_model.py -offline`; valida `status=verified_offline`, `offline=true`, idioma pt, CPU, ID exato do modelo e correspondência do caminho do modelo com o diretório efetivamente usado.
- Summary inclui o manifesto do ambiente; lote não inicia se o cache usado não for o mesmo cache que foi verificado offline.
- O teste com worker simulado foi atualizado para criar manifesto e diretório de modelo de fixture. CI #2080 / Run `47693946232` passou Build e Test cue timeline; #2083 / `47694000932` está validando a versão com vínculo de diretório e ainda está em Build.
- O perfil NeedsReview agora também persiste `AlignmentModel`; o cliente rejeita IDs não aprovados e o teste cobre parse/persistência e rejeição.
- Sem áudio real; pontuação continua 92/100.


## D1 — navegação geral e Ajuda do Assistente IA implementadas; CI pendente (2026-12-07)

- MainWindow.AiQuickPanel.cs: seletor de escopo da pesquisa online com padrão Música e letras (preserva o sufixo musical anterior) e opção Pesquisa geral (sem sufixo). O modo de preparação IA Offline/Híbrido/Online permanece separado e inalterado.
- WebView2 recebeu barra de endereço HTTP/HTTPS, busca Google quando o texto não é URL, e comandos Voltar/Avançar/Atualizar/Ir. Não foi adicionada API paga nem dependência externa nova; a pesquisa geral é navegação web integrada, não um chatbot conversacional.
- MainWindow.Help.cs: AiWorkspaceTab agora abre AiHelp própria, com biblioteca offline, busca musical/geral, endereço, navegação, preparação Whisper/WhisperX, NeedsReview/Validated e limitações do controle remoto.
- RemoteControlServer.cs: Ajuda móvel explica que Abrir IA no computador abre o assistente no Windows; a navegação geral e a barra de endereço são operadas no PC, não pelo celular. Nenhum comando remoto foi alterado.
- tests/help_coverage.py ampliado para exigir mapeamento AiWorkspaceTab, documentação dos controles do navegador e explicação na Ajuda remota.
- Commits D1 Principal: AiQuickPanel `25f633f6443967a023caa302234849f363146015`; Help `df960dd667677305baf6c07b0540bf98a908c2c5`; RemoteControlServer `4a21852c34c061514071c56ed4ae443aca52bc97`; help_coverage `889d41c136195c82664fab626993ee1a07ef153c`. CI #2669 / run 47888972363 em execução.
- Commits D1 Equipe: AiQuickPanel `c84327027d82bf0e1d9347b4a13ba6efc77c20b7`; Help `23f9da41bf9e6c0eecf5975d530c356778e6ce23`; RemoteControlServer `1c7a9fa4adfc1e6cb5c3f19948ae48b5b7ee599c`; help_coverage `140e748e92fde6663882a54dd52b1297e189f9df`. CI #2670 / run 47888985125 em execução/fila.
- Limite: pesquisa geral é feita pelo navegador WebView2 integrado; não existe ainda uma conversa/chat de IA geral independente. O controle remoto móvel apenas abre a aba no desktop.
- Progresso ponderado continua 92/100 até validação acústica/física e aceite do usuário.
