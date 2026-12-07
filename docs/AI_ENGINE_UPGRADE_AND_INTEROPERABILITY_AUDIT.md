# Lyravoxen — AI Engine Upgrade & Legal Interoperability Audit
Date: 2026-12-07
Scope: Windows Principal and Equipe branches only.

## Product requirement: upgradeable engines
The app must treat engines, model weights, dictionaries, runtime, and workflow packs as separately versioned assets. Never tie the app release to one frozen model. A user-facing AI Manager should expose:
- Check updates / Update now / choose version / release notes / compatibility / disk-space estimate / license and source.
- Stable (default), Beta, Experimental channels; opt-in per channel.
- Automatic update checks may notify, but installation is explicit and never interrupts an active task.
- Download to staging; HTTPS source validation; SHA-256 or signed digest when published; verify package structure and manifest; atomic activation; smoke test; rollback to prior known-good version.
- Keep project-level version pins and reproducibility manifest (engine, model revision, tokenizer, dictionary, runtime, workflow, parameters, seed, device).
- Separate update lanes for Whisper/WhisperX, alignment models, ComfyUI runtime, visual models, and workflows. A visual runtime update must never change the musical pipeline.
- Support pause/resume, cancel, repair, uninstall, storage cleanup with reference counting, and preserve user outputs. Never auto-download multi-GB models without consent.
- Capability manifest: task, languages, singing/speech domain, word/phoneme/line granularity, CPU/GPU vendors, VRAM/RAM/disk, quantization, license SPDX, model card, origin, immutable revision, file hashes, dependency constraints, min/max app version, security status.
- Compatibility resolver rejects incompatible combinations before download. Do not silently downgrade or replace a pinned production engine.
- Health and diagnostic page shows installed/available versions, integrity, last successful test, hardware fit, storage, and rollback action.

## Singing alignment research candidates (not yet integrated)
- Existing WhisperX remains baseline; current Portuguese wav2vec2 model was trained for speech and cannot be assumed accurate for singing.
- mVocalToolkit: modular local API exposing WhisperX transcription and aligner choices including SOFA, HubertFA, TIFA, WFL-ASR, MCFL, and optional mRefiner boundary refinement. Candidate harness only: https://github.com/Megageorgio/mVocalToolkit
- turbo-lyrics: known-lyrics CTC forced-alignment path and ASR path; reference implementation, not evidence of PT-BR performance: https://github.com/LoggeL/turbo-lyrics
- ATLAS: research benchmark for expressive singing styles and forced alignment, English GTSinger subset; useful for test design, not PT-BR validation: https://github.com/agiorgio99/atlas
- syncalong: MIT project for line-level LRC; useful for line-level fallback, not word-level replacement: https://github.com/retotito/syncalong
- stable-ts: archived 2026-05-30 per research source; retain only as frozen baseline if useful, not a strategic upgrade dependency.
- Some singing-tuned MMS/CTC checkpoints surfaced under CC-BY-NC-4.0. Do not ship/use as default without legal approval and license fit. Prefer permissively licensed models or user-authorized in-house training.
- MFA Brazilian Portuguese dictionary/acoustic model can be tested, but acoustic training is largely read speech/low-noise; singing, reverb, melisma, backing vocals and non-lexical syllables remain risks.
- Test candidates behind a common IAlignmentEngine adapter. Compare on same audio, exact user lyrics, two independent human references and adjudication. Metrics: word/phoneme boundary MAE, median/P95/max, omissions/extras/substitutions, lyric coverage, section drift, repeated chorus alignment, melisma handling, CPU/RAM/VRAM and wall time. Never average model timestamps blindly. Disagreement or unsupported cases remain NeedsReview.
- Vocal separation (Demucs/alternatives) is opt-in and must be compared against original mixture; preserve original timeline and report separation artifacts. DSP (librosa/onsets/chroma/energy) is supporting evidence, not a replacement aligner.
- stable-ts archive status and all external benchmark figures must be treated as third-party context, not Lyravoxen test results.

## Legal reverse engineering / interoperability policy
Allowed: inspect open-source source under its license; read public docs/issues/changelogs; use documented APIs and file formats; run black-box interoperability tests on authorized inputs; independently reproduce behavior from observable documented contracts; compare output quality; build clean adapters.
Not allowed: bypass DRM, authentication, paywalls, license checks, private APIs, rate limits or access controls; extract keys/secrets; copy proprietary source; redistribute model weights/datasets without rights; violate provider terms.
For each candidate keep a technology dossier: code license, separate model-weight license, dataset license, dependencies, attribution, copyleft/non-commercial flags, origin, immutable revision, hash, maintenance status, supported platform, reproducible benchmark and adopt/experiment/reject decision. Generate SBOM/THIRD_PARTY_NOTICES before distribution.

## Visual AI architecture
- ComfyUI is a modular runtime and local API candidate; workflows can package models/nodes/dependencies, but hosted Comfy API is paid and must not be presented as a free/local route. Local runtime and hosted provider must be distinct modes with clear cost/privacy disclosures.
- App-managed runtime: download, verify, extract safely, start/stop child process, health check, localhost-only binding (127.0.0.1), auth token where supported, queue, real progress, cancel, logs, repair and rollback. No visible console or PowerShell requirement.
- Keep runtime/model weights outside base installer and portable package; install on demand after hardware/disk/license checks.
- Model candidates are not approved until exact checkpoint license, model card, Comfy node dependencies, hashes, VRAM/RAM/disk and Windows execution are verified. Keep image and video workflows versioned independently.
- JSON is an internal workflow interchange. User sees presets and Import/Export/Restore buttons, not a requirement to hand-edit JSON. Validate schema, node allowlist, path confinement, resource limits and network access before execution. No arbitrary custom-node installation by default.
- Candidate image models: Z-Image-Turbo, FLUX.2 Klein, Qwen Image, LongCat Image; each exact checkpoint and license must be reviewed.
- Candidate video models: Wan2.2 TI2V-5B, LTX-2 family, LongCat-Video; weights/license/hardware must be verified separately from source-code license. No performance claims without Windows benchmarks.
- Hosted model APIs are optional only; disclose provider, data transfer, credentials, terms and charges. Never silently upload private media.

## Bible technology note — future project only
No Bible module is to be implemented in Lyravoxen Windows. For the separate future Bible project, investigate USFM 3.2 / USX / USJ JSON as exchange formats and OSIS / SWORD API for interoperability. Use SWORD/JSword APIs rather than reverse engineering the undocumented internal module format. Preserve canon, versification scheme, edition, language, revision, copyright/license, provenance, footnotes, cross-references and textual variants as first-class metadata. Never ingest copyrighted translations without permission; user-owned original translations remain separate and versioned.
References: https://docs.usfm.bible/usfm/latest/introduction.html ; https://docs.usfm.bible/usfm/latest/release-notes.html ; https://wiki.crosswire.org/File_Formats ; https://crosswire.org/sword/develop/swordmodule/

## Explicit implementation status at this audit
- This file is a research/architecture audit, not proof of code integration.
- The branch checks did not find VisualAiRuntimeService.cs or VisualAiWorkflowService.cs at the planned paths.
- CI runs #2691/#2692 returned queued with no jobs in the jobs endpoint; #2693 returned startup_failure with no jobs. Do not claim current source builds are validated.
- Musical score remains 92/100; visual AI has no score yet.
- The large green **TESTAR REAL** indicator must be enabled only after the current branch build is verified, automated gates pass, required in-app evidence workflow is ready, and real-world test instructions are prepared. Until then it must be visibly disabled/not-ready; do not invite the user to test stale artifacts.

## Next execution order
1. Diagnose GitHub runner/queue and obtain terminal builds on exact current code SHAs.
2. Audit existing engine adapter boundaries and add capability/version manifests without changing layouts.
3. Implement model/runtime upgrade manager and contract tests.
4. Build comparative singing-alignment harness; keep experimental engines opt-in until PT-BR singing evidence.
5. Implement in-app B2 evidence workflow and only then show large green TESTAR REAL.
6. Implement visual runtime manager, safe workflow presets, image/video generation, and model upgrade path as separate isolated batches.
7. Build both branches, validate Windows x64, Portable and Installer, update docs after each batch.

## Guardrails
No main changes, no merges, no branch mixing, no XAML/layout redesign, no Android/DeX/PhoneBox/ArteMica/quizzes in this project. Preserve pre-AI features. Do not invent test evidence, scores, artifacts or compatibility.
