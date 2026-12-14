"""Independent research baseline. Synthetic audio only; never a production trust grant.
Requires numpy, scipy and librosa. No network, credentials, or model downloads.
"""
from pathlib import Path
from tempfile import TemporaryDirectory
import json
import numpy as np
from scipy.io import wavfile
import librosa

SR = 16000
HOP = 256


def features(path):
    y, _ = librosa.load(path, sr=SR, mono=True)
    c = librosa.feature.chroma_stft(y=y, sr=SR, n_fft=2048, hop_length=HOP)
    o = librosa.onset.onset_strength(y=y, sr=SR, hop_length=HOP)
    return c, np.clip(o / (np.percentile(o, 95) + 1e-8), 0, 1)


def align(source, target, onsets=True):
    a, oa = features(source)
    b, ob = features(target)
    best = None
    for shift in range(12):
        c = np.roll(b, shift, axis=0)
        sim = a.T @ c / (np.linalg.norm(a, axis=0)[:, None] * np.linalg.norm(c, axis=0)[None, :] + 1e-8)
        cost = 1 - np.clip(sim, 0, 1)
        if onsets:
            cost += .18 * np.abs(oa[:, None] - ob[None, :])
        d, p = librosa.sequence.dtw(C=cost, subseq=False, backtrack=True, band_rad=.4, global_constraints=True)
        score = float(d[-1, -1] / len(p))
        if best is None or score < best[0]:
            best = (score, shift, p[::-1])
    score, shift, p = best
    ix = np.unique(p[:, 0])
    dest = np.array([np.median(p[p[:, 0] == i, 1]) for i in ix])
    return score, shift, ix * HOP / SR, dest * HOP / SR


def render(path, chords, durations, transpose=0, voice=False):
    chunks = []
    for j, (notes, dur) in enumerate(zip(chords, durations)):
        t = np.arange(round(SR * dur)) / SR
        env = np.minimum(1, t / .018) * np.minimum(1, (dur - t) / .04)
        y = sum(np.sin(2 * np.pi * (440 * 2 ** ((n + transpose - 69) / 12)) * t) for n in notes) / len(notes) * .21 * env
        for f in [0, .28, .62, .83]:
            pos = round(f * len(t))
            k = np.arange(min(round(.06 * SR), len(t) - pos)) / SR
            y[pos:pos + len(k)] += .18 * np.sin(2 * np.pi * 170 * k) * np.exp(-k * 80)
        if voice:
            # Simulated extra pitched sound, not a human voice or a lyrics model.
            freq = 440 * 2 ** ((notes[j % len(notes)] + 12 - 69) / 12)
            y += .10 * np.sin(2 * np.pi * freq * t + .12 * np.sin(2 * np.pi * 5 * t)) * env
        chunks.append(y)
    wavfile.write(path, SR, np.int16(np.clip(np.concatenate(chunks), -1, 1) * 32767))
    return np.r_[0, np.cumsum([round(SR * d) / SR for d in durations])]


def main():
    chords = [(60,64,67),(57,60,64),(65,69,72),(67,71,74),(62,65,69),(60,64,67),(65,69,72),(67,71,74),(64,67,71),(57,60,64),(62,65,69),(60,64,67)]
    other = [(61,65,68),(63,66,70),(59,63,66),(68,72,75),(66,70,73),(61,64,68),(59,62,66),(66,69,73),(63,67,70),(68,71,75),(65,68,72),(59,63,66)]
    with TemporaryDirectory() as tmp:
        source, target, negative = (Path(tmp) / name for name in ("source.wav", "target.wav", "negative.wav"))
        s = render(source, chords, [.8] * 12, voice=True)
        t = render(target, chords, [.91,.72,1.03,.67,.78,.9,.74,1.03,.81,.69,.86,.77], transpose=3)
        render(negative, other, [.8] * 12)
        results = []
        for use in (False, True):
            score, shift, x, y = align(source, target, use)
            errors = np.abs(np.interp(s[1:-1], x, y) - t[1:-1]) * 1000
            neg_score, neg_shift, _, _ = align(source, negative, use)
            results.append(dict(onsets=use, score=round(score,4), shift=shift,
                median_ms=round(float(np.median(errors)),1), p95_ms=round(float(np.percentile(errors,95)),1),
                max_ms=round(float(max(errors)),1), negative_score=round(neg_score,4), negative_shift=neg_shift))
        print(json.dumps(dict(scope="synthetic_audio_diagnostic_only", event_count=11,
            automatic_projection=False, results=results), indent=2))


if __name__ == "__main__":
    main()
