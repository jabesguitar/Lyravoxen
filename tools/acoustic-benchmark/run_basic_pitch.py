"""Run local CPU note transcription with Spotify Basic Pitch.

The wrapper only calls the installed ``basic_pitch`` package with an explicit
local model path. It never downloads models, never uses the network, never
modifies the input audio and writes outputs in exclusive-create mode. It fails
closed with exit code 3 when Basic Pitch or its runtime is not installed.

Usage:
    python run_basic_pitch.py --audio vocal.wav --output-csv vocal-notes.csv \
        --report vocal-basic-pitch.json
"""
from __future__ import annotations

import argparse
import csv
import hashlib
import importlib
import importlib.metadata
import json
import math
import sys
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
if str(Path(__file__).resolve().parent) not in sys.path:
    sys.path.insert(0, str(Path(__file__).resolve().parent))

HEADER = ["start_time_s", "end_time_s", "pitch_midi", "velocity", "pitch_bend"]
MAX_AUDIO_BYTES = 64 * 1024 * 1024
MAX_AUDIO_SECONDS = 600.0
DEFAULT_MAX_SECONDS = 120.0
DISTS = (
    "basic-pitch", "numpy", "scipy", "librosa", "onnxruntime", "pretty_midi",
    "mir_eval", "resampy", "scikit-learn", "soundfile", "tensorflow",
    "tflite-runtime", "coremltools",
)


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def hash_model_path(path: Path) -> tuple[str, str]:
    """Return (kind, sha256) for a model file or a SavedModel directory."""
    if path.is_file():
        return "file", sha256_file(path)
    if path.is_dir():
        digest = hashlib.sha256()
        for child in sorted(item for item in path.rglob("*") if item.is_file()):
            relative = child.relative_to(path).as_posix()
            digest.update(relative.encode("utf-8"))
            digest.update(b"\0")
            digest.update(sha256_file(child).encode("ascii"))
            digest.update(b"\n")
        return "directory_tree", digest.hexdigest()
    raise ValueError("model_path_missing")


def package_versions() -> dict:
    versions = {}
    for name in DISTS:
        try:
            versions[name] = importlib.metadata.version(name)
        except importlib.metadata.PackageNotFoundError:
            versions[name] = None
    return versions


def _fail(code: str, message: str, exit_code: int) -> int:
    print(json.dumps({"status": code, "error": message}), file=sys.stderr)
    return exit_code


def _write_exclusive_text(path: Path, text: str) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("x", encoding="utf-8", newline="\n") as handle:
        handle.write(text)


def _validate_output_path(path: Path, protected: list[Path], label: str) -> None:
    resolved = path.resolve()
    with_resolved = [item.resolve() for item in protected]
    if resolved in with_resolved:
        raise ValueError(f"{label}_collides_with_input")
    if path.exists():
        raise ValueError(f"{label}_already_exists")


def transcribe(audio_path: Path, output_csv: Path, report_path: Path | None = None, *,
               model_path: str | None = None, onset_threshold: float = 0.5,
               frame_threshold: float = 0.3, minimum_note_length_ms: float = 127.70,
               max_seconds: float = DEFAULT_MAX_SECONDS) -> dict:
    """Run Basic Pitch on one local audio file and return a diagnostic report."""
    if not audio_path.is_file():
        raise ValueError("audio_file_missing")
    if audio_path.stat().st_size <= 0:
        raise ValueError("audio_empty")
    if audio_path.stat().st_size > MAX_AUDIO_BYTES:
        raise ValueError("audio_file_budget_exceeded")
    if not (math.isfinite(onset_threshold) and 0.0 <= onset_threshold <= 1.0):
        raise ValueError("invalid_onset_threshold")
    if not (math.isfinite(frame_threshold) and 0.0 <= frame_threshold <= 1.0):
        raise ValueError("invalid_frame_threshold")
    if not (math.isfinite(minimum_note_length_ms) and 0.0 <= minimum_note_length_ms <= 5000.0):
        raise ValueError("invalid_minimum_note_length")
    if not (math.isfinite(max_seconds) and 1.0 <= max_seconds <= MAX_AUDIO_SECONDS):
        raise ValueError("invalid_max_seconds")

    protected = [audio_path]
    _validate_output_path(output_csv, protected, "output_csv")
    if report_path is not None:
        _validate_output_path(report_path, [audio_path, output_csv], "report")

    try:
        bp = importlib.import_module("basic_pitch")
        inference = importlib.import_module("basic_pitch.inference")
        librosa = importlib.import_module("librosa")
    except ImportError as exc:
        return {"status": "dependency_unavailable", "dependency": "basic-pitch",
                "error": str(exc), "report": None}

    selected = Path(model_path).resolve() if model_path else Path(bp.ICASSP_2022_MODEL_PATH).resolve()
    if not selected.exists():
        raise ValueError("model_path_missing")
    model_kind, model_sha_before = hash_model_path(selected)
    audio_sha_before = sha256_file(audio_path)
    duration = float(librosa.get_duration(path=str(audio_path)))
    sample_rate = int(librosa.get_samplerate(path=str(audio_path)))
    if not (math.isfinite(duration) and 0.0 < duration <= max_seconds):
        raise ValueError("audio_duration_outside_budget")

    started = time.perf_counter()
    model = inference.Model(selected)
    model_type = model.model_type.name
    providers = None
    if model_type == "ONNX":
        session = getattr(model, "model", None)
        providers = session.get_providers() if hasattr(session, "get_providers") else None
        if providers != ["CPUExecutionProvider"]:
            raise ValueError("onnx_provider_not_cpu_only")
    model_output, _midi_data, note_events = inference.predict(
        audio_path,
        model,
        onset_threshold=onset_threshold,
        frame_threshold=frame_threshold,
        minimum_note_length=minimum_note_length_ms,
    )
    elapsed = time.perf_counter() - started

    rows = []
    for event in note_events:
        if len(event) != 5:
            raise ValueError("unexpected_note_event_shape")
        start_time, end_time, pitch, amplitude, pitch_bend = event
        if not (math.isfinite(start_time) and math.isfinite(end_time) and math.isfinite(amplitude)):
            raise ValueError("non_finite_note_event")
        pitch_int = int(pitch)
        velocity = int(round(127 * float(amplitude)))
        if not (0.0 <= start_time < end_time <= duration + 1e-6):
            raise ValueError("note_event_outside_audio")
        if not (0 <= pitch_int <= 127 and 0 <= velocity <= 127):
            raise ValueError("note_event_out_of_range")
        bends = [int(value) for value in (pitch_bend or [])]
        rows.append((float(start_time), float(end_time), pitch_int, velocity, bends))

    csv_path = output_csv
    csv_path.parent.mkdir(parents=True, exist_ok=True)
    with csv_path.open("x", encoding="utf-8", newline="") as handle:
        writer = csv.writer(handle, lineterminator="\n")
        writer.writerow(HEADER)
        for start_time, end_time, pitch_int, velocity, bends in rows:
            row = [start_time, end_time, pitch_int, velocity]
            if bends:
                row.extend(bends)
            writer.writerow(row)

    audio_sha_after = sha256_file(audio_path)
    model_sha_after = hash_model_path(selected)[1]
    if audio_sha_after != audio_sha_before:
        raise ValueError("audio_changed_during_inference")
    if model_sha_after != model_sha_before:
        raise ValueError("model_changed_during_inference")
    frame_count = None
    if isinstance(model_output, dict) and "note" in model_output:
        frame_count = int(len(model_output["note"]))

    report = {
        "schema_version": 1,
        "tool": "spotify-basic-pitch",
        "local_cpu_only": True,
        "scope": "local_diagnostic_run",
        "diagnostic_only": True,
        "rights_verified": False,
        "human_review_required": True,
        "is_acoustic_acceptance_evidence": False,
        "automatic_projection": False,
        "audio": {
            "path_name": audio_path.name,
            "sha256": audio_sha_before,
            "duration_seconds": duration,
            "sample_rate_hz": sample_rate,
            "bytes": audio_path.stat().st_size,
        },
        "model": {
            "path_name": selected.name,
            "kind": model_kind,
            "sha256": model_sha_before,
            "backend": model_type,
            "providers": providers,
        },
        "parameters": {
            "onset_threshold": onset_threshold,
            "frame_threshold": frame_threshold,
            "minimum_note_length_ms": minimum_note_length_ms,
            "maximum_frequency_hz": None,
            "minimum_frequency_hz": None,
            "melodia_trick": True,
        },
        "output": {
            "csv_name": csv_path.name,
            "csv_sha256": sha256_file(csv_path),
            "note_count": len(rows),
            "model_output_frames": frame_count,
        },
        "elapsed_seconds": elapsed,
        "dependency_versions": package_versions(),
        "license": {
            "package": "basic-pitch",
            "spdx": "Apache-2.0",
            "notice": "Model weights are bundled in the official wheel; retain LICENSE and NOTICE.",
        },
        "limitations": [
            "Local software inference on the named audio only; not a human annotation or rights verification.",
            "Automatic transcription accuracy depends on source material and has not been validated on an authorized human corpus.",
            "This report cannot promote timeline cues, projection or trust evidence and cannot close milestone 6/9.",
        ],
    }
    if report_path is not None:
        _write_exclusive_text(report_path, json.dumps(report, indent=2, allow_nan=False) + "\n")
    return report


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--audio", type=Path, required=True)
    parser.add_argument("--output-csv", type=Path, required=True)
    parser.add_argument("--report", type=Path)
    parser.add_argument("--model", help="Local model file or SavedModel directory; defaults to bundled ICASSP 2022 model.")
    parser.add_argument("--onset-threshold", type=float, default=0.5)
    parser.add_argument("--frame-threshold", type=float, default=0.3)
    parser.add_argument("--minimum-note-length-ms", type=float, default=127.70)
    parser.add_argument("--max-seconds", type=float, default=DEFAULT_MAX_SECONDS)
    args = parser.parse_args(argv)
    try:
        report = transcribe(
            args.audio,
            args.output_csv,
            args.report,
            model_path=args.model,
            onset_threshold=args.onset_threshold,
            frame_threshold=args.frame_threshold,
            minimum_note_length_ms=args.minimum_note_length_ms,
            max_seconds=args.max_seconds,
        )
        if report.get("status") == "dependency_unavailable":
            print(json.dumps({key: report[key] for key in ("status", "dependency", "error")}), file=sys.stderr)
            return 3
        print(json.dumps(report, indent=2, allow_nan=False))
        return 0
    except ValueError as exc:
        return _fail("invalid_input", str(exc), 2)
    except Exception as exc:  # noqa: BLE001 - keep failure JSON parseable and non-zero
        return _fail("inference_failed", f"{type(exc).__name__}: {exc}", 4)


if __name__ == "__main__":
    raise SystemExit(main())
