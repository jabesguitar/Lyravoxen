# AI Sync — trust, provenance and real evidence gates

## Purpose
Keep acoustic synchronization evidence separate from compile/test evidence. A successful CI proves only the code paths that ran; it does not prove a vendor's identity, authorized audio provenance, sung-word accuracy, or live playback timing.

## Trust requirements (14A)
A vendor/model manifest is accepted only when it is:
- Authenticated to a trust root distributed independently from the manifest being evaluated (pinned public-key/certificate fingerprint or an equivalent managed trust-store entry).
- Signed over a canonical, versioned payload containing vendor identity, model/runtime identifiers, versions, artifact digests, supported language/task, license identifiers, source URLs and validity/revocation metadata.
- Verified with an allow-listed signature algorithm and strict key-use policy; reject unknown keys, expired/revoked credentials, duplicate/ambiguous identities, malformed canonical payloads, hash mismatch, unsupported model/language, and downgrade/replay.
- Verified before model/artifact extraction or loading. Fail closed: never silently fall back to unsigned metadata or mutable tags.
- Auditable: persist trust-root ID, signer fingerprint, signature algorithm, payload digest, artifact digest, verification time and policy version. Never log secrets/private keys.

A checksum supplied by the same untrusted manifest proves integrity only relative to that manifest, not vendor authenticity. TLS download alone does not establish long-term artifact provenance. Do not invent or embed a production vendor public key; a real trust root must come from a verified upstream distribution path and be reviewed.

## Corpus provenance requirements (14E)
Each recording requires documented rights/permission for the exact use (offline transcription/alignment, storage, testing, derivative timing annotations, and any sharing). Record owner/rightsholder, source, license/consent reference, allowed scope, acquisition date, responsible curator, and restrictions. Preserve a source hash and immutable original; never commit audio/lyrics or private consent documents to a public Git repository.

A valid musical case pairs a vocal reference recording with the exact corresponding instrumental playback recording and exact lyric revision. At least three distinct authorized recordings are needed for initial evaluation; duplicate audio hashes do not count. Keep a separate held-out recording set that is not used to tune thresholds.

## Evidence levels
1. Static/contract tests: input guards and state transitions.
2. Synthetic signal tests: implementation determinism only.
3. Authorized recorded cases: acoustic metrics against independently annotated reference.
4. Held-out evaluation: independent adjudication, no threshold tuning on holdout.
5. Physical acceptance: supported CPU/hardware, actual player/seek and Holyrics projection with operator observation.

Do not promote candidate maps, create live WordCue, or publish cues automatically as a consequence of levels 1–4. Existing NeedsReview/human approval is mandatory.

## Real corpus minimum workflow
1. Two annotators independently annotate every sung word's start/end and identity (section_id, occurrence_id, layer) from authorized reference audio.
2. Resolve disagreement by a third adjudicator; retain both original annotations, adjudicated version, annotator IDs, tool/version, timestamp, and rationale.
3. Mark vocal layer/lead/backing/ad-lib and repeated stanza identity; do not infer occurrence IDs from model output.
4. Freeze train/dev/holdout split by recording hash; thresholds may be calibrated on train/dev only.
5. Run WhisperX batch repeatedly for each vocal source under the pinned Portuguese model/runtime manifest; record CPU/RAM/elapsed and phase timings. Compare word-level timings against adjudicated labels.
6. Run reference-vocal→instrumental mapping separately. Report median/P95/max absolute error, signed drift (ms/min), coverage, omissions, ambiguous/rejected sections and per-layer/per-occurrence metrics.
7. Retain reproducible reports outside Git if they include audio-derived protected content; commit only redacted aggregate metrics and manifest identifiers/digests.

## Explicit non-goals / blockers
No legitimate corpus, licenses, consent or trust roots are present merely because a schema or validator exists. Without user/rightsholder-supplied authorized material and authentic upstream keys, 14A/14E remain blocked. Never substitute generated/synthetic audio or invented consent. Physical i5/Xeon and Holyrics acceptance must be performed on those systems.

## Current checkpoint
- Principal CI #3765 / run 48887672473: SUCCESS 6/6, including Sync Windows/Ubuntu, Cloud Worker, Playwright, Windows build/artifacts and FlaUI smoke.
- Acoustic score remains 92/100; CI result does not change that.
- Safe software work can improve the local evaluator and documentation, but must not claim real-data validation until the gates above pass.
