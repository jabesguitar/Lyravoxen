#!/usr/bin/env python3
"""Local Basic Pitch note-evidence worker (offline, zero cost).

Reads one JSON request from stdin and writes one JSON response to stdout.
Runs real neural inference with the pinned Basic Pitch ICASSP 2022 ONNX
model shipped inside the basic-pitch package (Apache-2.0). No network,
no service, no cues, no projection and no trust decision happen here:
the numeric CSV output is diagnostic evidence for the existing C# matcher
(BasicPitchNoteEvidenceAdapter).

Request:  {"protocolVersion":1,"audioPath":"...","onsetThreshold":0.5,
           "frameThreshold":0.3,"minimumNoteLengthMs":50}
Response: {"protocolVersion":1,"engine":"basic-pitch","engineVersion":"0.4.0",
           "modelFile":"icassp_2022/nmp.onnx","modelSha256":"...","audioSha256":"...",
           "audioBytes":N,"durationSeconds":x,"noteCount":n,"csv":"..."}
Failure:  {"error":"code"} with exit code 1.
"""
from __future__ import annotations

import contextlib
import hashlib
import json
import math
from pathlib import Path
import os
import sys
from operator import index as operator_index
from typing import NoReturn

PROTOCOL_VERSION = 1
ENGINE_NAME = "basic-pitch"
PINNED_ENGINE_VERSION = "0.4.0"
PINNED_MODEL_RELATIVE_PATH = "saved_models/icassp_2022/nmp.onnx"
PINNED_MODEL_SHA256 = "2c3c1d144bfa61ad236e92e169c13535c880469a12a047d4e73451f2c059a0ec"

CSV_HEADER = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend"
MAX_REQUEST_BYTES = 64 * 1024
MAX_AUDIO_BYTES = 500 * 1024 * 1024
MAX_DURATION_SECONDS = 1800.0
MAX_NOTES = 50000
MIN_THRESHOLD, MAX_THRESHOLD = 0.01, 0.99
MIN_NOTE_LENGTH_MS, MAX_NOTE_LENGTH_MS = 1, 5000


def fail(code: str) -> NoReturn:
    sys.stdout.write(json.dumps({"error": code}) + "\n")
    sys.stdout.flush()
    raise SystemExit(1)


def verify_model_sha256(model_path: str, expected_sha256: str = PINNED_MODEL_SHA256) -> str:
    """Returns the digest when it matches the pinned model, otherwise raises ValueError."""
    digest = hashlib.sha256()
    with open(model_path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    actual = digest.hexdigest()
    if actual != expected_sha256:
        raise ValueError("model_sha256_mismatch")
    return actual


def resolve_pinned_model_path() -> str:
    """Locates the pinned ONNX model inside the installed basic-pitch package."""
    import basic_pitch

    package_root = os.path.dirname(os.path.abspath(basic_pitch.__file__))
    model_path = os.path.join(package_root, *PINNED_MODEL_RELATIVE_PATH.split("/"))
    if not os.path.isfile(model_path):
        raise FileNotFoundError("pinned_model_missing")
    return model_path


def _reject_duplicate_pairs(pairs):
    seen = set()
    for key, _ in pairs:
        if key in seen:
            raise ValueError("request_duplicate_member")
        seen.add(key)
    return dict(pairs)


def parse_request(payload: bytes) -> dict:
    """Strict request validation shared with the unit tests (no heavy imports)."""
    if len(payload) > MAX_REQUEST_BYTES:
        raise ValueError("request_too_large")
    try:
        request = json.loads(payload.decode("utf-8"), object_pairs_hook=_reject_duplicate_pairs)
    except UnicodeDecodeError:
        raise ValueError("request_json_invalid")
    except json.JSONDecodeError:
        raise ValueError("request_json_invalid")
    if not isinstance(request, dict):
        raise ValueError("request_json_invalid")
    if type(request.get("protocolVersion")) is not int or request["protocolVersion"] != PROTOCOL_VERSION:
        raise ValueError("request_protocol_unsupported")
    audio_path = request.get("audioPath")
    if not isinstance(audio_path, str) or not audio_path or "\x00" in audio_path:
        raise ValueError("request_audio_path_invalid")

    def threshold(name: str) -> float:
        value = request.get(name, 0.5)
        if isinstance(value, bool) or not isinstance(value, (int, float)):
            raise ValueError("request_threshold_invalid")
        value = float(value)
        if not (MIN_THRESHOLD <= value <= MAX_THRESHOLD):
            raise ValueError("request_threshold_invalid")
        return value

    minimum_note_length_ms = request.get("minimumNoteLengthMs", 50)
    if isinstance(minimum_note_length_ms, bool) or not isinstance(minimum_note_length_ms, (int, float)):
        raise ValueError("request_note_length_invalid")
    if not math.isfinite(minimum_note_length_ms) or minimum_note_length_ms != int(minimum_note_length_ms):
        raise ValueError("request_note_length_invalid")
    minimum_note_length_ms = int(minimum_note_length_ms)
    if not (MIN_NOTE_LENGTH_MS <= minimum_note_length_ms <= MAX_NOTE_LENGTH_MS):
        raise ValueError("request_note_length_invalid")

    onset_threshold = threshold("onsetThreshold")
    frame_threshold = threshold("frameThreshold")

    if not os.path.isfile(audio_path):
        raise ValueError("audio_file_missing")
    if os.path.getsize(audio_path) <= 0 or os.path.getsize(audio_path) > MAX_AUDIO_BYTES:
        raise ValueError("audio_size_out_of_bounds")
    return {
        "audioPath": audio_path,
        "onsetThreshold": onset_threshold,
        "frameThreshold": frame_threshold,
        "minimumNoteLengthMs": minimum_note_length_ms,
    }


def format_seconds(value: float) -> str:
    """Fixed six-decimal invariant formatting; never locale dependent."""
    if not (0.0 <= value < 1e7):
        raise ValueError("note_time_out_of_bounds")
    return f"{value:.6f}"


def build_note_csv(note_events, duration_seconds: float) -> str:
    """Converts upstream note_events tuples into the C# adapter's CSV contract.

    Each event is (start, end, pitch, amplitude 0..1, bends). Velocity is the
    rounded 0..127 amplitude; zero-velocity events are dropped because they
    carry no chroma. Output rows stay inside [0, duration].
    """
    rows = []
    for event in note_events:
        start, end, pitch, amplitude, bends = event[0], event[1], event[2], event[3], event[4]
        try:
            # Upstream returns numpy scalars (np.float64/np.float32/np.int64);
            # normalize to Python numbers before validating.
            start_f, end_f, amplitude_f = float(start), float(end), float(amplitude)
            pitch_i = int(operator_index(pitch))
            bend_list = list(bends) if isinstance(bends, (list, tuple)) else None
        except (TypeError, ValueError):
            raise ValueError("note_event_invalid")
        if bend_list is None:
            raise ValueError("note_event_invalid")
        if not (start_f == start_f and end_f == end_f and amplitude_f == amplitude_f and
                -1e9 < start_f < 1e9 and -1e9 < end_f < 1e9 and -1e9 < amplitude_f < 1e9):
            raise ValueError("note_event_invalid")
        if end_f <= start_f or end_f > duration_seconds + 1e-9 or start_f < 0.0:
            raise ValueError("note_event_invalid")
        if not 0 <= pitch_i <= 127:
            raise ValueError("note_event_invalid")
        velocity = int(round(amplitude_f * 127))
        if velocity <= 0:
            continue
        velocity = min(velocity, 127)
        bend_values = []
        for bend in bend_list:
            try:
                bend_i = int(operator_index(bend))
            except (TypeError, ValueError):
                raise ValueError("note_event_invalid")
            if not -8192 <= bend_i <= 8191:
                raise ValueError("note_event_invalid")
            bend_values.append(str(bend_i))
        rows.append(",".join([
            format_seconds(start_f),
            format_seconds(end_f),
            str(pitch_i),
            str(velocity),
        ] + bend_values))
        if len(rows) > MAX_NOTES:
            raise ValueError("note_budget_exceeded")
    if not rows:
        raise ValueError("no_notes_detected")
    return CSV_HEADER + "\n" + "\n".join(rows) + "\n"


def sha256_file(path: str) -> str:
    digest = hashlib.sha256()
    with open(path, "rb") as handle:
        for chunk in iter(lambda: handle.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def run(request: dict) -> dict:
    """Real local inference. Heavy imports stay inside run() so the validation
    and CSV contract helpers remain testable without basic-pitch installed."""
    # Set offline/thread hints before any heavy imports.
    os.environ.setdefault("HF_HUB_OFFLINE", "1")
    os.environ.setdefault("TRANSFORMERS_OFFLINE", "1")
    os.environ.setdefault("OMP_NUM_THREADS", "2")
    os.environ.setdefault("MKL_NUM_THREADS", "2")
    try:
        model_path = resolve_pinned_model_path()
        model_sha256 = verify_model_sha256(model_path)
    except ValueError as error:
        if str(error) == "model_sha256_mismatch":
            raise
        raise ValueError("pinned_model_missing")
    except Exception:
        raise ValueError("pinned_model_missing")

    audio_path = request["audioPath"]
    audio_sha256 = sha256_file(audio_path)

    try:
        import importlib.metadata as importlib_metadata

        import librosa
        from basic_pitch.inference import Model, predict  # type: ignore
    except ImportError:
        raise ValueError("runtime_dependency_missing")
    try:
        engine_version = importlib_metadata.version("basic-pitch")
    except Exception:
        raise ValueError("runtime_dependency_missing")
    if str(engine_version) != PINNED_ENGINE_VERSION:
        raise ValueError("engine_version_unpinned")

    try:
        duration_seconds = float(librosa.get_duration(path=audio_path))
    except Exception:
        raise ValueError("audio_duration_unreadable")
    if not 0.0 < duration_seconds <= MAX_DURATION_SECONDS:
        raise ValueError("audio_duration_out_of_bounds")

    # Offline hygiene mirroring the WhisperX worker contract.
    os.environ.setdefault("HF_HUB_OFFLINE", "1")
    os.environ.setdefault("TRANSFORMERS_OFFLINE", "1")
    os.environ.setdefault("OMP_NUM_THREADS", "2")
    os.environ.setdefault("MKL_NUM_THREADS", "2")

    try:
        model = Model(Path(model_path))
        if model.model_type != Model.MODEL_TYPES.ONNX or model.model.get_providers() != ["CPUExecutionProvider"]:
            raise ValueError("runtime_not_onnx_cpu")
        # Upstream predict() prints a progress line to stdout; keep the worker's
        # stdout contract strictly one JSON document by moving it to stderr.
        with contextlib.redirect_stdout(sys.stderr):
            _, _, note_events = predict(
                audio_path, model,
                onset_threshold=request["onsetThreshold"],
                frame_threshold=request["frameThreshold"],
                minimum_note_length=int(request["minimumNoteLengthMs"]),
                melodia_trick=True,
            )
    except Exception:
        raise ValueError("inference_failed")

    if sha256_file(audio_path) != audio_sha256:
        raise ValueError("audio_changed_during_inference")
    try:
        csv_text = build_note_csv(note_events, duration_seconds)
    except ValueError:
        raise

    return {
        "protocolVersion": PROTOCOL_VERSION,
        "engine": ENGINE_NAME,
        "engineVersion": PINNED_ENGINE_VERSION,
        "modelFile": PINNED_MODEL_RELATIVE_PATH,
        "modelSha256": model_sha256,
        "audioSha256": audio_sha256,
        "audioBytes": os.path.getsize(audio_path),
        "durationSeconds": round(duration_seconds, 6),
        "noteCount": csv_text.count("\n") - 1,
        "csv": csv_text,
    }


def main() -> None:
    payload = sys.stdin.buffer.read(MAX_REQUEST_BYTES + 1)
    try:
        request = parse_request(payload)
    except ValueError as error:
        fail(str(error))
    try:
        with contextlib.redirect_stdout(sys.stderr):
            response = run(request)
    except ValueError as error:
        fail(str(error))
    sys.stdout.write(json.dumps(response) + "\n")
    sys.stdout.flush()


if __name__ == "__main__":
    main()
