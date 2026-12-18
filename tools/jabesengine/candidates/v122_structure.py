"""FastSync shadow adapter for All-In-One-Infer (no projection, no provisioning).

The optional, reviewed fork avoids the old compiled NATTEN dependency. A local
pinned installation, eight verified model files and four pre-separated PCM
WAVs are required. Results are structural hypotheses, not lyric timestamps.
"""
import argparse
import contextlib
import hashlib
import importlib.metadata
import json
import math
import os
from pathlib import Path
import shutil
import sys
import tempfile
import wave

REVISION = "c83bc00800fe5e6edf568ace427fd35587d7d567"
UPSTREAM = "https://github.com/openmirlab/all-in-one-infer"
STEMS = ("bass", "drums", "other", "vocals")
PINS = {
    "harmonix-fold0-0vra4ys2.pth": "0db596dfb0995f41d62f6267d76a9d54c046f1649bd35e1dbeca0c5f9a7b8acd",
    "harmonix-fold1-3ozjhtsj.pth": "607b4864eaabccd4f6951410d5ea6676666ad1cfa6ce2e18bc99f3824b77c3b7",
    "harmonix-fold2-gmgo0nsy.pth": "67c28ec7ca612d365e5fcb152f6530eb53e34c4303940afb30fd17a295c958a4",
    "harmonix-fold3-i92b7m8p.pth": "446d05672b2669cdb7d9b8bbbc228a4f3592484335a7995cca89a744e3950ddc",
    "harmonix-fold4-1bql5qo0.pth": "96327222ab9b33c005388b788ba602f529aa03cc4dde1c859c011f1004490493",
    "harmonix-fold5-x4z5zeef.pth": "c87f162a1090290bcbb863688746784919cf912c56744fb3d81a1a7dba3b114e",
    "harmonix-fold6-x7t226rq.pth": "13e7e639bf30fcd3fa049ad863088773a4e57b06d7c68581385b3ef625c60688",
    "harmonix-fold7-qwwskhg6.pth": "b888b7fba95efa3d5a37ca013fe7efe2741621ea9ca335e6b2723e4fd0fade57",
}
MAX_SECONDS = 900


def sha(path):
    with path.open("rb") as f:
        return hashlib.file_digest(f, "sha256").hexdigest()


def local_file(path):
    path = Path(path)
    if path.is_symlink() or not path.is_file():
        raise ValueError("required local regular file missing")
    return path.resolve(strict=True)


def check_install():
    dist = importlib.metadata.distribution("all-in-one-infer")
    data = json.loads(dist.read_text("direct_url.json") or "{}")
    if data.get("url", "").removesuffix(".git").rstrip("/") != UPSTREAM:
        raise ValueError("unverified All-In-One-Infer origin")
    if data.get("vcs_info", {}).get("commit_id") != REVISION:
        raise ValueError("unverified All-In-One-Infer revision")


def verify_cache(cache, destination):
    """Only copy known weights; do not let upstream mutate original files."""
    for name, expected in PINS.items():
        src = local_file(Path(cache) / name)
        if src.stat().st_size != 1400571 or sha(src) != expected:
            raise ValueError("invalid model checkpoint: " + name)
        dst = destination / name
        shutil.copyfile(src, dst)
        if sha(dst) != expected:
            raise ValueError("checkpoint changed during copy")


def inspect_inputs(source, directory):
    """Bind the exact bytes without asserting the stems came from this source."""
    source = local_file(source)
    paths = {name: local_file(Path(directory) / (name + ".wav")) for name in STEMS}
    formats = []
    for path in paths.values():
        with wave.open(str(path), "rb") as f:
            rate, frames = f.getframerate(), f.getnframes()
            if f.getcomptype() != "NONE" or not 1 <= f.getnchannels() <= 2 or f.getsampwidth() != 2:
                raise ValueError("each stem must be 16-bit PCM mono or stereo")
            if not 16000 <= rate <= 48000 or not 1 <= frames / rate <= MAX_SECONDS:
                raise ValueError("invalid stem duration or rate")
            formats.append((rate, frames, f.getnchannels()))
    if len(set(formats)) != 1:
        raise ValueError("stems must share sample rate, frames and channels")
    rate, frames, _ = formats[0]
    identity = {"source_sha256": sha(source), "stems_sha256": {k: sha(v) for k, v in paths.items()}}
    return paths, frames / rate, identity


def normalized(result, duration):
    """Keep only bounded, ordered structural data. Never creates lyric cues."""
    def number(x):
        v = float(x)
        if not math.isfinite(v):
            raise ValueError("non-finite structure value")
        return v

    def times(rows):
        out = [number(t) for t in rows]
        if len(out) > 20000 or any(not 0 <= t <= duration for t in out):
            raise ValueError("beat outside audio")
        if any(a >= b for a, b in zip(out, out[1:])):
            raise ValueError("unordered beats")
        return out

    bpm = number(result.bpm)
    if not 20 <= bpm <= 400:
        raise ValueError("tempo outside diagnostic range")
    beats = times(result.beats)
    downbeats = times(result.downbeats)
    if not beats or not downbeats:
        raise ValueError("no metrical structure")
    sections = []
    last = 0.
    for segment in result.segments:
        start, end = number(segment.start), number(segment.end)
        label = segment.label
        # Allow a frame of quantization at the end, but never export beyond audio.
        if end > duration and end <= duration + .02:
            end = duration
        if not last <= start < end <= duration:
            raise ValueError("overlap or section outside audio")
        if not isinstance(label, str) or not label.strip() or len(label) > 40:
            raise ValueError("invalid section label")
        # The model may emit consecutive identical labels, including a one-frame
        # tail at the end of the track. Preserve the boundary only when it
        # represents a genuine label transition or a gap.
        if sections and sections[-1]["label"] == label and abs(start-last) <= 1e-6:
            sections[-1]["end"] = end
        else:
            sections.append({"start": start, "end": end, "label": label})
        last = end
    if not sections or len(sections) > 2000:
        raise ValueError("no usable sections")
    return {"bpm": bpm, "beats": beats, "downbeats": downbeats, "sections": sections,
            "automaticProjection": False, "lyricTimingValidated": False,
            "recordingIdentityCertified": False}


def run(source, stems, cache, *, acknowledge_noncommercial=False):
    if not acknowledge_noncommercial:
        raise ValueError("noncommercial checkpoint terms require explicit acknowledgement")
    paths, duration, identity = inspect_inputs(source, stems)
    check_install()
    # No auto-download: all eight checkpoint files must exist and match the pinned
    # upstream manifest before the package is loaded. A fresh private cache avoids
    # stale artifacts; all four supplied stems bypass Demucs downloads.
    with tempfile.TemporaryDirectory(prefix="v122-structure-") as directory:
        work = Path(directory)
        weights = work / "weights"
        weights.mkdir()
        verify_cache(cache, weights)
        os.environ["TORCH_FORCE_WEIGHTS_ONLY_LOAD"] = "1"
        os.environ["HF_HUB_OFFLINE"] = "1"
        os.environ["TRANSFORMERS_OFFLINE"] = "1"
        from allin1_infer import AllInOneSession, StemsInput
        with contextlib.redirect_stdout(sys.stderr):
            with AllInOneSession(model="harmonix-all", device="cpu", cache_dir=weights) as session:
                result = session.infer(stems_input=StemsInput(
                    **{k: str(v) for k, v in paths.items()}, identifier="v122"),
                    out_dir=None, demix_dir=work / "demix", spec_dir=work / "spec",
                    multiprocess=False, keep_byproducts=False)
                evidence = normalized(result, duration)
        _, duration_after, identity_after = inspect_inputs(source, stems)
        if duration_after != duration or identity_after != identity:
            raise ValueError("audio inputs changed during inference")
    return dict(evidence, **identity, provider="all-in-one-infer", revision=REVISION,
                duration_seconds=duration, checkpoint_license="CC-BY-NC-SA-4.0",
                structureOnly=True, modelInference=True)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--source", type=Path, required=True)
    parser.add_argument("--stems", type=Path, required=True)
    parser.add_argument("--cache", type=Path, required=True)
    parser.add_argument("--acknowledge-noncommercial", action="store_true")
    args = parser.parse_args()
    print(json.dumps(run(args.source, args.stems, args.cache,
                         acknowledge_noncommercial=args.acknowledge_noncommercial), allow_nan=False))
