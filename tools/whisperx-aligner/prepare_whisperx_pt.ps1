[CmdletBinding()]
param(
    [switch]$Install,
    [switch]$PreparePortugueseModel,
    [switch]$OfflineVerify,
    [switch]$HashModelFiles,
    [string]$PythonVersion = "3.11",
    [string]$Root = (Join-Path $env:LOCALAPPDATA "Lyravoxen"),
    [string]$RepositoryRoot = (Split-Path -Parent (Split-Path -Parent $PSScriptRoot))
)
$ErrorActionPreference = "Stop"
$venv = Join-Path $Root "whisperx-env"
$python = Join-Path $venv "Scripts\python.exe"
$modelDir = Join-Path $Root "WhisperXModels"
$verifier = Join-Path $PSScriptRoot "verify_model.py"

New-Item -ItemType Directory -Force -Path $Root | Out-Null
Write-Host "Lyravoxen WhisperX pt-BR environment"
Write-Host "Root: $Root"
Write-Host "Python: $python"
Write-Host "Model: $modelDir"

function Refresh-ProcessPath {
    $machine = [Environment]::GetEnvironmentVariable("PATH", "Machine")
    $user = [Environment]::GetEnvironmentVariable("PATH", "User")
    $links = Join-Path $env:LOCALAPPDATA "Microsoft\WinGet\Links"
    $env:PATH = @($machine, $user, $links) -join [IO.Path]::PathSeparator
}

function Find-BasePython {
    $launcher = Get-Command py -ErrorAction SilentlyContinue
    if ($launcher) {
        $info = & py "-$PythonVersion" -c "import sys,struct; print(sys.executable + '|' + str(struct.calcsize('P')*8))" 2>$null
        if ($LASTEXITCODE -eq 0) { return $info }
    }
    $candidateRoot = Join-Path $env:LOCALAPPDATA "Programs\Python"
    if (Test-Path $candidateRoot) {
        $candidate = Get-ChildItem $candidateRoot -Directory -Filter "Python311*" -ErrorAction SilentlyContinue |
            Sort-Object Name -Descending | ForEach-Object { Join-Path $_.FullName "python.exe" } |
            Where-Object { Test-Path $_ } | Select-Object -First 1
        if ($candidate) {
            $info = & $candidate -c "import sys,struct; print(sys.executable + '|' + str(struct.calcsize('P')*8))"
            if ($LASTEXITCODE -eq 0) { return $info }
        }
    }
    return $null
}

$pythonInfo = Find-BasePython
if (-not $pythonInfo -and $Install) {
    $winget = Get-Command winget -ErrorAction SilentlyContinue
    if (-not $winget) { throw "O Windows não disponibilizou o App Installer (winget). Atualize o App Installer pela Microsoft Store e tente novamente." }
    Write-Host "Instalando Python 3.11 automaticamente para este usuário..."
    & winget install --id Python.Python.3.11 --exact --scope user --silent --accept-package-agreements --accept-source-agreements
    if ($LASTEXITCODE -ne 0) { throw "O Windows não conseguiu instalar Python 3.11 pelo winget." }
    Refresh-ProcessPath
    $pythonInfo = Find-BasePython
}
if (-not $pythonInfo) { throw "Python 3.11 64-bit não foi localizado após a instalação automática." }
if ($pythonInfo -notmatch "\|64$") { throw "É necessário Python 64-bit. Detectado: $pythonInfo" }
$basePython = ($pythonInfo -split "\|")[0]
Write-Host "Python base: $basePython"

if ($Install) {
    if (-not (Test-Path $python)) {
        & $basePython -m venv $venv
        if ($LASTEXITCODE -ne 0) { throw "Falha ao criar virtualenv." }
    }
    & $python -m pip install --upgrade pip
    if ($LASTEXITCODE -ne 0) { throw "Falha ao atualizar pip." }
    & $python -m pip install torch torchaudio --index-url https://download.pytorch.org/whl/cpu
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar PyTorch CPU." }
    & $python -m pip install whisperx psutil
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar WhisperX e psutil." }

    # A partially-created venv is repaired by rerunning the same idempotent install steps.
    & $python -m pip check
    if ($LASTEXITCODE -ne 0) { throw "O ambiente Python contém dependências incompatíveis. Execute novamente para reparar ou reinstale o ambiente WhisperX." }

    & $python -c "import torch, whisperx, psutil; assert torch.version.cuda is None, 'Expected CPU-only PyTorch'; print('WhisperX=' + str(getattr(whisperx, '__version__', 'installed')) + '; PyTorch=' + str(torch.__version__) + '; CUDA=' + str(torch.version.cuda) + '; psutil=' + str(psutil.__version__))"
    if ($LASTEXITCODE -ne 0) { throw "O teste de importação WhisperX/PyTorch CPU falhou. Execute novamente para reparar o ambiente." }
}

if (-not (Test-Path $python)) {
    throw "Ambiente virtual não encontrado. Execute novamente com -Install."
}
$ffmpeg = Get-Command ffmpeg -ErrorAction SilentlyContinue
if (-not $ffmpeg -and $Install) {
    $winget = Get-Command winget -ErrorAction SilentlyContinue
    if ($winget) {
        Write-Host "Instalando FFmpeg automaticamente..."
        & winget install --id Gyan.FFmpeg --exact --silent --accept-package-agreements --accept-source-agreements
        if ($LASTEXITCODE -eq 0) {
            Refresh-ProcessPath
            $ffmpeg = Get-Command ffmpeg -ErrorAction SilentlyContinue
            if (-not $ffmpeg) {
                $packages = Join-Path $env:LOCALAPPDATA "Microsoft\WinGet\Packages"
                $candidate = Get-ChildItem $packages -Filter ffmpeg.exe -File -Recurse -ErrorAction SilentlyContinue |
                    Select-Object -First 1
                if ($candidate) {
                    $env:PATH = (Split-Path $candidate.FullName) + [IO.Path]::PathSeparator + $env:PATH
                    $ffmpeg = Get-Command ffmpeg -ErrorAction SilentlyContinue
                }
            }
        }
    }
}
if (-not $ffmpeg) { throw "FFmpeg não foi localizado. A instalação automática não conseguiu concluir; instale FFmpeg e tente novamente." }
Write-Host "FFmpeg: $($ffmpeg.Source)"
Set-Content -Path (Join-Path $Root "ffmpeg.path") -Value $ffmpeg.Source -Encoding utf8

if ($PreparePortugueseModel) {
    Write-Warning "Esta etapa pode acessar a internet para baixar o modelo pt. Verifique licença e espaço em disco."
    $oldHubOffline = $env:HF_HUB_OFFLINE
    $oldTransformersOffline = $env:TRANSFORMERS_OFFLINE
    try {
        Remove-Item Env:HF_HUB_OFFLINE -ErrorAction SilentlyContinue
        Remove-Item Env:TRANSFORMERS_OFFLINE -ErrorAction SilentlyContinue
        & $python $verifier --model-dir $modelDir
        if ($LASTEXITCODE -ne 0) { throw "Falha ao preparar/carregar modelo português." }
    } finally {
        if ($null -eq $oldHubOffline) { Remove-Item Env:HF_HUB_OFFLINE -ErrorAction SilentlyContinue }
        else { $env:HF_HUB_OFFLINE = $oldHubOffline }
        if ($null -eq $oldTransformersOffline) { Remove-Item Env:TRANSFORMERS_OFFLINE -ErrorAction SilentlyContinue }
        else { $env:TRANSFORMERS_OFFLINE = $oldTransformersOffline }
    }
}
if ($OfflineVerify) {
    $oldHub = $env:HF_HUB_OFFLINE
    $oldTransformers = $env:TRANSFORMERS_OFFLINE
    try {
        $env:HF_HUB_OFFLINE = "1"
        $env:TRANSFORMERS_OFFLINE = "1"
        $workerScript = Join-Path $PSScriptRoot "align.py"
        $verifyArgs = @($verifier, "--model-dir", $modelDir, "--offline",
            "--manifest-output", (Join-Path $Root "whisperx-pt-environment.json"),
            "--worker-script", $workerScript)
        if ($HashModelFiles) { $verifyArgs += "--hash-model-files" }
        & $python @verifyArgs
        if ($LASTEXITCODE -ne 0) { throw "Modelo pt não carregou em modo offline." }
    } finally {
        $env:HF_HUB_OFFLINE = $oldHub
        $env:TRANSFORMERS_OFFLINE = $oldTransformers
    }
}
Write-Host "Diagnóstico concluído. O app continua opt-in e NeedsReview; este script não altera a configuração do Lyravoxen.";
