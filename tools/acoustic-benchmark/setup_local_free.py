"""Create an isolated free/local Python environment for acoustic diagnostics.

This script only creates a local virtual environment and installs pinned
packages from PyPI (or a supplied local wheel for Basic Pitch). It makes no
purchase, contacts no paid service and changes no product files.

Profiles are separate because Basic Pitch 0.4.0 on Python 3.11 requests
TensorFlow 2.15 / numpy<2, while Sync Toolbox 1.4.2 requests numpy>=2.
The Basic Pitch profile uses the official ONNX model bundled in its wheel
with onnxruntime on CPU, avoiding TensorFlow.

Usage:
    python setup_local_free.py --profile basic-pitch --venv C:/temp/lyravoxen-bp
    python setup_local_free.py --profile synctoolbox --venv C:/temp/lyravoxen-st
"""
from __future__ import annotations

import argparse
import json
import subprocess
import sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
PROFILES = ("basic-pitch", "synctoolbox")


def create_environment(profile: str, venv_dir: Path, wheel: Path | None = None) -> dict:
    if profile not in PROFILES:
        raise ValueError("unknown_profile")
    if venv_dir.exists():
        raise ValueError("venv_already_exists")
    if wheel is not None and (profile != "basic-pitch" or not wheel.is_file()):
        raise ValueError("invalid_local_wheel")
    requirements = HERE / ("requirements-basic-pitch-onnx.txt" if profile == "basic-pitch"
                           else "requirements-synctoolbox.txt")
    if not requirements.is_file():
        raise ValueError("requirements_file_missing")
    subprocess.run([sys.executable, "-m", "venv", str(venv_dir)], check=True)
    python = venv_dir / ("Scripts/python.exe" if sys.platform == "win32" else "bin/python")
    if not python.is_file():
        raise ValueError("venv_python_missing")
    if profile == "basic-pitch":
        target = wheel.resolve() if wheel is not None else "basic-pitch==0.4.0"
        subprocess.run([str(python), "-m", "pip", "install", "--no-deps", str(target)], check=True)
        subprocess.run([str(python), "-m", "pip", "install", "-r", str(requirements)], check=True)
    else:
        subprocess.run([str(python), "-m", "pip", "install", "-r", str(requirements)], check=True)
    return {
        "profile": profile,
        "venv": str(venv_dir),
        "python": str(python),
        "requirements": requirements.name,
        "network_used_for_install_only": True,
        "local_wheel": str(wheel) if wheel else None,
    }


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--profile", choices=PROFILES, required=True)
    parser.add_argument("--venv", type=Path, required=True)
    parser.add_argument("--wheel", type=Path, help="Optional local basic-pitch wheel path.")
    args = parser.parse_args(argv)
    try:
        result = create_environment(args.profile, args.venv, args.wheel)
        print(json.dumps(result, indent=2))
        return 0
    except (ValueError, OSError, subprocess.CalledProcessError) as exc:
        print(json.dumps({"status": "setup_failed", "error": str(exc)}), file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
