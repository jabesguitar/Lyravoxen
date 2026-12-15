"""Research-only pair benchmark. Never signs evidence or changes live cues.
Dependencies: numpy, librosa. Uses local, explicitly authorized audio files.
"""
import argparse
import hashlib
import json
import time
from pathlib import Path
import numpy as np
import librosa

SR = 16000
HOP = 1024  # 64 ms; report the resolution, do not claim sub-frame accuracy
MAX_CELLS = 8_000_000
MAX_SECONDS = 600


def sha(path):
    with path.open('rb') as f:
        return hashlib.file_digest(f, 'sha256').hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def read_audio(path, expected):
    require(path.is_file() and len(expected) == 64 and sha(path) == expected.lower(), 'missing audio or SHA-256 mismatch')
    duration = librosa.get_duration(path=path)
    require(0 < duration <= MAX_SECONDS, 'audio duration outside benchmark budget')
    y, _ = librosa.load(path, sr=SR, mono=True, duration=MAX_SECONDS)
    require(np.isfinite(y).all() and np.max(np.abs(y)) > 1e-5, 'invalid or silent audio')
    c = librosa.feature.chroma_stft(y=y, sr=SR, n_fft=4096, hop_length=HOP)
    o = librosa.onset.onset_strength(y=y, sr=SR, hop_length=HOP, n_fft=4096)
    c = c / np.maximum(np.linalg.norm(c, axis=0, keepdims=True), 1e-8)
    o = np.clip(o / max(float(np.percentile(o, 95)), 1e-8), 0, 1)
    require(len(o) == c.shape[1], 'feature length mismatch')
    require(sha(path) == expected.lower(), 'audio changed during extraction')
    return c, o, duration


def path_profile(path):
    """Summarize one forward DTW path with the default unit steps."""
    # Equal source indices form contiguous runs. The target advances by one
    # within a run, so its median is exactly the midpoint of the endpoints.
    source, target = path.T
    starts = np.r_[0, np.flatnonzero(np.diff(source)) + 1]
    ends = np.r_[starts[1:] - 1, len(path) - 1]
    medians = (target[starts] + target[ends]) / 2
    target_spans = ends - starts
    source_spans = np.diff(np.r_[0, np.flatnonzero(np.diff(target)) + 1, len(path)]) - 1
    diagnostics = dict(
        source_frames_with_multiple_targets=int(np.count_nonzero(target_spans)),
        target_frames_with_multiple_sources=int(np.count_nonzero(source_spans)),
        max_target_span_ms=int(target_spans.max()) * HOP * 1000 / SR,
        max_source_span_ms=int(source_spans.max()) * HOP * 1000 / SR,
    )
    return source[starts] * HOP / SR, medians * HOP / SR, diagnostics


def align(a, b, onset_weight):
    c, o, _ = a
    d, p, _ = b
    require(c.shape[1] * d.shape[1] <= MAX_CELLS, 'alignment matrix budget exceeded; use pre-registered excerpts')
    choices = []
    best = None
    for shift in range(12):
        cost = 1 - np.clip(c.T @ np.roll(d, shift, axis=0), 0, 1)
        if onset_weight:
            cost += onset_weight * np.abs(o[:, None] - p[None, :])
        accum, path = librosa.sequence.dtw(C=cost, global_constraints=True, band_rad=.35)
        score = float(accum[-1, -1] / len(path))
        require(np.isfinite(score), 'unreachable alignment endpoint')
        choices.append((score, shift))
        if best is None or score < best[0]:
            best = (score, shift, path[::-1].copy())
    score, shift, path = best
    x, y, diagnostics = path_profile(path)
    ranked = sorted(choices)
    return score, shift, ranked[1][0] - score, x, y, diagnostics


def benchmark(manifest, root):
    require(manifest.get('schema') == 1, 'unsupported manifest schema')
    require(manifest.get('scope') in ('synthetic', 'authorized_research'), 'declare benchmark scope')
    require(isinstance(manifest.get('rights_evidence'), str) and bool(manifest['rights_evidence'].strip()), 'missing rights evidence reference (not proof of license)')
    src, tgt = (manifest[k] for k in ('source', 'target'))
    require(src['sha256'].lower() != tgt['sha256'].lower(), 'identical input bytes')
    a = read_audio((root / src['path']).resolve(), src['sha256'])
    b = read_audio((root / tgt['path']).resolve(), tgt['sha256'])
    events = manifest['events']
    require(isinstance(events, list) and 3 <= len(events) <= 5000, 'need 3 to 5000 independently specified events')
    ids = [e['id'] for e in events]
    require(all(isinstance(i, str) and i.strip() for i in ids) and len(set(ids)) == len(ids), 'invalid or duplicate event IDs')
    s, t = (np.array([e[k] for e in events], dtype=float) for k in ('source_seconds', 'target_seconds'))
    for x, audio in ((s, a), (t, b)):
        require(np.isfinite(x).all() and np.all(np.diff(x) > 0) and x[0] >= 0 and x[-1] <= audio[2], 'non-monotonic or out-of-range annotations')
    results = []
    for name, weight in (('chroma', 0), ('chroma_onset', .18)):
        start = time.perf_counter()
        score, shift, margin, x, y, diagnostics = align(a, b, weight)
        require(s[0] >= x[0] and s[-1] <= x[-1], 'annotation outside aligned frame span')
        errors = (np.interp(s, x, y) - t) * 1000
        results.append(dict(method=name, normalized_cost=score, competing_shift_margin=margin,
            shift_mod12=shift, path_diagnostics=diagnostics, median_absolute_ms=float(np.median(abs(errors))),
            p95_absolute_ms=float(np.percentile(abs(errors), 95)), max_absolute_ms=float(max(abs(errors))),
            elapsed_seconds=time.perf_counter()-start))
    return dict(scope=manifest['scope'], frame_ms=HOP/SR*1000, event_count=len(events),
        source_sha256=src['sha256'], target_sha256=tgt['sha256'],
        automatic_projection=False, rights_verified=False, results=results)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('manifest', type=Path)
    p.add_argument('--output', type=Path)
    a = p.parse_args()
    result = benchmark(json.loads(a.manifest.read_text(encoding='utf-8')), a.manifest.parent)
    text = json.dumps(result, indent=2, allow_nan=False)
    if a.output:
        a.output.write_text(text+'\n', encoding='utf-8')
    print(text)

if __name__ == '__main__':
    main()
