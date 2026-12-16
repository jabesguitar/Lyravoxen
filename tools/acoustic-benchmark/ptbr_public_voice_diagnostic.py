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

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--output", type=Path, required=True)
    args = p.parse_args()
    report = {"source": "https://doi.org/10.18710/3PKATY", "license": "CC0-1.0",
              "attribution": "Andrade Santos, Cassio (2018), DataverseNO",
              "language": "pt-BR", "scope": "public_example_stanzas",
              "diagnostic_only": True, "gate_6_eligible": False,
              "accuracy_measured": False, "automatic_projection": False, "samples": []}
    with tempfile.TemporaryDirectory() as tmp:
        for name, suffix, checksum in FILES:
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
                "nonzero_chroma_frames": active})
    with args.output.open("x", encoding="utf-8") as f:
        json.dump(report, f, indent=2, allow_nan=False)
        f.write("\n")
    print("PASS: PT-BR public example-stanza feature extraction:", len(report["samples"]))

if __name__ == "__main__":
    main()
