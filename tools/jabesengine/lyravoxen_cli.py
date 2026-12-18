#!/usr/bin/env python3
"""Bounded agent-facing CLI. Inspired by CLI-Anything, no arbitrary shell."""
import hashlib
import json
import subprocess
import sys
from pathlib import Path

SOURCE = "dbaf3c720b12401095ee6baee5300f50f59551df"
DLL_HASH = "b547c17b60bb110da5b3b79e7a7c211945d73488e04500e07610d855f6eec2ae"
COMMANDS = ("capabilities", "projection-contract", "inventory", "engine-check")


def emit(**fields):
    print(json.dumps(fields, sort_keys=True))


def run(argv):
    if len(argv) != 1 or argv[0] not in COMMANDS:
        emit(ok=False, error="unsupported-command", allowed=list(COMMANDS))
        return 2
    if argv[0] == "capabilities":
        emit(ok=True, schema=1, commands=list(COMMANDS), arbitraryShell=False,
             writesProduct=False, source=SOURCE, requiresWindows=["projection-contract"])
        return 0
    if argv[0] in ("inventory", "engine-check"):
        # Only reviewed local entry points; do not accept arbitrary commands or paths.
        base = Path(__file__).resolve().parent
        try:
            if argv[0] == "inventory":
                from runtime_inventory import inventory
                emit(ok=True, command=argv[0], result=inventory(base))
                return 0
            check = subprocess.run([sys.executable, "-m", "unittest", "free_router", "test_mfa126", "test_textgrab118"], cwd=base, shell=False, capture_output=True, text=True, timeout=120)
            emit(ok=check.returncode==0, command=argv[0], exitCode=check.returncode, report=check.stderr[-3000:], fullApplication=False, acousticVerified=False)
            return 0 if check.returncode==0 else 1
        except Exception as e:
            emit(ok=False, command=argv[0], errorType=type(e).__name__)
            return 1
    root = Path.cwd()
    project = root / "tests/Lyravoxen.DesktopUiSmokeTests/Lyravoxen.DesktopUiSmokeTests.csproj"
    package = root / "artifacts/original-app"
    dll = package / "Lyravoxen.dll"
    try:
        if not project.is_file() or not dll.is_file() or dll.is_symlink():
            raise ValueError("missing-fixed-input")
        if subprocess.check_output(["git", "rev-parse", "HEAD"], cwd=root,
                                   text=True, timeout=10).strip() != SOURCE:
            raise ValueError("wrong-source")
        if hashlib.sha256(dll.read_bytes()).hexdigest() != DLL_HASH:
            raise ValueError("wrong-published-dll")
        result = subprocess.run(
            ["dotnet", "run", "--project", str(project), "-c", "Release",
             "--", "--published-projection-contract", str(package)],
            cwd=root, shell=False, capture_output=True, text=True, timeout=180)
        expected = "PASS: PUBLISHED_PROJECTION_CONTRACT sha256=" + DLL_HASH.upper()
        verified = result.returncode == 0 and expected in result.stdout
        emit(ok=verified, command=argv[0], source=SOURCE, dllSha256=DLL_HASH,
             exitCode=result.returncode, publishedContract=verified,
             acousticVerified=False, fullApplication=False)
        return 0 if verified else 1
    except Exception as e:
        emit(ok=False, command=argv[0], errorType=type(e).__name__)
        return 1


if __name__ == "__main__":
    sys.exit(run(sys.argv[1:]))
