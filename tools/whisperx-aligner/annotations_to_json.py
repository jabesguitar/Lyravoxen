#!/usr/bin/env python3
"""Convert independent CSV/ELAN annotations and predictions into evaluator JSON."""
import argparse
import csv
import json
import math
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

FIELDS = ("word", "start", "end")
IDENTITY_FIELDS = ("section_id", "occurrence_id", "layer")


def _local_name(tag):
    return tag.rsplit("}", 1)[-1]


def _reject_unsafe_xml_declarations(raw, label):
    """Reject DTD/entity declarations across XML's supported Unicode encodings."""
    candidates = [raw.decode("latin-1").upper()]
    # XML parsers can auto-detect UTF-16/32 from BOMs or the initial byte pattern.
    # Scanning only raw UTF-8 bytes misses declarations encoded with interleaved NULs.
    for encoding in ("utf-8-sig", "utf-16", "utf-16-le", "utf-16-be",
                     "utf-32", "utf-32-le", "utf-32-be"):
        try:
            candidates.append(raw.decode(encoding, errors="ignore").upper())
        except (LookupError, UnicodeError):
            continue
    if any("<!DOCTYPE" in value or "<!ENTITY" in value for value in candidates):
        raise ValueError(f"{label} EAF: DTD/entity declarations are not supported")


def read_eaf_words(path, label, tier=None):
    """Read word-level alignable annotations from one explicit ELAN EAF tier.

    EAF TIME_VALUE values are milliseconds. Tier names are selectors only: they
    are never guessed to be section, occurrence, or vocal-layer identities.
    """
    raw = path.read_bytes()
    _reject_unsafe_xml_declarations(raw, label)
    try:
        root = ET.fromstring(raw)
    except ET.ParseError as exc:
        raise ValueError(f"{label} EAF: invalid XML document") from exc
    if _local_name(root.tag) != "ANNOTATION_DOCUMENT":
        raise ValueError(f"{label} EAF: root must be ANNOTATION_DOCUMENT")

    time_slots = {}
    for element in root.iter():
        if _local_name(element.tag) != "TIME_SLOT":
            continue
        slot_id = element.attrib.get("TIME_SLOT_ID", "").strip()
        if not slot_id or slot_id in time_slots:
            raise ValueError(f"{label} EAF: missing or duplicate TIME_SLOT_ID")
        raw_time = element.attrib.get("TIME_VALUE")
        if raw_time is None:
            time_slots[slot_id] = None
            continue
        try:
            milliseconds = float(raw_time)
        except (TypeError, ValueError) as exc:
            raise ValueError(f"{label} EAF: TIME_VALUE for {slot_id} must be numeric milliseconds") from exc
        if not math.isfinite(milliseconds) or milliseconds < 0:
            raise ValueError(f"{label} EAF: TIME_VALUE for {slot_id} must be finite and non-negative")
        time_slots[slot_id] = milliseconds / 1000.0

    alignable_tiers = []
    for tier_element in root.iter():
        if _local_name(tier_element.tag) != "TIER":
            continue
        tier_id = tier_element.attrib.get("TIER_ID", "").strip()
        alignable = [
            element for element in tier_element.iter()
            if _local_name(element.tag) == "ALIGNABLE_ANNOTATION"
        ]
        has_reference = any(
            _local_name(element.tag) == "REF_ANNOTATION"
            for element in tier_element.iter()
        )
        if alignable and has_reference:
            raise ValueError(f"{label} EAF tier {tier_id!r}: mixed alignable/reference annotations are unsupported")
        if alignable:
            if not tier_id:
                raise ValueError(f"{label} EAF: alignable tier has no TIER_ID")
            alignable_tiers.append((tier_id, alignable))

    if tier is not None:
        selected = [item for item in alignable_tiers if item[0] == tier]
        if len(selected) != 1:
            available = ", ".join(item[0] for item in alignable_tiers) or "(none)"
            raise ValueError(f"{label} EAF: tier {tier!r} not found as one alignable tier; available: {available}")
    else:
        if len(alignable_tiers) != 1:
            available = ", ".join(item[0] for item in alignable_tiers) or "(none)"
            raise ValueError(f"{label} EAF: select exactly one word tier with --{label}-tier; available: {available}")
        selected = alignable_tiers

    words = []
    selected_tier, annotations = selected[0]
    for index, annotation in enumerate(annotations, start=1):
        start_ref = annotation.attrib.get("TIME_SLOT_REF1", "")
        end_ref = annotation.attrib.get("TIME_SLOT_REF2", "")
        if start_ref not in time_slots or end_ref not in time_slots:
            raise ValueError(f"{label} EAF tier {selected_tier}: annotation {index} references an unknown time slot")
        start, end = time_slots[start_ref], time_slots[end_ref]
        if start is None or end is None:
            raise ValueError(f"{label} EAF tier {selected_tier}: annotation {index} has an unresolved time slot")
        value_element = next(
            (element for element in annotation if _local_name(element.tag) == "ANNOTATION_VALUE"),
            None
        )
        word = "".join(value_element.itertext()).strip() if value_element is not None else ""
        if not word:
            continue
        if not math.isfinite(start) or not math.isfinite(end) or start < 0 or end <= start:
            raise ValueError(f"{label} EAF tier {selected_tier}: annotation {index} has an invalid word interval")
        words.append({"word": word, "start": start, "end": end})

    if not words:
        raise ValueError(f"{label} EAF tier {selected_tier}: no timed word annotations found")
    return sorted(words, key=lambda item: (item["start"], item["end"]))


def read_words(path, label, tier=None):
    if path.suffix.lower() == ".eaf":
        words = read_eaf_words(path, label, tier)
    else:
        if tier is not None:
            raise ValueError(f"{label} tier selection is supported only for ELAN .eaf files")
        words = []
        with path.open("r", encoding="utf-8-sig", newline="") as stream:
            reader = csv.DictReader(stream)
            if reader.fieldnames is None or not set(FIELDS).issubset(reader.fieldnames):
                raise ValueError(f"{label} CSV must contain columns: {', '.join(FIELDS)}")
            for line, row in enumerate(reader, start=2):
                word = (row.get("word") or "").strip()
                try:
                    start, end = float(row.get("start", "")), float(row.get("end", ""))
                except (TypeError, ValueError) as exc:
                    raise ValueError(f"{label} line {line}: start/end must be numeric") from exc
                if not word or not math.isfinite(start) or not math.isfinite(end) or start < 0 or end <= start:
                    raise ValueError(f"{label} line {line}: invalid word interval")
                item = {"word": word, "start": start, "end": end}
                raw_score = (row.get("score") or "").strip()
                if raw_score:
                    try:
                        score = float(raw_score)
                    except ValueError as exc:
                        raise ValueError(f"{label} line {line}: score must be numeric") from exc
                    if not math.isfinite(score) or score < 0 or score > 1:
                        raise ValueError(f"{label} line {line}: score must be between 0 and 1")
                    item["score"] = score
                for field in IDENTITY_FIELDS:
                    value = (row.get(field) or "").strip()
                    if value:
                        item[field] = value
                words.append(item)
    if label == "reference" and not words:
        raise ValueError("reference file must contain at least one word")
    return words


def optional_metric(value, name):
    if value is None:
        return None
    number = float(value)
    if not math.isfinite(number) or number < 0:
        raise ValueError(f"{name} must be finite and non-negative")
    return number


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reference_file", type=Path, help="CSV or ELAN EAF word annotations")
    parser.add_argument("predicted_file", type=Path, help="CSV or ELAN EAF word annotations")
    parser.add_argument("--reference-tier", help="Required when the reference EAF has multiple alignable tiers")
    parser.add_argument("--predicted-tier", help="Required when the predicted EAF has multiple alignable tiers")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--tolerance-ms", type=float, default=150)
    parser.add_argument("--cpu-percent", type=float)
    parser.add_argument("--ram-mb", type=float)
    parser.add_argument("--elapsed-seconds", type=float)
    args = parser.parse_args()
    try:
        if not math.isfinite(args.tolerance_ms) or args.tolerance_ms < 0:
            raise ValueError("tolerance-ms must be finite and non-negative")
        payload = {
            "tolerance_ms": args.tolerance_ms,
            "reference": read_words(args.reference_file, "reference", args.reference_tier),
            "predicted": read_words(args.predicted_file, "predicted", args.predicted_tier),
        }
        metrics = {
            "cpu_percent": optional_metric(args.cpu_percent, "cpu-percent"),
            "ram_mb": optional_metric(args.ram_mb, "ram-mb"),
            "elapsed_seconds": optional_metric(args.elapsed_seconds, "elapsed-seconds"),
        }
        if any(value is not None for value in metrics.values()):
            payload["resources"] = metrics
        output = json.dumps(payload, ensure_ascii=False, indent=2)
        if args.output:
            args.output.write_text(output + "\n", encoding="utf-8")
        print(output)
        return 0
    except (OSError, ValueError, TypeError) as exc:
        print(json.dumps({"status": "invalid_input", "error": str(exc)}, ensure_ascii=False), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
