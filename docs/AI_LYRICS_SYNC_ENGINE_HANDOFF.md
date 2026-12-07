# Lyravoxen AI Lyrics Sync Engine — handoff

Updated: 2026-12-06
Repository: https://github.com/jabesguitar/Lyravoxen
Working branch: feature/ai-lyrics-sync-engine
Scope: Windows Desktop only. Do not alter main, do not merge, do not touch Android/APK files or workflows.

## Implemented in this work session

1. Shared single-flight preparation coordinator with bounded priority queue (maximum two workers).
2. Priority order: CurrentPlayback, NextTrack, Request, Background.
3. Queued jobs can be promoted without duplicate execution; duplicate active jobs share the same completion task.
4. Each job receives an isolated snapshot of the current library data.
5. Explicit persisted modes:
   - Offline: local library/cache/profile lookup only; no network-capable delegate; force refresh remains offline.
   - Hybrid: local-first lookup with external fallback.
   - Online: external metadata/catalog lookup.
   - Job identity includes mode + video ID so Offline never joins a network-enabled job.
6. Offline title/artist search for saved library lyrics; automatic preparation and manual Buscar letra respect Offline.
7. Explicit online actions (e.g. compact panel Buscar online) remain online only when the operator chooses them.
8. Saved local sync-profile candidates are discovered by normalized composition key. Exact-arrangement lookup requires a fingerprint and, by default, a Validated profile.
9. Validated profiles cannot be overwritten by a lower-confidence or non-validated candidate.
10. Local MP3/WAV playback starts offline saved-profile discovery; late results are ignored if another file became current.
11. Request cards and remote queue expose queued/running state and effective priority.
12. WordCueProjectionAdapter converts existing word timestamps to legacy LyricCue phrases without inventing timestamps.
13. First Whisper model download now asks for explicit consent; Offline mode never starts a missing-model download. Model readiness updates after installation.
14. Help, specification, quick guide and progress log updated.

## Main code paths

- src/Lyravoxen.Desktop/Services/AiPreparationCoordinator.cs
- src/Lyravoxen.Desktop/Services/AiPreparationModeStore.cs
- src/Lyravoxen.Desktop/Services/LyricsPreviewService.cs
- src/Lyravoxen.Desktop/Services/SyncProfileStore.cs
- src/Lyravoxen.Desktop/Models/WordCueProjectionAdapter.cs
- src/Lyravoxen.Desktop/MainWindow.NextLyrics.cs
- src/Lyravoxen.Desktop/MainWindow.xaml.cs
- src/Lyravoxen.Desktop/MainWindow.RemoteQueue.cs
- src/Lyravoxen.Desktop/MainWindow.xaml
- tests/Lyravoxen.TimelineTests/Program.cs
- tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj

## Tests added, not yet executed

- Priority ordering and queued job promotion.
- Duplicate coalescing while queued and while running.
- Per-song queued/running state.
- Offline lookup never calls network delegates, including forced refresh.
- Hybrid and Online use distinct lookup delegates.
- Offline title search hit/miss.
- Local profile discovery tolerates a damaged JSON file.
- Exact arrangement + lyrics revision matching.
- Validated profile downgrade protection.
- Composition key normalization.
- WordCue to LyricCue projection grouping, punctuation, gaps and timestamp validation.

## Validation status

- Static brace/string scan passed on modified C# source files.
- XAML tag balance passed.
- No physical newline remains inside ordinary C# string literals in modified desktop source.
- .NET SDK is unavailable in the current environment (dotnet: command not found).
- No Windows build or console tests were executed.
- No CI run is associated with the current feature-branch HEAD; workflow dispatch is configured but no dispatch action was available here.
- Do not claim compilation or runtime validation.

## Important limitations

- No actual sung-audio forced word-level alignment has been implemented yet.
- Whisper transcription is not itself a music forced aligner.
- Music/arrangement fingerprint extraction is not implemented; profile candidates are not auto-applied unless exact identity can be proven.
- Local MP3/WAV profile lookup is implemented, but no automatic fingerprint extraction or word-profile application.
- Whisper download still lacks percentage progress, dedicated cancellation/retry UI, and integrity/hash verification.
- The online search panel remains an embedded Google search; it is not a fully integrated lyrics ingestion agent.
- Heavy optional separation/alignment models remain unimplemented.

## Next execution batches

1. Add request-card stage detail and status event reporting from the coordinator.
2. Persist a preparation-result cache with provenance and explicit mode/source markers.
3. Add audio fingerprint extraction for local/user-provided media and a safe profile matching pipeline.
4. Apply exact Validated word profiles through WordCueProjectionAdapter only after composition + arrangement + lyrics revision checks.
5. Implement actual sung-word forced alignment with CPU-first optional local models and low-confidence handling.
6. Add Whisper model manager: consent, progress, cancel, retry, integrity verification.
7. Complete remote/history/library/queue integration checks and Windows event-flow tests.
8. Run Windows CI manually on this branch; inspect build and test artifacts before marking any feature validated.

## Required operating rules

- Never change main or merge.
- Never touch Android/APK project files, workflows, minSdk, or packaging.
- Playback and projection must never wait for AI preparation.
- Never auto-apply a profile from a different arrangement.
- Never overwrite Validated synchronization with a lower-confidence candidate.
- Every new batch updates this handoff and docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md.


## Batch 7 — coordinator event lifecycle + preparation cache

Commits:
- `82d017a202999633aeb31e595b7880b127500757`
- `4ee2f75ef9abae3afb96526f9ed700acbdc82b56`

Files:
- `Services/AiPreparationStatusFeed.cs`
- `Services/PreparationResultCache.cs`
- `Services/AiPreparationCoordinator.cs`
- `tests/Lyravoxen.TimelineTests/Program.cs`
- `tests/Lyravoxen.TimelineTests/Lyravoxen.TimelineTests.csproj`

The coordinator now consults an atomic, versioned preparation cache before external/local lyric discovery and only persists positive lookup outcomes. Cache identity includes video ID, explicit preparation mode and engine version; metadata records source, creation/expiry timestamps, lyrics and legacy cue timing. Offline, Hybrid and Online keys are isolated. NotFound/Error results are deliberately not cached.

A thread-safe status feed is exposed via `StatusFeed` plus `StatusChanged`. Real transitions emitted today: Queued, Identifying, FindingLyrics, Ready, NeedsReview, Failed. LookingUpProfile/Aligning/Saving enum values are reserved, not falsely emitted as completed stages.

The cache is for lyric discovery only. It does not establish recording fingerprint, generate sung-word alignment or create/apply a SyncProfile. Cache hit still reloads candidate sync profiles for UI/review visibility.

New test cases cover persistence round-trip, mode isolation and engine-version invalidation. They were added but not executed in this environment. Windows build/functional validation remains pending.


## Batches 8–9 — status UI, local audio identity and exact profile reuse

Commits:
- `58be143841f1da672bab5a9869f46048b89e148c`
- `096bdb7ebe2fbe14e9118d04b254c7d2e8ae2c09`

The status feed is now connected to the Windows live, next-track and request surfaces. The local audio fingerprint service decodes user-provided MP3/WAV via NAudio, normalizes gain, hashes the decoded mono signal and persists the hash on the library item. It is an exact local audio-content identity, not a tempo/key-invariant arrangement fingerprint.

Local playback now computes a lyrics revision hash and looks for a profile whose composition, audio fingerprint and lyrics revision all match exactly. A profile is reused only when Validated, confidence >= 0.90, and no existing cue set would be overwritten. This path preserves saved/manual cues and checks that the same local track is still current before applying.

Tests were added for fingerprint gain normalization, distinct audio, duration, status feed transitions, lyrics revision normalization and profile mismatch rejection. They remain unexecuted.

Weighted completion source: `docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`. Current implementation coverage 60%, remaining 40%; Windows build/test validation remains 0/10.


## Batch 10 — Whisper token timestamps and reviewable word drafts

Commit: `ee94fee34c13e3d9d6041ef3dee460222ef922d9`

Whisper.net 1.9.1's experimental `WithTokenTimestamps()` is now enabled for local recognition. Token times are converted to absolute playback time and grouped into recognized words. `WordCueAligner` uses ordered LCS matching to map recognized words onto the supplied lyric line; unmatched lyric words are left without invented times.

When a line match is sufficiently strong, aligned word cues are accumulated and saved at recognition stop as a `NeedsReview` SyncProfile with a deterministic lyrics revision and no arrangement fingerprint. Such drafts are discoverable but cannot be auto-applied. This is ASR-assisted word timing, not forced alignment; singing accuracy and runtime performance remain to be tested.

Regression tests were added for complete and partial word matching. They have not been run.


## Batch 11 — cancellable and verified Whisper model installer

Commit: `a9ecb44debd478f57c0ee83f654902690047c3f0`

Added `WhisperModelManager` for the pinned Whisper.net 1.9.1 base-model artifact:
- streaming HTTP download with percent/MB progress;
- cancellation token passed to HTTP request and stream reads;
- retry from the UI after cancellation or failure;
- temporary file cleanup and atomic final move;
- exact upstream size and SHA-256 validation before installation;
- existing model is hash-checked before reuse; corrupt model is isolated.

The Windows workflow now runs on pushes to this feature branch, in addition to its existing main/PR triggers. Run #1660 was started for this commit and was still in progress at handoff. No pass is claimed until the run finishes.


## Batches 12–14 — fingerprint cache integrity, offline precedence and shared cancellation

Commits:
- `dec3d4dea296a55ef1f5609734e26b45decc53e6`
- `c7627cd76df656269022642109aa8139fce5a5a0`
- `85ac179e5bd79accb1358b8be57acfe0664b8be0`
- `17ff204432e17559afeb3107a1b94788833a21d5`

The local fingerprint cache now checks file length and last-write ticks before reuse and serializes fingerprint generation to one worker. Current local library lyrics, including Offline items, override stale discovery-cache results. The coordinator tracks waiter references: cancelling one waiter does not cancel shared work; a queued job is removed and marked Cancelled when its last waiter leaves before execution. Status history is bounded to 200 recent tracks.

## Latest continuation — Offline/Hybrid lookup audit (2026-12-06)

The route audit found direct name-based catalog lookups and URL-hint preview calls that bypassed the selected preparation mode. These were routed through the shared mode policy: Offline is local-only, Hybrid checks the saved library before external fallback, and Online deliberately queries the external catalog. Automatic Vagalume fallback and title/artist-order resolution are suppressed in Offline; explicit operator-triggered online actions remain opt-in.

Changed files: `LyricsPreviewService.cs`, `MainWindow.LinkLyrics.cs`, `MainWindow.NextLyrics.cs`, and `tests/Lyravoxen.TimelineTests/Program.cs`. Deterministic tests cover Offline hit/miss without network, Hybrid local-first/fallback and Online direct lookup. Commits: `d524237cdf32a028f616b6714ced1d238410e830`, `4435b0e13a3daf4c34ae113cca6775c8b93ec2f4`, `a00861a11b18e2801bd9a9c34f67b05c8eb3300e`, `9219ff34b41c249c4aa618569fa1432503f7f122`, `2f4fd07623847ee0c087e8c9a441162cf962cbd0`, `bfb0f57fd3ee773e360103b04a3e4842280a207b`.

Current validation: Windows CI runs for these pushes are pending/active; check the latest branch run before claiming success. Weighted progress remains 87/100 until an actual incomplete checklist capability is implemented and validated.

Regression cases cover fingerprint invalidation, offline library precedence, partial cancellation and last-waiter cancellation. CI #1676 passed build, tests, portable package and installer; #1678 passed build/tests after cancellation work; #1679 is validating the latest serialized fingerprint-worker commit.

Weighted completion: 82%, 18% remaining. Manual Windows live/device acceptance is still reserved.


## Validation status at latest handoff

Weighted checklist: 82% implementation coverage, 18% remaining. The checklist is the calculation source.

- Windows CI #1676 completed build, regression tests, portable ZIP and installer successfully.
- Windows CI #1678 passed build and tests after cancellation/offline-precedence work.
- CI #1679 is the current run for the serialized local fingerprint worker; build passed and test execution was still underway at the last check.
- No local .NET SDK is installed in the chat environment; do not claim a local build.
- Two completion points remain reserved for real-device Windows live playback, audio capture and projection/Holyrics smoke acceptance.

## Per-track stage publication clarification

The live coordinator publishes `LookingUpProfile` before local profile lookup. `Saving` means writing the lyric-discovery cache only. The live Whisper word-matching path now publishes `Aligning`, then `SavingProfile` while persisting a `NeedsReview` WordCue draft, followed by `NeedsReview`. This is ASR-assisted timing, not true forced alignment; it is never auto-promoted to Validated.


## Percentage calculation correction

The prior 82% figure was superseded because its category weights totaled 108 rather than 100. The current official checklist now totals exactly 100 and reports **76% complete / 24% remaining**. This is a math correction, not a code rollback.

## Latest implementation — local profile review and word-level projection

The local word-sync draft now stores a verified local audio-content hash when a local file exists. It remains NeedsReview until an operator opens the manual-sync review action, sees a timestamped sample of the first 12 words and confirms. Approval requires exact composition, exact local audio hash, exact non-empty lyrics revision, at least 90% confidence and valid word cues. Declining or failing a gate preserves NeedsReview. Async completion is guarded against a track switch.

Exact profile lookup now fails closed if the lyrics revision is missing. A stateless word playback clock highlights the active word in the local ProjectionWindow for exact Validated profiles and supports pause/seek. Holyrics remains phrase-cue based.

Weighted checklist: 79% complete / 21% remaining. See `AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`.


## Batch 15 — model integrity regression

Added a deterministic no-network regression that creates a sparse file with the expected model length but invalid SHA-256. `EnsureInstalledAsync` must quarantine it as `.corrupt.*`, throw `InvalidDataException`, and never accept it as installed. The test does not download the model. Weighted coverage remains 79% / 21%; this adds validation depth, not a new capability point.

## Latest coordinator route — local audio preparation

The newest branch commit routes local MP3/WAV preparation through `AiPreparationCoordinator.PrepareLocalAudioAsync`. The shared route computes/refreshes the local audio hash, finds composition candidates, computes the lyrics revision and returns only an exact Validated profile when all identity gates match. The live UI consumes this result and keeps the existing stale-track guard. A regression covers exact local-profile discovery through this coordinator.

## Local audio route and streaming fingerprint update

Local MP3/WAV preparation now runs through `AiPreparationCoordinator.PrepareLocalAudioAsync`, which centralizes streaming fingerprint generation, composition candidate lookup, exact lyrics revision and Validated profile lookup. The fingerprint implementation uses a temporary spool and incremental SHA-256 with constant memory, a versioned `sha256:v2:` prefix, serialized work and file-change checks before/after decoding. Invalid audio cleanup and local exact-profile reuse have regression coverage.

CI #1707 passed build, tests and portable package; installer generation was in progress at the last check. Weighted checklist: 81% complete / 19% remaining.


## CI validation after streaming/local route batches

CI #1706 completed successfully with Windows publish, regression suite, portable ZIP, installer build and artifact uploads. CI #1707 passed Windows publish, all console tests including temporary spool cleanup, and portable ZIP; installer upload was still running at the last handoff. Weighted checklist remains 81% / 19%.


## CI #1707 final result

CI #1707 completed successfully: Windows publish, full console regression suite, portable ZIP, Inno Setup installer and artifact uploads. Manual PC/audio/Holyrics acceptance remains outstanding.


## Batches 18–19 — chroma candidate signatures and per-word confidence gates

A local audio fingerprint now also produces a coarse transposition-invariant chroma signature (`chroma-v1`) using windowed FFT pitch-class energy and canonical 12-semitone rotation. It is stored on the library item and copied through the coordinator snapshot. Word-sync drafts persist the signature. Local preparation returns same-composition profiles with the same chroma signature but a different exact audio hash as alternate-key candidates.

Critical safety boundary: chroma is only a candidate filter. It is not proof of the temporal arrangement, does not replace exact SHA-256 identity and never authorizes automatic application. Applying a Validated profile still requires exact recording fingerprint and exact non-empty lyrics revision. Synthetic C-major/G-major transposition and C-minor distinction tests pass; a regression verifies a matching chroma signature cannot bypass the exact-hash gate.

WordCue now retains individual confidence. Profile approval requires overall confidence >=90% and every valid word >=82%. The review preview shows each word's confidence.

CI #1711 passed full Windows build/tests/portable ZIP/installer for chroma feature. CI #1716 and #1717 passed build/tests for candidate integration and exact-hash safety; packaging was still running at last check. Intermediate CI #1712–#1715 failures exposed array Count/Length and interpolation mistakes; fixes are in #1716/#1717.

Weighted checklist: **83% complete / 17% remaining**. Remaining work includes full temporal/tempo arrangement verification, true music-aware forced alignment, full route parity, Holyrics word-level output and final physical Windows acceptance.


## Batch 20 — safe automatic lyric selection/application

The lyric catalog now returns MatchScore, MatchMargin and CandidateCount. A safe automatic match requires synchronized cues, matching artist, score >=6, one candidate or margin >=1, at least two cues and sufficient text. Metrics persist in cache schema 2 under engine version 3.

Live auto-save only applies if the current song/session still matches and there are no existing/manual lyrics or cues. Next-track and request routes save only safe matches. Ambiguous duplicates, plain text, artist mismatch, missing/NaN metrics fail closed.

CI #1720 passed build/tests for strong, ambiguous and plain-only matching. CI #1721 validates missing/invalid metric rejection. The weighted checklist moves to 84/100; remaining 16/100.


## Batch 21 — route audit and lexical-score terminology

Audited all six route families:
- Live `LoadVideoAsync` → shared coordinator, CurrentPlayback.
- Next track → shared coordinator, NextTrack.
- Requests → shared coordinator, Request.
- Remote queue req/lib/url → `QueueLyricsCheckIfNeeded` → shared coordinator.
- History selection → `LoadVideoAsync` → same live coordinator path.
- Local MP3/WAV library playback → `QueueLocalProfileDiscovery` → `PrepareLocalAudioAsync`.

All route families are now wired; physical end-to-end validation remains manual.

Important terminology correction: WordCueAligner scores lexical similarity between supplied lyrics and Whisper-recognized tokens. This is not acoustic confidence and does not measure timestamp precision. The model/UI/docs now use "lexical similarity" wording; legacy Confidence properties remain for compatibility. 82% per-word and 90% average are lexical gates only. True music-aware forced alignment is still outstanding.

Weighted checklist: **85/100; 15/100 remaining**.


## Batch 22 — temporal chord-progression signature

Local chroma candidate identity is now a 12-segment temporal sequence rather than a global histogram. Each FFT window contributes pitch-class energy to a segment relative to total track duration. A single global semitone rotation canonicalizes the full sequence, preserving chord order while tolerating global transposition and uniform duration scaling. The prefix is now `chroma-temporal-v2:`; old `chroma-v1` cache/signatures are recalculated.

Tests confirm C→F and G→C are equivalent transpositions, F→C reversed order is different, and uniform 6s→7s per-chord duration scaling preserves the signature. This remains a candidate filter only, never an exact identity or auto-apply gate. Local tempo changes, removed/repeated sections and complete arrangement matching remain open.

CI #1723 passed build/tests for temporal order and transposition. CI #1724 passed build/tests including uniform duration scaling and portable ZIP; installer was still running at last check.

Weighted checklist: **86/100; 14/100 remaining**.


## Batch 23 — fail-closed word timeline integrity

Added `WordCueTimelineValidator`: word cues require positive duration, monotonic order and no material overlap greater than 80 ms (small ASR boundary overlap is tolerated). Both draft validation and Validated profile application use the validator. Invalid entries are preserved by profile loading and cause rejection; they are not silently dropped before validation.

Tests cover zero duration, reversed interval, valid interval, tolerated 80ms overlap, excessive overlap and invalid word retained/rejected. CI #1727 passed full build/tests/portable/installer; CI #1728 passed build/tests and packaging was running.

Weighted checklist: **87/100; 13/100 remaining**.


## Lote 24 — handoff de retomada (2026-12-06)

Último commit corretivo de código: `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe` (retenção do status feed em 200 entradas, alinhada à regressão existente). Registro de diagnóstico: `9e3bcd2fba52909db5aec12adad8eaddb9459b17`.

Runs Windows consultados:
- #1734 / run 47683063513 / commit 44389dca6cdecf4086fab0c41995689c8783aed0: sucesso, último checkpoint verde antes dos ajustes.
- #1735 / run 47683190931: falha na asserção WordCue→LyricCue.
- #1736 / run 47683255714: CS0128, variável `boundedStatusFeed` duplicada.
- #1737 / run 47683344777: mesma CS0128.
- #1738 / run 47683495433: publish passou; regressão do feed esperava retenção em 200, implementação mantinha 250.

Próxima ação: acompanhar o workflow acionado pelo commit corretivo; se não houver run automático, executar Windows build manualmente na mesma branch. Inspecionar logs, manter as regressões de projeção e retenção, gerar pacote somente quando a suíte concluir. Não iniciar novos lotes funcionais até estabilizar os testes.

Diretriz nova do usuário — seleção de letras: priorizar Português do Brasil (pt-BR) como idioma padrão e preferencial na descoberta, comparação de candidatos e alinhamento. Não traduzir automaticamente letra de outra língua; preservar a versão original e apresentar alternativa/tradução claramente identificada. Permitir seleção manual de idioma/versão quando necessário. Quando houver múltiplos candidatos equivalentes, escolher primeiro a versão brasileira comprovadamente sincronizada e compatível com a gravação; jamais sacrificar identidade/qualidade temporal por preferência de idioma.

Diretrizes futuras solicitadas — independência do Holyrics/Rolyrics (não implementar nesta frente de estabilização):
1. Mapear dependências atuais separando integração de projeção, controle remoto, catálogo de letras e conteúdo bíblico. Manter adaptadores substituíveis e modo de operação independente, sem depender do Holyrics para funções essenciais.
2. Bíblia: catálogo expansível de traduções, priorizando versões evangélicas e as usadas no Rolyrics/Holyrics quando houver fonte legalmente redistribuível. Antes da inclusão, validar licença, domínio público, autorização/termos e formato; repositórios públicos/gratuitos não significam automaticamente ausência de direitos. Criar provedores modulares, metadados por versão, índice local/offline, busca por referência/tema/palavra, comparação e projeção. Não copiar texto protegido sem licença.
3. Nova área principal “Utilitários”, com subabas amplas: Imagens, Vídeos, Slides/Apresentações e Sorteios. Suportar importação de arquivos, organização, pré-visualização e projeção em tela; interface moderna e independente.
4. Área “Temas”: gerenciar fundos distintos para Letras, Bíblia e Sorteios, com imagens estáticas e animações; seleção pelo operador, pré-visualização e persistência por tipo de conteúdo.
5. Importação/exportação entre celular e computador: pacote portátil com biblioteca, letras, perfis de sincronismo, temas, slides e preferências; manifesto/versionamento, verificação de integridade, conflito/duplicidade, exportação seletiva e compatibilidade sem perda de metadados.
6. Acervo próprio de letras: espaço de depósito/ingestão com origem, idioma, versão, artista, composição, gravação, direitos/termos e proveniência; IA seleciona, compara e alinha, preservando versões e aprovação humana quando ambíguo. Não depender do catálogo do Holyrics.
7. Preparação tecnológica futura: pesquisar e validar bibliotecas/repositórios open source maduros antes de selecionar. Preferir formatos abertos, arquitetura modular, indexação local, cache, aceleração opcional e CPU-first para hardware modesto. Registrar licenças, manutenção, compatibilidade, custo zero e riscos de cada dependência. Não adicionar API paga ou serviço obrigatório.

Estes itens são requisitos/propostas de roadmap, não funcionalidades implementadas nem aprovadas tecnicamente em detalhe. A frente atual continua focada em estabilizar e concluir a IA de sincronização.

Progresso da IA: **87/100**, fonte única `AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`; sem aumento até novo item funcional com validação CI. Não confundir com percentual do aplicativo completo.


## Requisito de idioma e roadmap futuro — consolidado

Idioma principal de letras: Português brasileiro (`pt-BR`), preservando originais, metadados e sincronismo; seleção manual quando houver variantes e nenhum uso de tradução automática não identificada.

Independência Holyrics/Rolyrics a mapear e evoluir por módulos: projeção e controle remoto; catálogo próprio de letras; Bíblia modular e offline (incluir apenas versões com direito/licença verificados); Utilitários para imagens, vídeos, slides e sorteio; Temas com fundos próprios para letras/Bíblia/sorteio, imagens e animações; importação/exportação segura entre celular e computador; depósito próprio de letras e proveniência para alimentar a IA. Selecionar tecnologias depois de pesquisa de repositórios, qualidade, atividade, compatibilidade, licença, custo zero e desempenho CPU-first. Requisitos futuros, não entregues neste lote.



## CI #1739 — validação parcial (2026-12-06)

Run `47684066288`: regressão de retenção em 200 estados passou; publish e testes passaram; ZIP portátil e executável Windows foram gerados/enviados. O instalador ainda estava em construção na última verificação. Consultar o run antes de declarar CI totalmente verde.


## CI #1739 — resultado final e retomada (2026-12-06)

Run `47684066288` finalizou `completed / success`: Restore, Windows publish, testes completos, ZIP portátil, upload do executável, instalação Inno Setup, geração do instalador e upload do instalador passaram. A regressão do status feed (retenção 200) está validada. Não reexecutar os lotes de correção CS0128/retention como se estivessem pendentes.

HEAD de código corretivo validado: `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`. Commits posteriores de documentação preservam o resultado; o commit de estilo `6fd9edc7386c836cc3a431398cf6200513f4c69d` só normaliza indentação do campo de limite. Consultar sempre o HEAD real da branch antes do próximo lote.

Percentual de sincronização IA: **87/100**, com pesos em `AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md`. Não elevar percentual por simples CI verde; atribuir pontos apenas a capacidades implementadas e validadas conforme a tabela.


## Comando de retomada — próxima conversa (2026-12-06)

Copie e cole integralmente:

```text
CONTINUE LYRAVOXEN AI LYRICS SYNC ENGINE A PARTIR DO ESTADO REAL NO GITHUB. NÃO RECOMECE.

Repositório: https://github.com/jabesguitar/Lyravoxen
Branch exclusiva: feature/ai-lyrics-sync-engine
Último CI validado: Windows build #1739 — https://github.com/jabesguitar/Lyravoxen/actions/runs/47684066288 — completed/success (publish, testes, ZIP portátil, executável, instalador Inno Setup e uploads).
Commit corretivo validado: ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe.
Último commit de estilo: 6fd9edc7386c836cc3a431398cf6200513f4c69d.
Último commit de histórico: ec26664b0d63b5b3568894a8735e10295e1fedcf.

REGRAS OBRIGATÓRIAS:
- Trabalhar exclusivamente na branch feature/ai-lyrics-sync-engine.
- Não alterar main, não fazer merge e não tocar no escopo Android/APK nesta frente.
- Antes de editar, consultar: docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md, docs/AI_LYRICS_SYNC_ENGINE_PROGRESS.md, docs/AI_LYRICS_SYNC_ENGINE_HANDOFF.md, docs/AI_LYRICS_SYNC_ENGINE_SPEC.md, docs/AI_AUTOMATIC_PREPARATION_QUICK_GUIDE.md e docs/AI_LYRICS_SYNC_ENGINE_MANUAL_ACCEPTANCE.md.
- Conferir HEAD, status da branch, workflows e artefatos atuais; não assumir que SHAs antigos ainda são HEAD.
- Não remover testes para fazer CI passar. Corrigir a causa e manter regressões.
- Atualizar handoff, progresso, checklist e HISTORICO_LYRAVOXEN_8.md ao final de cada lote/conversa.
- Exibir o percentual ponderado por evidência real. Não somar progresso por commits, documentação ou CI verde sem novo requisito funcional validado.

ESTADO ATUAL:
- Sincronismo IA: 87/100; 13 pontos restantes. O checklist ponderado é a única fonte do percentual.
- CI #1735–#1738 diagnosticados e resolvidos; #1739 passou completamente, inclusive retenção de 200 estados, Test cue timeline, ZIP portátil, executável e instalador.
- Próxima execução: avançar nos pontos funcionais restantes em lotes maiores sem abrir mão de testes. Priorizar true music-aware forced alignment, identidade completa de arranjo/tempo e variantes de gravação, segurança de perfis externos/YouTube, projeção palavra a palavra no Holyrics e teste físico Windows. Consultar pesos e limites exatos na checklist antes de implementar.
- Aceite manual em PC real/projeção continua pendente; não declarar 100% sem o aceite exigido.

REQUISITO NOVO PARA LETRAS:
- Priorizar Português brasileiro (pt-BR) na descoberta e comparação de versões, desde que corresponda à gravação e tenha sincronismo confiável.
- Preservar letra original, idioma, versão e metadados; não traduzir silenciosamente; expor escolha manual.
- Identidade da gravação e precisão temporal têm prioridade sobre idioma isoladamente.

ROADMAP FUTURO REGISTRADO (NÃO IMPLEMENTAR MISTURADO COM A ESTABILIZAÇÃO ATUAL):
- Independência do Holyrics/Rolyrics com adaptadores próprios de projeção, controle, acervo de letras e conteúdo.
- Catálogo bíblico modular/offline, com versões evangélicas e desejadas apenas após validação de licença/autorização e proveniência.
- Aba Utilitários com Imagens, Vídeos, Slides/Apresentações e Sorteios.
- Aba Temas com fundos independentes de imagens e animações para Letras, Bíblia e Sorteios.
- Importação/exportação segura entre celular e PC, preservando biblioteca, letras, sincronismos, temas, slides e metadados.
- Acervo próprio para depósito/ingestão de letras com idioma, versão, artista, gravação, origem e termos de uso.
- Pesquisar tecnologias e repositórios open source por maturidade, atividade, licença, compatibilidade, custo zero e desempenho CPU-first. Repositório público não significa licença para redistribuir texto bíblico.

META DESTA PRÓXIMA CONVERSA:
Continuar a partir dos 87%, corrigir/implementar capacidades reais dos 13 pontos restantes, trabalhar em lotes grandes e independentes, rodar CI após cada conjunto coerente e atualizar percentual apenas com evidência. Não repetir os lotes já concluídos nem a correção do feed de status.
```


## Lote 25 — decisão técnica para alinhamento verdadeiro

Avaliar WhisperX (BSD-2-Clause, alinhamento fonético por dynamic programming) como backend opcional; ELYSY (MIT) como referência de fluxo Demucs + WhisperX + edição manual, mas baixa maturidade aparente; Ax-Easy como referência de alinhamento de canto com MMS_FA e validação de atividade vocal; Lyrics-to-Audio-Alignment como referência acadêmica HMM; Xingyu como worker local-first CTC, porém CJK-first. Nenhum está aprovado como dependência central. Próximo passo: protótipo de backend isolado com JSON versionado, cancelamento/timeout, consentimento e verificação de modelos, limites CPU/RAM, fallback seguro para NeedsReview, testes de canto pt-BR e não promoção automática sem validação. Percentual segue 87/100.


## Frente futura separada — independência Holyrics/Rolyrics

O comando de início desta frente foi separado em `COMANDO_INICIO_INDEPENDENCIA_HOLYRICS.md` na raiz do repositório. Ele orienta uma nova conversa a escanear o projeto inteiro, auditar dependências e funcionalidades existentes, pesquisar tecnologias/repositórios/licenças, desenhar arquitetura e só então iniciar implementação em branch própria. Não usar esse comando para interromper a conclusão do AI Lyrics Sync Engine.


## Current continuation — Lote 27: fine temporal chroma + bounded DTW (2026-12-06)

Weighted progress: **88/100**. Source of truth: docs/AI_LYRICS_SYNC_ENGINE_COMPLETION_CHECKLIST.md.

The local fingerprint still uses normalized decoded-audio SHA-256 as exact identity. A new ArrangementFeatures property stores 48 temporal chroma segments. CompareArrangementFeatures performs bounded DTW with one global pitch-class rotation; candidate discovery now tolerates local tempo changes and a removed intermediate section. The coordinator uses a >=0.75 similarity threshold only to surface same-composition alternate-arrangement profiles when exact SHA-256 differs. This does not authorize automatic application. Exact Validated application still requires exact audio hash, exact lyrics revision and existing human approval rules.

Windows run #1785 (47686193761) completed full success: Restore, Build, Test cue timeline, portable ZIP, installer and artifact uploads passed, including transposition, local tempo variation, section removal and reversed-order rejection. Run #1786 also passed Restore, Build and Test cue timeline with the additional coordinator snapshot-copy regression; packaging/installer was still running at last check.

Latest code commits: e756ec19630501a31754419a76687603334dc28d, 3f4ac4d3478f991375f46082b333c5c741d4ca27, c45f665ced69dde7470f361854eb14fd308ecfa5, f3220fb2a6dc4b42f6f35431027830eff9662643, 3557547700635e6af7d5244406b19be995883446, ae38a0bdbc1babd5f408f32345970ce80ee5af95, 275e9b538c00332c81740df86ddbb80a1ddd1173, 0c1a59618caf5320478067b073526a34e925cc29, 2ec665bdd630b3c77ae02b011f56eefe6a6ace4f.

Next: verify run #1786, check final terminal status of #1785 and latest branch HEAD, then proceed to the next unfinished weighted item. Do not claim forced alignment from DTW; the sung-word forced aligner remains separate and outstanding.


## Lote 28 — protótipo WhisperX local (2026-12-06)

An optional local forced-alignment path has been added, but it is not yet counted in the weighted score:
- C# process client + versioned JSON protocol v1.
- Python WhisperX worker, CPU-only, offline environment, no automatic model downloads.
- Explicit user config under %APPDATA%/Lyravoxen; Python/model weights remain separate from the base installer.
- Integrated only for local audio files with reference lyrics; every output remains NeedsReview.
- Acoustic AlignmentScore is stored separately from lexical Confidence. Protocol, word count, duration, monotonicity, overlap and timeline validation fail closed.
- Setup guide: docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md.

CI #1794–#1800 exposed a missing System.IO import for InvalidDataException. Fixed in commit 8dd2e0c2f539cffdfae1013edb36ac7eeaf5b409. Run #1809 (47686919441) completed success across Restore, Build, Test cue timeline, portable ZIP, installer and artifact uploads; it also includes cancellation on app close/task abandonment.

Run #1809 (47686919441) passed the complete workflow. Credit 2 infrastructure points: 1 for the optional offline CPU worker/protocol/timeout/cancellation; 1 for app integration, strict parsing, separate acoustic score, ASR fallback and NeedsReview gating. Sung-word alignment is now 13/19. Do not credit the remaining 6 until an installed model aligns a real pt-BR singing recording and musical quality is reviewed. Setup guide: docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md.


## Current continuation — Lote 29: exact YouTube source identity (2026-12-06)

Weighted progress: **89/100**. The checklist remains the calculation source.

Profiles can now be manually approved and reused for a YouTube video without a local file through a separate source-identity path. SyncProfile stores SourceVideoId and SourceDurationSeconds. Validation/application require the exact same parsed YouTube ID, duration within 0.5 seconds, exact composition key, exact lyrics revision, >=90% average lexical similarity, >=82% per word, valid timeline and explicit operator approval. Source-ID profiles must have no local ArrangementFingerprint; local files continue to use exact SHA-256.

No title/artist/arrangement or cross-video fallback is permitted. YouTube ID + duration is a stable source identifier, not a cryptographic audio hash; an in-place replacement preserving ID and duration is not detected.

Tests cover wrong ID, wrong duration, wrong lyrics revision, exact lookup and rejection for another ID. CI #1821 (47687330074) passed Restore, Build and Test cue timeline; portable ZIP/installer was still running at last check. Verify terminal status and latest branch HEAD before handoff.

Remaining 11 points: 8 forced-alignment/music validation, 1 Holyrics word-level projection, 2 real-PC/live/projection acceptance. The optional WhisperX adapter is still not scored until it is tested with an installed model and a real pt-BR singing recording.


## Current continuation — Lote 30: Holyrics word-by-word projection (2026-12-06)

Weighted progress: **90/100**. Checklist is the source of truth.

Validated WordCue timelines now produce a Holyrics Quick Presentation with one full-phrase slide per word. StyledText highlights the active word in cyan/bold; ActionGoToIndex moves between slides from local-audio and YouTube playback timestamps. This adapter consumes existing Validated word cues and does not create timestamps.

ActionGoToIndex permission is optional so phrase-level projection remains available. Slides require Holyrics API Server Local v2.23+; missing permission, unsupported version or navigation errors fall back to phrase-level. Playback end closes the quick presentation; manual projection can override the sequence.

Tests cover per-word slide generation, stable index mapping, StyledText escaping and rejection of unsorted cues. Run #1846 (47688160561) completed success across Restore, Build, Test cue timeline, portable ZIP, installer and artifact uploads. Runs #1838 and #1835 also completed success. Do not trust a pinned documentation HEAD: fetch the live `feature/ai-lyrics-sync-engine` branch before continuing. Last validated code SHA: `5730e9754f7bc4618997e44f0c16e6207a452988`; CI #1846 (47688160561) completed success for that code SHA. The copy-ready next-session command is in the repository root: `COMANDO_RETOMADA_LYRAVOXEN_IA.md`.

Remaining 10 points: 8 for actual pt-BR singing forced-alignment validation with installed local model, and 2 for physical acceptance on the user's Windows PC/Holyrics/projection.


## Updated weighted status

Progress is now **92/100**. The optional WhisperX implementation earns 2 points for the tested worker/protocol and app integration. The remaining 6 points in Sung-word alignment require a real installed-model run against pt-BR singing with manual quality review; no claim of musical accuracy is made yet. The final 2 points remain physical Windows/Holyrics/projection acceptance.


## Retomada pós-Lote 31 — validação WhisperX pt-BR

Estado: HEAD contém os artefatos do Lote 31. O avaliador possui teste de lógica sintético; nenhuma amostra musical real foi executada e nenhuma precisão foi alegada.

Próximo passo obrigatório no Windows autorizado:
1. Instalar e preparar o WhisperX CPU com modelo pt explicitamente em cache, registrando versão/licença/hash/tamanho.
2. Confirmar execução offline após preparação do modelo.
3. Obter pelo menos três gravações autorizadas de canto pt-BR e letras revisadas.
4. Criar anotação manual independente, com section_id/occurrence_id para refrões repetidos e camadas separadas para backing vocals/ad-libs.
5. Executar duas passagens por faixa; recolher CPU, RAM e duração; comparar JSON com `tools/whisperx-aligner/evaluate_alignment.py`.
6. Inspecionar omissões, extras, deslocamentos, mediana/P95 e pausas; corrigir o alinhamento antes de qualquer alegação de precisão.
7. Manter resultados NeedsReview. Atualizar os 6 pontos somente após evidência real e critério de aceitação registrado.
8. Depois entregar artefato Windows para os 2 pontos de aceite físico (Windows, Holyrics, projeção). Não declarar 100% sem aceite executado.

Limites de acesso: esta sessão não dispõe do PC Windows do usuário, gravações de canto autorizadas nem ambiente WhisperX local. Nenhum dado de desempenho/acurácia foi inventado.


## Lote 32 — teste do avaliador integrado ao CI Windows

- O projeto de teste agora copia `tools/whisperx-aligner/evaluate_alignment.py` para a pasta de saída.
- `tests/Lyravoxen.TimelineTests/Program.cs` executa o CLI Python com fixture sintética e confere contagens/mediana esperadas, além de exigir exit code 2 para tolerâncias inválidas (-1, NaN, Infinity).
- O teste requer Python disponível no runner Windows; a disponibilidade precisa ser confirmada pelo CI. A validação não usa áudio/modelo nem pontua precisão musical.
- Após o push deste lote, consultar o CI mais recente; não declarar o teste integrado verde antes do resultado.


## Lote 33 — teste da ferramenta dentro do CI

A suíte C# executa `evaluate_alignment.py` copiado para `AppContext.BaseDirectory/tools/whisperx-aligner`, com fixture sintética e asserções dos campos principais e tolerâncias inválidas. Run #1880 / `47689793580` foi observado em andamento no commit `c94da7310136efde64d1d2127f90d1db2eb2b3b7`; confirmar conclusão antes de chamar validado. Não alegar precisão musical: não foram fornecidas gravações reais nem referência manual.


## CI #1880 — falha e correção

O primeiro Windows build do teste CLI do avaliador falhou somente em `Test cue timeline` porque faltava `using System.Diagnostics;` em Program.cs (CS0246/CS0103). O build do aplicativo passou. Namespace incluído. O avaliador foi também endurecido para rejeitar raiz JSON não-objeto e elementos de palavra não-objeto antes de acessar campos. Testes CLI sintéticos locais passaram; aguardar novo CI Windows. Não há crédito de precisão musical.


## Evidência Windows CI #1889

Run `47689995404` / commit `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`: Restore, Build, Test cue timeline com o CLI avaliador e casos inválidos, ZIP portátil, uploads do build/ZIP, Inno Setup, Build do instalador e upload do instalador concluídos com success. Código corrigiu import `System.Diagnostics` ausente que causou a falha #1880. O CI usa amostras sintéticas e não significa avaliação acústica real.


## CI #1905 — correção mais recente do teste CLI

Commit `90a927826a9df790265a814a376bd3c95395657b` corrige a variável no bloco que testa JSON malformado. Run #1905 / `47690228901` iniciado; confirmar resultado final em nova consulta. Não substituir a evidência verde #1889, que valida o commit anterior sem o bloco de JSON inválido adicional.

## Estado do avaliador e do setup do modelo

CLI local passou fixture sintética e rejeitou seis entradas inválidas. Métricas sintéticas não demonstram precisão musical. Setup existente orienta Python 3.11 + PyTorch CPU + WhisperX + cache explícito do modelo pt; o hook WhisperX executa para áudio local, não diretamente para stream YouTube. CI #1905 / `47690228901` estava em Test cue timeline após Build passar; conferir conclusão.

## HEAD de código verificado — execução CI #1919

Corrigido no SHA `5385db378c033bd4ca79472ead1b321d9576ed20` o import System.Diagnostics no topo e a referência pythonScript no loop de payloads inválidos. CI #1919 / Run `47690435999` foi iniciado para exatamente este SHA. Conferir resultado final. Não usar CI #1905 como validação desse HEAD.


## Run #1919 — evidência de build e suíte

Run `47690435999`, SHA testado `5385db378c033bd4ca79472ead1b321d9576ed20`: Build success, Test cue timeline success, portable ZIP success, upload app x64 artifact `16005410631` e portable artifact `16004816769` concluídos, Inno Setup success. Na última checagem, Build Windows installer estava em andamento; conferir upload/conclusion final. Isso não é medição WhisperX/acústica.

## Run #1919 — CI COMPLETO SUCCESS

Run ID `47690435999`, SHA testado `5385db378c033bd4ca79472ead1b321d9576ed20`. Todas as etapas passaram: Restore, Build, Test cue timeline, ZIP portátil, app upload, ZIP upload, Inno Setup, Build installer e installer upload.

Artifacts: app ID `16005410631`; ZIP portátil ID `16004816769`; installer ID `16004882335`. SHA256 app `5c37fb9e2e7b07f3adfdeb73a3e6e969b7b6274412d761d818c9eb6d0989b174`, ZIP `75b7f6ca7e70cfb739b75ae16c369ca5af351805f8b3bdcf59710d3671c8b9f5`, installer `30f0d82de48987e7164547a41428797a5e6287d9e3e7f13fb62a94e17d0cc5b5`.

CI valida software/testes sintéticos, não precisão WhisperX real. Estado ponderado segue 92/100. Próxima execução requer áudio local autorizado, anotação independente e ambiente WhisperX pt. Depois aceite físico em PC/Holyrics.


## Lote 35 — correção do registro CI #1919 (2026-12-06)

Confirmação terminal do Run #1919 / `47690435999`, SHA testado `5385db378c033bd4ca79472ead1b321d9576ed20`: `completed / success`. Todas as etapas passaram, inclusive installer build/upload. IDs: app x64 `16005410631`; ZIP portátil `16004816769`; instalador `16004882335`. Corrige a nota intermediária que dizia para ainda confirmar o installer. O CI testa build e fixtures sintéticas, não execução WhisperX real nem áudio cantado.

## Lotes 36–40 — estado técnico
Avaliador agora agrupa por seção/ocorrência/camada e mede erros absolutos de início/fim/ponto médio (mediana/P95). Adicionados scripts opt-in para instalar ambiente WhisperX CPU, preparar modelo pt e verificar carregamento offline; helper CLI e scripts são copiados para output de teste. Testes C# incluem ocorrência de refrão e camada backing separada. CI #1961 / `47691882283` verifica a assertion corrigida; conferir status terminal. Sem gravações reais, peso permanece 92/100.

## Lotes 41–43 — telemetria de recursos
Worker devolve elapsed, CPU média aproximada e RSS RAM ao final; C# mantém em Resources e valida finitude/não negatividade. psutil incluído no setup. Testes sintéticos cobrem parsing e rejeição de recurso negativo. RAM não é peak; campos nulos = não medido. Aguardar CI #1973 / `47692071078`. Sem áudio real: 92/100.

## Lotes 44–45 — telemetria persistida
O resultado WhisperX já era usado para substituir timestamps no rascunho, mas CPU/RAM/tempo não eram guardados. Agora SyncProfile armazena os três campos opcionais, MainWindow preenche ao salvar NeedsReview e loga resumo; teste cobre round-trip JSON. Run #1988 / `47692337700` aguarda conclusão. RAM é RSS final, não pico. Peso 92/100 até áudio real e aceite físico.

## CI #1988 — SUCCESS completo
Run `47692337700` / SHA `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`: Build, Test cue timeline, ZIP, app upload, installer e uploads concluídos com success. Testes cobriram persistência CPU/RSS/duração em SyncProfile. Artefatos: app `16004858215`, ZIP `16004703680`, installer `16005222717`; hashes registrados em RETOMADA_ATUAL e checklist. Isso ainda não mede música real. Conversor CSV adicionado depois e aguarda CI #2003+.

## CI #2000 / #2004 — estado
#2000 `47692490019` completed/success com Build, suite, ZIP e installer. Artefatos app `16005364522`, ZIP `16005617799`, installer `16005961159`. #2004 `47692604985` passou Build e Test cue timeline, incluindo pipeline CSV->JSON->avaliador e separação de ocorrência/camada; installer ainda estava em andamento na última consulta. #2012 verifica correção do setup script. Sem gravações reais, 92/100.

## Lotes 46–50 — modelo fixado e batch runner
Modelo WhisperX pt fixado para `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; verificador cria manifesto e pode calcular hash do cache. Novo runner exige 3 gravações autorizadas, executa repetidamente em offline, grava CSV/JSON e SHA-256 de áudio/letra, e aborta se fontes mudarem. Teste C# usa worker fake e 3 casos. #2030 completed/success; #2037/#2038/#2039/#2041 passaram Build/Test; #2050 valida opções finais de manifesto. Confirmar runs terminais. Sem áudio real, 92/100.

## Lote 51 — modelo identificado no perfil
O worker agora informa ID exato do alinhador pt; cliente valida o modelo esperado e SyncProfile persiste AlignmentModel junto com CPU/RAM/duração. MainWindow grava e loga. Testes cobrem parse, rejeição de ID inesperado e round-trip. CI #2069 / `47693779897` em andamento. Sem áudio real, 92/100.

## Lotes 51–52 — identidade de modelo e gate offline
O worker reporta o ID fixado; cliente valida, SyncProfile persiste e MainWindow loga. O batch runner exige manifesto `verified_offline`, offline=true, idioma pt, CPU, modelo esperado e mesmo modelDirectory. CI #2080 passou Build/Test; #2083 verifica a checagem de diretório. Sem gravações reais, 92/100.

## CI #2080–#2084 — correção do fake manifest
#2080 falhou por ausência do argumento obrigatório --environment-manifest no teste; #2083 falhou porque o manifesto fake não informava device=cpu e model_directory. Fixtures corrigidas. #2084 passou Build/Test cue timeline, ZIP e uploads app/ZIP; installer build ainda em andamento. O gate offline agora valida status, idioma, device, modelo e caminho do cache. Sem áudio real: 92/100.

## CI #2084 — completed/success
Run `47694024147` / SHA `864de56c3bb6ac0035b800aa163a7f93612d3cdc`: todas as etapas passaram, incluindo Test cue timeline e installer upload. Artefatos app `16005853467`, ZIP `16005874832`, installer `16006615593`; hashes no registro de progresso. O teste usa manifesto e worker sintéticos; não é avaliação musical real. 92/100.

## Lotes 53–54 — repetibilidade e drift
Batch runner compara repetições por sequência e jitter temporal (mediana/P95/máximo). Avaliador mede drift assinado ms/min global e por grupo. Teste fake de 3 faixas/2 runs passou no CI #2107 Build/Test; ZIP em andamento. CI seguinte valida drift. Não confundir estabilidade com precisão; 92/100.

## CI #2110–#2128 — drift por grupo
Falha identificada: grupo de backing vocal existente só na previsão não possuía arrays de erro no default, causando KeyError ao calcular drift. Corrigido no SHA `801853a...`; CI #2128 / `47694615848` valida. Teste de refrão/backing cobre esse caso. Sem áudio real; 92/100.

## CI #2128 — drift fix
Run `47694615848` / SHA `801853ab...`: Build/Test cue timeline passaram com grupo backing-only e drift sem correspondência; ZIP/app upload passaram, Inno Setup em progresso. #2135 testa a revisão mais recente do batch runner. Sem áudio real, 92/100.

## CI #2135 — batch runner e drift
Run `47694689019` / SHA `dea3099d...`: Build/Test passaram com batch de 3 casos/2 runs, manifesto offline, hashes áudio/letra e jitter; ZIP/app upload passaram, installer build em andamento. Não é medição acústica real. 92/100.

## CI #2135 — SUCCESS completo
Run `47694689019` / SHA `dea3099dcb647e3dcd579c1709fc42747c8b048b`: todas as etapas Windows passaram. Artefatos app `16006786222`, ZIP `16007190349`, instalador `16007245199`; hashes no progresso/checklist. Testes usam worker fake e fixtures sintéticas, não canto real. 92/100.

## Dependência externa para 100%
Não há áudio anexado nesta conversa nem gravações na Library. Os 6 pontos de precisão musical dependem de três gravações autorizadas pt-BR, letras e anotação manual independente; executar o runner local no Windows e trazer os relatórios/CSVs. Os 2 pontos restantes dependem de aceite físico Windows/Holyrics/projeção. Não fabricar evidência.

## Templates de entrada para a validação real
Criados `tests/fixtures/whisperx-evaluation/manifest.example.json` (3 faixas) e `annotations.example.csv` (colunas de palavra/tempo/seção/ocorrência/camada). Copiar para pasta local, preencher caminhos e anotações; manter áudios e resultados fora do Git.
## Batch 44 — in-app WhisperX bootstrap for installer + portable (2026-12-06)

User request: include the PowerShell preparation in both Windows installer and portable so the operator does not need to run commands manually.

Implemented:
- Services/WhisperXSetupService.cs runs the bundled script from the app, streams stdout/stderr lines to the UI, supports cancellation, verifies Python/venv/model/manifest outputs, then writes the enabled settings file only after successful offline verification.
- Assistente IA → Biblioteca offline now has a Preparar IA de canto automaticamente button with explicit consent and a progress/status dialog.
- The app package copies align.py, prepare_whisperx_pt.ps1, and verify_model.py to ai/whisperx-aligner.
- The script attempts user-scope Python 3.11 and FFmpeg installation through WinGet when absent, then installs CPU PyTorch, WhisperX and psutil, prepares the pinned Portuguese model, and verifies offline loading/hash.
- The portable ZIP staging folder receives lyravoxen.portable. Portable data/settings are stored in data/ai-runtime when writable; the installer continues using per-user LocalAppData/AppData.
- CI parses the PowerShell script and asserts all three assets exist in the published output before packaging.

Important limitations:
- First setup requires internet, several GB of free space, and explicit confirmation. Model weights are downloaded at first run, not redistributed in installer/ZIP.
- The bootstrap depends on WinGet/App Installer to provision missing Python/FFmpeg. If WinGet is absent or package installation is unavailable, the UI reports the failure; do not claim universal zero-touch setup until tested across supported Windows versions.
- The UI setup path is not yet a substitute for real singing validation. Checklist remains 92/100.
- CI #2180 began on an earlier intermediate commit; check the run triggered by the latest HEAD before claiming build/test/package success.
Follow-up hardening: the setup script records the absolute ffmpeg.exe path in ffmpeg.path. WhisperXSetupService requires that executable before declaring setup ready, and WhisperXForcedAlignmentClient prepends its directory to the worker process PATH. This avoids relying on the parent app's stale PATH after WinGet installs FFmpeg.
## Batch 44 CI correction

Run #2180 (47695991895) checked out intermediate SHA 13aa603b9b77fc11aec82b5ed5eff51bdcaa38c6. PowerShell parser validation and Restore passed; Build failed on ambiguous WPF/WinForms references to MessageBox and ProgressBar in MainWindow.AiQuickPanel.cs. Fixed in commit 35bcd4ee391c13d6d217a6b673e673911b26459e by fully qualifying WPF types.

Subsequent commits added persistent FFmpeg path handoff and validation. They are newer than the failed CI checkout and have not been compiled by a later run. No green CI for current HEAD has been found; local environment has no dotnet SDK. Keep installer/portable validation pending.
Ajuste do provisionamento FFmpeg: usar o pacote WinGet Gyan.FFmpeg (sem --scope explícito), cujo manifesto cria o alias de comando ffmpeg. O pacote Gyan.FFmpeg.Shared não é mais usado. A instalação segue via WinGet com validação do executável localizado.


## Retomada acelerada — CI #2208/#2209 e estado do setup (2026-12-06)

- HEAD verificado da branch `feature/ai-lyrics-sync-engine`: `0d0b04c119f55c832ae2154c26d384d086a433e0`; branch está em 0 commits à frente do SHA de entrada anterior, mas é HEAD real, `main` não foi alterada nesta operação.
- CI #2208 / Run `47696351411` / SHA `7936c4cb316cf2d56ef811f74be810766d0b81a4`: completed/success. Job `build` e suas 15 etapas passaram: parser do setup, Restore, Build, verificação dos três assets WhisperX, Test cue timeline, portable ZIP, app upload, portable upload, Inno Setup, installer build e upload. Artefatos: app `16006854592`, ZIP `16007551270`, instalador `16006752917`.
- CI #2209 / Run `47696371174` / SHA `0d0b04c119f55c832ae2154c26d384d086a433e0`: completed/success. Job `build` e as mesmas 15 etapas passaram. Artefatos: app `16007506487`, ZIP `16007073814`, instalador `16006599630`.
- #2208 registrou WinGet `Gyan.FFmpeg` sem `--scope` explícito, e #2209 esclareceu na UI a distinção entre Whisper de transcrição e WhisperX de alinhamento musical. A comparação entre os commits mostra que #2209 alterou somente `src/Lyravoxen.Desktop/MainWindow.AiQuickPanel.cs` (2 adições/2 remoções); #2208 foi uma alteração documental em `COMANDO_RETOMADA_LYRAVOXEN_IA.md`.
- A build confirma compilação/testes automatizados/empacotamento dos artefatos, não execução real de instalação WinGet, preparação de modelo em hardware do usuário, precisão de canto pt-BR nem aceite físico.
- Checklist oficial continua 92/100: 6 pontos dependem de três gravações pt-BR autorizadas com anotações independentes; 2 pontos dependem do teste real em PC Windows/Holyrics/projeção. Não alterar esses pontos por CI sintético.
- Implementação de bootstrap foi inspecionada: `WhisperXSetupService.cs` inicia o PowerShell, encaminha logs, permite cancelamento com kill da árvore de processos, valida Python/modelo/manifesto/FFmpeg e grava configurações via arquivo temporário/rename. `prepare_whisperx_pt.ps1` provisiona Python 3.11/FFmpeg pelo WinGet, instala PyTorch CPU/WhisperX/psutil sem pins de versão, prepara modelo pt e verifica offline. O CI valida sintaxe PowerShell e presença dos três assets, mas não executa bootstrap em Windows limpo.
- Observação de robustez para próximo lote: o script atualmente usa ambiente virtual persistente e instala dependências sem lock/pins; uma falha pode deixar o venv parcialmente atualizado. Avaliar reexecução/idempotência/recuperação, registro de versões e propagação de progresso. Não quebrar compatibilidade com o contrato de manifesto exigido por `run_validation_batch.py`.
- Próxima execução: adicionar testes automatizados do bootstrap com mocks/fixtures, testar reexecução e falhas de dependência/modelo, verificar SettingsPath/portable fallback, revisar preservação de variáveis de ambiente nulas e evitar declarar Setup Ready somente por existência dos arquivos: validar JSON do manifesto, ID do modelo, offline=true, language=pt, device=cpu, model_directory correspondente e existência/execução de ffmpeg.exe.
- Estado de bloqueio: nenhum áudio cantado foi fornecido nesta conversa; sem dados reais não medir nem conceder os 6 pontos acústicos. Os 2 pontos físicos permanecem dependentes do PC real do usuário.


## Continuidade acelerada — lote 56/57 (2026-12-06)

- Branch: `feature/ai-lyrics-sync-engine`; manter `main` somente leitura. Escopo Windows Desktop; não misturar Android.
- CI do lote 55: Windows build #2216, run `47698518892`, commit `d7df949d269a13ec6cdb4550b05e139adc3870a7`, completed/success. Todas as etapas passaram: validação PowerShell, Restore, Build, assets, Test cue timeline, portable ZIP, installer e uploads.
- Lote 56: extraída a validação do manifesto para `WhisperXSetupService.IsValidOfflineManifest`, agora testável isoladamente. `IsPrepared` usa essa validação e falha fechado para JSON ausente/malformado, status incorreto, offline=false, idioma/device/modelo diferentes ou diretório de cache divergente.
- Lote 56: `PrepareAsync` revalida `IsPrepared` antes de escrever `enabled=true`, evitando ativar backend por mero exit code zero/arquivos presentes.
- Lote 56: adicionada matriz automatizada para manifesto válido e inválidos (offline false, idioma errado, device errado, modelo errado, diretório diferente, JSON malformado e arquivo ausente).
- Lote 57: `prepare_whisperx_pt.ps1` agora executa `pip check` e smoke import de torch/whisperx/psutil, exigindo PyTorch CPU (`torch.version.cuda is None`) antes de continuar para preparar/verificar o modelo. O script mantém reexecução de pip como recuperação de venv parcial.
- Lote 57: teste de contrato confirma que o bootstrap contém `pip check`, import smoke e validação de PyTorch CPU.
- Commits recentes: `9846c19c793c839602e1dac4a9399ab4043d771c` (gate activation), `77a6a7662e5c74df63c77087e91fa09d85dc1cc3` (manifest validator), `ebaf7a79e01a89c947d289af708a5e15d41cfa08` (matrix tests), `14b863a5798e5108befee519f9b7377b41cafdcc` (bootstrap smoke), `7d5c470238a5dd6a8910302b80bd4048fc0be097` (bootstrap test). Confirmar HEAD e CI mais recente antes de novas alterações.
- Nota histórica substituída: CI #2222 `47699284267` no SHA `7d5c470...` concluiu completed/success integral, inclusive instalador e upload.
- Percentual ponderado oficial continua 92/100. Não atribuir pontos por testes sintéticos de contrato. Restam 6 pontos de alinhamento musical que exigem ao menos três gravações pt-BR autorizadas e referências manuais independentes; 2 pontos exigem teste real em PC Windows com áudio/projeção/Holyrics.
- Bloqueio para 100% de aceitação: nesta sessão não há gravações cantadas reais nem acesso ao PC/Holyrics do usuário. CI verde não mede precisão acústica nem substitui teste físico.
- Próxima ação: consultar run #2220 e o run associado ao último SHA; corrigir qualquer falha; depois preparar uma execução guiada local de avaliação com 3 arquivos autorizados do usuário, usando `run_validation_batch.py`, `annotations_to_json.py` e `evaluate_alignment.py`. Após isso realizar smoke test real no PC/projeção.


## Atualização de evidências — lote 56/57 e CI #2222 (2026-12-06)

- Run #2216 `47698518892`, SHA `d7df949d269a13ec6cdb4550b05e139adc3870a7`: completed/success integral. Validou lote 55.
- Lotes seguintes: `WhisperXSetupService.IsValidOfflineManifest` tornou-se função isolada e testável; a matriz testa manifesto correto e seis classes de falha. `PrepareAsync` só grava `enabled=true` após `IsPrepared` validar manifesto offline/modelo/cache/FFmpeg.
- O setup PowerShell agora verifica `pip check` e faz smoke import de `torch`, `whisperx` e `psutil`, exigindo `torch.version.cuda is None` antes de prosseguir.
- O CI #2222 `47699284267`, SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`, concluiu completed/success integral: Restore, Build, assets, Test cue timeline, portable, app, Inno Setup, instalador e uploads.
- Artefatos #2222: app `16009075064`; portable `16007913787`; instalador `16008712324`.
- Criado `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, roteiro operacional para 3 gravações pt-BR autorizadas, repetição duas vezes, anotação independente por seção/ocorrência/camada, avaliação mediana/P95/drift e aceite físico Windows/Holyrics. Roteiro não é evidência de execução.
- Atualizado `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` para deixar o fluxo integrado no app como procedimento recomendado; os comandos manuais históricos ficam apenas como referência.
- Progresso ponderado oficial permanece 92/100. Nenhum ponto novo atribuído: 6 dependem de gravações reais pt-BR com referência independente; 2 dependem de PC físico/projeção/Holyrics. Não confundir CI/fixtures com precisão acústica.
- HEAD após commits documentais/runbook deve ser consultado antes de prosseguir; `main` permanece intocada.


## CI #2222 — conclusão integral (2026-12-06)

- Run `47699284267`, SHA testado `7d5c470238a5dd6a8910302b80bd4048fc0be097`, branch `feature/ai-lyrics-sync-engine`: completed/success.
- Passaram: PowerShell parser, Restore, Windows Build, verificação dos assets, Test cue timeline (incluindo a matriz de manifesto e smoke-check do setup), portable ZIP, upload do app, upload do portable, Inno Setup, geração e upload do instalador.
- Artefatos: Windows x64 `16009075064` (75,772,104 bytes); portable ZIP `16007913787` (75,806,707 bytes); instalador `16008712324` (53,298,777 bytes).
- Run #2216 `47698518892` também permanece completed/success, validando o primeiro lote de readiness fail-closed.
- CI #2222 não executou o modelo WhisperX real com canto pt-BR; os testes de áudio usam fixtures/worker fake para validar protocolo, fluxo e métricas determinísticas. Não equivale a precisão acústica.
- Checklist ponderado permanece 92/100. Não aumentar a pontuação por estabilidade de build ou testes sintéticos. Restam os 6 pontos de validação com 3 gravações reais e referência independente, e 2 pontos de aceite físico no PC/Holyrics/projeção.
- Próxima ação para fechar os 8 pontos: usuário executar o roteiro `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md` com três gravações autorizadas e fornecer relatórios anonimizados; depois realizar teste físico no PC/projeção. Se algum critério falhar, corrigir motor e repetir lote antes de aprovar.


## Verificação final de continuidade — HEAD documental (2026-12-06)

- HEAD da branch `feature/ai-lyrics-sync-engine`: `78fe21bd6a272dd868509ee4306500176c0e4057`.
- HEAD de `main` observado: `af1707305fc6851628fcf070f5a19b26b2471134`; não foi alterado por esta sessão.
- CI #2222 `47699284267` completed/success no SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`; app, portable e instalador publicados.
- Checklist ponderado permanece 92/100. A conclusão dos 8 pontos exige evidência externa: 3 gravações reais autorizadas com referência independente (6 pontos) e teste físico Windows/Holyrics/projeção (2 pontos). Não há como substituir essas evidências por commits, testes fake ou CI.
- Roteiro: `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`.


## Lote 58 — identidade obrigatória no aceite final (2026-12-06)

- Reauditoria do avaliador encontrou que section_id, occurrence_id e layer eram aceitos como opcionais por compatibilidade histórica.
- Isso permitia executar avaliação final sem separar explicitamente refrões repetidos e camadas vocais.
- Adicionado modo fail-closed --require-identities: exige os três campos em toda palavra da referência e da previsão e rejeita previsão vazia.
- Teste Windows integrado: pipeline CSV→JSON→avaliador usa modo estrito; fixture incompleta precisa terminar com exit code 2.
- Runbook e protocolo atualizados para exigir o modo estrito na aceitação musical.
- Não altera pesos nem percentual: permanece 92/100. É hardening do aceite, não evidência de precisão acústica.
- Próxima ação: validar o commit no Windows CI; depois executar as três gravações autorizadas e o aceite físico.


## Estado de execução do lote 58 — correção e CI (2026-12-06)

- Primeiro CI do lote 58: Windows build #2250, run 47699987263, falhou em Test cue timeline por erro de sintaxe Python no novo modo --require-identities (f-string incompleta). Build do aplicativo havia passado; empacotamento foi pulado após falha nos testes.
- Correção aplicada em evaluate_alignment.py no commit ffb9a034ddb640c38d9f3e543e482a8962048f32; a mensagem de erro agora é montada por concatenação segura.
- Teste integrado ajustado no commit c5e12be21c51ac87e1851312fa6f70506b159f73 para confirmar exit code 2, saída padrão vazia e diagnóstico occurrence_id na saída de erro.
- CI #2258 / run 47700130813 valida o commit da correção; CI #2259 / run 47700139313 valida a correção mais o teste final. Ambos estavam in_progress na última consulta; não declarar o lote verde até resultado terminal.
- HEAD de código conhecido: c5e12be21c51ac87e1851312fa6f70506b159f73. HEAD documental anterior ao registro desta atualização: cbc54994e7922ab97825265787a1bbe88d2285a9.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.
- Progresso ponderado permanece 92/100. O hardening não atribui pontos de precisão musical nem aceite físico.


## Fechamento do lote 58 — CI #2259 aprovado (2026-12-06)

- Correção do avaliador e teste final integrados no commit de código c5e12be21c51ac87e1851312fa6f70506b159f73.
- CI Windows #2259, run 47700139313: completed/success. Passaram PowerShell setup validation, Restore, Build, verificação de assets WhisperX, Test cue timeline, portable ZIP, upload Windows x64, upload portable, Inno Setup, geração e upload do instalador.
- Artefatos #2259: Windows x64 16008399864 (75,772,104 bytes; SHA-256 46a63c7dfdba217a1eee4955d47b6c412eb7bf3a441d4145fcfac7aeb9fdd44d); portable ZIP 16008523189 (75,806,641 bytes; SHA-256 f80ff0b604f15c2577b7bc75d1e4997138f5a0da1722b047b210a0296000d89d); instalador 16009275522 (53,293,101 bytes; SHA-256 d5fffc401c051d445fd281b086de3b8846fc533dd0c2c677097b2cc1bdceb5e4).
- CI #2258, run 47700130813, também completed/success no commit de correção ffb9a034ddb640c38d9f3e543e482a8962048f32.
- CI #2250, run 47699987263, permanece registrado como falha inicial corrigida: erro de sintaxe Python no primeiro rascunho do modo estrito. Não contar como CI aprovado.
- O teste final verifica caminho CSV→JSON→avaliador com --require-identities e rejeita identidade incompleta (exit code 2, stdout vazio e diagnóstico em stderr).
- Progresso ponderado oficial permanece 92/100. Não atribuir pontos adicionais por hardening/CI: faltam 6 pontos de avaliação acústica em três gravações cantadas pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção.
- Artefatos não executam o modelo WhisperX em gravações reais; a suíte usa fixtures/worker fake. A validação acústica e o aceite físico continuam NÃO TESTADOS.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.


## Lote 59 — hardening do runner de validação (2026-12-06)

- run_validation_batch.py agora rejeita caminhos absolutos e path traversal para áudio/letra, incluindo symlinks que escapem da pasta do manifesto.
- Exige três gravações com SHA-256 distintos; não permite cumprir o mínimo de três casos com cópias byte a byte da mesma gravação.
- Valida contrato do worker: JSON object, protocolo v1, engine whisperx, language pt, modelo português fixado, duração positiva/finita, pelo menos duas palavras, tempos finitos/positivos/ordenados/dentro da duração, score opcional em [0,1] e métricas CPU/RAM/elapsed finitas e não negativas.
- lcs_pairs não associa tokens cuja normalização fica vazia (ex.: pontuação isolada), evitando estabilidade artificial.
- Teste de contrato adicionado à suíte Windows para paths fora da pasta, duplicação de hash, duração inválida, intervalos fora do áudio, modelo inesperado, score inválido e tokens vazios. Worker fake foi atualizado para declarar engine/language/model corretamente.
- Commits: runner f2759ea6f57862036c4b6000e2e1eb06e9484c0d; testes 6548700e582782b32f5163c5ed9b66191dd30125; correção de indentação do script Python embutido 9dce8e62acd41b4e21631c647c452938ac5fd71f.
- O CI #2259 (run 47700139313) é anterior ao lote 59; aguardar novo CI do commit atual.
- Pontuação continua 92/100. Não atribuir pontos: são guardas de validade do conjunto e protocolo, não evidência de acurácia musical.


## Fechamento do lote 59 — CI #2280 aprovado (2026-12-06)

- Commit validado: a809c82407d5593856d1a27cd67c5aac7c9ccccd.
- CI Windows #2280 / Run 47701274348: completed/success. Restore, Build, verificação dos assets WhisperX, Test cue timeline, ZIP portable, uploads, Inno Setup, geração e upload do instalador passaram.
- Artefatos: Windows x64 16008763986 (75,772,105 bytes; SHA-256 59b4bbd3af7c0a8569cfe0eb2431d62e9e403fc159f1f91e709b1f65f25b8e96); portable ZIP 16009447275 (75,806,478 bytes; SHA-256 a49fb64b20fcdb054594c9ddcd047608a8fbc905d84c822f120b5ff4b7f16463); instalador 16009183775 (53,295,580 bytes; SHA-256 da1c2658c3bfb6ee7e6cf5f212bcfba4074a59a624b5e5244689d7c689610c17).
- CI #2272 / Run 47701128694 falhou em Test cue timeline por indentação do script Python embutido; correção do delimitador raw string no commit a809c824...; CI #2280 confirmou a correção e todos os passos finais.
- O CI #2280 comprova build, contrato e testes automatizados; não executou WhisperX com canto real pt-BR. As 6 pontuações de precisão musical e 2 de aceite físico continuam pendentes.
- O teste de hashes impede arquivos byte-a-byte idênticos; hashes diferentes não garantem por si só gravações musicalmente distintas (ex.: mesma faixa reencodificada). A distinção musical/independência dos casos continua sujeita a confirmação humana.
- Progresso ponderado permanece 92/100. Não atribuir pontos por hardening/CI.
- main observada e não alterada: af1707305fc6851628fcf070f5a19b26b2471134.


Lote 60 — validação estática de prontidão do pipeline (2026-12-06)

- Auditoria em HEAD inicial `50e9ab7fa2e1da7d737686e18999aafa4fb8d17a`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O pipeline existente já contém `run_validation_batch.py`, `annotations_to_json.py`, `evaluate_alignment.py --require-identities`, worker WhisperX, modelo pt fixado e roteiro de aceite. Não foi criado segundo motor nem repetido o Lote 59.
- Batch runner exige pelo menos três casos, manifesto offline verificado, modelo pt fixado, execução CPU, caminhos contidos, hashes distintos e contrato do worker; duas execuções por caso no padrão documentado.
- Batch runner produz CSV previsto com section_id/occurrence_id vazios intencionalmente; a anotação humana deve atribuir seção, ocorrência e camada antes da avaliação estrita. Não preencher identidades automaticamente.
- O conversor `annotations_to_json.py` exige colunas word/start/end, valida intervalos e aceita identidades; avaliador estrito exige identidades completas.
- Runbook exige três gravações cantadas pt-BR, autorizadas, letras exatas, duas anotações independentes e adjudicação, relatório de cobertura/omissões/extras/mediana/P95/drift/CPU/RAM/tempo e aceite Windows/Holyrics.
- Não há áudio autorizado, letras/referências independentes nem PC/Holyrics físico fornecidos nesta sessão. Nenhuma inferência WhisperX real foi executada. Não conceder os 8 pontos.
- CI #2280 / run 47701274348 continua sendo a evidência terminal para o último código validado `a809c82407d5593856d1a27cd67c5aac7c9ccccd`; confirma build/testes/artefatos e não precisão acústica.
- Progresso ponderado oficial permanece 92/100. Necessário: execução externa no PC autorizado com 3 gravações reais e depois teste físico de playback/projeção.
- Limite metodológico: dois passes independentes feitos pelo mesmo operador não equivalem necessariamente a dois anotadores independentes; registrar identidade de anotadores anonimizadas e adjudicação.


## Lote 61 — instrumentação da amostragem externa (2026-12-06)

- HEAD acompanhado: `6cd507e41a2ad6d541b8566726690d4d15053130`; branch exclusiva `feature/ai-lyrics-sync-engine`.
- O commit atual contém ajuste/teste de amostragem periódica de árvore de processos com processo filho de longa duração. O runner separa recursos reportados pelo worker (CPU/RSS no término) dos recursos observados pelo runner (CPU amostrada, RAM máxima observada e duração).
- O teste embarcado verifica uma execução de processo prolongada, retorno JSON, método de amostragem, valor de RAM observado e duração mínima. A suíte também mantém os testes de path traversal, hash duplicado, contrato do worker e saída inválida do Lote 59.
- Limitação explícita: `peak_ram_mb` é o máximo entre amostras de processo/descendentes; picos transitórios entre amostras podem ser perdidos. Isso não é pico absoluto garantido. Ausência de psutil ou falha de amostragem deve ser tratada como NÃO MEDIDO.
- CI Windows #2307 / Run `47724978896`, SHA `6cd507e41a2ad6d541b8566726690d4d15053130`: última consulta em `2026-12-07T00:49:50Z`, estado `in_progress`; setup PowerShell e Restore concluídos, Build em execução; teste cue timeline e empacotamento ainda pendentes. Não declarar CI verde.
- Não houve execução WhisperX em gravação real, nem validação manual independente, nem aceite físico Windows/Holyrics. Pontuação não muda: **92/100**; lote 59 não repetido.
- Próxima ação: confirmar conclusão do CI #2307; se verde, avançar para preparação no PC Windows com três gravações autorizadas, letras exatas e anotação independente; os dois pontos físicos permanecem pendentes até o aceite real.
- Restrições preservadas: sem alterações em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox, `NeedsReview` e aprovação humana mantidos.

## Handoff — Lote 61 fechado em CI (2026-12-06)

- Branch `feature/ai-lyrics-sync-engine`; código validado `1eb6b099ffc55e1504561d90039ba2e8123fcc2a`; HEAD documental antes deste fechamento `e9eef2111abb1bfcd510f2135e8fffaa229f96c4`.
- CI #2318 (`47725991915`) e #2319 (`47726072160`) completed/success. Build, Test cue timeline e geração/upload de Windows x64, portable ZIP e instalador passaram.
- Artefatos e SHA-256 estão listados em `RETOMADA_ATUAL.md` e `AI_LYRICS_SYNC_ENGINE_PROGRESS.md`.
- Teste Python inline C# foi estabilizado sem raw string aninhada. Telemetria CPU/RAM periódica implementada; RAM é máximo observado entre amostras e não pico absoluto.
- Pontuação continua 92/100. Próxima fase obrigatória: validação com 3 gravações reais autorizadas pt-BR com letras e anotações independentes, depois aceite físico PC Windows/Holyrics. Não conceder 8 pontos por CI/fixtures/documentação.
- `NeedsReview` e aprovação humana permanecem obrigatórios; não aplicar perfil por conta própria.

## Lote 62 — robustez de telemetria parcial / fallback (2026-12-06)

- O runner passou a validar cada leitura de processo antes de agregar RSS/CPU. Processos filhos que desaparecem ou ficam inacessíveis são ignorados na amostra parcial, com erro registrado; a execução do worker continua.
- Campos explícitos: `cpu_metrics_status`, `peak_metrics_status`, `sampling_error_count`; quando psutil está ausente, CPU/RAM ficam `not_measured` e `null`, nunca zero artificial.
- Testes integrados adicionados: ausência de psutil (fallback); processo filho que desaparece entre enumeração e leitura; amostra parcial ainda mensurável com processo raiz; worker continua normalmente.
- Código runner: `c0129960d87626353658a27923e2476cc76e957d`. Teste fallback: `d279beb246d5b0c74909cb08198543940bc6c7bd`. Ajuste do mock para compartilhar a classe de erro do psutil: `d71989a4d98f0da8eb004a1a419b69b0eccf45df`.
- CI #2321 / Run `47726542853` (runner), #2322 / Run `47726566191` (fallback/filho inacessível), e #2324 / Run `47726911885` (mock combinado corrigido): todos **completed / success**. O CI #2323 falhou por mock de teste com hierarquia de exceção divergente; corrigido em `d71989a4...` e confirmado por #2324.
- CI #2324 artefatos: Windows x64 `16019722501` (75,772,094 bytes; SHA-256 `dcd3122a7d53d5bb41d2cfd1fa2739830961eb532ddb447a938efebd399f33d9`); portable ZIP `16018779453` (75,806,562 bytes; SHA-256 `128c544bfc83a61c2e1480a50e7a2f16f8cf88d6c58a35d39e3398153ff77308`); instalador `16019712405` (53,294,335 bytes; SHA-256 `5e1b6fc4fb16e092d9c0867eb334833116d4801a48ccc8f5af9dd5159a89e037`).
- Limite metodológico: a RAM máxima é o máximo observado entre amostras; picos entre amostras podem escapar. Filhos inacessíveis são excluídos da soma e contados em `sampling_error_count`, não estimados por suposição.
- Progresso ponderado segue **92/100**. Lote 62 é robustez de telemetria e testes automatizados; não concede os 6 pontos de validação acústica real nem os 2 pontos de aceite físico Windows/Holyrics.
- Próximo lote recomendado: endurecer timeout/cancelamento e garantir encerramento/recolha de worker e descendentes, drenagem stdout/stderr sem deadlock e tratamento de BrokenPipe/worker que fecha stdin; depois executar três gravações reais autorizadas pt-BR e aceite físico.
- Sem alteração em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox. `NeedsReview` e aprovação humana preservados.

## Lote 63 — encerramento de worker e descendentes (2026-12-06)

- Código: `df9f96f311119ee7d0daed8c64dc507254dee0c2` adicionou `terminate_worker_tree` e drenagem de stdout/stderr com tempo limite; `ccb174a826711e90495e83c6f30af7a7fec67372` registra stdin fechado; `d2d8452a78e4d8bf0794f448048ddab4c87e29dc` tenta terminar descendentes mesmo se o pai já saiu.
- Testes: timeout com filho herdando pipes e worker que fecha stdin com descendente vivo em `08b14e993ab384e5abbb956102f6f8bb224a6018`; scripts filhos simplificados em `6e9673eccc78db29d7f3bd2b84439dcadf270aca`; teste PID sentinel após saída normal do pai em `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2330 / Run `47727419637` em `6e9673e...`: completed/success. Restore, Build, Test cue timeline, portable, Windows x64 e installer passaram. Artefatos: Windows `16020051844` SHA-256 `297681894a2b78a5a0380a9705b12c4565cba8bea2725a3e06b3d4835cef7f14`; portable `16019249586` SHA-256 `9603e3e83bdcf42838080877f6bff5159e238c80962d6f296b71853877bc710d`; installer `16019939029` SHA-256 `710bf60675ebdcf74fa96181eb861833ef66d0a4f2818c9e08d1b0be6e2afd50`.
- CI #2331 / Run `47728527771` testa o PID sentinel após saída normal do pai; status na última consulta: in_progress, Restore/Build concluídos e Test cue timeline em execução. Confirmar estado terminal antes de encerrar o lote.
- Lote 63 (timeout com pipes herdados) passou Test cue timeline em #2330. O teste PID sentinel está no #2331 e é o check adicional do cenário de pai saindo antes do filho.
- Não pontuar esse lote; progresso permanece 92/100. Os 6 pontos acústicos exigem três gravações pt-BR reais autorizadas, letras exatas e anotações humanas independentes. Os 2 pontos restantes exigem PC Windows/Holyrics e projeção real.
- Pendências para próxima sessão: obter 3 gravações autorizadas distintas musicalmente e letras exatas; rodar duas vezes cada no WhisperX CPU/offline português; coletar referências independentes com seção/ocorrência/camada; avaliar cobertura/omissões/extras/mediana/P95/drift/estabilidade/CPU/RAM/duração; depois aceite físico no Windows com áudio local, pause/resume/seek/troca, projeção palavra a palavra e Holyrics QuickPresentation/permissões/fallback.
- Restrições: main intocada, sem merge; não misturar Android/APK/DeX/PhoneBox; NeedsReview e aprovação humana mantidos.


## Handoff atualizado — próxima ação é validação externa, não nova implementação (2026-12-06)

Branch `feature/ai-lyrics-sync-engine`; código `0a33b0218f3e26391e6d9f3a22ff84543575fef3`; HEAD documental `19a013c81506198d1687f32cd39d50c1de2b7540`.

- #2331 / `47728527771`: completed/success, PID sentinel aprovado.
- #2332 / `47728745464`: completed/success; Restore, Build, Test cue timeline, PowerShell setup validation, packaged WhisperX assets, portable ZIP, Windows installer e uploads aprovados.
- Artefatos prontos: installer `16021320963`, Windows x64 `16020557142`, portable ZIP `16020267588`.
- Próxima fase: usar instalador, preparar WhisperX pt CPU (primeira preparação exige internet), executar OfflineVerify, depois lote de 3 gravações autorizadas com 2 execuções por faixa e anotação humana independente. Finalizar com aceite físico Windows/Holyrics.
- Nenhuma alteração em main/merge/Android. Não elevar 92/100 sem evidências acústicas e físicas; preservar NeedsReview.
