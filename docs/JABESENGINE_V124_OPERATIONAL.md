# V124 — Operational CPU qualification

Isolated laboratory fork of V122. No production, desktop/player, Android, projection,
or earlier candidate edits. No paid API calls; no user media/model weights in Git.

## Reproduced on Linux CPU, Python 3.12

| Component | Real operation | Limitation |
|---|---|---|
| Faster-Whisper small | SHA-256-verified model, Portuguese speech, silence control; VAD 1/0, lexical margin 9 | Speech fixture, not singing |
| Wav2Vec2 pt-BR | Verified Portuguese checkpoint; 262 frames, actual decoded speech | Speech fixture |
| WhisperX | Forced alignment of 13/13 supplied words | Forced text, not recognition |
| HT-Demucs | Verified htdemucs weight, four finite stereo sources (1,4,2,352800) | Synthetic mixture, no separation quality claim |
| CTC Segmentation | Actual compiled dynamic program, two ordered segments | Synthetic posteriors |
| Basic Pitch | Bundled ONNX SHA-256 checked; 440 Hz -> MIDI 69 | Synthetic note |
| CREPE / torchcrepe | 441.7 Hz, confidence about 0.927 | Synthetic note |
| Matchmaker / OLTW | 60 frames tracked at about 5.9 s on identical feature sequence | Shared single run, not independent engines or covers |
| stable-ts | Actual Faster-Whisper model, two segments | Speech fixture |
| Essentia | 440.33 Hz, confidence 0.984 | Synthetic note |
| All-In-One | Exact V122 code revision, eight verified hashes, 32 s synthetic stems: 120 BPM, 64 beats, 16 downbeats | CC-BY-NC-SA weights, structural lab use only; not lyric timing |
| whisper.cpp | Built exact pinned revision, disabled native/AVX/AVX2/AVX512/BMI2/SSE42; verified tiny model, actual Portuguese decode | Linux only, imperfect transcription; no physical no-AVX hardware proof |
| Tesseract Portuguese / FFmpeg | Caption review V118: 120 frames, 3 OCR calls, 0.0 s offset | Acoustic stub in this caption fixture |
| Economy116 / Ingest116 / Inbox116 / Replica120 / V120 review / capability router / local project | Regression suite 69 tests including V124 guards, OCR adapter, FastSync and VozGuia | Tests are not a WPF or product field test |
| SQLite FTS5, SHA-256, tiktoken | Real SQLite query, digest, encoding | Local runtime |
 
Fixes: GCC instead of unavailable clang for the CTC C extension; PyAV 16.1.0
after installed 19.1.0 rejected metadata_errors; local Portuguese punkt_tab data
for WhisperX; pre-provision genuine MuseScore General SF3 for partitura/Matchmaker
(SHA-256 5b85b6c2c61d10b2b91cddd41efcce7b25cd31c8271d511c73afafbef20b6fa3);
move environment/cache out of tmpfs to avoid memory exhaustion; use verified
system proxy CA for git, not disabled TLS. All-In-One suppresses adjacent
duplicate labels without changing the analysis clock.

**Still blocked or unverified:** MFA is scheduled only in isolated qualification
workflow; UFPAlign requires a configured Linux Kaldi toolchain/models; SOFA
requires independently verified compatible Brazilian-Portuguese singing weights
and lexicon. SOFA invocation now exists in the V112 adapter and fails closed if
assets are unverified. External free LLM HTTP transport now exists, but no
configured provider key/verified quota or actual external inference. Text Grab
Windows OCR and Windows whisper.cpp actual inference are independently attempted
in CI; do not mark them verified unless the jobs pass. GUI/player field tests
and real cover/song label alignment are not implied by any lab test.

## Reproduce

Install the CPU Torch stack first, then the explicit V124 requirements.
Use real local model files and asset directories. Do not use synthetic fills
for real recording stems. Do not permit paid fallbacks or auto projection.

```sh
cd tools/jabesengine
PYTHONPATH=.:candidates python -m unittest free_router test_sync14_inventory \
 test_v122_structure test_v120_review test_replica120 test_local_project \
 test_textgrab118 test_ingest116 test_economy116 test_v116 test_vozguia test_operational124
cd candidates
python qualify124.py ctc
python qualify124.py basic-pitch
python qualify124.py essentia
python qualify124.py crepe
python qualify124.py oltw
python qualify124.py whisper --speech /local/clip.wav --whisper-model /local/small
python qualify124.py stable-ts --speech /local/clip.wav --whisper-model /local/small
python qualify124.py wav2vec --speech /local/clip.wav --wav2vec-model /local/wav2vec
python qualify124.py whisperx --speech /local/clip.wav --wav2vec-model /local/wav2vec --transcript /local/clip.txt
python qualify124.py demucs --source /local/source.wav --weights /local/torch/hub/checkpoints/955717e8-8726e21a.th
python qualify124.py structure --source /local/source.wav --stems /local/stems --harmonix /local/harmonix --acknowledge-noncommercial
```

The qualified model files are acquired separately, verified against the pinned
hashes in the probe. Respect model license and local-only inference. The
qualification command intentionally does not claim singing accuracy or product
promotion. Do not replace prior V121 timings based on these controls.
