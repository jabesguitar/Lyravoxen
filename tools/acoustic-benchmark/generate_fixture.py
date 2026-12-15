"""Create a deterministic synthetic vocal/instrumental WAV pair for local checks.

The fixture is an original additive sine synthesis with 10 notes (C4, E4, G4
repeated, ending on C4). The instrumental version is transposed +5 semitones
and adds harmonics and soft click pulses. It is synthetic, contains no human
performance, and cannot be used as acoustic or rights evidence.

Writes only new files (exclusive create). The expected-note CSV is a synthetic
reference, not a Basic Pitch result.
"""
from __future__ import annotations

import argparse
import json
import math
import sys
import wave
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
if str(Path(__file__).resolve().parent) not in sys.path:
    sys.path.insert(0, str(Path(__file__).resolve().parent))
from note_events import format_basic_pitch_csv  # noqa: E402

SR = 16000
NOTES = (60, 64, 67, 60, 64, 67, 72, 67, 64, 60)
DURATIONS = (0.5,) * len(NOTES)


def render(path: Path, shift: int = 0, rich: bool = False, pulses: bool = False) -> dict:
    if path.exists():
        raise ValueError(f"fixture_output_exists:{path.name}")
    total_seconds = sum(DURATIONS) + 0.25
    samples = [0.0] * round(total_seconds * SR)
    start = 0.0
    events = []
    for note, duration in zip(NOTES, DURATIONS):
        end = start + duration
        events.append({"start": start, "end": end, "pitch": note + shift, "velocity": 100, "pitch_bend": []})
        first = round(start * SR)
        last = min(len(samples), round(end * SR))
        frequency = 440.0 * 2.0 ** ((note + shift - 69) / 12.0)
        for position in range(first, last):
            elapsed = (position - first) / SR
            remaining = (last - position) / SR
            envelope = min(1.0, elapsed / 0.015) * min(1.0, remaining / 0.04)
            phase = 2.0 * math.pi * frequency * elapsed
            value = 0.24 * math.sin(phase)
            value += 0.09 * math.sin(2.0 * phase) + 0.04 * math.sin(3.0 * phase) if rich else 0.04 * math.sin(2.0 * phase)
            samples[position] += value * envelope
        if pulses:
            click_first = round(start * SR)
            for k in range(min(240, len(samples) - click_first)):
                samples[click_first + k] += 0.18 * math.sin(2.0 * math.pi * 900.0 * k / SR) * math.exp(-90.0 * k / SR)
        start = end
    path.parent.mkdir(parents=True, exist_ok=True)
    frames = b"".join(
        int(max(-32768, min(32767, round(value * 32767)))).to_bytes(2, "little", signed=True)
        for value in samples
    )
    with wave.open(str(path), "wb") as stream:
        stream.setnchannels(1)
        stream.setsampwidth(2)
        stream.setframerate(SR)
        stream.writeframes(frames)
    return {"path": path, "events": events, "shift": shift, "rich": rich, "pulses": pulses}


def generate_directory(directory: Path) -> dict:
    directory.mkdir(parents=True, exist_ok=True)
    vocal = render(directory / "synthetic-vocal.wav", shift=0, rich=False, pulses=False)
    instrumental = render(directory / "synthetic-instrumental.wav", shift=5, rich=True, pulses=True)
    for name, item in (("synthetic-vocal-expected-notes.csv", vocal),
                       ("synthetic-instrumental-expected-notes.csv", instrumental)):
        target = directory / name
        if target.exists():
            raise ValueError(f"fixture_output_exists:{name}")
        with target.open("x", encoding="utf-8", newline="\n") as handle:
            handle.write(format_basic_pitch_csv(item["events"]))
    manifest = {
        "schema_version": 1,
        "scope": "synthetic",
        "original_deterministic_fixture": True,
        "human_performance": False,
        "rights_note": "Generated locally from arithmetic; no third-party audio or annotations.",
        "sample_rate_hz": SR,
        "notes_midi_vocal": list(NOTES),
        "note_duration_seconds": DURATIONS[0],
        "instrumental_shift_semitones": 5,
        "files": {
            "vocal_wav": "synthetic-vocal.wav",
            "instrumental_wav": "synthetic-instrumental.wav",
            "vocal_expected_notes_csv": "synthetic-vocal-expected-notes.csv",
            "instrumental_expected_notes_csv": "synthetic-instrumental-expected-notes.csv",
        },
        "limits": "Too short and synthetic for accuracy claims; use only for deterministic smoke tests.",
    }
    target = directory / "synthetic-fixture-manifest.json"
    if target.exists():
        raise ValueError("fixture_output_exists:synthetic-fixture-manifest.json")
    with target.open("x", encoding="utf-8", newline="\n") as handle:
        handle.write(json.dumps(manifest, indent=2) + "\n")
    return manifest


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output-dir", type=Path, required=True)
    args = parser.parse_args(argv)
    try:
        manifest = generate_directory(args.output_dir)
        print(json.dumps(manifest, indent=2))
        return 0
    except (ValueError, OSError) as exc:
        print(json.dumps({"status": "invalid_input", "error": str(exc)}), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
