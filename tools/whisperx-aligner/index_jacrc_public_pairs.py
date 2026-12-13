#!/usr/bin/env python3
"""Index public JaCRC vocal/jinghu metadata and optionally verify extracted PCM files.

This is corpus intake only. It does not run the Lyravoxen acoustic aligner or
promote this Chinese Jingju corpus to the PT-BR milestone.
"""
import argparse
import csv
import hashlib
import json
import math
import sys
import wave
from pathlib import Path, PurePosixPath

REQUIRED_FIELDS = (
    "file name", "source", "role type", "shengqiang", "banshi", "work", "artist",
    "level", "accompaniment", "date", "recording setting", "related score", "note",
    "TextGrid", "phrase", "phrase_ZH", "syllable", "phoneme", "lyrics",
)
NEW_RECORDING_SOURCES = {
    "DX", "London", "MTG", "NACTA", "NLGX", "QM", "Renmin", "SZ", "UPF", "USTB", "YC"
}


def fail(message):
    raise ValueError(message)


def safe_vocal_filename(value, line):
    name = (value or "").strip()
    if not name or "\\" in name or "/" in name or PurePosixPath(name).name != name:
        fail(f"metadata line {line}: unsafe vocal filename")
    if Path(name).suffix.casefold() != ".wav":
        fail(f"metadata line {line}: accompanied vocal must be a WAV filename")
    return name


def resolve_inside(root, relative, label):
    base = Path(root).resolve(strict=True)
    relative_path = Path(relative)
    if relative_path.is_absolute() or any(part in ("", ".", "..") for part in relative_path.parts):
        fail(f"{label}: invalid relative path")
    candidate = base / relative_path
    try:
        resolved = candidate.resolve(strict=True)
    except FileNotFoundError:
        fail(f"{label}: file is missing")
    try:
        resolved.relative_to(base)
    except ValueError:
        fail(f"{label}: path escapes dataset root")
    current = base
    for part in relative_path.parts:
        current = current / part
        if current.is_symlink():
            fail(f"{label}: symlinks are not permitted")
    if not resolved.is_file():
        fail(f"{label}: file is missing")
    return resolved


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def wav_info(path, label):
    try:
        with wave.open(str(path), "rb") as audio:
            frames, rate = audio.getnframes(), audio.getframerate()
            channels, width = audio.getnchannels(), audio.getsampwidth()
            if frames <= 0 or rate <= 0 or channels <= 0 or width not in (1, 2, 3, 4):
                fail(f"{label}: invalid PCM WAV metadata")
            if audio.getcomptype() != "NONE":
                fail(f"{label}: compressed WAV is not accepted")
            duration = frames / rate
            if not math.isfinite(duration) or duration <= 0:
                fail(f"{label}: invalid WAV duration")
            return {
                "sha256": sha256_file(path), "sample_rate_hz": rate,
                "channels": channels, "sample_width_bytes": width,
                "frames": frames, "duration_seconds": round(duration, 6),
            }
    except (wave.Error, EOFError) as exc:
        fail(f"{label}: unreadable PCM WAV ({exc})")


def build_index(metadata_path, dataset_root=None):
    metadata_path = Path(metadata_path).resolve(strict=True)
    pairs, seen = [], set()
    excluded_commercial = 0
    with metadata_path.open("r", encoding="utf-8-sig", newline="") as stream:
        reader = csv.DictReader(stream, delimiter=";", strict=True)
        headers = reader.fieldnames or []
        if len(headers) != len(set(headers)):
            fail("JaCRC metadata contains duplicate columns")
        missing = [field for field in REQUIRED_FIELDS if field not in headers]
        if missing:
            fail("JaCRC metadata missing columns: " + ", ".join(missing))
        row_count = 0
        for line, row in enumerate(reader, start=2):
            row_count += 1
            if row_count > 10_000:
                fail("JaCRC metadata exceeds the row limit")
            if (row.get("accompaniment") or "").strip().casefold() != "yes":
                continue
            source = (row.get("source") or "").strip()
            if source.casefold() == "commercial":
                excluded_commercial += 1
                continue
            vocal_name = safe_vocal_filename(row.get("file name"), line)
            if vocal_name.casefold() in seen:
                fail(f"metadata line {line}: duplicate accompanied vocal filename")
            seen.add(vocal_name.casefold())

            # JaCRC README defines "-jh" as the jinghu accompaniment filename suffix.
            companion_name = f"{Path(vocal_name).stem}-jh.wav"
            if source == "SVAD":
                rights_status = "source_specific_license_review_required"
            elif source in NEW_RECORDING_SOURCES:
                rights_status = "CC_BY_4_0_newly_created_recording"
            else:
                rights_status = "unrecognized_source_license_review_required"

            pair = {
                "pair_id": Path(vocal_name).stem,
                "vocal_file": f"JaCRC-recordings/{vocal_name}",
                "accompaniment_file": (
                    "JaCRC-recordings/JaCRC-accompaniment-recordings/" + companion_name
                ),
                "accompaniment_type": "live_jinghu_recording",
                "source": source,
                "rights_status": rights_status,
                "language_scope": "Chinese Jingju; not PT-BR",
                "annotations": {
                    "textgrid_phases": [
                        item.strip() for item in (row.get("TextGrid") or "").split(",")
                        if item.strip()
                    ],
                    "phrase_pinyin": (row.get("phrase") or "").strip().casefold() == "yes",
                    "phrase_chinese": (row.get("phrase_ZH") or "").strip().casefold() == "yes",
                    "syllable": (row.get("syllable") or "").strip().casefold() == "yes",
                    "phoneme": (row.get("phoneme") or "").strip().casefold() == "yes",
                    "lyrics_csv_level": (row.get("lyrics") or "").strip(),
                },
                "alignment_note": (
                    "The singer performed with live jinghu in a different room; "
                    "do not assume sample-clock identity or zero offset."
                ),
                "gate_6_eligible": False,
                "gate_6_exclusion": (
                    "Not PT-BR; supplied annotations do not equal two blind independent "
                    "annotations plus a separate adjudication."
                ),
            }
            if dataset_root is not None:
                vocal_path = resolve_inside(dataset_root, pair["vocal_file"], f"{pair['pair_id']} vocal")
                accompaniment_path = resolve_inside(
                    dataset_root, pair["accompaniment_file"], f"{pair['pair_id']} accompaniment"
                )
                pair["vocal_audio"] = wav_info(vocal_path, f"{pair['pair_id']} vocal")
                pair["accompaniment_audio"] = wav_info(
                    accompaniment_path, f"{pair['pair_id']} accompaniment"
                )
                pair["duration_delta_seconds"] = round(
                    abs(pair["vocal_audio"]["duration_seconds"] -
                        pair["accompaniment_audio"]["duration_seconds"]), 6
                )
                pair["sample_rate_match"] = (
                    pair["vocal_audio"]["sample_rate_hz"] ==
                    pair["accompaniment_audio"]["sample_rate_hz"]
                )
            pairs.append(pair)

    if not pairs:
        fail("JaCRC metadata contains no accessible rows marked accompaniment=yes")
    licensed_count = sum(
        item["rights_status"] == "CC_BY_4_0_newly_created_recording" for item in pairs
    )
    return {
        "schema_version": 1,
        "dataset": "Jingju a Cappella Recordings Collection (JaCRC)",
        "dataset_record": "https://zenodo.org/records/6536490",
        "status": "audio_files_verified" if dataset_root is not None
                  else "metadata_indexed_audio_not_verified",
        "metadata_rows": row_count,
        "paired_recording_count": len(pairs),
        "newly_created_cc_by_4_0_pair_count": licensed_count,
        "source_license_review_pair_count": len(pairs) - licensed_count,
        "excluded_commercial_metadata_rows": excluded_commercial,
        "audio_files_verified": dataset_root is not None,
        "acoustic_alignment_executed": False,
        "pairs": pairs,
        "limitations": [
            "The corpus is Chinese Jingju, not Brazilian Portuguese.",
            "The accompaniment is live jinghu, not a full-band playback instrumental stem.",
            "The accompaniment was recorded in a different room; offset/drift must be measured.",
            "The supplied annotations are not two blind independent annotations plus adjudication.",
            "This index is intake verification only, not acoustic alignment evidence or gate 6/9 approval.",
        ],
    }


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--metadata", required=True, help="JaCRC-recordings-info.csv")
    parser.add_argument("--dataset-root", type=Path,
                        help="Optional extracted dataset root; verifies both WAVs and SHA-256")
    parser.add_argument("--output", type=Path, help="Optional JSON index output path")
    args = parser.parse_args(argv)
    try:
        report = build_index(args.metadata, args.dataset_root)
        rendered = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
        if args.output:
            args.output.parent.mkdir(parents=True, exist_ok=True)
            args.output.write_text(rendered, encoding="utf-8")
        print(rendered, end="")
        return 0
    except (OSError, ValueError, TypeError, csv.Error) as exc:
        print(f"JACRC INDEX REJECTED: {exc}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
