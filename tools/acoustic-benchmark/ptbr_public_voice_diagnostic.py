"""Bounded real PT-BR example-stanza diagnostic, not gate 6 evidence.

Andrade Santos, Cássio (2018), DataverseNO, doi:10.18710/3PKATY, CC0.
Only the three public example stanzas, no participant inference or redistribution.
"""
from pathlib import Path
import argparse
import hashlib
import json
import tempfile
import urllib.request
import math
import benchmark_musical_features as bench

FILES = (
    ("pata", "GQAJRB", "c40f6563570bcbf64593eeb3b1f108fb"),
    ("pitapa", "RBET5C", "93980306284edb7953ac6b35adb30afa"),
    ("tapu", "MU8O7T", "c2cdf11487bcd95a6edaec4253aac9a6"),
)
BASE = "https://dataverse.no/api/access/datafile/:persistentId?persistentId=doi:10.18710/3PKATY/"
MAX_BYTES = 1024 * 1024

def retrieve(suffix, expected_md5):
    with urllib.request.urlopen(BASE + suffix, timeout=35) as response:
        raw = response.read(MAX_BYTES + 1)
    bench.require(0 < len(raw) <= MAX_BYTES, "public_audio_budget_exceeded")
    bench.require(hashlib.md5(raw).hexdigest() == expected_md5, "public_audio_md5_mismatch")
    return raw

def measure_controlled_delay(samples, rate, source, delay_seconds):
    """Human source, derived delayed copy: known offset, not independent stems."""
    delay_samples = round(delay_seconds * rate)
    exact_delay = delay_samples / rate
    delayed = bench.extract_features([0.0] * delay_samples + samples, rate, hop_seconds=0.1)
    aligned = bench.align_dtw(source, delayed, shift=0)
    errors_ms = []
    skipped_silent = 0
    for vi, ii in zip(aligned["x_frames"], aligned["y_frames"]):
        if max(source["chroma"][vi]) <= 0.0:
            skipped_silent += 1
            continue
        expected = source["frame_times"][vi] + exact_delay
        predicted = delayed["frame_times"][ii]
        errors_ms.append(abs(predicted - expected) * 1000.0)
    bench.require(bool(errors_ms), "no_active_reference_frames")
    return {"injected_delay_ms": exact_delay * 1000.0,
            "evaluated_active_frames": len(errors_ms), "excluded_silent_reference_frames": skipped_silent,
            "p50_absolute_error_ms": bench._percentile(errors_ms, 0.5),
            "p95_absolute_error_ms": bench._percentile(errors_ms, 0.95),
            "max_absolute_error_ms": max(errors_ms),
            "fraction_within_100ms": sum(e <= 100.0 + 1e-8 for e in errors_ms) / len(errors_ms),
            "unaligned_baseline_absolute_error_ms": exact_delay * 1000.0,
            "normalized_dtw_cost": aligned["normalized_cost"]}

def self_test():
    # Synthetic sanity check only; no network and no corpus acceptance.
    rate = 8000
    samples = [0.2 * math.sin(2 * math.pi * (220 if i < rate // 2 else 330) * i / rate)
               for i in range(rate)]
    source = bench.extract_features(samples, rate, hop_seconds=0.1)
    identity = measure_controlled_delay(samples, rate, source, 0.0)
    bench.require(identity["max_absolute_error_ms"] < 1e-6, "identity timing mismatch")
    for delay in (0.6, 1.2):
        case = measure_controlled_delay(samples, rate, source, delay)
        bench.require(case["evaluated_active_frames"] > 0 and
                      math.isfinite(case["p95_absolute_error_ms"]) and
                      0 <= case["fraction_within_100ms"] <= 1 and
                      abs(case["injected_delay_ms"] - delay * 1000) < 1e-6,
                      "controlled timing report invalid")
    print("PASS: offline controlled-delay measurement contract (synthetic only)")

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--output", type=Path)
    p.add_argument("--input-dir", type=Path, help="Previously authorized public example WAVs, named pata.wav, pitapa.wav, tapu.wav")
    p.add_argument("--allow-public-download", action="store_true", help="Explicitly allow the documented public source when access is available")
    p.add_argument("--self-test", action="store_true")
    args = p.parse_args()
    if args.self_test:
        self_test()
        return
    if args.output is None or bool(args.input_dir) == bool(args.allow_public_download):
        p.error("require --output and exactly one of --input-dir or --allow-public-download")
    report = {"source": "https://doi.org/10.18710/3PKATY", "license": "CC0-1.0",
              "attribution": "Andrade Santos, Cassio (2018), DataverseNO",
              "language": "pt-BR", "scope": "public_example_stanzas",
              "diagnostic_only": True, "gate_6_eligible": False,
              "accuracy_measured": False, "automatic_projection": False, "samples": [],
              "controlled_delay_test": {"reference": "known zero-prefix inserted into a copy of the same human audio",
                  "independent_recordings": False, "lyric_ground_truth": False,
                  "production_accuracy_measured": False, "scoring": "active reference chroma frames, representative DTW mapping; no pass threshold"}}
    with tempfile.TemporaryDirectory() as tmp:
        for name, suffix, checksum in FILES:
            if args.input_dir is not None:
                with (args.input_dir / (name + ".wav")).open("rb") as handle:
                    raw = handle.read(MAX_BYTES + 1)
                bench.require(0 < len(raw) <= MAX_BYTES, "public_audio_budget_exceeded")
                bench.require(hashlib.md5(raw).hexdigest() == checksum, "public_audio_md5_mismatch")
            else:
                raw = retrieve(suffix, checksum)
            path = Path(tmp) / (name + ".wav")
            path.write_bytes(raw)
            samples, rate = bench.read_pcm_wav(path, max_seconds=60)
            features = bench.extract_features(samples, rate, hop_seconds=0.1)
            active = sum(max(row) > 0 for row in features["chroma"])
            bench.require(active > 0 and all(math.isfinite(v) for row in features["chroma"] for v in row),
                          "public_features_invalid")
            report["samples"].append({"example": name, "doi": "10.18710/3PKATY/" + suffix,
                "sha256": hashlib.sha256(raw).hexdigest(), "sample_rate": rate,
                "duration_seconds": len(samples) / rate, "chroma_frames": len(features["chroma"]),
                "nonzero_chroma_frames": active,
                "controlled_delays": [measure_controlled_delay(samples, rate, features, delay)
                                      for delay in (0.0, 0.6, 1.2)]})
    with args.output.open("x", encoding="utf-8") as f:
        json.dump(report, f, indent=2, allow_nan=False)
        f.write("\n")
    print("PASS: PT-BR public example-stanza feature extraction:", len(report["samples"]))
    for sample in report["samples"]:
        for case in sample["controlled_delays"]:
            print("CONTROLLED_DELAY", sample["example"], json.dumps(case, allow_nan=False))

if __name__ == "__main__":
    main()
