#!/usr/bin/env python3
"""Validate and fingerprint the exact candidate runtime package snapshot.

Candidate-only provenance check. It does not approve licenses or authorize runner execution.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
from pathlib import Path
from typing import Any


PIN = re.compile(r"^([A-Za-z0-9_.-]+)==([A-Za-z0-9_.+!-]+)$")
LOCK = re.compile(r"^([A-Za-z0-9_.-]+)==([A-Za-z0-9_.+!-]+) --hash=sha256:([0-9a-fA-F]{64})$")


def normalize(name: str) -> str:
    return re.sub(r"[-_.]+", "-", name).lower()


def sha256_file(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def parse_pins(path: Path, pattern: re.Pattern[str], label: str) -> dict[str, tuple[str, str | None]]:
    result: dict[str, tuple[str, str | None]] = {}
    for raw in path.read_text(encoding="utf-8-sig").splitlines():
        line = raw.strip()
        if not line or line.startswith("#") or line.startswith("--"):
            continue
        match = pattern.fullmatch(line)
        if not match:
            raise ValueError(f"{label}: unsupported or unpinned line: {line}")
        name, version, *hash_value = match.groups()
        key = normalize(name)
        if key in result:
            raise ValueError(f"{label}: duplicate normalized package: {name}")
        result[key] = (version, hash_value[0] if hash_value else None)
    return result


def build_snapshot(root: Path) -> dict[str, Any]:
    freeze = parse_pins(root / "pip-freeze.txt", PIN, "pip-freeze")
    lock = parse_pins(root / "requirements-windows-py311-cpu-candidate.lock", LOCK, "lock")
    distributions_payload = json.loads((root / "distributions.json").read_text(encoding="utf-8-sig"))
    packages = distributions_payload.get("packages")
    if not isinstance(packages, dict):
        raise ValueError("distributions.json: packages object missing")
    distributions = {normalize(name): meta["version"] for name, meta in packages.items()}
    manifest = json.loads((root / "wheelhouse-manifest.json").read_text(encoding="utf-8"))
    wheel_rows: dict[str, dict[str, Any]] = {}
    for item in manifest:
        key = normalize(item["name"])
        if key in wheel_rows:
            raise ValueError(f"wheelhouse manifest: duplicate package {key}")
        if not re.fullmatch(r"[0-9a-fA-F]{64}", item.get("sha256", "")):
            raise ValueError(f"wheelhouse manifest: invalid hash for {key}")
        wheel_rows[key] = item

    sets = {"pip-freeze": set(freeze), "lock": set(lock), "distributions": set(distributions), "wheelhouse": set(wheel_rows)}
    expected = sets["pip-freeze"]
    mismatches = {
        label: {
            "missing": sorted(expected - values),
            "unexpected": sorted(values - expected),
        }
        for label, values in sets.items() if values != expected
    }
    if mismatches:
        raise ValueError("package set mismatch: " + json.dumps(mismatches, sort_keys=True))

    canonical_packages = []
    for name in sorted(expected):
        version = freeze[name][0]
        if lock[name][0] != version or distributions[name] != version or wheel_rows[name]["version"] != version:
            raise ValueError(f"package version mismatch across sources: {name}")
        if lock[name][1].lower() != wheel_rows[name]["sha256"].lower():
            raise ValueError(f"lock/wheel hash mismatch: {name}")
        canonical_packages.append({
            "name": name,
            "version": version,
            "wheel": wheel_rows[name]["wheel"],
            "wheel_sha256": wheel_rows[name]["sha256"].lower(),
        })

    implementation = distributions_payload.get("implementation")
    architecture = distributions_payload.get("architecture_bits")
    python_version = distributions_payload.get("python")
    if implementation != "CPython" or architecture != 64 or not isinstance(python_version, str) or not python_version:
        raise ValueError("runtime interpreter identity is not CPython x64")
    if not python_version.startswith("3.11."):
        raise ValueError("runtime_python_version_unsupported")
    for required in ("torch", "torchaudio", "torchvision"):
        version = freeze.get(required, (None, None))[0]
        if not version or "+cpu" not in version:
            raise ValueError(f"CPU-only PyTorch package pin missing: {required}")

    inputs = {
        "schema": 1,
        "python": python_version,
        "implementation": implementation,
        "architecture_bits": architecture,
        "platform": distributions_payload.get("platform", ""),
        "lock_sha256": sha256_file(root / "requirements-windows-py311-cpu-candidate.lock"),
        "pip_freeze_sha256": sha256_file(root / "pip-freeze.txt"),
        "distributions_sha256": sha256_file(root / "distributions.json"),
        "wheelhouse_manifest_sha256": sha256_file(root / "wheelhouse-manifest.json"),
        "packages": canonical_packages,
    }
    canonical = json.dumps(inputs, sort_keys=True, separators=(",", ":"), ensure_ascii=False).encode("utf-8")
    fingerprint = hashlib.sha256(canonical).hexdigest()
    return {
        "status": "CANDIDATE_SNAPSHOT_CONSISTENT_NOT_APPROVED",
        "candidate_only": True,
        "eligible_for_runner": False,
        "package_count": len(canonical_packages),
        "runtime_snapshot_sha256": fingerprint,
        "runtime_id_candidate": "whisperx-win-x64-py311-cpu:" + fingerprint,
        "inputs": inputs,
        "disclaimer": "Consistency fingerprint only. It is not a signed attestation, license approval, model approval, or permission to execute an alignment runner.",
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", default="whisperx-runtime-audit")
    args = parser.parse_args()
    root = Path(args.root)
    snapshot = build_snapshot(root)
    output = root / "runtime-snapshot-candidate.json"
    output.write_text(json.dumps(snapshot, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"RUNTIME_SNAPSHOT_OK packages={snapshot['package_count']} sha256={snapshot['runtime_snapshot_sha256']} candidate_only=true")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
