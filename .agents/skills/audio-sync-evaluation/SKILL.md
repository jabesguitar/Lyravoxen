---
name: audio-sync-evaluation
description: Evaluate singing-to-lyrics and vocal-reference-to-instrumental synchronization with reproducible acoustic evidence. Use when changing alignment engines, candidate ranking, cue timestamps, chroma/subsequence matching, or sync quality gates.
---

# Audio Sync Evaluation

## Required context
Read `AGENTS.md`, `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, the current sync roadmap, and the active branch's sync requirements before acting.

## Workflow
1. Identify the exact baseline engines, versions, models, configuration, and active fallback. Do not replace or reorder them.
2. Inspect current tests and recent CI logs. Reproduce the first causal failure before editing.
3. Use only authorized recordings. Record source authorization, SHA-256, duration, sample rate, channels, language, and musical conditions. Never upload private recordings to third-party services without explicit authorization.
4. Separate synthetic fixtures from real singing recordings. Label every result with evidence class: static, synthetic, speech-only, singing-real, or physical end-to-end.
5. Benchmark one candidate at a time against the unchanged baseline and a held-out set. Record WER/CER, temporal median/P95/max, drift, coverage, top-1/top-2 margin, occurrence identity, abstention rate, CPU/RAM/time, and model provenance.
6. Treat speech forced alignment as a candidate for singing only; validate PT-BR singing with real authorized recordings.
7. Require abstention/NeedsReview when independent temporal occurrences are indistinguishable. Deduplicate alternate windows/transpositions of the same occurrence without merging genuinely separate occurrences.
8. Keep new engines shadow-only until holdout evidence, licensing, trusted provenance, and regression gates pass.
9. Preserve stable fallback and active cues. Never auto-promote untrusted scores or synthetic test outputs.
10. Record exact commands, commits, CI run IDs, failures, artifacts, evidence hashes, and next action in continuity docs.

## Acceptance
- Reproducible holdout report with exact engine/model revisions.
- Tests cover same-occurrence duplicates and distinct equally strong occurrences.
- No invented timestamps; no promotion without trusted evidence.
- No regression to existing sync paths or layouts.

## Prohibited
- Claiming a build or mock proves acoustic accuracy.
- Using copyrighted/unapproved recordings without permission.
- Disabling ambiguity rejection to make tests pass.
- Replacing the production engine based on a single fixture.
