# 14E.1 — Corpus validation operator workflow

## Current repository state
This is an operator-facing workflow specification. The private intake validator is now integrated at `tools/whisperx-aligner/validate_corpus_intake.py`; it validates local corpus integrity and annotation identity before the separate acoustic evaluation pipeline. It does not create or authorize a corpus.

## Existing tools
- tools/whisperx-aligner/run_validation_batch.py: requires at least three cases, rejects duplicate audio hashes, unsafe relative paths, unverified offline environment, and model mismatch. It runs cases repeatedly and writes word timing CSVs and a batch summary.
- tools/whisperx-aligner/annotations_to_json.py: converts separate reference and prediction CSVs to evaluator JSON. Supports section_id, occurrence_id and layer.
- tools/whisperx-aligner/evaluate_alignment.py: computes coverage, omissions, start/end/midpoint median and P95 error, drift per minute, grouping and diagnostic CTC score distributions. The --require-identities option requires all identity keys.
- tests/whisperx_evaluator_tests.py: is the CI check for evaluator behavior. It does not prove that real recordings exist or that human labels are correct.

## Required operator sequence
1. Privately collect at least three distinct authorized vocal recordings, corresponding instrumental playback files and exact lyric revisions. Keep permission evidence private and record reference IDs in an access-controlled manifest.
2. Obtain independent annotations from two people before showing model output. Adjudicate disagreements and freeze a holdout by recording hash.
3. Prepare the offline environment manifest with status verified_offline, offline true, language pt, device cpu, the exact pinned alignment model jonatasgrosman/wav2vec2-large-xlsr-53-portuguese, and the exact model directory. This is not a replacement for cryptographic vendor provenance/trust-root verification.
4. Run `run_validation_batch.py --intake-manifest` with the original private intake manifest, the verified Python executable, model directory, environment manifest and a fresh private output directory. See the example below.
5. Annotate predicted output with section_id, occurrence_id and layer using human review; do not fill these fields from predicted order.
6. Convert each reference/prediction pair with annotations_to_json.py and run evaluate_alignment.py --require-identities.
7. Review errors, coverage, omissions, drift, per-layer/occurrence results and resource metrics. Do not tune on the frozen holdout.
8. Publish only redacted aggregate reports and manifest/recording hashes; keep audio and full annotations outside Git.

## From intake to the vocal batch

Use the original schema 1 JSON. The redacted intake report omits the paths needed to run a batch. Review permission scope before running. Keep the offline model, inputs, stdout, logs and output directory in private storage.

```sh
python tools/whisperx-aligner/run_validation_batch.py \
  --intake-manifest "$PRIVATE_ROOT/intake.json" \
  --python "$VERIFIED_PYTHON" --model-dir "$VERIFIED_MODEL" \
  --environment-manifest "$PRIVATE_ROOT/environment.json" \
  --output-dir "$PRIVATE_OUTPUT" --runs-per-case 2
```

The runner validates every case, including the instrumental file and independent annotations, before starting the first worker. Use IDs of 1–64 ASCII letters, digits, underscores or hyphens. IDs must be unique ignoring case and usable as Windows directory names. Each case runs two to five times. The runner rechecks the vocal and lyrics hashes against the validated intake before processing each case and checks the WAV before and after every repetition. It passes only the vocal recording and lyrics as musical inputs to WhisperX.

Check `results[].split` and `repeatability[].split` in `batch_summary.json` before analyzing the predictions. Keep the holdout separate. Human reference annotations remain independent, and predicted identities stay blank until review. This step measures the vocal path only. Instrumental transfer and musical acceptance require separate evidence.

The legacy `--manifest` option takes the original batch format with `id`, `audio` and `lyrics_file`. It does not perform intake validation. Choose only one input option.

## Known limitation to fix in implementation
Fixed in commit 025f5de5bb870170b3bee151f84d5a4e49ba7a4d: run_validation_batch.py now leaves section_id, occurrence_id and layer empty in predicted_words.csv until independent human annotation. The new test verifies that an unannotated prediction remains identity-incomplete and is rejected by strict --require-identities evaluation. Never infer layer/occurrence from prediction order. CI #3766 / run 48889122614 passed SUCCESS 6/6 for the exporter commit. CI #3767 / run 48889128092 / SHA 025f5de5bb870170b3bee151f84d5a4e49ba7a4d passed SUCCESS 6/6, including the evaluator diagnostics test and Desktop UI smoke. This sublot is validated at code/CI level only; no acoustic corpus was supplied.

## Gate status
No corpus files, permission evidence, independently annotated set, holdout or trust anchor were found in the repository during this audit. This is a data-availability blocker, not proof of a code defect. Safe implementation work may clarify placeholder handling and manifest metadata validation, but must not manufacture cases or mark 14E complete.


## Implemented intake validator — 13/12/2026

- CLI: `python tools/whisperx-aligner/validate_corpus_intake.py --manifest <private-corpus-root>/intake.json --output <private-output>/intake-report.json`.
- Schema version 1: root object with `schema_version: 1` and `cases` array. Each case declares unique `case_id`, `recording_id`, one split (`train`, `dev`, `holdout`), and descriptors `vocal_audio`, `instrumental_audio`, `lyrics` containing relative `path` and physical `sha256`.
- Each case includes `rights.permission_reference`, `rights.scope`, `rights.expires_on` and exactly three annotation descriptors: roles `annotator_a`, `annotator_b`, `adjudicated`; each has a distinct `annotator_id`, relative CSV `path` and physical `sha256`.
- CSV word-level columns are mandatory: `word,start,end,section_id,occurrence_id,layer`. The validator checks UTF-8, row count, finite/in-range/monotonic timestamps, nonempty identity fields, occurrence-to-section consistency, SHA-256, WAV PCM metadata, path traversal/symlinks and duplicate audio hashes. It requires at least three cases and one distinct case in each split.
- CI step: `Validate private PT-BR corpus intake contract`; tests in `tests/corpus_intake_tests.py`. Windows build #3935 / run `49043966998` SUCCESS 6/6.
- Privacy: audio, lyric contents, permission documents and full annotations stay outside Git. Only redacted case IDs, hashes, split and aggregate row counts are emitted. Rights fields are references/metadata; the validator does not adjudicate legal sufficiency or cryptographically verify external trust roots.
- **Interpretation:** this is intake-integrity validation only. It does not prove audio alignment, singer-to-instrumental transfer, calibration, hardware performance or product acceptance. Gate 6/9 remains blocked until authorized real recordings are supplied.


## Hardening do parser CSV — 13/12/2026

O leitor agora usa `csv.reader(..., strict=True)` e exige cabeçalho exatamente igual a `word,start,end,section_id,occurrence_id,layer`, com nomes únicos e sem colunas adicionais. Cada linha deve conter exatamente seis valores; linhas curtas/excedentes e aspas malformadas são rejeitadas. Testes regressivos dedicados passaram em #3939 (SUCCESS 6/6). Isso protege integridade estrutural, não substitui adjudicação humana nem prova acústica.
