# 14K.3A-3o.3 — diagnostic Windows x64 hash-lock candidate.
# Candidate only; it does not promote a runtime or change the application installer.
$ErrorActionPreference = "Stop"
$report = Join-Path $env:GITHUB_WORKSPACE "whisperx-runtime-audit"
$wheelhouse = Join-Path $report "wheelhouse"
New-Item -ItemType Directory -Force -Path $wheelhouse | Out-Null

python -m pip download --only-binary=:all: --dest $wheelhouse --index-url https://download.pytorch.org/whl/cpu --extra-index-url https://pypi.org/simple --requirement (Join-Path $report "pip-freeze.txt")
if ($LASTEXITCODE -ne 0) { throw "Wheelhouse resolution failed; no lock candidate is valid" }

@'
import hashlib, json, re, sys
from pathlib import Path
from packaging.utils import parse_wheel_filename, canonicalize_name
from packaging.version import Version

root = Path("whisperx-runtime-audit")
wheel_dir = root / "wheelhouse"
expected = {}
for raw in (root / "pip-freeze.txt").read_text(encoding="utf-8-sig").splitlines():
    line = raw.strip()
    if not line or line.startswith("#"):
        continue
    match = re.fullmatch(r"([A-Za-z0-9_.-]+)==([A-Za-z0-9_.+!-]+)", line)
    if not match:
        raise SystemExit(f"Unsupported non-pinned requirement; refusing lock: {line}")
    name, version = match.groups()
    key = canonicalize_name(name)
    if key in expected:
        raise SystemExit(f"Duplicate normalized distribution: {name}")
    expected[key] = Version(version)

found = {}
for wheel in wheel_dir.glob("*.whl"):
    name, version, build, tags = parse_wheel_filename(wheel.name)
    key = canonicalize_name(name)
    if key in found:
        raise SystemExit(f"More than one wheel for {key}; refusing ambiguous lock")
    found[key] = (version, wheel)

missing = sorted(set(expected) - set(found))
unexpected = sorted(set(found) - set(expected))
if missing or unexpected:
    raise SystemExit(json.dumps({"missing_wheels": missing, "unexpected_wheels": unexpected}, indent=2))

lines = [
    "# Diagnostic candidate generated on Windows x64 / CPython 3.11.",
    "# Candidate is not approved for redistribution until license review passes.",
    "--only-binary=:all:",
]
manifest = []
for key in sorted(expected):
    version, wheel = found[key]
    if version != expected[key]:
        raise SystemExit(f"Version mismatch for {key}: expected {expected[key]}, got {version}")
    digest = hashlib.sha256(wheel.read_bytes()).hexdigest()
    lines.append(f"{key}=={version} --hash=sha256:{digest}")
    manifest.append({"name": key, "version": str(version), "wheel": wheel.name, "sha256": digest, "size_bytes": wheel.stat().st_size})

(root / "requirements-windows-py311-cpu-candidate.lock").write_text("\n".join(lines) + "\n", encoding="utf-8")
(root / "wheelhouse-manifest.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")

license_rows = json.loads((root / "licenses.json").read_text(encoding="utf-8-sig"))
known = {canonicalize_name(row["Name"]): row for row in license_rows}
distributions = json.loads((root / "distributions.json").read_text(encoding="utf-8-sig"))["packages"]
review = []
for name, meta in sorted(distributions.items(), key=lambda item: canonicalize_name(item[0])):
    row = known.get(canonicalize_name(name))
    license_value = row.get("License") if row else None
    if not license_value or license_value.strip().upper() in {"UNKNOWN", "UNKNOWN LICENSE"}:
        review.append({"name": name, "version": meta["version"], "reported_license": license_value, "reason": "missing-or-unknown-license-metadata"})
(root / "license-review-required.json").write_text(json.dumps({
    "status": "REVIEW_REQUIRED" if review else "METADATA_COMPLETE_REQUIRES_HUMAN_REVIEW",
    "unresolved_count": len(review),
    "unresolved": review,
    "note": "Package metadata is not legal approval. Verify upstream license text, notices, model terms and redistribution scope."
}, indent=2), encoding="utf-8")

venv = Path("whisperx-runtime-audit") / "lock-validation-venv"
import subprocess
subprocess.run([sys.executable, "-m", "venv", str(venv)], check=True)
py = venv / "Scripts" / "python.exe"
subprocess.run([str(py), "-m", "pip", "install", "--no-index", "--find-links", str(wheel_dir.resolve()), "--require-hashes", "-r", str((root / "requirements-windows-py311-cpu-candidate.lock").resolve())], check=True)
subprocess.run([str(py), "-m", "pip", "check"], check=True)
subprocess.run([str(py), "-c", "import torch, torchaudio, torchvision, whisperx; assert torch.__version__.endswith('+cpu'); assert torchaudio.__version__.endswith('+cpu'); assert torchvision.__version__.endswith('+cpu'); assert not torch.cuda.is_available(); print(torch.__version__, torchaudio.__version__, torchvision.__version__)"], check=True)
print(f"LOCK_CANDIDATE_OK packages={len(manifest)} wheels={len(manifest)} unresolved_licenses={len(review)}")
'@ | python -
if ($LASTEXITCODE -ne 0) { throw "Hashed lock candidate validation failed" }
