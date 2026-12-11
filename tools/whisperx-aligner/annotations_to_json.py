#!/usr/bin/env python3
"""Convert independently annotated reference/prediction CSV files into evaluator JSON."""
import argparse
import csv
import json
import math
import sys
from pathlib import Path

FIELDS = ("word", "start", "end")
IDENTITY_FIELDS = ("section_id", "occurrence_id", "layer")


def read_words(path, label, require_identities=False):
    words = []
    with path.open("r", encoding="utf-8-sig", newline="") as stream:
        reader = csv.DictReader(stream)
        if reader.fieldnames is None or not set(FIELDS).issubset(reader.fieldnames):
            raise ValueError(f"{label} CSV must contain columns: {', '.join(FIELDS)}")
        if require_identities:
            missing_headers = [field for field in IDENTITY_FIELDS if field not in reader.fieldnames]
            if missing_headers:
                raise ValueError(f"{label} CSV is missing required identity columns: {', '.join(missing_headers)}")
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
                if require_identities and not value:
                    raise ValueError(f"{label} line {line}: missing required identity field {field}")
                if value:
                    item[field] = value
            words.append(item)
    if label == "reference" and not words:
        raise ValueError("reference CSV must contain at least one word")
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
    parser.add_argument("reference_csv", type=Path)
    parser.add_argument("predicted_csv", type=Path)
    parser.add_argument("--output", type=Path)
    parser.add_argument("--require-identities", action="store_true",
                        help="Require section_id, occurrence_id and layer on every CSV row.")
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
            "reference": read_words(args.reference_csv, "reference", args.require_identities),
            "predicted": read_words(args.predicted_csv, "predicted", args.require_identities),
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
