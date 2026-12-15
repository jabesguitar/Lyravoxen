"""Verify local dependency versions and licenses against licenses.json.

Fails closed:
- exit 3 when a required profile dependency is missing;
- exit 2 when an installed distribution is not catalogued, has an unapproved
  review status, or its installed version differs from the verified version.
No network access. No component is installed by this script.
"""
from __future__ import annotations

import argparse
import importlib.metadata
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
CATALOG = Path(__file__).resolve().parent / "licenses.json"
IGNORED = {"pip", "setuptools", "wheel"}
PROFILES = {
    "basic-pitch": ("basic-pitch", "onnxruntime", "numpy", "scipy", "librosa",
                    "pretty-midi", "mir-eval", "resampy", "scikit-learn",
                    "typing-extensions", "soundfile"),
    "synctoolbox": ("synctoolbox", "numpy", "scipy", "librosa", "numba",
                    "soundfile", "pretty-midi", "music21", "matplotlib", "pandas",
                    "libfmp"),
}


def normalize(name: str) -> str:
    return re.sub(r"[-_.]+", "-", name).lower()


def load_catalog(path: Path = CATALOG) -> dict:
    data = json.loads(path.read_text(encoding="utf-8"))
    if data.get("schema_version") != 1 or not isinstance(data.get("components"), dict):
        raise ValueError("license_catalog_invalid")
    return data


def installed_metadata() -> dict:
    result = {}
    for dist in importlib.metadata.distributions():
        name = normalize(dist.metadata["Name"])
        meta = dist.metadata
        license_text = meta.get("License") or ""
        license_expression = meta.get("License-Expression") or ""
        classifiers = [c for c in (meta.get_all("Classifier") or []) if "License" in c]
        lines = (license_expression or license_text or "").strip().splitlines()
        summary = lines[0][:160] if lines else ""
        result[name] = {
            "version": dist.version,
            "license_metadata": summary,
            "license_classifiers": classifiers,
        }
    return result


def verify(profile: str, catalog_path: Path = CATALOG) -> dict:
    if profile not in PROFILES:
        raise ValueError("unknown_profile")
    catalog = load_catalog(catalog_path)
    components = {normalize(key): value for key, value in catalog["components"].items()}
    installed = installed_metadata()
    missing = [name for name in PROFILES[profile] if name not in installed]
    failures = []
    checked = {}
    for requirement in PROFILES[profile]:
        entry = components.get(requirement)
        if entry is None:
            failures.append(f"required_dependency_not_in_catalog:{requirement}")
        elif requirement in installed:
            checked[requirement] = installed[requirement]
    for name, info in sorted(installed.items()):
        if name in IGNORED:
            continue
        entry = components.get(name)
        if entry is None:
            failures.append(f"unlisted_installed_dependency:{name}")
            continue
        status = entry.get("review_status")
        if status not in ("verified_local_diagnostic", "approved"):
            failures.append(f"dependency_not_approved:{name}:{status}")
        verified_versions = entry.get("verified_versions") or [entry.get("verified_version")]
        if info["version"] not in verified_versions:
            failures.append(f"version_mismatch:{name}:installed={info['version']}:verified={verified_versions}")
        spdx = entry.get("spdx")
        if not isinstance(spdx, str) or not spdx.strip():
            failures.append(f"missing_spdx_catalog:{name}")
        metadata_text = " ".join([info["license_metadata"], *info["license_classifiers"]])
        aliases = entry.get("metadata_aliases") or [spdx]
        if metadata_text.strip():
            if not any(alias.lower() in metadata_text.lower() for alias in aliases if alias):
                failures.append(f"metadata_license_mismatch:{name}:{info['license_metadata']}")
    report = {
        "schema_version": 1,
        "profile": profile,
        "catalog_sha256": __import__("hashlib").sha256(catalog_path.read_bytes()).hexdigest(),
        "status": "verified" if not failures and not missing else ("dependency_unavailable" if missing else "license_failure"),
        "required": list(PROFILES[profile]),
        "missing": missing,
        "installed_verified": checked,
        "failures": failures,
        "license_notice": "Local diagnostic verification only; not a legal opinion and not redistribution approval.",
    }
    return report


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--profile", choices=sorted(PROFILES), required=True)
    parser.add_argument("--catalog", type=Path, default=CATALOG)
    parser.add_argument("--output", type=Path)
    args = parser.parse_args(argv)
    try:
        report = verify(args.profile, args.catalog)
    except (ValueError, OSError, UnicodeError, json.JSONDecodeError) as exc:
        print(json.dumps({"status": "invalid_input", "error": str(exc)}), file=sys.stderr)
        return 2
    if args.output is not None:
        try:
            with args.output.open("x", encoding="utf-8", newline="\n") as handle:
                handle.write(json.dumps(report, indent=2) + "\n")
        except OSError as exc:
            print(json.dumps({"status": "invalid_input", "error": str(exc)}), file=sys.stderr)
            return 2
    print(json.dumps(report, indent=2))
    if report["missing"]:
        return 3
    return 0 if report["status"] == "verified" else 2


if __name__ == "__main__":
    raise SystemExit(main())
