"""Basic Pitch CSV note-event parsing shared by the local diagnostic tools.

This module parses the numeric CSV produced by Spotify Basic Pitch
(`start_time_s,end_time_s,pitch_midi,velocity,pitch_bend...`). It never runs
inference and never changes cues, timelines or projection state. It mirrors
the strict validation semantics of the C# BasicPitchNoteEvidenceAdapter so a
local run can feed the same diagnostic contract.
"""
from __future__ import annotations

import math
from pathlib import Path

HEADER = "start_time_s,end_time_s,pitch_midi,velocity,pitch_bend"
MAX_CSV_CHARACTERS = 8 * 1024 * 1024
MAX_NOTES = 50_000


def parse_basic_pitch_csv(text: str, duration_seconds: float) -> list[dict]:
    """Parse Basic Pitch note CSV strictly and fail closed on ambiguity."""
    if not isinstance(text, str) or not text or len(text) > MAX_CSV_CHARACTERS:
        raise ValueError("note_evidence_csv_invalid")
    if not isinstance(duration_seconds, (int, float)) or isinstance(duration_seconds, bool):
        raise ValueError("invalid_note_evidence_duration")
    if not math.isfinite(duration_seconds) or duration_seconds <= 0:
        raise ValueError("invalid_note_evidence_duration")

    lines = text.splitlines()
    if not lines or lines[0].lstrip("\ufeff").strip() != HEADER:
        raise ValueError("note_evidence_header_invalid")

    events: list[dict] = []
    seen = 0
    for line in lines[1:]:
        if not line.strip():
            continue
        seen += 1
        if seen > MAX_NOTES:
            raise ValueError("note_evidence_note_budget_exceeded")
        parts = line.split(",")
        if len(parts) < 4:
            raise ValueError("note_evidence_event_invalid")
        try:
            start = float(parts[0])
            end = float(parts[1])
            pitch = int(parts[2])
            velocity = int(parts[3])
        except ValueError as exc:
            raise ValueError("note_evidence_event_invalid") from exc
        if (
            not math.isfinite(start)
            or not math.isfinite(end)
            or start < 0
            or end <= start
            or end > duration_seconds
            or pitch < 0
            or pitch > 127
            or velocity < 0
            or velocity > 127
        ):
            raise ValueError("note_evidence_event_invalid")
        bends: list[int] = []
        for raw in parts[4:]:
            try:
                bends.append(int(raw))
            except ValueError as exc:
                raise ValueError("note_evidence_pitch_bend_invalid") from exc
        events.append({
            "start": start,
            "end": end,
            "pitch": pitch,
            "velocity": velocity,
            "pitch_bend": bends,
        })
    if seen == 0:
        raise ValueError("note_evidence_empty")
    return events


def load_basic_pitch_csv(path: Path, duration_seconds: float) -> list[dict]:
    if not path.is_file():
        raise ValueError("note_evidence_file_missing")
    return parse_basic_pitch_csv(path.read_text(encoding="utf-8-sig"), duration_seconds)


def format_basic_pitch_csv(events: list[dict]) -> str:
    """Serialize events in the exact upstream header order (test/helper only)."""
    rows = [HEADER]
    for event in events:
        start = float(event["start"])
        end = float(event["end"])
        pitch = int(event["pitch"])
        velocity = int(event["velocity"])
        bends = "".join(f",{int(b)}" for b in event.get("pitch_bend", []))
        rows.append(f"{start:.6f},{end:.6f},{pitch},{velocity}{bends}")
    return "\n".join(rows) + "\n"
