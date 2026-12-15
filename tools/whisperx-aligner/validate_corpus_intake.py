#!/usr/bin/env python3
"""Fail-closed intake validator for a private PT-BR vocal/instrumental corpus.

Only redacted case IDs, split labels, hashes and aggregate counts are printed.
Audio, lyrics, permissions and annotation contents must remain in private storage.
"""
import argparse
import csv
import hashlib
import json
from datetime import date
import math
import re
import sys
import unicodedata
import wave
from pathlib import Path

HEX_SHA256 = re.compile(r"^[0-9a-f]{64}$")
CSV_FIELDS = ("word", "start", "end", "section_id", "occurrence_id", "layer")
ROLES = {"annotator_a", "annotator_b", "adjudicated"}
MAX_ANNOTATION_BYTES = 4 * 1024 * 1024
MAX_ROWS = 100_000


def fail(message):
    raise ValueError(message)


def unique_json_object(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            fail("manifest contains duplicate JSON members")
        result[key] = value
    return result


def sha256_file(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def resolve_private_file(root, value, label):
    if not isinstance(value, str) or not value.strip():
        fail(f"{label}: path is required")
    candidate = Path(value)
    if candidate.is_absolute() or any(part in ("", ".", "..") for part in value.replace("\\", "/").split("/")):
        fail(f"{label}: path must be a normalized relative path")
    base = root.resolve(strict=True)
    path = (base / candidate).resolve(strict=True)
    try:
        path.relative_to(base)
    except ValueError:
        fail(f"{label}: path escapes corpus root")
    current = base
    for part in candidate.parts:
        current = current / part
        if current.is_symlink():
            fail(f"{label}: symlinks are not permitted")
    if not path.is_file():
        fail(f"{label}: file is missing")
    return path


def verify_asset(root, asset, label):
    if not isinstance(asset, dict):
        fail(f"{label}: asset descriptor must be an object")
    expected = asset.get("sha256")
    if not isinstance(expected, str) or not HEX_SHA256.fullmatch(expected):
        fail(f"{label}: expected SHA-256 is invalid")
    path = resolve_private_file(root, asset.get("path"), label)
    actual = sha256_file(path)
    if actual != expected:
        fail(f"{label}: SHA-256 mismatch")
    return path, actual


def wav_duration(path, label, *, seen_pcm=None):
    try:
        with wave.open(str(path), "rb") as audio:
            frames, rate, channels, width = audio.getnframes(), audio.getframerate(), audio.getnchannels(), audio.getsampwidth()
            if frames <= 0 or rate <= 0 or channels <= 0 or width not in (1, 2, 3, 4):
                fail(f"{label}: WAV PCM metadata is invalid")
            if audio.getcomptype() != "NONE":
                fail(f"{label}: compressed WAV is not accepted")
            # The WAV header can advertise more frames than the file contains.
            pcm = hashlib.sha256()
            remaining = frames
            while remaining:
                count = min(remaining, 1048576 // (channels * width))
                block = audio.readframes(count)
                if len(block) != count * channels * width:
                    fail(f"{label}: truncated PCM data")
                pcm.update(block)
                remaining -= count
            if seen_pcm is not None:
                identity = (rate, channels, width, pcm.digest())
                if identity in seen_pcm:
                    fail(f"{label}: duplicate audio content across corpus assets")
                seen_pcm.add(identity)
            return frames / rate
    except (wave.Error, EOFError) as exc:
        fail(f"{label}: readable PCM WAV required ({exc})")


def validate_annotation(root, descriptor, role, duration, case_id, *, collect_rows=None):
    if not isinstance(descriptor, dict) or descriptor.get("role") != role:
        fail(f"{case_id}: exactly one {role} annotation is required")
    annotator = descriptor.get("annotator_id")
    if not isinstance(annotator, str) or not annotator.strip():
        fail(f"{case_id}: {role} annotator_id is required")
    path, digest = verify_asset(root, descriptor, f"{case_id} {role}")
    if path.stat().st_size > MAX_ANNOTATION_BYTES:
        fail(f"{case_id}: {role} annotation exceeds size limit")
    try:
        with path.open("r", encoding="utf-8-sig", newline="") as stream:
            reader = csv.reader(stream, strict=True)
            header = next(reader, None)
            if header is None or len(header) != len(CSV_FIELDS) or len(set(header)) != len(header) or tuple(header) != CSV_FIELDS:
                fail(f"{case_id}: {role} CSV header must exactly match {', '.join(CSV_FIELDS)} with no duplicates")
            count = 0
            previous_start = -1.0
            occurrence_sections = {}
            for values in reader:
                count += 1
                if count > MAX_ROWS:
                    fail(f"{case_id}: {role} annotation exceeds row limit")
                if len(values) != len(CSV_FIELDS):
                    fail(f"{case_id}: {role} row {count} has an invalid column count")
                row = dict(zip(CSV_FIELDS, values))
                if any(not isinstance(row.get(field), str) or not row[field].strip() for field in CSV_FIELDS):
                    fail(f"{case_id}: {role} row {count} has missing lexical/identity fields")
                try:
                    start, end = float(row["start"]), float(row["end"])
                except (TypeError, ValueError):
                    fail(f"{case_id}: {role} row {count} has invalid timestamps")
                if not math.isfinite(start) or not math.isfinite(end) or start < 0 or end <= start or end > duration + 0.05:
                    fail(f"{case_id}: {role} row {count} has an out-of-range interval")
                if start < previous_start:
                    fail(f"{case_id}: {role} timestamps are not monotonic")
                previous_start = start
                # Match the identifiers used by annotations_to_json.read_words.
                occurrence = row["occurrence_id"].strip()
                section = row["section_id"].strip()
                prior = occurrence_sections.setdefault(occurrence, section)
                if prior != section:
                    fail(f"{case_id}: {role} occurrence maps to multiple sections")
                if collect_rows is not None:
                    collect_rows.append(row)
            if count < 2:
                fail(f"{case_id}: {role} requires at least two word/event rows")
    except (UnicodeDecodeError, csv.Error) as exc:
        fail(f"{case_id}: {role} CSV is unreadable ({exc})")
    return {"role": role, "annotator_id": annotator, "sha256": digest, "rows": count}


def validate_manifest(manifest_path, *, agreement_tolerance_ms=None, require_song_identities=False,
                      require_gate6_evidence=False):
    """Return only the redacted report, never the underlying private manifest."""
    _, report = load_validated_intake(manifest_path, agreement_tolerance_ms=agreement_tolerance_ms,
                                      require_song_identities=require_song_identities,
                                      require_gate6_evidence=require_gate6_evidence)
    return report


def load_validated_intake(manifest_path, *, agreement_tolerance_ms=None, require_song_identities=False,
                          require_gate6_evidence=False):
    """Read once and return the private manifest and report after all cases pass."""
    manifest_path = Path(manifest_path).resolve(strict=True)
    root = manifest_path.parent
    try:
        manifest = json.loads(manifest_path.read_text(encoding="utf-8"), object_pairs_hook=unique_json_object)
    except (UnicodeDecodeError, json.JSONDecodeError) as exc:
        fail(f"manifest is not valid UTF-8 JSON ({exc})")
    if (not isinstance(manifest, dict) or type(manifest.get("schema_version")) is not int
            or manifest["schema_version"] not in (1, 2)):
        fail("manifest schema_version 1 or 2 is required")
    schema_version = manifest["schema_version"]
    if require_gate6_evidence and schema_version != 2:
        fail("gate 6 preparation requires manifest schema_version 2")
    check_evidence = schema_version == 2
    if check_evidence and manifest.get("language_tag") != "pt-BR":
        fail("schema_version 2 language_tag must be pt-BR")
    cases = manifest.get("cases")
    if not isinstance(cases, list) or len(cases) < 3:
        fail("at least three distinct cases are required")
    check_songs = check_evidence or require_song_identities or any(
        isinstance(case, dict) and ("song_identity" in case or "arrangement_identity" in case)
        for case in cases
    )
    song_splits = {}
    seen_pcm = set()
    ids, recording_ids, all_hashes, splits = set(), set(), set(), set()
    summaries = []
    for case in cases:
        if not isinstance(case, dict):
            fail("case entries must be objects")
        case_id = case.get("case_id")
        if not isinstance(case_id, str) or not re.fullmatch(r"[A-Za-z0-9_-]{1,80}", case_id) or case_id in ids:
            fail("case_id must be unique and use ASCII letters, digits, '_' or '-'")
        ids.add(case_id)
        split = case.get("split")
        if split not in ("train", "dev", "holdout"):
            fail(f"{case_id}: split must be train, dev or holdout")
        splits.add(split)
        if check_songs:
            for field in ("song_identity", "arrangement_identity"):
                if not isinstance(case.get(field), str) or not case[field].strip():
                    fail(f"{field} is required for every recording")
            # Every take of the same song stays together, even across arrangements.
            song = unicodedata.normalize("NFC", case["song_identity"].strip()).casefold()
            if song_splits.setdefault(song, split) != split:
                fail("song_identity occurs across multiple splits")
        rights = case.get("rights")
        if not isinstance(rights, dict) or any(not isinstance(rights.get(key), str) or not rights[key].strip()
            for key in ("permission_reference", "scope", "expires_on")):
            fail(f"{case_id}: rights permission_reference, scope and expires_on are required")
        try:
            permission_expiry = date.fromisoformat(rights["expires_on"])
        except (TypeError, ValueError):
            fail(f"{case_id}: rights.expires_on must be an ISO date (YYYY-MM-DD)")
        if permission_expiry < date.today():
            fail(f"{case_id}: permission reference is expired")
        if check_evidence:
            # Bind private evidence bytes, not the legal validity of those documents.
            if not isinstance(case.get("consent_reference"), str) or not case["consent_reference"].strip():
                fail(f"{case_id}: consent_reference is required")
            for field in ("rights_evidence", "consent_evidence"):
                label = f"{case_id} {field}"
                try:
                    evidence_path, _ = verify_asset(root, case.get(field), label)
                    if evidence_path.stat().st_size == 0:
                        fail(f"{label}: document is empty")
                except OSError:
                    fail(f"{label}: document is unavailable")
        recording_id = case.get("recording_id")
        if not isinstance(recording_id, str) or not recording_id.strip() or recording_id in recording_ids:
            fail(f"{case_id}: recording_id is missing or duplicated")
        recording_ids.add(recording_id)
        assets = {}
        for field in ("vocal_audio", "instrumental_audio", "lyrics"):
            path, digest = verify_asset(root, case.get(field), f"{case_id} {field}")
            assets[field] = digest
            if field.endswith("audio"):
                if digest in all_hashes:
                    fail(f"{case_id}: duplicate audio content across corpus assets")
                all_hashes.add(digest)
        lyrics_path = resolve_private_file(root, case["lyrics"]["path"], f"{case_id} lyrics")
        try:
            lyrics_text = lyrics_path.read_text(encoding="utf-8")
        except UnicodeDecodeError:
            fail(f"{case_id}: lyrics must be valid UTF-8")
        if not lyrics_text.strip() or "\x00" in lyrics_text:
            fail(f"{case_id}: lyrics must be non-empty UTF-8 text without NUL bytes")
        vocal_path = resolve_private_file(root, case["vocal_audio"]["path"], f"{case_id} vocal_audio")
        instrumental_path = resolve_private_file(root, case["instrumental_audio"]["path"], f"{case_id} instrumental_audio")
        vocal_duration = wav_duration(vocal_path, f"{case_id} vocal_audio", seen_pcm=seen_pcm)
        instrumental_duration = wav_duration(instrumental_path, f"{case_id} instrumental_audio", seen_pcm=seen_pcm)
        annotations = case.get("annotations")
        if not isinstance(annotations, list) or len(annotations) != 3:
            fail(f"{case_id}: exactly two independent annotations and one adjudication are required")
        by_role = {item.get("role"): item for item in annotations if isinstance(item, dict)}
        if set(by_role) != ROLES or len(by_role) != 3:
            fail(f"{case_id}: annotation roles must be annotator_a, annotator_b and adjudicated")
        # Collect only the two original annotations, from the same validated CSV pass.
        originals = {"annotator_a": [], "annotator_b": []} if agreement_tolerance_ms is not None else {}
        checked = [validate_annotation(root, by_role[role], role, vocal_duration, case_id,
                                       collect_rows=originals.get(role))
                   for role in ("annotator_a", "annotator_b", "adjudicated")]
        annotators = [item["annotator_id"].strip().casefold() for item in checked]
        if len(set(annotators)) != 3:
            fail(f"{case_id}: independent annotators and adjudicator must be distinct")
        case_annotation_hashes = [item["sha256"] for item in checked]
        if len(set(case_annotation_hashes)) != 3:
            fail(f"{case_id}: annotation content must be independent and unique")
        summary = {
            "case_id": case_id, "recording_id": recording_id, "split": split,
            "vocal_sha256": assets["vocal_audio"], "instrumental_sha256": assets["instrumental_audio"],
            "lyrics_sha256": assets["lyrics"], "vocal_duration_seconds": round(vocal_duration, 3),
            "instrumental_duration_seconds": round(instrumental_duration, 3),
            "annotation_rows": {item["role"]: item["rows"] for item in checked}
        }
        if originals:
            from evaluate_alignment import annotator_agreement

            summary["agreement"] = annotator_agreement(
                originals["annotator_a"], originals["annotator_b"], agreement_tolerance_ms)
            summary["agreement"]["source_sha256"] = {
                item["role"]: item["sha256"] for item in checked if item["role"] in originals
            }
        summaries.append(summary)
    if splits != {"train", "dev", "holdout"}:
        fail("train, dev and holdout splits must all be present")
    report = {
        "status": "intake_validated",
        "schema_version": schema_version,
        "case_count": len(summaries),
        "holdout_case_ids": [item["case_id"] for item in summaries if item["split"] == "holdout"],
        "cases": summaries,
        "note": "Intake integrity only; not acoustic alignment evidence, calibration approval or production trust."
    }
    if check_evidence:
        report["rights_consent_bindings_checked"] = True
    if check_songs:
        report["songs_by_split"] = {
            split: sum(value == split for value in song_splits.values())
            for split in ("train", "dev", "holdout")
        }
    return manifest, report


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--manifest", required=True, help="Private corpus intake JSON manifest")
    parser.add_argument("--require-song-identities", action="store_true",
                        help="Require song and arrangement identities and separate splits by song")
    parser.add_argument("--require-gate6-evidence", action="store_true",
                        help="Require schema 2, pt-BR and hashed rights/consent documents for gate 6 preparation")
    parser.add_argument("--agreement-tolerance-ms", type=float,
                        help="Compare independent A/B annotations with this boundary tolerance in ms")
    parser.add_argument("--output", help="Optional new redacted JSON report path (must not exist)")
    args = parser.parse_args(argv)
    try:
        report = validate_manifest(args.manifest, agreement_tolerance_ms=args.agreement_tolerance_ms,
                                   require_song_identities=args.require_song_identities,
                                   require_gate6_evidence=args.require_gate6_evidence)
        rendered = json.dumps(report, ensure_ascii=False, indent=2) + "\n"
        if args.output:
            output = Path(args.output)
            output.parent.mkdir(parents=True, exist_ok=True)
            # Exclusive creation prevents accidental replacement of private
            # inputs or an earlier report, including existing symlink aliases.
            with output.open("x", encoding="utf-8") as stream:
                stream.write(rendered)
        print(rendered, end="")
        return 0
    except (OSError, ValueError, TypeError) as exc:
        print(f"CORPUS INTAKE REJECTED: {exc}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
