#!/usr/bin/env python3
"""Convert independent CSV/ELAN annotations and predictions into evaluator JSON."""
import argparse
import csv
import json
import math
import re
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


REVIEW_HASHES = ("audio_sha256", "lyrics_sha256", "adjudicated_sha256", "predicted_sha256")


def check_comparisons(comparisons, group):
    remaining = set(group) - {1}
    if not isinstance(comparisons, list) or len(comparisons) != len(remaining):
        raise ValueError("missing intake comparisons")
    for item in comparisons:
        if not isinstance(item, dict) or any(type(item.get(field)) is not int for field in (
                "baseline_run", "comparison_run", "reference_words", "comparison_words")):
            raise ValueError("invalid intake comparison")
        number = item["comparison_run"]
        if (item["baseline_run"] != 1 or number not in remaining
                or item["reference_words"] != group[1]["word_count"]
                or item["comparison_words"] != group[number]["word_count"]):
            raise ValueError("comparison does not match intake runs")
        remaining.remove(number)


def checked_runs(summary):
    """Check internal consistency of an intake export before selecting one run."""
    count, runs = summary.get("case_count"), summary.get("runs_per_case")
    results, repeats = summary.get("results"), summary.get("repeatability")
    if (type(count) is not int or count < 3 or type(runs) is not int or not 2 <= runs <= 5
            or not isinstance(results, list) or len(results) != count * runs
            or not isinstance(repeats, list) or len(repeats) != count):
        raise ValueError("incomplete intake batch")

    cases = {}
    for row in results:
        if not isinstance(row, dict) or row.get("status") != "ok":
            raise ValueError("successful intake runs required")
        key, number = row.get("case_id"), row.get("run")
        if not isinstance(key, str) or not re.fullmatch(r"[A-Za-z0-9_-]{1,64}", key):
            raise ValueError("invalid intake case ID")
        group = cases.setdefault(key, {})
        if type(number) is not int or not 1 <= number <= runs or number in group:
            raise ValueError("invalid or duplicate intake run")
        if type(row.get("word_count")) is not int or row["word_count"] < 2:
            raise ValueError("invalid intake word count")
        if row.get("split") not in ("train", "dev", "holdout"):
            raise ValueError("invalid intake split")
        for field in REVIEW_HASHES:
            if not isinstance(row.get(field), str) or not re.fullmatch(r"[0-9a-f]{64}", row[field]):
                raise ValueError(f"batch result requires {field}")
        group[number] = row

    if len(cases) != count or len({key.casefold() for key in cases}) != count:
        raise ValueError("inconsistent intake case count")
    # Each case has at most 'runs' distinct indices. The total guarantees all are present.
    if len({group[1]["audio_sha256"] for group in cases.values()}) != count:
        raise ValueError("audio reused across intake cases")
    if {group[1].get("split") for group in cases.values()} != {"train", "dev", "holdout"}:
        raise ValueError("all intake splits required")
    seen = set()
    for repeat in repeats:
        if not isinstance(repeat, dict) or repeat.get("status") != "compared":
            raise ValueError("intake comparison required")
        key = repeat.get("case_id")
        if not isinstance(key, str) or key not in cases or key in seen:
            raise ValueError("unexpected or duplicate case comparison")
        seen.add(key)
        group = cases[key]
        check_comparisons(repeat.get("comparisons"), group)
        for row in group.values():
            if (row.get("split") != repeat.get("split")
                    or row["adjudicated_sha256"] != repeat.get("adjudicated_sha256")
                    or row["audio_sha256"] != group[1]["audio_sha256"]
                    or row["lyrics_sha256"] != group[1]["lyrics_sha256"]):
                raise ValueError("inconsistent intake sources or split across runs")
    return cases


def check_review(summary_path, case_id, run, reference_path, reviewed):
    """Allow human identity labels while retaining the exact intake run's evidence."""
    from validate_corpus_intake import resolve_private_file, sha256_file

    if not case_id or not re.fullmatch(r"[A-Za-z0-9_-]{1,64}", case_id) or type(run) is not int or run < 1:
        raise ValueError("batch review requires a case ID and positive run number")
    summary = json.loads(summary_path.read_text(encoding="utf-8"))
    if not isinstance(summary, dict) or summary.get("status") != "completed":
        raise ValueError("completed batch summary required")
    result = checked_runs(summary).get(case_id, {}).get(run)
    if result is None:
        raise ValueError("expected exactly one successful case and run")
    if sha256_file(reference_path) != result["adjudicated_sha256"]:
        raise ValueError("reference differs from the adjudicated intake file")
    path = resolve_private_file(summary_path.resolve().parent,
                                f"{case_id}/run_{run:02d}/predicted_words.csv", "original prediction")
    if sha256_file(path) != result["predicted_sha256"]:
        raise ValueError("original prediction changed after batch export")
    original = read_words(path, "predicted")
    if not original or len(original) != result.get("word_count") or len(reviewed) != len(original):
        raise ValueError("review changed prediction length")
    for row, (raw, annotated) in enumerate(zip(original, reviewed), 1):
        if any(not annotated.get(field) for field in IDENTITY_FIELDS):
            raise ValueError(f"prediction row {row} needs all identity fields")
        if any(raw.get(field) != annotated.get(field) for field in (*FIELDS, "score")):
            raise ValueError(f"prediction row {row} changed during identity review")
    return {key: result[key] for key in ("case_id", "run", "split", *REVIEW_HASHES)}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("reference_file", type=Path, help="CSV or ELAN EAF word annotations")
    parser.add_argument("predicted_file", type=Path, help="CSV or ELAN EAF word annotations")
    parser.add_argument("--reference-tier", help="Required when the reference EAF has multiple alignable tiers")
    parser.add_argument("--predicted-tier", help="Required when the predicted EAF has multiple alignable tiers")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--batch-summary", type=Path, help="Bind the reviewed CSV to an intake batch")
    parser.add_argument("--case-id")
    parser.add_argument("--run", type=int)
    parser.add_argument("--tolerance-ms", type=float, default=150)
    parser.add_argument("--cpu-percent", type=float)
    parser.add_argument("--ram-mb", type=float)
    parser.add_argument("--elapsed-seconds", type=float)
    args = parser.parse_args(argv)
    try:
        if not math.isfinite(args.tolerance_ms) or args.tolerance_ms < 0:
            raise ValueError("tolerance-ms must be finite and non-negative")
        payload = {
            "tolerance_ms": args.tolerance_ms,
            "reference": read_words(args.reference_file, "reference", args.reference_tier),
            "predicted": read_words(args.predicted_file, "predicted", args.predicted_tier),
        }
        if args.batch_summary is not None:
            payload["source"] = check_review(args.batch_summary, args.case_id, args.run,
                                             args.reference_file, payload["predicted"])
        elif args.case_id is not None or args.run is not None:
            raise ValueError("--case-id and --run require --batch-summary")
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
