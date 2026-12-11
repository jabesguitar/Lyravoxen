# PT-BR singing corpus — independent annotation protocol

## Scope
This protocol governs the vocal-reference/instrumental-playback corpus for 14E. Only recordings with explicit permission for the stated evaluation use are eligible. Do not upload protected files to GitHub.

## Case record
A case record should identify:
- Stable case ID (ASCII letters, digits, underscore/hyphen).
- Vocal recording relative to a private manifest and its SHA-256.
- Corresponding instrumental playback recording and SHA-256.
- Lyrics text/revision ID and SHA-256.
- Rightsholder/performer/recording owner and evidence-of-permission reference (private, not the permission document itself).
- License/consent scope and expiry/restrictions.
- Language (pt-BR), recording format/sample rate/channels/duration.
- Curator and acquisition/verification dates.
- Train/dev/holdout split; distinct recordings must not share an audio hash.
- Alignment model/runtime identifiers and exact artifact digests.

## Annotation
Two human annotators work independently from the vocal recording. Each marks spoken/sung token boundaries in seconds and fills:
- word: exactly heard lyric token (retain punctuation only by agreed style).
- start, end: word interval relative to original recording, no shifting to model output.
- section_id: stable structural section (verse/chorus/bridge/etc.).
- occurrence_id: unique actual pass through a repeated section/stanza.
- layer: lead, backing, harmony, ad_lib, duet_voice_1, etc., using a controlled vocabulary agreed before annotation.
Annotators must not view model-predicted timestamps during first-pass annotation. Keep each annotator's original CSV immutable.

## Adjudication
Compare annotation sets by word and identity, not LCS alone where repeated words/sections occur. A third adjudicator resolves lexical/timing disagreements and layer/occurrence mismatch. Preserve a discrepancy log with both original values, final value, reason and adjudicator. Never overwrite independent annotations.

## Quality control and evaluation
- Validate finite, non-negative, monotonic intervals and exact identity fields.
- Compute annotator agreement before model evaluation; predefine boundary tolerance and report median/P95/max differences, coverage and per-layer/occurrence agreement.
- Freeze distinct recordings into train/dev/holdout by content hash. Do not tune confidence thresholds on holdout.
- Run each case repeatedly (at least two repetitions) and keep timing/resource reports.
- Report word count, coverage, omissions, unmatched words, start/end/midpoint median/P95/max, signed drift (ms/min), per-identity metrics and CTC-score distribution (diagnostic only).
- CTC scores are not calibrated probabilities. Thresholds require empirical PT-BR singing validation.
- Separate vocal transcription/alignment evaluation from mapping the vocal reference onto the corresponding instrumental playback.

## Privacy and retention
Audio, lyric files, consent documents, annotated word-level timestamps and worker responses may be copyrighted or personal. Keep source files and full outputs in access-controlled storage with explicit retention/deletion policy. Put only redacted metadata, hashes and aggregate reports into Git.

## Status
This document defines the process; it does not assert that any authorized corpus exists. Evaluation remains blocked until three distinct authorized cases and a genuinely independent held-out set have been curated and adjudicated.
