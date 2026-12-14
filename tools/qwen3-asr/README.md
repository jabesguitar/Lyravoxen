# Qwen3-ASR local worker — N8.1/N8.2 scaffold

This worker is not registered as a trusted production engine.

## Immutable pins
- Python package: `qwen-asr==0.0.6`
- Model: `Qwen/Qwen3-ASR-0.6B`
- Revision: `deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2`
- Model/package license declaration: Apache-2.0; retain the exact package, model-card, tokenizer and transitive dependency notices with the installation.

The upstream lists Portuguese, singing voice and songs with background music. This capability statement is not evidence of Lyravoxen accuracy.

## Manifest
Keep the manifest outside Git. Required structure:
```json
{
  "schema_version": 1,
  "engine_id": "qwen3-asr",
  "package": {"name": "qwen-asr", "version": "0.0.6"},
  "model": {
    "repo": "Qwen/Qwen3-ASR-0.6B",
    "revision": "deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2",
    "license_spdx": "Apache-2.0",
    "directory": "model",
    "files": [{"path": "model.safetensors", "sha256": "64-hex-digits"}]
  },
  "runtime": {"device": "cpu", "dtype": "float32", "batch_size": 1, "network": "disabled"}
}
```
The files array must contain every regular model file exactly once, including configuration, tokenizer and weight files. Each SHA-256 must be verified against the exact immutable revision. The manifest itself must be hashed and its trusted SHA-256 supplied to the worker. Never trust a manifest merely because hashes were computed after an arbitrary download.

## Execution
```powershell
python tools/qwen3-asr/worker.py --manifest "C:\Lyravoxen\Qwen\manifest.json" --manifest-sha256 "<trusted-manifest-sha256>" --audio "D:\Audio\authorized.wav" --language pt-BR
```

The worker does not install/download anything; forces offline mode; checks package/model pins, manifest digest, exact file set, SHA-256, path containment and symlink absence; uses CPU/float32/batch 1; emits JSON only; and marks output shadow-only. It never creates WordCue or changes the active timeline.

Still required before product integration: complete transitive dependency lock with wheel hashes, trusted manifest delivery from C#, cancellation/timeout process adapter, Windows CPU inference smoke with authorized audio, resource measurements on i5/Xeon, and independent PT-BR singing benchmark. Do not expose this worker as available in the UI yet.

## Experimental forced aligner (optional, off by default)
Optional manifest block `forced_aligner`: repo `Qwen/Qwen3-ForcedAligner-0.6B`, revision `c7cbfc2048c462b0d63a45797104fc9db3ad62b7`, `license_spdx` `Apache-2.0`, a `directory` that is a single-component sibling of the ASR model directory, and `files` with exact SHA-256 for every file (same rules as the ASR model: no missing/extra files, no traversal, no symlinks). The manifest hash is still supplied by the host; this repository creates no manifest or trust anchor.

Pass `--timestamps` to request word timestamps. Without the flag: transcription only, `alignment.status=not_requested`. With the flag and no aligner: `not_available` / `forced_aligner_absent`. With an aligner the worker calls `Qwen3ASRModel.from_pretrained(<asr_dir>, ..., forced_aligner=<aligner_dir>)` and `transcribe(..., return_time_stamps=True)`.

Returned timestamps are validated strictly (finite, non-negative, not reversed, monotonic, within the audio; never corrected) and reported as `EXPERIMENTAL_CANDIDATE_NEEDS_HUMAN_REVIEW` with `shadow_only=true`, `accepted=false`, `singing_validated=false`; violations give `alignment.status=rejected` with a reason code and no words. Limits: audio over 180 s (qwen-asr 0.0.6 timestamp chunk limit) or WAV duration unreadable gives `not_available`; at most 20000 words.

The official model card describes the aligner as speech-only. The ASR model may handle songs, but timestamps on singing are not validated and require human review.

Recovered from archived Railway task 1098fda9-89bf-4d8c-a35e-d093be595074 and tightened by the integrator. The exact eight runtime files in the pinned tree were independently verified at https://huggingface.co/Qwen/Qwen3-ForcedAligner-0.6B/tree/c7cbfc2048c462b0d63a45797104fc9db3ad62b7 (Apache-2.0; weights not downloaded). The worker rejects a null optional manifest, declared extra files, zero-length words and oversized sequences, and supports the upstream .items wrapper. The local 180 s cap is conservative; no real inference or compatibility benchmark has been run. C# host does not activate this feature. Output remains strictly shadow-only.
