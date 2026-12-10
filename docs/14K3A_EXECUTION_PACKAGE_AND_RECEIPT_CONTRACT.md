# 14K.3A — Execution package and immutable receipt contract

Date: 2026-12-09
Branch: feature/ai-sync-batch-13c-current-session-guard
Baseline: 14K.2B, CI #3397, run 48428008954, commit 34724bc14fd1496a66ac8c27315f46c0d55629f1 (SUCCESS).

## Purpose

Define the smallest truthful, auditable boundary for one local singing-alignment evaluation. This lot is candidate/evaluation-only. It does not create or publish projection cues, change playback, modify scheduler state, or claim acoustic success.

## Package inputs (all mandatory)

- Exact vocal-reference file selected by the operator, role-confirmed and rights/consent verified for synchronization-evaluation.
- Independent instrumental playback/reference file for the same composition and arrangement, independently sourced and separately authorized.
- Exact PT-BR lyric revision, represented by a revision identifier and SHA-256; never persist lyric text in the receipt.
- Validated VocalToInstrumentalMapBundle with human-audited anchors and occurrence/section identity; no auto-invented map.
- Validated AuthorizedCorpusManifest entries for both recordings, with SHA-256, duration, sample rate, rights holder, license, consent and permitted use.
- Independently annotated onset ground truth with annotator/reviewer provenance. Missing ground truth means NotMeasured, never a synthetic score.
- Explicit local engine profile, exact model/worker/runtime hashes and valid offline attestation. Missing or stale attestation blocks process invocation.

## Receipt schema (v1)

Required fields:
- SchemaVersion, RunId, StartedAtUtc, CompletedAtUtc, Status, ReasonCode.
- Opaque recording IDs and roles, source SHA-256 values, duration/sample rate and source-independence result.
- Composition/arrangement/occurrence IDs and map/evidence-set fingerprint.
- LyricRevisionId and LyricSha256 only (no lyric text).
- EngineId, EngineKind, ModelId, ModelRevision, ModelSha256, RuntimeId, WorkerSha256, attestation fingerprint.
- Chroma extractor/version/profile fingerprint and per-source sequence provenance IDs.
- Stage records: validation, extraction, alignment, mapping, benchmark; start/end, outcome, elapsed time, exit code where applicable.
- Word counts, abstention state/reason, benchmark status and metric values only when valid ground truth exists.
- Result payload SHA-256 and receipt integrity hash.

Privacy:
- Do not persist audio bytes, lyric text, personal data, absolute local paths, secrets, access tokens or consent documents in Git.
- Use opaque asset IDs and metadata hashes. Keep local paths and audio only in the operator's local environment.
- Receipt must not imply rights approval merely because a file is readable.

## Fail-closed status model

- NotMeasured: required real input or ground truth absent; metrics are null.
- Rejected: provenance, rights, integrity, source role, session binding, map, or attestation invalid.
- Cancelled: cancellation/timeout; preserve partial stage metadata without output acceptance.
- CandidateReady: full processing completed and candidate produced, still NeedsReview and not projectable.
- EvaluationComplete: independent ground truth validated and metrics computed; still no projection authorization.
- Failed: unexpected runtime/process failure with bounded reason code.

No default score, no zero substituted for missing metric, no auto-publish, no fallback to system loopback as an independent instrumental source.

## Implementation sequence

1. 14K.3A-1: add immutable receipt DTO and validators; test required/forbidden metadata, hash formats, chronology, stage consistency and status invariants.
2. 14K.3A-2: add orchestration boundary using injected file verifier, alignment runner, mapping evaluator and clock; adapters must return explicit abstention when unavailable.
3. 14K.3A-3: add deterministic fake-adapter tests for fail-closed branches only. These tests prove orchestration contracts, not acoustic accuracy.
4. 14K.3A-4: wire test project explicitly, compile and run TimelineTests, OfflineTests and Windows build; review diff allowlist.
5. 14K.4: execute the real local process with operator-supplied authorized vocal/instrumental WAV pair, exact lyrics revision, approved map, valid local WhisperX attestation and independent ground truth. Capture receipt locally and report measured metrics. No media uploaded to GitHub.

## Mandatory negative tests

- Missing vocal or instrumental file; same hash or same source ID; file changes while reading.
- Wrong role, unverified rights/consent, use not permitted, malformed manifest.
- Missing lyrics revision/hash; stale session/revision/cancellation generation.
- Missing or ambiguous map; mismatched composition/arrangement/occurrence.
- Missing/stale model or worker attestation; engine not enabled; timeout/cancel.
- Missing ground truth; invalid annotator provenance; duplicate/leaked recording group in holdout.
- Any candidate output remains CandidateOnly=true, PublishedToScheduler=false, CanProject=false.

## Protected surfaces

No edits to main, no merge, no Android/APK/DeX, no Principal/Equipe UI layout, no active player behavior, no scheduler, no definitive WordCue persistence, no Holyrics/projection, no manual sync/fallback, no worker/model upgrade, and no changes to the separately protected Principal/Equipe branches.

## Exit criteria

- Receipt and orchestration contract tests pass.
- Both CI jobs and all existing timeline/offline tests pass on the exact final commit.
- No forbidden files changed; review full diff.
- Real acoustic metrics remain NOT MEASURED until 14K.4 executes with authorized assets and independent ground truth.


## 09/12/2026 — 14K.3A-2 implementado; CI #3400 pendente

- 14K.3A-1 CI #3398 / run 48431151988: COMPLETED/SUCCESS. Jobs cloud-worker-tests e build passaram; três artefatos Equipe publicados. Isso valida a CI/compilação, não sincronização acústica real.
- 14K.3A-2 código criado em `src/Lyravoxen.Desktop/Services/SingingAlignmentEvaluationOrchestrator.cs`. Commits: implementação inicial `24201f979e00f10039dc20c27027b794a43839c0`; correção de binding `a25b2e98e11b4025dad4528f27596f468d42baa0`.
- O orquestrador usa dependências injetadas para verificação de integridade WAV, runner local opt-in e avaliação de mapeamento. Faz preflight fail-closed de sessão vinculada, manifesto autorizado, par vocal/instrumental independente, URI local, mapa estrutural, revisão/hash da letra e perfil chroma; verifica hashes/metadados antes e depois do processamento; valida proveniência do runner e do candidato; emite receipt somente candidate-only, sem mídia/letra/caminhos absolutos.
- Ajuste importante: IDs dos assets no manifesto são recebidos separadamente dos SourceIds da sessão; não se presume que sejam a mesma identidade. PlaybackId também é validado separadamente do TrackIdentity.
- O runner real continua dependência explícita injetada e deve permanecer desabilitado/abster-se sem configuração e attestation válidas. Não foi criado adaptador fictício nem alegado alinhamento acústico real. Mapeamento também é injetado e não cria âncoras.
- CI do commit final `a25b2e98e11b4025dad4528f27596f468d42baa0`: run `48432424789`, Windows build #3400, status PENDING no momento do registro. Aguardar resultado antes de outro commit de código.
- Próximo lote pré-registrado: 14K.3A-3 — testes determinísticos de abstention, cancelamento, mutação de arquivo, manifesto/URI/hash divergente, mapa inválido, runner desabilitado/attestation ausente e invariantes candidate-only. Depois 14K.3A-4 fará wiring explícito do harness e validação CI completa.
- Métricas acústicas continuam **NÃO MEDIDAS**. Nenhum resultado de fixture, build ou adapter simulado será tratado como sincronização funcional.
- Proteções mantidas: branch `feature/ai-sync-batch-13c-current-session-guard`; sem main, merge, Android/APK/DeX, Principal/Equipe UI, player, scheduler, WordCue definitivo ou projeção/Holyrics.


## 09/12/2026 — diagnóstico CI #3400 e correção de compilação

- CI #3400 / run 48432424789, commit a25b2e98e11b4025dad4528f27596f468d42baa0: cloud-worker-tests SUCCESS; job build FAILED na compilação desktop. Logs apontaram exclusivamente símbolos de I/O sem namespace importado em SingingAlignmentEvaluationOrchestrator.cs: Path, FileInfo, FileStream, FileMode, FileAccess, FileShare, FileNotFoundException e InvalidDataException (CS0103/CS0246). Não foram apontados erros adicionais no compilador.
- Correção mínima aplicada no commit 933b785c2acb94bb2a62732d0117668508d758df: inclusão explícita de `using System.IO;` no novo arquivo do lote 14K.3A-2. Nenhum arquivo funcional pré-existente foi alterado.
- CI de verificação da correção: run 48433820900, Windows build #3401, status IN_PROGRESS no registro. Aguardar conclusão; não iniciar 14K.3A-3 antes do resultado. Se falhar, diagnosticar e corrigir primeiro.
- 14K.3A-2 permanece implementado, porém ainda não validado pela CI. 14K.3A-3 continua pré-registrado, sem código iniciado.
- Métricas acústicas: NÃO MEDIDAS. Build/testes de contrato não comprovam sincronização real.


## 10/12/2026 — CI e integração do harness

- CI #3401 / run 48433820900 / commit 933b785c2acb94bb2a62732d0117668508d758df: SUCCESS (cloud-worker-tests + build).
- 14K.3A-3 commit c0304da1fded98e1557153351eb77fd6b981d8ed adiciona testes determinísticos para request ausente, pacote incompleto, cancelamento antes do processamento e invariantes candidate-only. Dependências fake são configuradas para falhar se invocadas.
- 14K.3A-4: o projeto TimelineTests compila explicitamente SingingAlignmentEvaluationOrchestrator.cs e Program.cs registra a suíte. CI #3404 / run 48435663933 / commit c0304da: SUCCESS em ambos jobs. O log Windows confirma execução do comando TimelineTests em Release; três artefatos Equipe publicados.
- Cobertura pendente: arquivo alterado durante execução; manifesto/URI/hash divergente; runner desabilitado ou abstendo-se; mapa inválido. Não inferir que esses casos estão testados.
- A CI valida contratos/compilação, não alinhamento acústico. 14K.4 só poderá ser executado com par autorizado de WAVs independentes, revisão exata da letra, mapa auditado, ground truth humano e attestation local.
- Métricas acústicas: **NÃO MEDIDAS**.
