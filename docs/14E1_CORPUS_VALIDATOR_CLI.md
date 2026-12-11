# 14E.1 — Corpus validation operator workflow

## Current repository state
This is an operator-facing workflow specification, not a claim that a local corpus CLI implementation is already integrated. Earlier agent patches were not published or recoverable and must not be treated as source.

## Existing tools
- tools/whisperx-aligner/run_validation_batch.py: requires at least three cases, rejects duplicate audio hashes, unsafe relative paths, unverified offline environment, and model mismatch. It runs cases repeatedly and writes word timing CSVs and a batch summary.
- tools/whisperx-aligner/annotations_to_json.py: converts separate reference and prediction CSVs to evaluator JSON. Supports section_id, occurrence_id and layer.
- tools/whisperx-aligner/evaluate_alignment.py: computes coverage, omissions, start/end/midpoint median and P95 error, drift per minute, grouping and diagnostic CTC score distributions. The --require-identities option requires all identity keys.
- tests/whisperx_evaluator_tests.py: is the CI check for evaluator behavior. It does not prove that real recordings exist or that human labels are correct.

## Required operator sequence
1. Privately collect at least three distinct authorized vocal recordings, corresponding instrumental playback files and exact lyric revisions. Keep permission evidence private and record reference IDs in an access-controlled manifest.
2. Obtain independent annotations from two people before showing model output. Adjudicate disagreements and freeze a holdout by recording hash.
3. Prepare the offline environment manifest with status verified_offline, offline true, language pt, device cpu, the exact pinned alignment model jonatasgrosman/wav2vec2-large-xlsr-53-portuguese, and the exact model directory. This is not a replacement for cryptographic vendor provenance/trust-root verification.
4. Run run_validation_batch.py using the manifest, Python executable, model directory, environment manifest and private output directory. Keep at least two runs per case.
5. Annotate predicted output with section_id, occurrence_id and layer using human review; do not fill these fields from predicted order.
6. Convert each reference/prediction pair with annotations_to_json.py and run evaluate_alignment.py --require-identities.
7. Review errors, coverage, omissions, drift, per-layer/occurrence results and resource metrics. Do not tune on the frozen holdout.
8. Publish only redacted aggregate reports and manifest/recording hashes; keep audio and full annotations outside Git.

## Known limitation to fix in implementation
Fixed in commit 025f5de5bb870170b3bee151f84d5a4e49ba7a4d: run_validation_batch.py now leaves section_id, occurrence_id and layer empty in predicted_words.csv until independent human annotation. The new test verifies that an unannotated prediction remains identity-incomplete and is rejected by strict --require-identities evaluation. Never infer layer/occurrence from prediction order. CI #3766 / run 48889122614 passed SUCCESS 6/6 for the exporter commit. CI #3767 / run 48889128092 / SHA 025f5de5bb870170b3bee151f84d5a4e49ba7a4d passed SUCCESS 6/6, including the evaluator diagnostics test and Desktop UI smoke. This sublot is validated at code/CI level only; no acoustic corpus was supplied.

## Gate status
No corpus files, permission evidence, independently annotated set, holdout or trust anchor were found in the repository during this audit. This is a data-availability blocker, not proof of a code defect. Safe implementation work may clarify placeholder handling and manifest metadata validation, but must not manufacture cases or mark 14E complete.
