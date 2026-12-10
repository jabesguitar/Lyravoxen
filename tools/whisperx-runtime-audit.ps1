# 14K.3A-3o.1 — disposable Windows x64 runtime resolution audit.
# This is diagnostic only: it does not modify the application installer or user runtime.
$ErrorActionPreference = "Stop"
$report = Join-Path $env:GITHUB_WORKSPACE "whisperx-runtime-audit"
New-Item -ItemType Directory -Force -Path $report | Out-Null
Start-Transcript -Path (Join-Path $report "install-transcript.txt") -Force

python --version
python -c "import struct,sys; assert struct.calcsize('P')*8 == 64; assert sys.version_info[:2] == (3,11); print('CPython',sys.version)"
python -m pip install --upgrade pip
# Resolve the complete WhisperX dependency graph first. WhisperX constrains the
# torch family, so pin the CPU wheels AFTER dependency resolution to prevent
# PyPI's CUDA-capable/default wheels from replacing the CPU build.
python -m pip install whisperx psutil pip-licenses
python -m pip install --force-reinstall --no-deps torch==2.8.0+cpu torchaudio==2.8.0+cpu torchvision==0.23.0+cpu --index-url https://download.pytorch.org/whl/cpu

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
pip-licenses --with-system --format=json --with-urls --with-license-file --output-file (Join-Path $report "licenses.json")
if ($LASTEXITCODE -ne 0) { throw "pip-licenses CLI failed" }

python -c "import torch, torchaudio, torchvision, whisperx, psutil; assert '+cpu' in torch.__version__, torch.__version__; assert '+cpu' in torchaudio.__version__, torchaudio.__version__; assert '+cpu' in torchvision.__version__, torchvision.__version__; assert not torch.cuda.is_available(); print('torch',torch.__version__,'cuda',torch.cuda.is_available()); print('torchaudio',torchaudio.__version__); print('torchvision',torchvision.__version__); print('whisperx',getattr(whisperx,'__version__','unknown')); print('psutil',psutil.__version__)"
if ($LASTEXITCODE -ne 0) { throw "WhisperX CPU smoke import/CPU assertion failed" }

Stop-Transcript
