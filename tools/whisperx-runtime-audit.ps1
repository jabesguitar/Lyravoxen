# 14K.3A-3o.1 — disposable Windows x64 runtime resolution audit.
# This is diagnostic only: it does not modify the application installer or user runtime.
$ErrorActionPreference = "Stop"
$report = Join-Path $env:GITHUB_WORKSPACE "whisperx-runtime-audit"
New-Item -ItemType Directory -Force -Path $report | Out-Null
Start-Transcript -Path (Join-Path $report "install-transcript.txt") -Force

python --version
python -c "import struct,sys; assert struct.calcsize('P')*8 == 64; assert sys.version_info[:2] == (3,11); print('CPython',sys.version)"
python -m pip install --upgrade pip
python -m pip install torch torchaudio --index-url https://download.pytorch.org/whl/cpu
python -m pip install whisperx psutil pip-licenses

python -m pip check
if ($LASTEXITCODE -ne 0) { throw "pip check failed" }

@'
import importlib.metadata as md
import json, platform, struct, sys
packages = {}
for dist in sorted(md.distributions(), key=lambda d: (d.metadata.get("Name") or "").lower()):
    name = dist.metadata.get("Name")
    if name:
        packages[name] = {
            "version": dist.version,
            "license": dist.metadata.get("License"),
            "requires_python": dist.metadata.get("Requires-Python"),
        }
payload = {
    "python": sys.version,
    "implementation": platform.python_implementation(),
    "platform": platform.platform(),
    "architecture_bits": struct.calcsize("P") * 8,
    "packages": packages,
}
with open("whisperx-runtime-audit/distributions.json", "w", encoding="utf-8") as f:
    json.dump(payload, f, indent=2, ensure_ascii=False)
'@ | python -

python -m pip freeze --all | Out-File -FilePath (Join-Path $report "pip-freeze.txt") -Encoding utf8
python -m pip-licenses --format=json --with-urls --with-license-file --output-file (Join-Path $report "licenses.json")
if ($LASTEXITCODE -ne 0) { throw "pip-licenses failed" }

python -c "import torch, torchaudio, whisperx, psutil; print('torch',torch.__version__,'cuda',torch.cuda.is_available()); print('torchaudio',torchaudio.__version__); print('whisperx',getattr(whisperx,'__version__','unknown')); print('psutil',psutil.__version__)"
if ($LASTEXITCODE -ne 0) { throw "WhisperX CPU smoke import failed" }

Stop-Transcript
