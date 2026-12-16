"""Diagnostic musical-feature benchmark between vocal and instrumental WAVs.

Pure Python standard library implementation: no third-party package is needed
to compute notes, melody, harmony, key and rhythm agreement. Optional note
event CSV files (for example from Spotify Basic Pitch) enable the note metrics.
The report is diagnostic only: it never verifies rights, never signs evidence,
never promotes cues or projection and is not a human ground-truth acceptance.
"""
from __future__ import annotations

import argparse
import array
import hashlib
import json
import math
import sys
import time
import wave
from bisect import bisect_left, bisect_right
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
if str(Path(__file__).resolve().parent) not in sys.path:
    sys.path.insert(0, str(Path(__file__).resolve().parent))
from note_events import load_basic_pitch_csv  # noqa: E402

MAX_SECONDS = 600.0
# Bound decoded Python sample allocations independently of WAV duration.
MAX_PCM_SAMPLES = 12_000_000
MAX_NOTE_COMPARISONS = 2_000_000
MAX_ONSET_CANDIDATES = 2_000_000
MAX_CELLS = 8_000_000
MAX_FRAMES = 12_000
ONSET_WEIGHT = 0.18
NOTE_TOLERANCE_SECONDS = 0.25
KEY_MAJOR = (6.35, 2.23, 3.48, 2.33, 4.38, 4.09, 2.52, 5.19, 2.39, 3.66, 2.29, 2.88)
KEY_MINOR = (6.33, 2.68, 3.52, 5.38, 2.60, 3.53, 2.54, 4.75, 3.98, 2.69, 3.34, 3.17)
NOTE_NAMES = ("C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B")


def require(condition: bool, message: str) -> None:
    if not condition:
        raise ValueError(message)


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as handle:
        for chunk in iter(lambda: handle.read(1 << 20), b""):
            digest.update(chunk)
    return digest.hexdigest()


def read_pcm_wav(path: Path, max_seconds: float = MAX_SECONDS) -> tuple[list[float], int]:
    require(path.is_file(), "audio_file_missing")
    try:
        with wave.open(str(path), "rb") as stream:
            channels = stream.getnchannels()
            width = stream.getsampwidth()
            sample_rate = stream.getframerate()
            frame_count = stream.getnframes()
            compression = stream.getcomptype()
            # Reject oversized headers before reading or allocating PCM.
            require(compression == "NONE", "audio_wav_requires_pcm")
            require(channels in (1, 2), "audio_channel_count_unsupported")
            require(8_000 <= sample_rate <= 192_000, "audio_sample_rate_unsupported")
            require(width in (1, 2, 3, 4), "audio_sample_width_unsupported")
            require(frame_count > 0, "audio_empty")
            duration = frame_count / sample_rate
            require(0 < duration <= max_seconds, "audio_duration_outside_budget")
            require(frame_count * channels <= MAX_PCM_SAMPLES, "audio_sample_budget_exceeded")
            raw = stream.readframes(frame_count)
    except (wave.Error, EOFError, OSError) as exc:
        raise ValueError("audio_wav_unreadable") from exc
    require(len(raw) == frame_count * channels * width, "audio_wav_truncated")
    total = frame_count * channels
    if width == 1:
        samples = [(value - 128) / 128.0 for value in raw]
    elif width == 2:
        values = array.array("h")
        values.frombytes(raw)
        if sys.byteorder == "big":
            values.byteswap()
        samples = [value / 32768.0 for value in values]
    elif width == 3:
        samples = []
        for index in range(0, len(raw), 3):
            value = raw[index] | (raw[index + 1] << 8) | (raw[index + 2] << 16)
            if value & 0x800000:
                value -= 1 << 24
            samples.append(value / 8388608.0)
    else:
        values = array.array("i")
        values.frombytes(raw)
        if sys.byteorder == "big":
            values.byteswap()
        samples = [value / 2147483648.0 for value in values]
    if channels == 2:
        mono = [(samples[i] + samples[i + 1]) * 0.5 for i in range(0, total, 2)]
    else:
        mono = samples
    require(len(mono) > 0 and max(abs(v) for v in mono) > 1e-5, "audio_silent_or_invalid")
    require(all(math.isfinite(v) for v in mono), "audio_non_finite")
    return mono, sample_rate


def _fft(values: list[complex]) -> list[complex]:
    n = len(values)
    j = 0
    result = list(values)
    for i in range(1, n):
        bit = n >> 1
        while j & bit:
            j ^= bit
            bit >>= 1
        j ^= bit
        if i < j:
            result[i], result[j] = result[j], result[i]
    length = 2
    while length <= n:
        angle = -2.0 * math.pi / length
        wlen = complex(math.cos(angle), math.sin(angle))
        half = length >> 1
        for start in range(0, n, length):
            w = 1.0 + 0.0j
            for offset in range(half):
                u = result[start + offset]
                v = result[start + offset + half] * w
                result[start + offset] = u + v
                result[start + offset + half] = u - v
                w *= wlen
        length <<= 1
    return result


def _next_power_of_two(value: int) -> int:
    result = 1
    while result < value:
        result <<= 1
    return result


def extract_features(samples: list[float], sample_rate: int, hop_seconds: float = 0.25) -> dict:
    duration = len(samples) / sample_rate
    n_fft = min(8192, max(256, _next_power_of_two(round(0.092 * sample_rate))))
    hop = max(1, round(hop_seconds * sample_rate))
    starts = list(range(0, max(1, len(samples) - n_fft + 1), hop))
    require(bool(starts), "audio_too_short_for_frame")
    require(len(starts) <= MAX_FRAMES, "audio_frame_budget_exceeded")
    window = [0.5 - 0.5 * math.cos(2.0 * math.pi * i / (n_fft - 1)) for i in range(n_fft)]
    lo_hz, hi_hz = 50.0, 5000.0
    bin_pc: list[int | None] = [None] * (n_fft // 2 + 1)
    for k in range(1, n_fft // 2 + 1):
        freq = k * sample_rate / n_fft
        if lo_hz <= freq <= hi_hz:
            midi = 69.0 + 12.0 * math.log2(freq / 440.0)
            bin_pc[k] = int(round(midi)) % 12
    chroma_frames: list[list[float]] = []
    flux_raw: list[float] = []
    frame_times: list[float] = []
    previous: list[float] | None = None
    for start in starts:
        frame = samples[start:start + n_fft]
        if len(frame) < n_fft:
            frame = frame + [0.0] * (n_fft - len(frame))
        spectrum = _fft([complex(frame[i] * window[i], 0.0) for i in range(n_fft)])
        magnitudes = [abs(spectrum[k]) for k in range(n_fft // 2 + 1)]
        chroma = [0.0] * 12
        for k in range(1, n_fft // 2 + 1):
            pitch_class = bin_pc[k]
            if pitch_class is not None:
                chroma[pitch_class] += magnitudes[k] * magnitudes[k]
        norm = math.sqrt(sum(value * value for value in chroma))
        if norm > 0:
            chroma = [value / norm for value in chroma]
        if previous is None:
            flux = 0.0
        else:
            flux = 0.0
            for k in range(1, n_fft // 2 + 1):
                if bin_pc[k] is not None:
                    delta = magnitudes[k] - previous[k]
                    if delta > 0:
                        flux += delta
        flux_raw.append(flux)
        previous = magnitudes
        chroma_frames.append(chroma)
        frame_times.append((start + n_fft * 0.5) / sample_rate)
    ordered = sorted(flux_raw)
    p95 = ordered[min(len(ordered) - 1, int(0.95 * len(ordered)))]
    scale = max(p95, 1e-8)
    onset = [min(1.0, max(0.0, value / scale)) for value in flux_raw]
    return {
        "duration": duration,
        "sample_rate": sample_rate,
        "hop_seconds": hop_seconds,
        "frame_seconds": hop / sample_rate,
        "frame_times": frame_times,
        "chroma": chroma_frames,
        "onset": onset,
    }


def _shift_cycle(vector: list[float], shift: int) -> list[float]:
    return [vector[(index + shift) % 12] for index in range(12)]


def _dot(a: list[float], b: list[float]) -> float:
    return sum(x * y for x, y in zip(a, b))


def _average_chroma(features: dict) -> list[float]:
    total = [0.0] * 12
    frames = features["chroma"]
    for frame in frames:
        for index in range(12):
            total[index] += frame[index]
    norm = math.sqrt(sum(value * value for value in total))
    if norm > 0:
        total = [value / norm for value in total]
    return total


def estimate_shift(vocal: dict, instrumental: dict) -> tuple[int, float, float, list[tuple[float, int]]]:
    average_vocal = _average_chroma(vocal)
    average_instrumental = _average_chroma(instrumental)
    choices = []
    for shift in range(12):
        score = _dot(average_vocal, _shift_cycle(average_instrumental, shift))
        choices.append((score, shift))
    choices.sort(key=lambda item: (-item[0], item[1]))
    best_score, best_shift = choices[0]
    second_score = choices[1][0] if len(choices) > 1 else 0.0
    return best_shift, best_score, best_score - second_score, choices


def align_dtw(vocal: dict, instrumental: dict, shift: int, onset_weight: float = ONSET_WEIGHT) -> dict:
    a_chroma, b_chroma = vocal["chroma"], instrumental["chroma"]
    a_onset, b_onset = vocal["onset"], instrumental["onset"]
    n, m = len(a_chroma), len(b_chroma)
    require(n > 0 and m > 0, "alignment_empty")
    require(n * m <= MAX_CELLS, "alignment_matrix_budget_exceeded")
    shifted_b = [_shift_cycle(frame, shift) for frame in b_chroma]
    inf = float("inf")
    previous = [inf] * (m + 1)
    previous[0] = 0.0
    directions = [bytearray(m + 1) for _ in range(n + 1)]

    def local_cost(i: int, j: int) -> float:
        similarity = _dot(a_chroma[i], shifted_b[j])
        cost = 1.0 - min(1.0, max(0.0, similarity))
        if onset_weight:
            cost += onset_weight * abs(a_onset[i] - b_onset[j])
        return cost

    for i in range(1, n + 1):
        current = [inf] * (m + 1)
        # Global alignment has exactly one zero-cost origin: (0, 0).
        current[0] = inf
        for j in range(1, m + 1):
            cost = local_cost(i - 1, j - 1)
            diagonal = previous[j - 1] + cost
            vertical = previous[j] + cost
            horizontal = current[j - 1] + cost
            if diagonal <= vertical and diagonal <= horizontal:
                current[j] = diagonal
                directions[i][j] = 1
            elif vertical <= horizontal:
                current[j] = vertical
                directions[i][j] = 2
            else:
                current[j] = horizontal
                directions[i][j] = 3
        previous = current
    total_cost = previous[m]
    require(math.isfinite(total_cost), "alignment_unreachable")
    path = []
    i, j = n, m
    while i > 0 and j > 0:
        path.append((i - 1, j - 1))
        direction = directions[i][j]
        if direction == 1:
            i -= 1
            j -= 1
        elif direction == 2:
            i -= 1
        elif direction == 3:
            j -= 1
        else:
            raise ValueError("alignment_backtrace_invalid")
    require(i == 0 and j == 0, "alignment_backtrace_incomplete")
    path.reverse()
    x_frames: list[int] = []
    y_values: list[list[int]] = []
    for pi, pj in path:
        if x_frames and x_frames[-1] == pi:
            y_values[-1].append(pj)
        else:
            x_frames.append(pi)
            y_values.append([pj])
    y_medians = []
    for values in y_values:
        ordered = sorted(values)
        y_medians.append(ordered[len(ordered) // 2])
    require(len(x_frames) >= 2, "alignment_path_too_short")
    x_times = [vocal["frame_times"][index] for index in x_frames]
    y_times = [instrumental["frame_times"][index] for index in y_medians]
    diagonal_steps = sum(1 for (a, b), (c, d) in zip(path, path[1:]) if c > a and d > b)
    vocal_only_steps = sum(1 for (a, b), (c, d) in zip(path, path[1:]) if c > a and d == b)
    instrumental_only_steps = len(path) - 1 - diagonal_steps - vocal_only_steps
    return {
        "normalized_cost": total_cost / len(path),
        "path_length": len(path),
        "x_frames": x_frames,
        "x_times": x_times,
        "y_frames": y_medians,
        "y_times": y_times,
        "x_coverage_fraction": len(x_frames) / n,
        "y_coverage_fraction": len(set(y_medians)) / m,
        # Global DTW necessarily visits both complete axes. Representative
        # mapping coverage and path step composition are structural, not trust.
        "x_full_path_coverage_fraction": len({i for i, _ in path}) / n,
        "y_full_path_coverage_fraction": len({j for _, j in path}) / m,
        "diagonal_steps": diagonal_steps,
        "vocal_only_steps": vocal_only_steps,
        "instrumental_only_steps": instrumental_only_steps,
    }


def _interpolate(times: list[float], values: list[float], target: float) -> float | None:
    if target < times[0] - 1e-9 or target > times[-1] + 1e-9:
        return None
    if target <= times[0]:
        return values[0]
    if target >= times[-1]:
        return values[-1]
    lo, hi = 0, len(times) - 1
    while hi - lo > 1:
        mid = (lo + hi) // 2
        if times[mid] <= target:
            lo = mid
        else:
            hi = mid
    span = times[hi] - times[lo]
    if span <= 0:
        return values[lo]
    ratio = (target - times[lo]) / span
    return values[lo] + (values[hi] - values[lo]) * ratio


def _percentile(values: list[float], fraction: float) -> float | None:
    if not values:
        return None
    ordered = sorted(values)
    index = min(len(ordered) - 1, max(0, int(round(fraction * (len(ordered) - 1)))))
    return ordered[index]


def _index_notes_by_pitch_class(events: list[dict]) -> list[list[tuple[float, int, dict]]]:
    buckets: list[list[tuple[float, int, dict]]] = [[] for _ in range(12)]
    for index, event in enumerate(events):
        buckets[int(event["pitch"]) % 12].append((float(event["start"]), index, event))
    for bucket in buckets:
        bucket.sort(key=lambda entry: (entry[0], entry[1]))
    return buckets


def _matching_note_entries(bucket: list[tuple[float, int, dict]],
                           start: float, tolerance: float):
    # Bisect on the same subtraction used by the exhaustive predicate:
    # avoids rounding differences from computing start +/- tolerance.
    def delta(entry):
        return entry[0] - start
    lo = bisect_left(bucket, -tolerance, key=delta)
    hi = bisect_right(bucket, tolerance, key=delta)
    for pos in range(lo, hi):
        entry = bucket[pos]
        error = delta(entry)
        if abs(error) <= tolerance:
            yield entry[1], entry[2], error


def note_metrics(vocal_events: list[dict], instrumental_events: list[dict], shift: int,
                 alignment: dict, tolerance_seconds: float = NOTE_TOLERANCE_SECONDS) -> dict:
    vocal_active = [event for event in vocal_events if int(event["velocity"]) > 0]
    inst_active = [event for event in instrumental_events if int(event["velocity"]) > 0]
    if not vocal_active or not inst_active:
        return {
            "status": "not_measured_no_active_notes",
            "vocal_note_count": len(vocal_active),
            "instrumental_note_count": len(inst_active),
        }
    # Preserve the conservative worst-case candidate allocation budget,
    # independently of the faster pitch/time index.
    require(len(vocal_active) * len(inst_active) <= MAX_NOTE_COMPARISONS,
            "note_matching_budget_exceeded")
    x_times = alignment["x_times"]
    y_times = alignment["y_times"]
    candidates = []
    mapped_vocal = []
    inst_index_by_class = _index_notes_by_pitch_class(inst_active)
    for index, event in enumerate(vocal_active):
        start_time = float(event["start"])
        end_time = float(event["end"])
        # A note must have positive overlap with the mapped time domain.
        # Otherwise clamping creates a phantom note at a boundary.
        if end_time <= x_times[0] or start_time >= x_times[-1]:
            continue
        clipped_start = start_time < x_times[0]
        clipped_end = end_time > x_times[-1]
        start = _interpolate(x_times, y_times, max(start_time, x_times[0]))
        end = _interpolate(x_times, y_times, min(end_time, x_times[-1]))
        if start is None or end is None:
            continue
        mapped = {
            "start": start,
            "end": end,
            "pitch_class": (int(event["pitch"]) + shift) % 12,
            "clipped_start": clipped_start,
            "clipped_end": clipped_end,
        }
        mapped_vocal.append((index, mapped))
        for inst_index, inst_event, delta in _matching_note_entries(
                inst_index_by_class[mapped["pitch_class"]], start, tolerance_seconds):
            candidates.append((abs(delta), index, inst_index, delta, mapped, inst_event))
    candidates.sort(key=lambda item: (item[0], item[1], item[2]))
    used_vocal: set[int] = set()
    used_inst: set[int] = set()
    onset_errors: list[float] = []
    offset_errors: list[float] = []
    matched = 0
    for _, vocal_index, inst_index, delta, mapped, inst_event in candidates:
        if vocal_index in used_vocal or inst_index in used_inst:
            continue
        used_vocal.add(vocal_index)
        used_inst.add(inst_index)
        matched += 1
        # Clamped boundaries are not observed endpoints; exclude them
        # from endpoint error statistics while retaining agreement counts.
        if not mapped["clipped_start"]:
            onset_errors.append(abs(delta) * 1000.0)
        if not mapped["clipped_end"]:
            offset_errors.append(abs(float(inst_event["end"]) - mapped["end"]) * 1000.0)
    precision = matched / len(inst_active)
    recall = matched / len(vocal_active)
    f1 = 0.0 if precision + recall == 0 else 2.0 * precision * recall / (precision + recall)
    return {
        "status": "measured_from_external_note_events",
        "vocal_note_count": len(vocal_active),
        "instrumental_note_count": len(inst_active),
        "vocal_notes_in_aligned_span": len(mapped_vocal),
        "matched_notes": matched,
        "onset_error_sample_count": len(onset_errors),
        "offset_error_sample_count": len(offset_errors),
        "precision": precision,
        "recall": recall,
        "f1": f1,
        "onset_absolute_error_ms": {
            "median": _percentile(onset_errors, 0.5),
            "p95": _percentile(onset_errors, 0.95),
            "max": max(onset_errors) if onset_errors else None,
        },
        "offset_absolute_error_ms": {
            "median": _percentile(offset_errors, 0.5),
            "p95": _percentile(offset_errors, 0.95),
            "max": max(offset_errors) if offset_errors else None,
        },
        "tolerance_ms": tolerance_seconds * 1000.0,
        "matching_uses_pitch_class_after_transposition": True,
        "note": "Cross-recording agreement diagnostic, not adjudicated ground truth.",
    }


def _chord_label(chroma: list[float]) -> tuple[int, str, float]:
    best = (-1.0, 0, "maj")
    peak = max(chroma) if chroma else 0.0
    if peak <= 0:
        return 0, "none", 0.0
    # Suppress spectral leakage so near-zero bins cannot break template ties.
    cleaned = [value if value >= 0.05 * peak else 0.0 for value in chroma]
    norm = math.sqrt(sum(value * value for value in cleaned))
    if norm <= 0:
        return 0, "none", 0.0
    for root in range(12):
        for mode, intervals in (("maj", (0, 4, 7)), ("min", (0, 3, 7))):
            score = sum(cleaned[(root + interval) % 12] for interval in intervals) / (norm * math.sqrt(3.0))
            if score > best[0]:
                best = (score, root, mode)
    return best[1], best[2], best[0]


def key_from_chroma(features: dict) -> dict:
    average = _average_chroma(features)
    norm = math.sqrt(sum(value * value for value in average))
    if norm <= 0:
        return {"key": "unknown", "tonic": None, "mode": None, "correlation": None, "margin": None}
    mean = sum(average) / 12.0
    centred = [value - mean for value in average]
    cnorm = math.sqrt(sum(value * value for value in centred))
    scored = []
    for tonic in range(12):
        for mode, profile in (("major", KEY_MAJOR), ("minor", KEY_MINOR)):
            pmean = sum(profile) / 12.0
            pcentred = [profile[(index - tonic) % 12] - pmean for index in range(12)]
            pnorm = math.sqrt(sum(value * value for value in pcentred))
            corr = sum(x * y for x, y in zip(centred, pcentred)) / (cnorm * pnorm) if cnorm > 0 else 0.0
            scored.append((corr, tonic, mode))
    scored.sort(key=lambda item: (-item[0], item[1], item[2]))
    corr, tonic, mode = scored[0]
    margin = corr - scored[1][0] if len(scored) > 1 else 0.0
    return {
        "key": f"{NOTE_NAMES[tonic]} {mode}",
        "tonic": tonic,
        "mode": mode,
        "correlation": corr,
        "margin": margin,
    }


def melody_metrics(vocal: dict, instrumental: dict, shift: int, alignment: dict) -> dict:
    matched_frames = 0
    dominant_correct = 0
    similarities = []
    for vocal_index, inst_index in zip(alignment["x_frames"], alignment["y_frames"]):
        a = vocal["chroma"][vocal_index]
        b = _shift_cycle(instrumental["chroma"][inst_index], shift)
        similarity = min(1.0, max(0.0, _dot(a, b)))
        similarities.append(similarity)
        if max(a) > 0 and max(instrumental["chroma"][inst_index]) > 0:
            matched_frames += 1
            vocal_dominant = max(range(12), key=lambda index: (a[index], -index))
            inst_dominant = max(range(12), key=lambda index: (instrumental["chroma"][inst_index][index], -index))
            if (vocal_dominant + shift) % 12 == inst_dominant:
                dominant_correct += 1
    return {
        "aligned_frames": len(similarities),
        "chroma_similarity_mean": sum(similarities) / len(similarities) if similarities else None,
        "chroma_similarity_median": _percentile(similarities, 0.5),
        "chroma_similarity_p10": _percentile(similarities, 0.1),
        "dominant_pitch_class_frames": matched_frames,
        "dominant_pitch_class_accuracy": dominant_correct / matched_frames if matched_frames else None,
        "dominant_pitch_class_correct": dominant_correct,
    }


def harmony_metrics(vocal: dict, instrumental: dict, shift: int, alignment: dict) -> dict:
    compared = 0
    chord_agree = 0
    for vocal_index, inst_index in zip(alignment["x_frames"], alignment["y_frames"]):
        a = vocal["chroma"][vocal_index]
        b = _shift_cycle(instrumental["chroma"][inst_index], shift)
        if max(a) <= 0 or max(b) <= 0:
            continue
        compared += 1
        vocal_root, vocal_mode, _ = _chord_label(a)
        inst_root, inst_mode, _ = _chord_label(b)
        if vocal_root == inst_root and vocal_mode == inst_mode:
            chord_agree += 1
    return {
        "frames_compared": compared,
        "chord_agreement_fraction": chord_agree / compared if compared else None,
        "chords_agree": chord_agree,
        "note": "Triad-template heuristic on chroma; vocal melody is not a full chord ground truth.",
    }


def _tempo_from_onset(onset: list[float], frame_seconds: float) -> dict:
    count = len(onset)
    mean = sum(onset) / count if count else 0.0
    centred = [value - mean for value in onset]
    variance = sum(value * value for value in centred)
    if count < 4 or variance <= 1e-12:
        return {"bpm": None, "lag_frames": None, "confidence": None}
    lag_min = max(1, int(round(60.0 / 240.0 / frame_seconds)))
    lag_max = min(count - 1, max(lag_min + 1, int(round(60.0 / 40.0 / frame_seconds))))
    best_lag, best_value = None, -1.0
    for lag in range(lag_min, lag_max + 1):
        value = sum(centred[index] * centred[index + lag] for index in range(count - lag))
        value /= (count - lag)
        if value > best_value:
            best_lag, best_value = lag, value
    confidence = best_value / (variance / count) if variance > 0 else 0.0
    bpm = 60.0 / (best_lag * frame_seconds) if best_lag else None
    return {"bpm": bpm, "lag_frames": best_lag, "confidence": confidence}


def _match_onset_peaks(vocal_peaks: list[float], inst_peaks: list[float], tolerance: float) -> int:
    """Preserve greedy nearest-first ordering; enumerate only in-window pairs."""
    candidates = []
    for vi, vt in enumerate(vocal_peaks):
        # Search using the exact subtraction used by the acceptance predicate.
        # vt +/- tolerance can round differently at the floating-point boundary.
        lo, hi = 0, len(inst_peaks)
        while lo < hi:
            mid = (lo + hi) // 2
            if vt - inst_peaks[mid] > tolerance:
                lo = mid + 1
            else:
                hi = mid
        for ii in range(lo, len(inst_peaks)):
            it = inst_peaks[ii]
            if it - vt > tolerance:
                break
            delta = abs(vt - it)
            if delta <= tolerance:
                require(len(candidates) < MAX_ONSET_CANDIDATES, "onset_candidate_budget_exceeded")
                candidates.append((delta, vi, ii))
    candidates.sort()
    used_v, used_i = set(), set()
    for _, vi, ii in candidates:
        if vi in used_v or ii in used_i:
            continue
        used_v.add(vi)
        used_i.add(ii)
    return len(used_v)


def rhythm_metrics(vocal: dict, instrumental: dict, alignment: dict) -> dict:
    vocal_frames = vocal["chroma"]
    inst_frames = instrumental["chroma"]
    require(len(vocal_frames) > 0 and len(inst_frames) > 0, "empty_rhythm_features")
    tempo_vocal = _tempo_from_onset(vocal["onset"], vocal["frame_seconds"])
    tempo_inst = _tempo_from_onset(instrumental["onset"], instrumental["frame_seconds"])
    tempo_ratio = None
    tempo_agreement = None
    if tempo_vocal["bpm"] and tempo_inst["bpm"]:
        tempo_ratio = tempo_inst["bpm"] / tempo_vocal["bpm"]
        ratio = max(tempo_ratio, 1.0 / tempo_ratio)
        tempo_agreement = abs(ratio - 1.0) <= 0.05
    mapped_vocal = []
    mapped_inst = []
    for vocal_index, inst_index in zip(alignment["x_frames"], alignment["y_frames"]):
        mapped_vocal.append(vocal["onset"][vocal_index])
        mapped_inst.append(instrumental["onset"][inst_index])
    env_corr = None
    if len(mapped_vocal) >= 3:
        mean_a = sum(mapped_vocal) / len(mapped_vocal)
        mean_b = sum(mapped_inst) / len(mapped_inst)
        da = [value - mean_a for value in mapped_vocal]
        db = [value - mean_b for value in mapped_inst]
        denom = math.sqrt(sum(v * v for v in da) * sum(v * v for v in db))
        if denom > 1e-12:
            env_corr = max(-1.0, min(1.0, sum(x * y for x, y in zip(da, db)) / denom))
    threshold = 0.25
    x_times = alignment["x_times"]
    y_times = alignment["y_times"]
    vocal_peaks = []
    for index in range(1, len(vocal["onset"]) - 1):
        value = vocal["onset"][index]
        if value >= threshold and value >= vocal["onset"][index - 1] and value > vocal["onset"][index + 1]:
            mapped = _interpolate(x_times, y_times, vocal["frame_times"][index])
            if mapped is not None:
                vocal_peaks.append(mapped)
    inst_peaks = []
    for index in range(1, len(instrumental["onset"]) - 1):
        value = instrumental["onset"][index]
        if value >= threshold and value >= instrumental["onset"][index - 1] and value > instrumental["onset"][index + 1]:
            inst_peaks.append(instrumental["frame_times"][index])
    tolerance = max(0.15, max(vocal["frame_seconds"], instrumental["frame_seconds"]) * 1.5)
    matched = _match_onset_peaks(vocal_peaks, inst_peaks, tolerance)
    precision = matched / len(inst_peaks) if inst_peaks else None
    recall = matched / len(vocal_peaks) if vocal_peaks else None
    f1 = None
    if precision is not None and recall is not None:
        f1 = (2.0 * precision * recall / (precision + recall)
              if precision + recall > 0 else 0.0)
    return {
        "tempo_bpm_vocal": tempo_vocal["bpm"],
        "tempo_bpm_instrumental": tempo_inst["bpm"],
        "tempo_confidence_vocal": tempo_vocal["confidence"],
        "tempo_confidence_instrumental": tempo_inst["confidence"],
        "tempo_ratio": tempo_ratio,
        "tempo_agreement_within_5_percent": tempo_agreement,
        "onset_envelope_correlation": env_corr,
        "vocal_onset_peaks": len(vocal_peaks),
        "instrumental_onset_peaks": len(inst_peaks),
        "onset_peak_matched": matched,
        "onset_peak_precision": precision,
        "onset_peak_recall": recall,
        "onset_peak_f1": f1,
        "onset_peak_tolerance_ms": tolerance * 1000.0,
        "note": "Tempo comes from onset autocorrelation and is heuristic; short or sparse clips may be ambiguous.",
    }


def benchmark(vocal_path: Path, instrumental_path: Path, *, scope: str, rights_evidence: str,
              vocal_notes_path: Path | None = None, instrumental_notes_path: Path | None = None,
              hop_seconds: float = 0.25, note_tolerance_seconds: float = NOTE_TOLERANCE_SECONDS,
              max_seconds: float = MAX_SECONDS) -> dict:
    require(scope in ("synthetic", "authorized_research"), "invalid_scope")
    require(isinstance(rights_evidence, str) and bool(rights_evidence.strip()),
            "missing_rights_evidence_reference")
    require(math.isfinite(hop_seconds) and 0.05 <= hop_seconds <= 1.0, "invalid_hop_seconds")
    require(math.isfinite(note_tolerance_seconds) and 0.01 <= note_tolerance_seconds <= 2.0,
            "invalid_note_tolerance")
    require(math.isfinite(max_seconds) and 1.0 <= max_seconds <= MAX_SECONDS, "invalid_max_seconds")
    vocal_resolved = vocal_path.resolve()
    inst_resolved = instrumental_path.resolve()
    require(vocal_resolved.is_file() and inst_resolved.is_file(), "audio_file_missing")
    require(vocal_resolved != inst_resolved, "identical_audio_paths")
    require(vocal_path.stat().st_size > 0 and instrumental_path.stat().st_size > 0, "audio_empty")
    vocal_sha = sha256_file(vocal_resolved)
    inst_sha = sha256_file(inst_resolved)
    require(vocal_sha != inst_sha, "identical_audio_bytes")
    note_paths = [path for path in (vocal_notes_path, instrumental_notes_path) if path is not None]
    note_hashes = {str(path.resolve()): sha256_file(path.resolve()) for path in note_paths}
    start_time = time.perf_counter()
    vocal_samples, vocal_sr = read_pcm_wav(vocal_resolved, max_seconds)
    inst_samples, inst_sr = read_pcm_wav(inst_resolved, max_seconds)
    vocal = extract_features(vocal_samples, vocal_sr, hop_seconds)
    instrumental = extract_features(inst_samples, inst_sr, hop_seconds)
    vocal_events = None
    inst_events = None
    if vocal_notes_path is not None:
        vocal_events = load_basic_pitch_csv(vocal_notes_path.resolve(), vocal["duration"])
    if instrumental_notes_path is not None:
        inst_events = load_basic_pitch_csv(instrumental_notes_path.resolve(), instrumental["duration"])
    require((vocal_events is None) == (inst_events is None), "both_note_event_files_required_for_notes")
    shift, shift_score, shift_margin, shift_choices = estimate_shift(vocal, instrumental)
    alignment = align_dtw(vocal, instrumental, shift)
    notes = ({"status": "not_measured_missing_note_events",
              "note": "Provide both --vocal-notes and --instrumental-notes CSV files."}
             if vocal_events is None
             else note_metrics(vocal_events, inst_events, shift, alignment, note_tolerance_seconds))
    melody = melody_metrics(vocal, instrumental, shift, alignment)
    harmony = harmony_metrics(vocal, instrumental, shift, alignment)
    key_vocal = key_from_chroma(vocal)
    key_inst = key_from_chroma(instrumental)
    key_agreement = None
    if key_vocal["tonic"] is not None and key_inst["tonic"] is not None:
        key_agreement = (
            (key_vocal["tonic"] + shift) % 12 == key_inst["tonic"]
            and key_vocal["mode"] == key_inst["mode"]
        )
    rhythm = rhythm_metrics(vocal, instrumental, alignment)
    require(sha256_file(vocal_resolved) == vocal_sha, "vocal_audio_changed_during_extraction")
    require(sha256_file(inst_resolved) == inst_sha, "instrumental_audio_changed_during_extraction")
    for path in note_paths:
        require(sha256_file(path.resolve()) == note_hashes[str(path.resolve())],
                "note_events_changed_during_extraction")
    report = {
        "schema_version": 1,
        "scope": scope,
        "diagnostic_only": True,
        "rights_verified": False,
        "automatic_projection": False,
        "human_review_required": True,
        "can_apply_automatically": False,
        "is_acoustic_acceptance_evidence": False,
        "rights_evidence_reference": rights_evidence.strip(),
        "vocal": {
            "sha256": vocal_sha,
            "duration_seconds": vocal["duration"],
            "sample_rate": vocal["sample_rate"],
            "frames": len(vocal["chroma"]),
        },
        "instrumental": {
            "sha256": inst_sha,
            "duration_seconds": instrumental["duration"],
            "sample_rate": instrumental["sample_rate"],
            "frames": len(instrumental["chroma"]),
        },
        "note_event_files": [
            {"path_name": path.name, "sha256": note_hashes[str(path.resolve())]}
            for path in note_paths
        ],
        "frame_ms": hop_seconds * 1000.0,
        "transposition_semitones": shift,
        "transposition_average_chroma_similarity": shift_score,
        "transposition_competing_shift_margin": shift_margin,
        "transposition_candidates": [
            {"semitones": candidate_shift, "similarity": score}
            for score, candidate_shift in shift_choices
        ],
        "alignment": {
            "normalized_cost": alignment["normalized_cost"],
            "path_length": alignment["path_length"],
            "vocal_path_coverage_fraction": alignment["x_coverage_fraction"],
            "instrumental_path_coverage_fraction": alignment["y_coverage_fraction"],
            "onset_weight": ONSET_WEIGHT,
            "vocal_full_path_coverage_fraction": alignment["x_full_path_coverage_fraction"],
            "instrumental_full_path_coverage_fraction": alignment["y_full_path_coverage_fraction"],
            "instrumental_representative_mapping_coverage_fraction": alignment["y_coverage_fraction"],
            "diagonal_steps": alignment["diagonal_steps"],
            "vocal_only_steps": alignment["vocal_only_steps"],
            "instrumental_only_steps": alignment["instrumental_only_steps"],
            "note": "Global DTW covers both complete axes by construction; legacy path coverage fields describe the representative mapping. Step counts and coverage are structural diagnostics, not acoustic confidence or proof of identity.",
        },
        "metrics": {
            "notes": notes,
            "melody": melody,
            "harmony": harmony,
            "key": {
                "vocal": key_vocal,
                "instrumental": key_inst,
                "agreement_after_transposition": key_agreement,
                "note": "Krumhansl-Schmuckler correlation on averaged chroma is heuristic.",
            },
            "rhythm": rhythm,
        },
        "elapsed_seconds": time.perf_counter() - start_time,
        "limitations": [
            "Synthetic fixtures and software runs do not replace authorized human recordings or independent annotations.",
            "Features are estimated from PCM audio with a pure-Python STFT/chroma implementation; no neural separation or transcription is performed here.",
            "Notes are measured only when external note-event CSV files are supplied.",
            "This report cannot promote timeline cues, projection or trust evidence and cannot close milestone 6/9.",
        ],
    }
    return report


def _assert_finite(value, path="report") -> None:
    if isinstance(value, dict):
        for key, item in value.items():
            _assert_finite(item, f"{path}.{key}")
    elif isinstance(value, list):
        for index, item in enumerate(value):
            _assert_finite(item, f"{path}[{index}]")
    elif isinstance(value, float) and not math.isfinite(value):
        raise ValueError(f"non_finite_value:{path}")


def write_exclusive_json(path: Path, payload: dict, protected_paths: list[Path]) -> None:
    resolved = path.resolve()
    for protected in protected_paths:
        require(resolved != protected.resolve(), "output_collides_with_input")
    path.parent.mkdir(parents=True, exist_ok=True)
    text = json.dumps(payload, indent=2, allow_nan=False) + "\n"
    with path.open("x", encoding="utf-8", newline="\n") as handle:
        handle.write(text)


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--vocal", type=Path, required=True)
    parser.add_argument("--instrumental", type=Path, required=True)
    parser.add_argument("--vocal-notes", type=Path)
    parser.add_argument("--instrumental-notes", type=Path)
    parser.add_argument("--scope", choices=("synthetic", "authorized_research"), required=True)
    parser.add_argument("--rights-evidence", required=True)
    parser.add_argument("--hop-ms", type=float, default=250.0)
    parser.add_argument("--note-tolerance-ms", type=float, default=NOTE_TOLERANCE_SECONDS * 1000.0)
    parser.add_argument("--max-seconds", type=float, default=MAX_SECONDS)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args(argv)
    try:
        report = benchmark(
            args.vocal,
            args.instrumental,
            scope=args.scope,
            rights_evidence=args.rights_evidence,
            vocal_notes_path=args.vocal_notes,
            instrumental_notes_path=args.instrumental_notes,
            hop_seconds=args.hop_ms / 1000.0,
            note_tolerance_seconds=args.note_tolerance_ms / 1000.0,
            max_seconds=args.max_seconds,
        )
        _assert_finite(report)
        protected = [args.vocal, args.instrumental]
        if args.vocal_notes is not None:
            protected.append(args.vocal_notes)
        if args.instrumental_notes is not None:
            protected.append(args.instrumental_notes)
        if args.output is not None:
            write_exclusive_json(args.output, report, protected)
        print(json.dumps(report, indent=2, allow_nan=False))
        return 0
    except (ValueError, OSError, UnicodeError) as exc:
        print(json.dumps({"status": "invalid_input", "error": str(exc)}), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
