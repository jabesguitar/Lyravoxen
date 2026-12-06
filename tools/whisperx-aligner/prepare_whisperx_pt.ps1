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

$launcher = Get-Command py -ErrorAction SilentlyContinue
if (-not $launcher) { throw "Python Launcher (py.exe) não encontrado. Instale Python $PythonVersion 64-bit." }
$pythonInfo = & py "-$PythonVersion" -c "import sys,struct; print(sys.version.split()[0] + '|' + str(struct.calcsize('P')*8))" 2>$null
if ($LASTEXITCODE -ne 0) { throw "Python $PythonVersion não está instalado." }
if ($pythonInfo -notmatch "\|64$") { throw "É necessário Python 64-bit. Detectado: $pythonInfo" }

if ($Install) {
    if (-not (Test-Path $python)) {
        & py "-$PythonVersion" -m venv $venv
        if ($LASTEXITCODE -ne 0) { throw "Falha ao criar virtualenv." }
    }
    & $python -m pip install --upgrade pip
    if ($LASTEXITCODE -ne 0) { throw "Falha ao atualizar pip." }
    & $python -m pip install torch torchaudio --index-url https://download.pytorch.org/whl/cpu
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar PyTorch CPU." }
    & $python -m pip install whisperx psutil
    if ($LASTEXITCODE -ne 0) { throw "Falha ao instalar WhisperX e psutil." }
}

if (-not (Test-Path $python)) {
    throw "Ambiente virtual não encontrado. Execute novamente com -Install."
}
$ffmpeg = Get-Command ffmpeg -ErrorAction SilentlyContinue
if (-not $ffmpeg) { Write-Warning "ffmpeg.exe não está no PATH; instale FFmpeg antes de processar áudio." }
else { Write-Host "FFmpeg: $($ffmpeg.Source)" }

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
        $verifyArgs = @($verifier, "--model-dir", $modelDir, "--offline",
            "--manifest-output", (Join-Path $Root "whisperx-pt-environment.json"))
        if ($HashModelFiles) { $verifyArgs += "--hash-model-files" }
        & $python @verifyArgs
        if ($LASTEXITCODE -ne 0) { throw "Modelo pt não carregou em modo offline." }
    } finally {
        $env:HF_HUB_OFFLINE = $oldHub
        $env:TRANSFORMERS_OFFLINE = $oldTransformers
    }
}
Write-Host "Diagnóstico concluído. O app continua opt-in e NeedsReview; este script não altera a configuração do Lyravoxen.";
