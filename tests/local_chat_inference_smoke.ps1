$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$servicePath = Join-Path $repoRoot "src/Lyravoxen.Desktop/Services/LocalChatRuntimeService.cs"
$serviceSource = Get-Content -LiteralPath $servicePath -Raw

function Read-Constant([string]$Pattern, [string]$Name) {
    $match = [regex]::Match($serviceSource, $Pattern)
    if (-not $match.Success) { throw "Não foi possível localizar a constante $Name em LocalChatRuntimeService.cs." }
    return $match.Groups[1].Value
}

$runtimeVersion = Read-Constant 'RuntimeVersion\s*=\s*"([^"]+)"' "RuntimeVersion"
$modelFileName = Read-Constant 'ModelPath\s*=>\s*Path\.Combine\(ModelDirectory,\s*"([^"]+)"\)' "ModelPath"
$runtimeUrl = Read-Constant 'RuntimeUrl\s*=\s*"([^"]+)"' "RuntimeUrl"
$runtimeSha = Read-Constant 'RuntimeSha256\s*=\s*"([a-fA-F0-9]{64})"' "RuntimeSha256"
$runtimeBytes = [long]((Read-Constant 'RuntimeBytes\s*=\s*([\d_]+)' "RuntimeBytes").Replace("_", ""))
$modelUrl = Read-Constant 'ModelUrl\s*=\s*"([^"]+)"' "ModelUrl"
$modelSha = Read-Constant 'ModelSha256\s*=\s*"([a-fA-F0-9]{64})"' "ModelSha256"

$cacheRoot = Join-Path $env:RUNNER_TEMP "lyravoxen-local-chat-cache"
$dataRoot = $cacheRoot
$localRoot = Join-Path $dataRoot "LocalChat"
$runtimeDirectory = Join-Path $localRoot ("llama.cpp-" + $runtimeVersion)
$modelDirectory = Join-Path $localRoot "models"
$runtimeArchive = Join-Path $cacheRoot ("llama-" + $runtimeVersion + "-bin-win-cpu-x64.zip")
$modelPath = Join-Path $modelDirectory $modelFileName

New-Item -ItemType Directory -Force -Path $cacheRoot, $localRoot, $modelDirectory | Out-Null

function Ensure-VerifiedDownload([string]$Url, [string]$Path, [string]$ExpectedSha, [long]$ExpectedBytes) {
    $valid = $false
    if (Test-Path -LiteralPath $Path) {
        $item = Get-Item -LiteralPath $Path
        $hash = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
        $sizeValid = ($ExpectedBytes -le 0) -or ($item.Length -eq $ExpectedBytes)
        $valid = $sizeValid -and ($hash -eq $ExpectedSha.ToLowerInvariant())
    }
    if (-not $valid) {
        Remove-Item -LiteralPath $Path -Force -ErrorAction SilentlyContinue
        Write-Host "Baixando artefato oficial para smoke test: $Url"
        Invoke-WebRequest -Uri $Url -OutFile $Path -MaximumRedirection 10 -TimeoutSec 7200
    }
    $item = Get-Item -LiteralPath $Path
    $hash = (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash.ToLowerInvariant()
    if (($ExpectedBytes -gt 0) -and ($item.Length -ne $ExpectedBytes)) {
        throw "Tamanho inesperado para $Path. Esperado=$ExpectedBytes, recebido=$($item.Length)."
    }
    if ($hash -ne $ExpectedSha.ToLowerInvariant()) {
        throw "SHA-256 inválido para $Path. Esperado=$ExpectedSha, recebido=$hash."
    }
    Write-Host "SHA-256 confirmado: $Path ($hash; $($item.Length) bytes)"
}

Ensure-VerifiedDownload $runtimeUrl $runtimeArchive $runtimeSha $runtimeBytes
Remove-Item -LiteralPath $runtimeDirectory -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force -Path $runtimeDirectory | Out-Null
Expand-Archive -LiteralPath $runtimeArchive -DestinationPath $runtimeDirectory -Force
$server = Get-ChildItem -LiteralPath $runtimeDirectory -Filter "llama-server.exe" -Recurse | Select-Object -First 1
if (-not $server) { throw "llama-server.exe não foi encontrado no pacote oficial verificado." }
$serverHash = (Get-FileHash -LiteralPath $server.FullName -Algorithm SHA256).Hash.ToLowerInvariant()
Set-Content -LiteralPath ($server.FullName + ".sha256") -Value $serverHash -NoNewline -Encoding ascii

Ensure-VerifiedDownload $modelUrl $modelPath $modelSha 0
if ((Get-Item -LiteralPath $modelPath).Length -le 300000000) {
    throw "Modelo Qwen3 local menor que o limite mínimo esperado."
}
$installedModelHash = (Get-FileHash -LiteralPath $modelPath -Algorithm SHA256).Hash.ToLowerInvariant()
if ($installedModelHash -ne $modelSha.ToLowerInvariant()) {
    throw "SHA-256 do modelo instalado diverge do artefato verificado."
}

$env:LYRAVOXEN_TEST_DATA_ROOT = $dataRoot
$historyPath = Join-Path $localRoot "history.json"
Remove-Item -LiteralPath $historyPath -Force -ErrorAction SilentlyContinue
Push-Location $repoRoot
try {
    & dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release --no-build -- --local-chat-inference-smoke
    if ($LASTEXITCODE -ne 0) { throw "Smoke test de inferência local falhou com exit code $LASTEXITCODE." }
}
finally {
    Pop-Location
}
