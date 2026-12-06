#!/usr/bin/env python3
"""Compare WhisperX word timings with an independently annotated JSON reference.

Input JSON:
{
  "tolerance_ms": 150,
  "reference": [{"word":"glória","start":1.20,"end":1.55}, ...],
  "predicted": [{"word":"glória","start":1.26,"end":1.62}, ...],
  "resources": {"cpu_percent": 42.1, "ram_mb": 812, "elapsed_seconds": 31.7}
}
All times are seconds. No audio is uploaded or processed by this evaluator.
"""
import argparse
import json
import math
import statistics
import sys
from pathlib import Path
import unicodedata

def norm(value):
    value = unicodedata.normalize("NFKD", str(value).casefold())
    return "".join(ch for ch in value if not unicodedata.combining(ch)
                   and ch.isalnum())

def valid(items, label):
    if not isinstance(items, list):
        raise ValueError(f"{label} must be an array")
    result = []
    for index, item in enumerate(items):
        if not isinstance(item, dict):
            raise ValueError(f"{label}[{index}] must be an object")
        word = str(item.get("word", "")).strip()
        try:
            start, end = float(item.get("start")), float(item.get("end"))
        except (TypeError, ValueError) as exc:
            raise ValueError(f"{label}[{index}] has non-numeric timing") from exc
        if not word or not math.isfinite(start) or not math.isfinite(end):
            raise ValueError(f"{label}[{index}] has invalid word/timing")
        if start < 0 or end <= start:
            raise ValueError(f"{label}[{index}] has invalid interval")
        result.append({"word": word, "norm": norm(word), "start": start, "end": end})
    return result

def lcs_pairs(ref, pred):
    n, m = len(ref), len(pred)
    dp = [[0] * (m + 1) for _ in range(n + 1)]
    for i in range(n - 1, -1, -1):
        for j in range(m - 1, -1, -1):
            dp[i][j] = (1 + dp[i + 1][j + 1] if ref[i]["norm"] == pred[j]["norm"]
                        else max(dp[i + 1][j], dp[i][j + 1]))
    pairs, i, j = [], 0, 0
    while i < n and j < m:
        if ref[i]["norm"] == pred[j]["norm"]:
            pairs.append((i, j)); i += 1; j += 1
        elif dp[i + 1][j] >= dp[i][j + 1]:
            i += 1
        else:
            j += 1
    return pairs

def percentile(values, p):
    if not values: return None
    values = sorted(values)
    idx = (len(values) - 1) * p
    lo, hi = math.floor(idx), math.ceil(idx)
    return values[lo] if lo == hi else values[lo] + (values[hi] - values[lo]) * (idx - lo)

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args()
    try:
        payload = json.loads(args.input.read_text(encoding="utf-8"))
        if not isinstance(payload, dict):
            raise ValueError("input root must be a JSON object")
        ref = valid(payload.get("reference"), "reference")
        pred = valid(payload.get("predicted"), "predicted")
        if not ref: raise ValueError("reference must contain at least one word")
        pairs = lcs_pairs(ref, pred)
        matched_ref = {i for i, _ in pairs}
        matched_pred = {j for _, j in pairs}
        errors = []
        for i, j in pairs:
            errors.append({
                "reference_index": i, "predicted_index": j,
                "word": ref[i]["word"],
                "start_error_ms": round((pred[j]["start"] - ref[i]["start"]) * 1000, 2),
                "end_error_ms": round((pred[j]["end"] - ref[i]["end"]) * 1000, 2),
                "midpoint_abs_error_ms": round(abs(
                    ((pred[j]["start"] + pred[j]["end"]) -
                     (ref[i]["start"] + ref[i]["end"])) / 2) * 1000, 2)
            })
        midpoint = [e["midpoint_abs_error_ms"] for e in errors]
        tol = float(payload.get("tolerance_ms", 150))
        if not math.isfinite(tol) or tol < 0:
            raise ValueError("tolerance_ms must be a finite non-negative number")
        resources = payload.get("resources", {})
        if resources is None:
            resources = {}
        if not isinstance(resources, dict):
            raise ValueError("resources must be an object")
        report = {
            "status": "measured" if errors else "no_matches",
            "counts": {
                "reference_words": len(ref), "predicted_words": len(pred),
                "matched_words": len(pairs),
                "omitted_reference_words": len(ref) - len(matched_ref),
                "unmatched_predicted_words": len(pred) - len(matched_pred)
            },
            "metrics": {
                "matched_coverage": round(len(pairs) / len(ref), 4),
                "median_absolute_midpoint_error_ms": round(statistics.median(midpoint), 2) if midpoint else None,
                "p95_absolute_midpoint_error_ms": round(percentile(midpoint, .95), 2) if midpoint else None,
                "within_tolerance_words": sum(x <= tol for x in midpoint),
                "tolerance_ms": tol
            },
            "resources": resources,
            "matched_errors": errors,
            "limitations": [
                "Repeated identical refrains require manually assigned occurrence IDs or section annotations; LCS alone cannot disambiguate identical repeats.",
                "Backing vocals/ad-libs should be represented as separate annotated layers; this report evaluates only the supplied ordered reference.",
                "This evaluator does not establish musical accuracy unless the reference annotation is independent and reviewed."
            ]
        }
        output = json.dumps(report, ensure_ascii=False, indent=2)
        if args.output: args.output.write_text(output + "\n", encoding="utf-8")
        print(output)
        return 0
    except (OSError, ValueError, TypeError, json.JSONDecodeError) as exc:
        print(json.dumps({"status":"invalid_input","error":str(exc)}, ensure_ascii=False), file=sys.stderr)
        return 2

if __name__ == "__main__":
    raise SystemExit(main())
