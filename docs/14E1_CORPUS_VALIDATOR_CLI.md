## Gate 6 preparation — strict private evidence intake (14/12/2026)

The existing Python intake now also accepts schema 2. Schema 1 remains supported for legacy diagnostics, but must not be used to claim gate 6. For a real run use schema 2 with root `language_tag: "pt-BR"` and the existing cases. Each case must additionally have a nonempty `consent_reference` and two private asset descriptors `rights_evidence` and `consent_evidence` (each with normalized relative `path` and lowercase physical `sha256`). Files must exist, be nonempty, stay inside the private root and match their hashes. Existing rights fields and expiry still apply; song/arrangement identities and song-level splits are mandatory in schema 2. One genuine document may cover both scopes if reviewed by the operator. Do not fabricate it.

Add `--require-gate6-evidence` to **both** the intake validator and vocal batch commands below. It rejects schema 1 and legacy batch input; schema 2 is always validated even without the flag. The redacted intake report adds `rights_consent_bindings_checked: true`; the batch summary records `gate6_evidence_required: true` if requested. No document content, path or consent reference is copied into those outputs by this feature. This only binds bytes and declared language, not actual language, legal validity, scope, signatures or human independence. The vocal batch still does not execute instrumental transfer. The Principal Studio workflow and separate acoustic event-pair annotations are required for gate 6, plus human review. Do not publish private inputs or reports containing protected content.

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
2. Obtain independent annotations from two people before showing model output. Record a third person's adjudication, check agreement between the original annotations as described below, and freeze a holdout by recording hash.
3. Prepare the offline environment manifest with status verified_offline, offline true, language pt, device cpu, the exact pinned alignment model jonatasgrosman/wav2vec2-large-xlsr-53-portuguese, and the exact model directory. This is not a replacement for cryptographic vendor provenance/trust-root verification.
4. Run `run_validation_batch.py --intake-manifest` with the original private intake manifest, the verified Python executable, model directory, environment manifest and a fresh private output directory. See the example below.
5. Annotate a separate copy of each prediction with section_id, occurrence_id and layer using human review. Preserve the original CSV and do not infer identities from predicted order.
6. Measure each reviewed copy directly with the adjudicated CSV, trusted batch summary, case ID and run number as shown below. Use the JSON route only for private diagnosis.
7. Review errors, coverage, omissions, drift, per-layer/occurrence results and resource metrics. Do not tune on the frozen holdout.
8. Publish only redacted aggregate reports and manifest/recording hashes; keep audio and full annotations outside Git.

## Separate songs before freezing the holdout

For a real evaluation assign two private, nonempty string IDs to every case. Use the same `song_identity` for all takes, edits and versions of a song. Use `arrangement_identity` to distinguish arrangements. Keep both IDs separate from public case and recording IDs. Choose the split by song before tuning any thresholds.

If either field appears anywhere, both are required everywhere. The validator trims outer whitespace, normalizes song IDs to Unicode NFC and compares them without regard to case. A song cannot cross splits, even when its audio, lyrics and arrangement change. Separate songs may share lyrics or arrangement labels. Both commands below use `--require-song-identities` so that removing every ID cannot silently disable the check.

Check `songs_by_split` in both reports. It counts distinct declared songs, with at least one each in train, dev and holdout. Only counts are added to the output. The grouping depends on honest, consistent labeling. It cannot recognize a mislabeled recording from the audio. Older manifests without either field still work without the flag and omit these counts.

## Compare the original annotations before model evaluation

Predefine the boundary tolerance in milliseconds for the project. Keep annotations and identifiers private. Supply a fresh report path outside the input files.

```sh
python tools/whisperx-aligner/validate_corpus_intake.py \
  --manifest "$PRIVATE_ROOT/intake.json" --require-song-identities \
  --agreement-tolerance-ms "$TOLERANCE_MS" \
  --output "$PRIVATE_OUTPUT/agreement.json"
```

The optional flag adds `cases[].agreement` without starting a model. Check `source_sha256` against both original CSVs by role. The validated adjudication CSV remains mandatory but does not enter the comparison. Words match within the same section, occurrence and vocal layer. Use `first_row_a` and `first_row_b` to find each group in the private originals. Data rows start at 1 after the header. A missing side has a null row and null coverage.

- Check `coverage_a` and `coverage_b` separately. Each divides matches by all entries on that side. Punctuation-only rows earn no match.
- Start and end report median, P95 and maximum absolute differences in milliseconds. The fraction within tolerance requires **both** boundaries to agree and uses only matched words as its denominator. Without matches, timing statistics and this fraction are null.
- `requires_manual_review` flags unmatched words or boundary differences above tolerance. If `ambiguous_repetition` is true, unequal repetition counts can make word pairing ambiguous. Review the original timestamps before interpreting the metrics. Preserve the independent files and record the adjudication separately.
- Comparisons exceeding two million dynamic programming cells per case stop before allocating the alignment matrices. Inspect the section and occurrence labels if this happens.

An intake status of `intake_validated` confirms structural checks only. Review agreement and consent separately before proceeding. Omitting the flag preserves the original report.

## From intake to the vocal batch

Use the original schema 1 JSON. The redacted intake report omits the paths needed to run a batch. Review permission scope before running. Keep the offline model, inputs, stdout, logs and output directory in private storage.

For reproducible measurements, use the same local model cache and worker that passed offline verification. Generate the environment manifest outside the model directory with the prepared Python environment:

```sh
"$VERIFIED_PYTHON" tools/whisperx-aligner/verify_model.py \
  --offline --model-dir "$VERIFIED_MODEL" --hash-model-files \
  --worker-script tools/whisperx-aligner/align.py \
  --manifest-output "$PRIVATE_ROOT/environment.json"
```

Run the batch with an empty output directory outside the model cache:

```sh
python tools/whisperx-aligner/run_validation_batch.py \
  --intake-manifest "$PRIVATE_ROOT/intake.json" --require-song-identities \
  --python "$VERIFIED_PYTHON" --model-dir "$VERIFIED_MODEL" \
  --environment-manifest "$PRIVATE_ROOT/environment.json" --require-runtime-hashes \
  --output-dir "$PRIVATE_OUTPUT" --runs-per-case 2
```

The strict flag requires the directory SHA-256, file count, total bytes and worker SHA-256. Without it, older manifests can omit fingerprints. The runner checks any declared fingerprints and rejects partial model metadata. It checks the model at batch start and finish and the worker at both boundaries and before each invocation. Check `runtime_hash_checks` in the completed summary to see which checks ran. These comparisons establish file consistency at those times. They cannot establish model provenance, the contents of a running process or musical accuracy. Discard partial outputs after any failed run.

The runner validates every case, including the instrumental file and independent annotations, before starting the first worker. Use IDs of 1–64 ASCII letters, digits, underscores or hyphens. IDs must be unique ignoring case and usable as Windows directory names. Each case runs two to five times. The runner rechecks the vocal and lyrics hashes against the validated intake before processing each case and checks the WAV before and after every repetition. It passes only the vocal recording and lyrics as musical inputs to WhisperX.

Check `results[].split` and `repeatability[].split` in `batch_summary.json` before analyzing the predictions. Keep the holdout separate. Human reference annotations remain independent, and predicted identities stay blank until review. This step measures the vocal path only. Instrumental transfer and musical acceptance require separate evidence.

Review `repeatability[].comparisons[]` against run 1. If `ambiguous_repetition` is true, a repeated normalized word occurs a different number of times across runs. A missing occurrence can shift which timestamps are paired. Inspect the private originals before interpreting jitter, even when its median is zero. The flag preserves the original ordered comparison. Equal counts alone cannot certify occurrence identity. The independent flag `ambiguous_pairing` means multiple optimal ordered index pairings exist, even for equal counts (for example, "luz vem" versus "vem luz"). Review those comparisons before interpreting timing errors. Timestamps never break ties. Divergent nonempty sequences exceeding 2,000,000 matrix cells including borders stop the batch with an explicit error. Matching sequences skip the alignment matrix and still exclude punctuation-only entries.

The legacy `--manifest` option takes the original batch format with `id`, `audio` and `lyrics_file`. It does not perform intake validation. Choose only one input option.

## Check the human review against a frozen intake run

Keep the original `batch_summary.json` and its case directories together. Preserve the adjudicated reference byte for byte. On a copy of `predicted_words.csv`, add the three identity fields without changing words, row order, timings or scores. Choose a new private output path.

Use the complete summary, including all partitions. Both review paths check the case and run counts, unique recording hashes, stable split and source hashes per case, and one comparison against run 1 for each later run with matching word counts. Predictions can vary between runs. Different recordings can share a lyric or annotation hash. Only the selected reference and original prediction are rehashed from disk. Keep the trusted original summary frozen. Internal consistency cannot detect a coordinated rewrite.

### Measure a reviewed run without exporting individual words

Use a fresh output filename for each case and repetition. Keep the association between that file and the case in private storage. Set the midpoint tolerance before evaluation. The default is 150 ms.

```sh
python tools/whisperx-aligner/evaluate_alignment.py "$ADJUDICATED_CSV" \
  --reviewed-csv "$REVIEWED_CSV" --batch-summary "$PRIVATE_OUTPUT/batch_summary.json" \
  --case-id "$CASE_ID" --run 1 --tolerance-ms "$MIDPOINT_TOLERANCE_MS" \
  --output "$FRESH_AGGREGATE_PATH"
```

The evaluator checks the original prediction and reference hashes against the trusted summary, compares the reviewed rows to the prediction and requires all three identity fields. It measures those rows in memory. A comparison above two million alignment cells stops before matrix allocation. Check the section and occurrence labels if this limit is reached.

The result includes only split, run number, status, counts and aggregate metrics. Inspect coverage alongside timing. A result of `no_matches` has no timing estimate. The midpoint count includes the tolerance boundary, with a 1e-9 ms allowance for arithmetic noise. The annotation agreement check above measures both boundaries separately. Keep command lines, logs and artifacts private and verify permission before sharing any aggregate. This check cannot establish rights, human accuracy or the authenticity of the summary.

Check `max_absolute_error_ms` for start, end and midpoint alongside the median and P95. A single late word can be absent from both percentiles. Empty matches have null timing statistics.

### Inspect individual word errors privately

Use this path to diagnose per-word and per-group errors. Both commands print private data. A converted JSON file can change after conversion. Recompute aggregate evidence directly from the CSVs after review.

```sh
python tools/whisperx-aligner/annotations_to_json.py \
  "$ADJUDICATED_CSV" "$REVIEWED_CSV" \
  --batch-summary "$PRIVATE_OUTPUT/batch_summary.json" \
  --case-id "$CASE_ID" --run 1 --output "$PRIVATE_OUTPUT/review-1.json"
python tools/whisperx-aligner/evaluate_alignment.py \
  "$PRIVATE_OUTPUT/review-1.json" --require-identities
```

Repeat for each run with its own paths. The converter verifies the reference and original prediction hashes from the selected intake result, then compares the parsed prediction rows. Its private JSON includes the case, split, run and file digests under `source`. Keep the summary in trusted storage. The check establishes consistency with that summary, not independent authenticity. Legacy conversion without a batch summary cannot establish this link.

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
