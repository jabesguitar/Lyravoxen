#!/usr/bin/env python3
"""Inspect exact license metadata shipped inside WhisperX runtime wheels.

Diagnostic only. This report is not legal advice or redistribution approval.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import sys
import zipfile
from email.parser import Parser
from pathlib import Path
from typing import Any


LICENSE_BASENAMES = re.compile(r"(^|/)(LICENSE|LICENCE|COPYING|NOTICE)([._-].*)?$", re.I)


def sha256_bytes(data: bytes) -> str:
    return hashlib.sha256(data).hexdigest()


def canonicalize_name(name: str) -> str:
    return re.sub(r"[-_.]+", "-", name).lower()


def inspect_wheel(path: Path, expected_sha256: str) -> dict[str, Any]:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    raw_hash = digest.hexdigest()
    if raw_hash.lower() != expected_sha256.lower():
        raise ValueError(f"wheel hash mismatch: {path.name}")

    with zipfile.ZipFile(path) as archive:
        names = archive.namelist()
        metadata_paths = [n for n in names if n.endswith(".dist-info/METADATA")]
        if len(metadata_paths) != 1:
            raise ValueError(f"expected one dist-info/METADATA in {path.name}, found {len(metadata_paths)}")
        metadata_text = archive.read(metadata_paths[0]).decode("utf-8", errors="replace")
        metadata = Parser().parsestr(metadata_text)
        license_files = metadata.get_all("License-File", [])
        metadata_license = metadata.get("License")
        license_expression = metadata.get("License-Expression")
        evidence = []
        for member in names:
            basename = member.rsplit("/", 1)[-1]
            if LICENSE_BASENAMES.search(member) or basename in license_files:
                info = archive.getinfo(member)
                if info.file_size > 2_000_000:
                    evidence.append({"path": member, "size_bytes": info.file_size, "sha256": None,
                                     "note": "oversized-license-file-not-hashed"})
                    continue
                content = archive.read(member)
                decoded = content.decode("utf-8", errors="replace")
                evidence.append({
                    "path": member,
                    "size_bytes": len(content),
                    "sha256": sha256_bytes(content),
                    "text_excerpt": decoded[:12000],
                    "text_truncated": len(decoded) > 12000,
                })
        return {
            "wheel": path.name,
            "wheel_sha256": raw_hash,
            "distribution": metadata.get("Name"),
            "version": metadata.get("Version"),
            "metadata_license": metadata_license,
            "license_expression": license_expression,
            "license_file_fields": license_files,
            "license_evidence_files": evidence,
            "status": (
                "REVIEW_REQUIRED_UNKNOWN_LICENSE_METADATA"
                if (metadata_license or "").strip().lower() in {"unknown", "unknown license", "unknown license metadata"}
                else "EVIDENCE_LICENSE_FILE_ONLY_REQUIRES_HUMAN_REVIEW"
                if not (metadata_license or license_expression) and evidence
                else "REVIEW_REQUIRED_NO_LICENSE_METADATA_OR_FILES"
                if not (metadata_license or license_expression) and not evidence
                else "EVIDENCE_PRESENT_REQUIRES_HUMAN_REVIEW"
            ),
        }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", default="whisperx-runtime-audit")
    args = parser.parse_args()
    root = Path(args.root)
    manifest_path = root / "wheelhouse-manifest.json"
    if not manifest_path.is_file():
        raise SystemExit(f"wheelhouse manifest missing: {manifest_path}")
    manifest = json.loads(manifest_path.read_text(encoding="utf-8"))
    rows = []
    seen = set()
    for item in manifest:
        wheel_name = item["wheel"]
        if wheel_name in seen:
            raise SystemExit(f"duplicate wheel manifest entry: {wheel_name}")
        seen.add(wheel_name)
        wheel_path = root / "wheelhouse" / wheel_name
        if not wheel_path.is_file():
            raise SystemExit(f"wheel missing: {wheel_name}")
        row = inspect_wheel(wheel_path, item["sha256"])
        if row["distribution"] is None or row["version"] is None:
            raise SystemExit(f"wheel metadata identity missing: {wheel_name}")
        if canonicalize_name(row["distribution"]) != canonicalize_name(item["name"]):
            raise SystemExit(f"distribution name mismatch: {wheel_name}")
        if row["version"] != item["version"]:
            raise SystemExit(f"distribution version mismatch: {wheel_name}")
        rows.append(row)

    unresolved = [r for r in rows if r["status"].startswith("REVIEW_REQUIRED")]
    unknown_metadata = [r for r in rows if r["status"] == "REVIEW_REQUIRED_UNKNOWN_LICENSE_METADATA"]
    license_file_only = [r for r in rows if r["status"] == "EVIDENCE_LICENSE_FILE_ONLY_REQUIRES_HUMAN_REVIEW"]
    report = {
        "status": "REVIEW_REQUIRED" if unresolved else "METADATA_AND_LICENSE_FILES_INVENTORIED_REQUIRES_HUMAN_REVIEW",
        "wheel_count": len(rows),
        "unresolved_count": len(unresolved),
        "review_required_count": len(unresolved) + len(license_file_only),
        "unknown_metadata_count": len(unknown_metadata),
        "license_file_only_count": len(license_file_only),
        "unresolved": unresolved,
        "packages": sorted(rows, key=lambda r: (r["distribution"].lower(), r["version"])),
        "disclaimer": "Wheel metadata and bundled license files are evidence only; verify exact upstream terms, notices, model/weights and FFmpeg before any redistribution decision.",
    }
    output = root / "wheel-license-evidence.json"
    output.write_text(json.dumps(report, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print(f"WHEEL_LICENSE_AUDIT_OK wheels={len(rows)} unresolved={len(unresolved)} report={output}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
