#!/usr/bin/env python3
"""Prepare or verify the cached WhisperX Portuguese alignment model."""
import argparse
import hashlib
import json
import os
import sys
from pathlib import Path
from datetime import datetime, timezone


def file_sha256(path):
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for chunk in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(chunk)
    return digest.hexdigest()


def directory_fingerprint(directory):
    digest = hashlib.sha256()
    file_count = 0
    total_bytes = 0
    for path in sorted(item for item in directory.rglob("*") if item.is_file()):
        relative = path.relative_to(directory).as_posix()
        digest.update(relative.encode("utf-8"))
        digest.update(b"\0")
        with path.open("rb") as stream:
            for chunk in iter(lambda: stream.read(1024 * 1024), b""):
                digest.update(chunk)
                total_bytes += len(chunk)
        file_count += 1
    return digest.hexdigest(), file_count, total_bytes


def validate_manifest_destination(model_dir, manifest_output):
    # A manifest written inside the model cache changes the very fingerprint
    # it attests. Resolve aliases before testing containment, before loading
    # the model or creating output directories.
    if manifest_output is not None and manifest_output.resolve().is_relative_to(model_dir.resolve()):
        raise ValueError("keep the environment manifest outside the model directory")


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--offline", action="store_true")
    parser.add_argument("--manifest-output", type=Path)
    parser.add_argument("--hash-model-files", action="store_true")
    parser.add_argument("--worker-script", type=Path)
    args = parser.parse_args()
    try:
        validate_manifest_destination(args.model_dir, args.manifest_output)
        args.model_dir.mkdir(parents=True, exist_ok=True)
        if args.offline:
            os.environ["HF_HUB_OFFLINE"] = "1"
            os.environ["TRANSFORMERS_OFFLINE"] = "1"
        import torch
        import whisperx
        model, metadata = whisperx.load_align_model(
            language_code="pt",
            device="cpu",
            model_name="jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            model_dir=str(args.model_dir)
        )
        del model
        result = {
            "status": "verified_offline" if args.offline else "prepared_or_verified",
            "verified_at_utc": datetime.now(timezone.utc).isoformat(),
            "language": "pt",
            "device": "cpu",
            "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            "python_version": sys.version.split()[0],
            "torch_version": getattr(torch, "__version__", "unknown"),
            "whisperx_version": getattr(whisperx, "__version__", "unknown"),
            "model_directory": str(args.model_dir.resolve()),
            "metadata_language": metadata.get("language") if isinstance(metadata, dict) else getattr(metadata, "language", None),
            "offline": args.offline
        }
        if args.hash_model_files:
            fingerprint, file_count, total_bytes = directory_fingerprint(args.model_dir)
            result["model_directory_sha256"] = fingerprint
            result["model_file_count"] = file_count
            result["model_total_bytes"] = total_bytes
        if args.worker_script is not None:
            worker_script = args.worker_script.resolve()
            if not worker_script.is_file():
                raise FileNotFoundError("Worker script not found: " + str(worker_script))
            result["worker_script_sha256"] = file_sha256(worker_script)
        output = json.dumps(result, ensure_ascii=False, indent=2)
        if args.manifest_output:
            args.manifest_output.parent.mkdir(parents=True, exist_ok=True)
            args.manifest_output.write_text(output + "\n", encoding="utf-8")
        print(output)
        return 0
    except Exception as exc:
        print(json.dumps({
            "status": "model_not_ready",
            "offline": args.offline,
            "model_directory": str(args.model_dir.resolve()),
            "error_type": type(exc).__name__,
            "error": str(exc)
        }, ensure_ascii=False), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
