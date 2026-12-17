#!/usr/bin/env python3
"""Local-only WhisperX forced alignment worker. Protocol v1: one JSON request on stdin, one JSON response on stdout."""
import contextlib
import json
import os
import sys
import time
from pathlib import Path

# The application must never trigger an implicit model download.
os.environ["HF_HUB_OFFLINE"] = "1"
os.environ["TRANSFORMERS_OFFLINE"] = "1"
os.environ["HF_HUB_DISABLE_TELEMETRY"] = "1"
os.environ["OMP_NUM_THREADS"] = "2"
os.environ["MKL_NUM_THREADS"] = "2"
os.environ["OPENBLAS_NUM_THREADS"] = "2"


def write_response(payload, exit_code=0):
    sys.stdout.write(json.dumps(payload, ensure_ascii=False, separators=(",", ":")))
    sys.stdout.flush()
    raise SystemExit(exit_code)


def main():
    request = json.load(sys.stdin)
    if request.get("protocolVersion") != 1:
        write_response({"protocol_version": 1, "status": "error", "error": "Unsupported protocol version"}, 2)

    audio_path = Path(request.get("audioPath", "")).expanduser().resolve()
    model_directory = Path(request.get("modelDirectory", "")).expanduser().resolve()
    lyrics = str(request.get("lyricsText", "")).strip()
    language = str(request.get("languageCode", "pt")).strip().lower()

    if not audio_path.is_file():
        write_response({"protocol_version": 1, "status": "error", "error": "Audio file not found"}, 2)
    if not model_directory.is_dir():
        write_response({"protocol_version": 1, "status": "error", "error": "Local model directory not found"}, 2)
    if not lyrics or language != "pt":
        write_response({"protocol_version": 1, "status": "error", "error": "Lyrics are required and language must be pt"}, 2)

    started_at = time.perf_counter()
    timings = {
        "imports_seconds": None,
        "audio_load_seconds": None,
        "model_load_seconds": None,
        "alignment_seconds": None,
        "postprocess_seconds": None,
    }
    process_probe = None
    cpu_before = None
    try:
        import psutil
        process_probe = psutil.Process(os.getpid())
        cpu_times = process_probe.cpu_times()
        cpu_before = cpu_times.user + cpu_times.system
    except Exception:
        process_probe = None

    try:
        # Keep third-party progress/log output away from the machine-readable stdout channel.
        with contextlib.redirect_stdout(sys.stderr):
            phase_started = time.perf_counter()
            import torch
            import whisperx
            timings["imports_seconds"] = round(time.perf_counter() - phase_started, 3)

            torch.set_num_threads(2)
            try:
                torch.set_num_interop_threads(1)
            except RuntimeError:
                pass

            phase_started = time.perf_counter()
            audio = whisperx.load_audio(str(audio_path))
            timings["audio_load_seconds"] = round(time.perf_counter() - phase_started, 3)
            duration = float(len(audio)) / 16000.0
            if not duration or duration <= 0:
                raise ValueError("Audio has no usable duration")

            phase_started = time.perf_counter()
            align_model, metadata = whisperx.load_align_model(
                language_code=language,
                device="cpu",
                model_name="jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
                model_dir=str(model_directory),
            )
            timings["model_load_seconds"] = round(time.perf_counter() - phase_started, 3)
            segments = [{"start": 0.0, "end": duration, "text": lyrics}]
            phase_started = time.perf_counter()
            aligned = whisperx.align(
                segments,
                align_model,
                metadata,
                audio,
                "cpu",
                return_char_alignments=False,
            )
            timings["alignment_seconds"] = round(time.perf_counter() - phase_started, 3)

        phase_started = time.perf_counter()
        raw_words = aligned.get("word_segments", [])
        words = []
        for item in raw_words:
            start = item.get("start")
            end = item.get("end")
            word = str(item.get("word", "")).strip()
            score = item.get("score")
            if start is None or end is None or not word:
                continue
            entry = {"start": float(start), "end": float(end), "word": word}
            if score is not None:
                try:
                    entry["score"] = float(score)
                except (TypeError, ValueError):
                    pass
            words.append(entry)
        timings["postprocess_seconds"] = round(time.perf_counter() - phase_started, 3)

        if len(words) < 2:
            raise ValueError("WhisperX returned fewer than two aligned words")

        elapsed_seconds = max(0.0, time.perf_counter() - started_at)
        resources = {
            "cpu_percent": None,
            "ram_mb": None,
            "elapsed_seconds": round(elapsed_seconds, 3),
        }
        if process_probe is not None:
            try:
                cpu_times = process_probe.cpu_times()
                cpu_after = cpu_times.user + cpu_times.system
                if cpu_before is not None and elapsed_seconds > 0:
                    resources["cpu_percent"] = round(max(0.0, cpu_after - cpu_before) / elapsed_seconds * 100.0, 2)
                resources["ram_mb"] = round(process_probe.memory_info().rss / (1024 * 1024), 2)
            except Exception:
                pass

        write_response({
            "protocol_version": 1,
            "status": "ok",
            "engine": "whisperx",
            "language_code": language,
            "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            "duration_seconds": duration,
            "timings": {**timings, "worker_total_seconds": round(elapsed_seconds, 3)},
            "resources": resources,
            "words": words,
        })
    except SystemExit:
        raise
    except Exception as exc:
        write_response({
            "protocol_version": 1,
            "status": "error",
            "error": type(exc).__name__ + ": " + str(exc)[:1500],
        }, 2)


if __name__ == "__main__":
    main()
