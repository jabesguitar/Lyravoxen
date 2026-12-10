#!/usr/bin/env python3
"""Collect model-revision and FFmpeg binary evidence without promoting runtime state."""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import subprocess
from pathlib import Path
from typing import Any, Callable


MODEL_ID = "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese"
CACHE_DIR = "models--jonatasgrosman--wav2vec2-large-xlsr-53-portuguese"
REVISION = re.compile(r"^[0-9a-fA-F]{40,64}$")


def file_sha256(path: Path) -> str:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def model_directory_fingerprint(root: Path) -> dict[str, Any]:
    if root.is_symlink():
        raise ValueError("model_directory_contains_symlink")
    root = root.resolve(strict=True)
    if not root.is_dir():
        raise ValueError("model_directory_invalid")
    entries = []
    for path in root.rglob("*"):
        if path.is_symlink():
            raise ValueError("model_directory_contains_symlink")
        if path.is_file():
            relative = path.relative_to(root).as_posix()
            entries.append((relative, path))
    entries.sort(key=lambda item: item[0])
    if not entries:
        raise ValueError("model_directory_empty")
    digest = hashlib.sha256()
    total = 0
    for relative, path in entries:
        digest.update(relative.encode("utf-8"))
        digest.update(b"\0")
        with path.open("rb") as stream:
            for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                digest.update(chunk)
                total += len(chunk)
    return {"sha256": digest.hexdigest(), "file_count": len(entries), "total_bytes": total}


def find_immutable_model_revision(root: Path) -> tuple[str | None, str]:
    root = root.resolve()
    candidates = []
    for snapshot in root.rglob("*"):
        if snapshot.is_dir() and snapshot.parent.name == "snapshots" and snapshot.parent.parent.name == CACHE_DIR:
            if REVISION.fullmatch(snapshot.name):
                candidates.append(snapshot.name.lower())
    if root.name.lower() == CACHE_DIR and root.parent.name == "snapshots" and REVISION.fullmatch(root.name):
        candidates.append(root.name.lower())
    candidates = sorted(set(candidates))
    if len(candidates) != 1:
        return None, "model_revision_missing_or_ambiguous"
    revision = candidates[0]
    refs = root / CACHE_DIR / "refs" / "main"
    if refs.is_file():
        recorded = refs.read_text(encoding="utf-8").strip().lower()
        if recorded != revision:
            return None, "model_revision_ref_mismatch"
    return revision, "model_revision_immutable"


def inspect_ffmpeg(
    binary_path: Path,
    runner: Callable[..., Any] = subprocess.run,
) -> dict[str, str]:
    if binary_path.is_symlink():
        raise ValueError("ffmpeg_binary_is_symlink")
    binary_path = binary_path.resolve(strict=True)
    if not binary_path.is_file():
        raise ValueError("ffmpeg_binary_missing")
    result = runner(
        [str(binary_path), "-version"],
        capture_output=True,
        text=True,
        timeout=15,
        check=False,
    )
    if result.returncode != 0:
        raise ValueError("ffmpeg_version_probe_failed")
    first_line = (result.stdout or "").splitlines()[0].strip() if result.stdout else ""
    if not first_line.lower().startswith("ffmpeg version ") or len(first_line) > 500:
        raise ValueError("ffmpeg_version_output_invalid")
    return {"path": str(binary_path), "version_line": first_line, "sha256": file_sha256(binary_path)}


def build_candidate(
    manifest_path: Path,
    model_directory: Path,
    ffmpeg_binary: Path,
    worker_script: Path,
    runner: Callable[..., Any] = subprocess.run,
) -> dict[str, Any]:
    manifest = json.loads(manifest_path.read_text(encoding="utf-8-sig"))
    if manifest.get("status") != "verified_offline" or manifest.get("offline") is not True:
        raise ValueError("offline_model_manifest_not_verified")
    if manifest.get("alignment_model") != MODEL_ID:
        raise ValueError("alignment_model_identity_mismatch")
    declared_model_directory = manifest.get("model_directory")
    if declared_model_directory and Path(declared_model_directory).resolve() != model_directory.resolve():
        raise ValueError("model_directory_identity_mismatch")
    model = model_directory_fingerprint(model_directory)
    if manifest.get("model_directory_sha256", "").lower() != model["sha256"]:
        raise ValueError("model_directory_hash_mismatch")
    if manifest.get("model_file_count") != model["file_count"] or manifest.get("model_total_bytes") != model["total_bytes"]:
        raise ValueError("model_directory_inventory_mismatch")
    worker_hash = manifest.get("worker_script_sha256")
    if not isinstance(worker_hash, str) or not re.fullmatch(r"[0-9a-fA-F]{64}", worker_hash):
        raise ValueError("worker_script_hash_missing_or_invalid")
    if worker_script.is_symlink():
        raise ValueError("worker_script_is_symlink")
    actual_worker_hash = file_sha256(worker_script)
    if actual_worker_hash.lower() != worker_hash.lower():
        raise ValueError("worker_script_hash_mismatch")
    revision, revision_status = find_immutable_model_revision(model_directory)
    ffmpeg = inspect_ffmpeg(ffmpeg_binary, runner=runner)
    return {
        "status": "CANDIDATE_ONLY_EXTERNAL_LICENSE_REVIEW_PENDING",
        "candidate_only": True,
        "eligible_for_runner": False,
        "model_id": MODEL_ID,
        "model_revision": revision,
        "model_revision_status": revision_status,
        "model_directory": model,
        "worker_script_sha256": actual_worker_hash,
        "ffmpeg": ffmpeg,
        "license_review": "pending",
        "disclaimer": "Evidence collection only. Does not prove model terms, FFmpeg redistribution rights, signed trust, or singing accuracy.",
    }


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument("--manifest", required=True, type=Path)
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--ffmpeg", required=True, type=Path)
    parser.add_argument("--worker-script", required=True, type=Path)
    parser.add_argument("--output", required=True, type=Path)
    args = parser.parse_args()
    candidate = build_candidate(args.manifest, args.model_dir, args.ffmpeg, args.worker_script)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(candidate, indent=2, ensure_ascii=False) + "\n", encoding="utf-8")
    print("MODEL_FFMPEG_CANDIDATE_OK revision_status=" + candidate["model_revision_status"] + " candidate_only=true")
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
