#!/usr/bin/env python3
"""Evaluate private JSON or measure reviewed CSVs directly against an intake run.

Optional identity fields on each word: section_id, occurrence_id, layer.
When present, words are matched only inside the same identity group. This prevents
identical repeated choruses or backing-vocal layers from being cross-matched.
All timestamps are seconds. This tool does not process or upload audio.
"""
import argparse
import csv
import json
import math
import statistics
import sys
import unicodedata
from collections import Counter, defaultdict
from pathlib import Path

IDENTITY_FIELDS = ("section_id", "occurrence_id", "layer")


def norm(value):
    value = unicodedata.normalize("NFKD", str(value).casefold())
    return "".join(ch for ch in value if not unicodedata.combining(ch) and ch.isalnum())


def valid(items, label):
    if not isinstance(items, list):
        raise ValueError(f"{label} must be an array")
    result = []
    for index, item in enumerate(items):
        if not isinstance(item, dict):
            raise ValueError(f"{label}[{index}] must be an object")
        raw_word = item.get("word")
        if not isinstance(raw_word, str):
            raise ValueError(f"{label}[{index}].word must be a string")
        word = raw_word.strip()
        try:
            start, end = float(item.get("start")), float(item.get("end"))
        except (TypeError, ValueError) as exc:
            raise ValueError(f"{label}[{index}] has non-numeric timing") from exc
        if not word or not math.isfinite(start) or not math.isfinite(end):
            raise ValueError(f"{label}[{index}] has invalid word/timing")
        if start < 0 or end <= start:
            raise ValueError(f"{label}[{index}] has invalid interval")
        score = None
        if item.get("score") is not None:
            try:
                score = float(item["score"])
            except (TypeError, ValueError) as exc:
                raise ValueError(f"{label}[{index}].score must be numeric") from exc
            if not math.isfinite(score) or score < 0 or score > 1:
                raise ValueError(f"{label}[{index}].score must be finite and between 0 and 1")
        identity = {}
        for field in IDENTITY_FIELDS:
            value = item.get(field)
            if value is not None and (not isinstance(value, str) or not value.strip()):
                raise ValueError(f"{label}[{index}].{field} must be a non-empty string when provided")
            identity[field] = value.strip() if isinstance(value, str) else ""
        result.append({
            "word": word, "norm": norm(word), "start": start, "end": end,
            "score": score, **identity
        })
    return result


def identity_key(item):
    return tuple(item[field] for field in IDENTITY_FIELDS)


def lcs_pairs(ref, pred):
    n, m = len(ref), len(pred)
    dp = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            dp[i][j] = (
                1 + dp[i + 1][j + 1] if ref[i]["norm"] and ref[i]["norm"] == pred[j]["norm"]
                else max(dp[i + 1][j], dp[i][j + 1])
            )
    pairs, i, j = [], 0, 0
    while i < n and j < m:
        if ref[i]["norm"] and ref[i]["norm"] == pred[j]["norm"]:
            pairs.append((i, j))
            i += 1
            j += 1
        elif dp[i + 1][j] >= dp[i][j + 1]:
            i += 1
        else:
            j += 1
    return pairs


def grouped_pairs(ref, pred):
    ref_groups, pred_groups = defaultdict(list), defaultdict(list)
    for index, item in enumerate(ref):
        ref_groups[identity_key(item)].append((index, item))
    for index, item in enumerate(pred):
        pred_groups[identity_key(item)].append((index, item))
    pairs, groups = [], []
    ordered_keys = list(ref_groups)
    ordered_keys.extend(key for key in pred_groups if key not in ref_groups)
    for key in ordered_keys:
        ref_items = ref_groups.get(key, [])
        pred_items = pred_groups.get(key, [])
        local = lcs_pairs([x[1] for x in ref_items], [x[1] for x in pred_items])
        group_pairs = [(ref_items[i][0], pred_items[j][0]) for i, j in local]
        pairs.extend(group_pairs)
        groups.append({
            "identity": dict(zip(IDENTITY_FIELDS, key)),
            "reference_words": len(ref_items),
            "predicted_words": len(pred_items),
            "matched_words": len(group_pairs),
            "omitted_reference_words": len(ref_items) - len(group_pairs),
            "unmatched_predicted_words": len(pred_items) - len(group_pairs)
        })
    return sorted(pairs), groups


def percentile(values, p):
    if not values:
        return None
    values = sorted(values)
    idx = (len(values) - 1) * p
    lo, hi = math.floor(idx), math.ceil(idx)
    return values[lo] if lo == hi else values[lo] + (values[hi] - values[lo]) * (idx - lo)


def summarize(values):
    return {
        "median_absolute_error_ms": round(statistics.median(values), 2) if values else None,
        "p95_absolute_error_ms": round(percentile(values, .95), 2) if values else None,
        "max_absolute_error_ms": round(max(values), 2) if values else None
    }


def within_tolerance(error_ms, tolerance_ms):
    # Equal decimal timestamps can differ by a few binary rounding units after subtraction.
    return error_ms <= tolerance_ms + 1e-9


def check_comparison_size(a, b):
    counts_a = Counter(map(identity_key, a))
    counts_b = Counter(map(identity_key, b))
    # Intake allows long recordings. Bound total LCS work before allocating any matrix.
    keys = counts_a.keys() | counts_b.keys()
    if sum((counts_a[key] + 1) * (counts_b[key] + 1) for key in keys) > 2_000_000:
        raise ValueError("comparison exceeds the LCS cell limit")


def annotator_agreement(rows_a, rows_b, tolerance_ms):
    """Compare two independent labels. Return only counts and aggregate errors."""
    if not math.isfinite(tolerance_ms) or tolerance_ms < 0:
        raise ValueError("agreement tolerance must be finite and non-negative")
    a = valid(rows_a, "annotator_a")
    b = valid(rows_b, "annotator_b")
    check_comparison_size(a, b)

    def index_words(items):
        first_rows, words = {}, Counter()
        for row, item in enumerate(items, 1):
            key = identity_key(item)
            first_rows.setdefault(key, row)
            if item["norm"]:
                words[key, item["norm"]] += 1
        return first_rows, words

    first_a, words_a = index_words(a)
    first_b, words_b = index_words(b)
    # A missing repetition can change which word LCS pairs with a timestamp.
    ambiguous = {
        key for (key, word), count in (words_a | words_b).items()
        if count > 1 and words_a[key, word] != words_b[key, word]
    }

    pairs, groups = grouped_pairs(a, b)
    errors = []
    by_identity = defaultdict(list)
    for i, j in pairs:
        delta = tuple(abs(a[i][edge] - b[j][edge]) * 1000 for edge in ("start", "end"))
        errors.append(delta)
        by_identity[identity_key(a[i])].append(delta)

    def metrics(left, right, differences):
        n = len(differences)
        inside = sum(within_tolerance(max(delta), tolerance_ms) for delta in differences)
        return {
            "words_a": left, "words_b": right, "matched_words": n,
            "coverage_a": round(n / left, 4) if left else None,
            "coverage_b": round(n / right, 4) if right else None,
            "both_boundaries_within_tolerance": inside,
            "within_tolerance_fraction": round(inside / n, 4) if n else None,
            "requires_manual_review": inside != left or inside != right,
            "start": summarize([x for x, _ in differences]),
            "end": summarize([y for _, y in differences])
        }

    # Row numbers locate a group in the private CSVs without exposing its labels.
    summaries = []
    for index, group in enumerate(groups, 1):
        key = identity_key(group["identity"])
        summaries.append({
            "group": index,
            "first_row_a": first_a.get(key), "first_row_b": first_b.get(key),
            "ambiguous_repetition": key in ambiguous,
            **metrics(group["reference_words"], group["predicted_words"], by_identity[key])
        })
    return {
        "tolerance_ms": tolerance_ms,
        **metrics(len(a), len(b), errors),
        "groups": summaries
    }


def summarize_scores(values, total_count=None):
    """Diagnostic CTC score distribution; values are not calibrated confidence probabilities."""
    scores = [float(value) for value in values if value is not None]
    return {
        "available_count": len(scores),
        "missing_count": max(0, total_count - len(scores)) if total_count is not None else None,
        "median": round(statistics.median(scores), 4) if scores else None,
        "p05": round(percentile(scores, .05), 4) if scores else None,
        "p95": round(percentile(scores, .95), 4) if scores else None,
        "below_0_3_count": sum(value < .3 for value in scores),
        "below_0_5_count": sum(value < .5 for value in scores),
        "below_0_6_count": sum(value < .6 for value in scores)
    }


def drift_ms_per_minute(times_seconds, signed_errors_ms):
    if len(times_seconds) < 2:
        return None
    mean_time = statistics.mean(times_seconds)
    mean_error = statistics.mean(signed_errors_ms)
    variance = sum((value - mean_time) ** 2 for value in times_seconds)
    if variance <= 0:
        return None
    slope_ms_per_second = sum(
        (time_value - mean_time) * (error - mean_error)
        for time_value, error in zip(times_seconds, signed_errors_ms)
    ) / variance
    return round(slope_ms_per_second * 60, 2)


def validate_resources(resources):
    if resources is None:
        return {}
    if not isinstance(resources, dict):
        raise ValueError("resources must be an object")
    result = {}
    for field in ("cpu_percent", "ram_mb", "elapsed_seconds"):
        value = resources.get(field)
        if value is None:
            result[field] = None
            continue
        try:
            number = float(value)
        except (TypeError, ValueError) as exc:
            raise ValueError(f"resources.{field} must be numeric") from exc
        if not math.isfinite(number) or number < 0:
            raise ValueError(f"resources.{field} must be finite and non-negative")
        result[field] = number
    for field, value in resources.items():
        if field not in result:
            result[field] = value
    return result


def read_review(args):
    """Verify the original batch and measure the same parsed rows in memory."""
    from annotations_to_json import check_review, read_words

    if not all((args.batch_summary, args.reviewed_csv, args.case_id, args.run)):
        raise ValueError("incomplete batch selection")
    reference = read_words(args.input, "reference")
    predicted = read_words(args.reviewed_csv, "predicted")
    source = check_review(args.batch_summary, args.case_id, int(args.run), args.input, predicted)
    return {
        "reference": reference, "predicted": predicted,
        "tolerance_ms": args.tolerance_ms if args.tolerance_ms is not None else 150
    }, source


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path, help="Private JSON, or the adjudicated CSV in batch mode")
    parser.add_argument("--output", type=Path)
    parser.add_argument("--require-identities", action="store_true",
                        help="Require section_id, occurrence_id and layer on every word.")
    batch = parser.add_argument_group("Direct batch evaluation (aggregate output only)")
    batch.add_argument("--batch-summary", type=Path, help="Trusted intake batch_summary.json")
    batch.add_argument("--reviewed-csv", type=Path, help="Prediction copy with human identity labels")
    batch.add_argument("--case-id")
    batch.add_argument("--run", help="Positive run number")
    batch.add_argument("--tolerance-ms", help="Midpoint tolerance for this review (default 150)")
    args, unknown = parser.parse_known_args()
    direct = any(value is not None for value in (
        args.batch_summary, args.reviewed_csv, args.case_id, args.run, args.tolerance_ms
    ))
    if unknown and not direct:
        parser.error("unrecognized arguments: " + " ".join(unknown))
    try:
        if direct:
            if unknown:
                raise ValueError("unexpected batch arguments")
            payload, source = read_review(args)
        else:
            from validate_corpus_intake import unique_json_object
            payload = json.loads(args.input.read_text(encoding="utf-8"),
                                 object_pairs_hook=unique_json_object)
        if not isinstance(payload, dict):
            raise ValueError("input root must be a JSON object")
        ref = valid(payload.get("reference"), "reference")
        pred = valid(payload.get("predicted"), "predicted")
        if not ref:
            raise ValueError("reference must contain at least one word")
        if direct or args.require_identities:
            if not pred:
                raise ValueError("predicted must contain at least one word when identity validation is required")
            for label, items in (("reference", ref), ("predicted", pred)):
                for index, item in enumerate(items):
                    missing = [field for field in IDENTITY_FIELDS if not item[field]]
                    if missing:
                        raise ValueError(label + "[" + str(index) + "] is missing required identity fields: " + ", ".join(missing))
        try:
            tolerance = float(payload.get("tolerance_ms", 150))
        except (TypeError, ValueError) as exc:
            raise ValueError("tolerance_ms must be numeric") from exc
        if not math.isfinite(tolerance) or tolerance < 0:
            raise ValueError("tolerance_ms must be a finite non-negative number")
        resources = validate_resources(payload.get("resources", {}))

        # All input modes use the same quadratic matcher and must be bounded.
        check_comparison_size(ref, pred)
        pairs, groups = grouped_pairs(ref, pred)
        if direct:
            groups = []  # Detailed identities are only used for private diagnostics.
        matched_ref = {i for i, _ in pairs}
        matched_pred = {j for _, j in pairs}
        errors = []
        start_errors, end_errors, midpoint_errors = [], [], []
        signed_midpoint_errors, reference_midpoints = [], []
        grouped_errors = defaultdict(lambda: {"start": [], "end": [], "midpoint": [], "signed_midpoint": [], "reference_midpoints": [], "scores": []})
        for i, j in pairs:
            start_error = (pred[j]["start"] - ref[i]["start"]) * 1000
            end_error = (pred[j]["end"] - ref[i]["end"]) * 1000
            signed_midpoint_error = (
                ((pred[j]["start"] + pred[j]["end"]) -
                 (ref[i]["start"] + ref[i]["end"])) / 2
            ) * 1000
            midpoint_error = abs(signed_midpoint_error)
            reference_midpoint = (ref[i]["start"] + ref[i]["end"]) / 2
            start_errors.append(abs(start_error))
            end_errors.append(abs(end_error))
            midpoint_errors.append(midpoint_error)
            signed_midpoint_errors.append(signed_midpoint_error)
            reference_midpoints.append(reference_midpoint)
            if direct:
                continue
            group_error = grouped_errors[identity_key(ref[i])]
            group_error["start"].append(abs(start_error))
            group_error["end"].append(abs(end_error))
            group_error["midpoint"].append(midpoint_error)
            group_error["signed_midpoint"].append(signed_midpoint_error)
            group_error["reference_midpoints"].append(reference_midpoint)
            if pred[j]["score"] is not None:
                group_error["scores"].append(pred[j]["score"])
            errors.append({
                "reference_index": i,
                "predicted_index": j,
                "word": ref[i]["word"],
                "identity": {field: ref[i][field] or None for field in IDENTITY_FIELDS},
                "start_error_ms": round(start_error, 2),
                "end_error_ms": round(end_error, 2),
                "midpoint_abs_error_ms": round(midpoint_error, 2),
                "alignment_score": round(pred[j]["score"], 4) if pred[j]["score"] is not None else None
            })

        for group in groups:
            key = tuple(group["identity"].get(field) or "" for field in IDENTITY_FIELDS)
            values = grouped_errors.get(key, {
                "start": [], "end": [], "midpoint": [],
                "signed_midpoint": [], "reference_midpoints": [], "scores": []
            })
            group["metrics"] = {
                "start": summarize(values["start"]),
                "end": summarize(values["end"]),
                "midpoint": summarize(values["midpoint"]),
                "signed_midpoint_drift_ms_per_minute": drift_ms_per_minute(
                    values["reference_midpoints"], values["signed_midpoint"]
                ),
                "within_tolerance_words": sum(within_tolerance(value, tolerance) for value in values["midpoint"]),
                "alignment_score": summarize_scores(values["scores"], group["matched_words"])
            }

        report = {
            "status": "measured" if pairs else "no_matches",
            "counts": {
                "reference_words": len(ref),
                "predicted_words": len(pred),
                "matched_words": len(pairs),
                "omitted_reference_words": len(ref) - len(matched_ref),
                "unmatched_predicted_words": len(pred) - len(matched_pred)
            },
            "metrics": {
                "matched_coverage": round(len(pairs) / len(ref), 4),
                "start": summarize(start_errors),
                "end": summarize(end_errors),
                "midpoint": summarize(midpoint_errors),
                "signed_midpoint_drift_ms_per_minute": drift_ms_per_minute(
                    reference_midpoints, signed_midpoint_errors
                ),
                "within_tolerance_words": sum(within_tolerance(x, tolerance) for x in midpoint_errors),
                "tolerance_ms": tolerance,
                "predicted_alignment_score": summarize_scores([item["score"] for item in pred], len(pred)),
                "matched_alignment_score": summarize_scores(
                    [pred[j]["score"] for _, j in pairs], len(pairs)
                )
            },
            "resources": resources,
            "grouping": {
                "identity_fields": list(IDENTITY_FIELDS),
                "group_count": len(groups),
                "groups": groups
            },
            "matched_errors": errors,
            "limitations": [
                "Repeated sections are isolated only when section_id and occurrence_id are supplied consistently in both reference and prediction.",
                "Vocal layers are isolated only when layer is supplied consistently; ad-libs/backing vocals require independent annotations.",
                "A group with missing identity fields uses the empty identity and is treated as one legacy sequence.",
                "This evaluator does not establish musical accuracy unless the reference annotation is independent and reviewed.",
                "CTC alignment score distributions are diagnostic only; they are not calibrated confidence probabilities and thresholds require real pt-BR singing benchmarks."
            ]
        }
        if direct:
            # Allowlist the aggregate fields. Group labels and matched words stay private.
            report = {
                "split": source["split"], "run": source["run"],
                "status": report["status"], "counts": report["counts"], "metrics": report["metrics"]
            }
        output = json.dumps(report, ensure_ascii=False, indent=2)
        if args.output:
            with args.output.open("x", encoding="utf-8") as stream:
                stream.write(output + "\n")
        print(output)
        return 0
    except (OSError, ValueError, TypeError, csv.Error, OverflowError) as exc:
        # File errors may include private paths or labels.
        error = "Check batch selection, input files, identities, tolerance and fresh output path." if direct else str(exc)
        print(json.dumps({"status": "invalid_input", "error": error}, ensure_ascii=False), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
