"""Run local CPU audio-to-audio alignment with Sync Toolbox.

The wrapper uses librosa only to decode local audio and compute 50 Hz chroma
and onset features. Transposition search, the high-resolution cost matrix and
DTW come from the installed ``synctoolbox`` package. Both MrMsDTW and classic
DTW use Sync Toolbox code. It never downloads audio, never modifies inputs and
never writes files except exclusive-create JSON. It exits with code 3 when
Sync Toolbox or its runtime is unavailable.

Usage:
    python run_synctoolbox.py --vocal vocal.wav --instrumental instrumental.wav \
        --output synctoolbox-alignment.json [--method classic|mrmsdtw]
"""
from __future__ import annotations

import argparse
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

SAMPLE_RATE = 22050
HOP_LENGTH = 441  # 50 frames per second at 22050 Hz
FEATURE_RATE = 50
MAX_AUDIO_BYTES = 64 * 1024 * 1024
MAX_SECONDS = 120.0
METHODS = ("classic", "mrmsdtw")
DISTS = (
    "synctoolbox", "numpy", "scipy", "librosa", "numba", "soundfile",
    "pretty_midi", "music21", "matplotlib", "pandas", "libfmp",
)


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def sha256_bytes(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def package_versions() -> dict:
    versions = {}
    for name in DISTS:
        try:
            versions[name] = importlib.metadata.version(name)
        except importlib.metadata.PackageNotFoundError:
            versions[name] = None
    return versions


def _validate_path(path: Path, label: str) -> None:
    if not path.is_file():
        raise ValueError(f"{label}_missing")
    size = path.stat().st_size
    if size <= 0:
        raise ValueError(f"{label}_empty")
    if size > MAX_AUDIO_BYTES:
        raise ValueError(f"{label}_file_budget_exceeded")


def _write_exclusive_json(path: Path, payload: dict) -> None:
    path.parent.mkdir(parents=True, exist_ok=True)
    with path.open("x", encoding="utf-8", newline="\n") as handle:
        handle.write(json.dumps(payload, indent=2, allow_nan=False) + "\n")


def align(vocal_path: Path, instrumental_path: Path, output_path: Path | None = None, *,
          method: str = "classic", max_seconds: float = MAX_SECONDS) -> dict:
    """Align two local audio files with Sync Toolbox and return the report."""
    if method not in METHODS:
        raise ValueError("invalid_method")
    if not (math.isfinite(max_seconds) and 1.0 <= max_seconds <= 600.0):
        raise ValueError("invalid_max_seconds")
    _validate_path(vocal_path, "vocal_audio")
    _validate_path(instrumental_path, "instrumental_audio")
    if vocal_path.resolve() == instrumental_path.resolve():
        raise ValueError("identical_audio_paths")
    protected = [vocal_path.resolve(), instrumental_path.resolve()]
    if output_path is not None:
        resolved = output_path.resolve()
        if resolved in protected:
            raise ValueError("output_collides_with_input")
        if output_path.exists():
            raise ValueError("output_already_exists")

    try:
        np = importlib.import_module("numpy")
        librosa = importlib.import_module("librosa")
        utils = importlib.import_module("synctoolbox.dtw.utils")
        cost = importlib.import_module("synctoolbox.dtw.cost")
        core = importlib.import_module("synctoolbox.dtw.core")
        mrmsdtw = importlib.import_module("synctoolbox.dtw.mrmsdtw")
    except ImportError as exc:
        return {"status": "dependency_unavailable", "dependency": "synctoolbox", "error": str(exc)}

    vocal_sha = sha256_file(vocal_path)
    inst_sha = sha256_file(instrumental_path)
    started = time.perf_counter()
    y_vocal, sr_vocal = librosa.load(str(vocal_path), sr=SAMPLE_RATE, mono=True)
    y_inst, sr_inst = librosa.load(str(instrumental_path), sr=SAMPLE_RATE, mono=True)
    duration_vocal = len(y_vocal) / sr_vocal
    duration_inst = len(y_inst) / sr_inst
    if not (0.0 < duration_vocal <= max_seconds and 0.0 < duration_inst <= max_seconds):
        raise ValueError("audio_duration_outside_budget")
    if float(np.max(np.abs(y_vocal))) <= 1e-6 or float(np.max(np.abs(y_inst))) <= 1e-6:
        raise ValueError("audio_silent_or_invalid")

    chroma_vocal = librosa.feature.chroma_cqt(y=y_vocal, sr=sr_vocal, hop_length=HOP_LENGTH)
    chroma_inst = librosa.feature.chroma_cqt(y=y_inst, sr=sr_inst, hop_length=HOP_LENGTH)
    onset_vocal = librosa.onset.onset_strength(y=y_vocal, sr=sr_vocal, hop_length=HOP_LENGTH)
    onset_inst = librosa.onset.onset_strength(y=y_inst, sr=sr_inst, hop_length=HOP_LENGTH)
    chroma_vocal = np.asarray(chroma_vocal, dtype=np.float64)
    chroma_inst = np.asarray(chroma_inst, dtype=np.float64)
    # Sync Toolbox cosine_distance assumes normalized chroma and onset features.
    chroma_vocal = chroma_vocal / np.maximum(np.linalg.norm(chroma_vocal, axis=0, keepdims=True), 1e-12)
    chroma_inst = chroma_inst / np.maximum(np.linalg.norm(chroma_inst, axis=0, keepdims=True), 1e-12)
    onset_vocal = np.asarray(onset_vocal, dtype=np.float64).reshape(1, -1)
    onset_inst = np.asarray(onset_inst, dtype=np.float64).reshape(1, -1)
    onset_vocal = onset_vocal / max(1e-12, float(np.max(np.abs(onset_vocal))))
    onset_inst = onset_inst / max(1e-12, float(np.max(np.abs(onset_inst))))
    n_vocal = int(chroma_vocal.shape[1])
    n_inst = int(chroma_inst.shape[1])
    if n_vocal < 2 or n_inst < 2:
        raise ValueError("audio_too_short_for_alignment")

    # Sync Toolbox returns the shift added to instrumental chroma to match vocal.
    if not hasattr(utils, "compute_optimal_chroma_shift"):
        raise ValueError("synctoolbox_chroma_shift_api_missing")
    shift_inst_to_vocal = int(utils.compute_optimal_chroma_shift(chroma_vocal, chroma_inst)) % 12
    chroma_inst_shifted = np.roll(chroma_inst, shift_inst_to_vocal, axis=0)
    transposition_vocal_to_inst = (-shift_inst_to_vocal) % 12

    features = {
        "vocal": {
            "path_name": vocal_path.name,
            "sha256": vocal_sha,
            "duration_seconds": duration_vocal,
            "sample_rate_hz": int(sr_vocal),
            "frames": n_vocal,
        },
        "instrumental": {
            "path_name": instrumental_path.name,
            "sha256": inst_sha,
            "duration_seconds": duration_inst,
            "sample_rate_hz": int(sr_inst),
            "frames": n_inst,
        },
    }
    weights = np.asarray([1.0, 0.18], dtype=np.float64)
    if method == "classic":
        alignment_cost = cost.compute_high_res_cost_matrix(
            chroma_vocal, chroma_inst_shifted, onset_vocal, onset_inst, weights=weights
        )
        D, _E, wp = core.compute_warping_path(alignment_cost, implementation="synctoolbox")
        normalized_cost = float(D[-1, -1] / wp.shape[1])
        path_sha = sha256_bytes(np.ascontiguousarray(wp, dtype=np.int64).tobytes())
        cost_shape = [int(alignment_cost.shape[0]), int(alignment_cost.shape[1])]
    else:
        wp = mrmsdtw.sync_via_mrmsdtw_with_anchors(
            chroma_vocal, chroma_inst_shifted, onset_vocal, onset_inst,
            input_feature_rate=FEATURE_RATE, verbose=False,
            dtw_implementation="synctoolbox",
        )
        wp = np.asarray(wp, dtype=np.int64)
        normalized_cost = None
        path_sha = sha256_bytes(np.ascontiguousarray(wp, dtype=np.int64).tobytes())
        cost_shape = None

    if wp.ndim != 2 or wp.shape[0] != 2 or wp.shape[1] < 2:
        raise ValueError("alignment_path_invalid")
    if int(wp.min()) < 0 or int(wp[0].max()) >= n_vocal or int(wp[1].max()) >= n_inst:
        raise ValueError("alignment_path_out_of_bounds")
    path_steps_x = int(np.unique(wp[0]).size)
    path_steps_y = int(np.unique(wp[1]).size)
    elapsed = time.perf_counter() - started
    if sha256_file(vocal_path) != vocal_sha or sha256_file(instrumental_path) != inst_sha:
        raise ValueError("audio_changed_during_alignment")

    report = {
        "schema_version": 1,
        "tool": "sync-toolbox",
        "local_cpu_only": True,
        "scope": "local_diagnostic_run",
        "diagnostic_only": True,
        "rights_verified": False,
        "human_review_required": True,
        "is_acoustic_acceptance_evidence": False,
        "automatic_projection": False,
        "method": method,
        "features": {
            "sample_rate_hz": SAMPLE_RATE,
            "hop_length_samples": HOP_LENGTH,
            "feature_rate_hz": FEATURE_RATE,
            "chroma": "librosa.feature.chroma_cqt",
            "onset": "librosa.onset.onset_strength",
            "transposition_estimated_by": "synctoolbox.dtw.utils.compute_optimal_chroma_shift",
            "transposition_vocal_to_instrumental_semitones": transposition_vocal_to_inst,
            "synctoolbox_chroma_shift_instrumental_to_vocal": shift_inst_to_vocal,
            "chroma_l2_normalized": True,
            "onset_max_normalized": True,
            "cost_weights": [1.0, 0.18],
        },
        "audio": features,
        "alignment": {
            "path_length": int(wp.shape[1]),
            "normalized_cost": normalized_cost,
            "cost_matrix_shape": cost_shape,
            "vocal_frames_covered": path_steps_x,
            "instrumental_frames_covered": path_steps_y,
            "vocal_coverage_fraction": path_steps_x / n_vocal,
            "instrumental_coverage_fraction": path_steps_y / n_inst,
            "path_int64_sha256": path_sha,
            "note": "Path is a diagnostic correspondence; not proof of identity or human accuracy.",
        },
        "elapsed_seconds": elapsed,
        "dependency_versions": package_versions(),
        "license": {
            "package": "synctoolbox",
            "spdx": "MIT",
            "data_notice": "Example datasets in the project are not covered by the code MIT license; no dataset is bundled or used here.",
        },
        "limitations": [
            "Local software alignment on the named audio only; not human ground truth or rights verification.",
            "Feature extraction uses librosa; Sync Toolbox performs transposition, cost and DTW.",
            "This report cannot promote timeline cues, projection or trust evidence and cannot close milestone 6/9.",
        ],
    }
    if output_path is not None:
        _write_exclusive_json(output_path, report)
    return report


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--vocal", type=Path, required=True)
    parser.add_argument("--instrumental", type=Path, required=True)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--method", choices=METHODS, default="classic")
    parser.add_argument("--max-seconds", type=float, default=MAX_SECONDS)
    args = parser.parse_args(argv)
    try:
        report = align(args.vocal, args.instrumental, args.output, method=args.method,
                       max_seconds=args.max_seconds)
        if report.get("status") == "dependency_unavailable":
            print(json.dumps({key: report[key] for key in ("status", "dependency", "error")}), file=sys.stderr)
            return 3
        print(json.dumps(report, indent=2, allow_nan=False))
        return 0
    except ValueError as exc:
        print(json.dumps({"status": "invalid_input", "error": str(exc)}), file=sys.stderr)
        return 2
    except Exception as exc:  # noqa: BLE001 - keep failure JSON parseable and non-zero
        print(json.dumps({"status": "alignment_failed", "error": f"{type(exc).__name__}: {exc}"}), file=sys.stderr)
        return 4


if __name__ == "__main__":
    raise SystemExit(main())
