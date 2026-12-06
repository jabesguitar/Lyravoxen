#!/usr/bin/env python3
"""Prepare or verify the cached WhisperX Portuguese alignment model."""
import argparse
import json
import os
import sys
from pathlib import Path


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--model-dir", required=True, type=Path)
    parser.add_argument("--offline", action="store_true")
    args = parser.parse_args()
    args.model_dir.mkdir(parents=True, exist_ok=True)
    if args.offline:
        os.environ["HF_HUB_OFFLINE"] = "1"
        os.environ["TRANSFORMERS_OFFLINE"] = "1"
    try:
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
            "language": "pt",
            "device": "cpu",
            "alignment_model": "jonatasgrosman/wav2vec2-large-xlsr-53-portuguese",
            "torch_version": getattr(torch, "__version__", "unknown"),
            "whisperx_version": getattr(whisperx, "__version__", "unknown"),
            "model_directory": str(args.model_dir.resolve()),
            "metadata_language": getattr(metadata, "language", None) or metadata.get("language") if isinstance(metadata, dict) else None,
            "offline": args.offline
        }
        print(json.dumps(result, ensure_ascii=False, indent=2))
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
