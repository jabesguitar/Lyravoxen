#!/usr/bin/env python3
"""Standalone verification of the pinned Basic Pitch model (offline).

Usage: python3 verify_model.py [model_path]
Without an argument it locates the model inside the installed basic-pitch
package. Prints a JSON verdict and exits 0 only on an exact SHA-256 match.
"""
from __future__ import annotations

import json
import sys
import os

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))

from infer_notes import (  # noqa: E402
    PINNED_MODEL_RELATIVE_PATH,
    PINNED_MODEL_SHA256,
    resolve_pinned_model_path,
    verify_model_sha256,
)


def main() -> int:
    try:
        model_path = sys.argv[1] if len(sys.argv) > 1 else resolve_pinned_model_path()
    except Exception:
        print(json.dumps({"ok": False, "error": "pinned_model_missing",
                          "expected": PINNED_MODEL_RELATIVE_PATH}))
        return 1
    if not os.path.isfile(model_path):
        print(json.dumps({"ok": False, "error": "pinned_model_missing", "path": model_path}))
        return 1
    try:
        actual = verify_model_sha256(model_path)
    except ValueError:
        import hashlib
        digest = hashlib.sha256()
        with open(model_path, "rb") as handle:
            for chunk in iter(lambda: handle.read(1024 * 1024), b""):
                digest.update(chunk)
        print(json.dumps({"ok": False, "error": "model_sha256_mismatch",
                          "path": model_path, "actual": digest.hexdigest(),
                          "expected": PINNED_MODEL_SHA256}))
        return 1
    print(json.dumps({"ok": True, "path": model_path, "sha256": actual,
                      "expected": PINNED_MODEL_SHA256}))
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
