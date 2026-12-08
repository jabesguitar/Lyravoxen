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
$runtimeBytes = [long](Read-Constant 'RuntimeBytes\s*=\s*(\d+)' "RuntimeBytes")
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

$firewallRuleNames = [System.Collections.Generic.List[string]]::new()
$previousNoProxy = $env:NO_PROXY
$previousNoProxyLower = $env:no_proxy
$remoteRanges = @(
    "0.0.0.0/2",
    "64.0.0.0/3",
    "96.0.0.0/4",
    "112.0.0.0/5",
    "120.0.0.0/6",
    "124.0.0.0/7",
    "126.0.0.0/8",
    "128.0.0.0/1",
    "::/0"
)
$programPaths = @(
    $server.FullName,
    (Get-Command dotnet).Source,
    (Get-Process -Id $PID).Path
) | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -Unique

try {
    foreach ($programPath in $programPaths) {
        $ruleName = "Lyravoxen-LocalChat-OfflineSmoke-$PID-" + [IO.Path]::GetFileNameWithoutExtension($programPath)
        New-NetFirewallRule -DisplayName $ruleName -Direction Outbound -Action Block -Program $programPath -RemoteAddress $remoteRanges -Profile Any -Enabled True | Out-Null
        $firewallRuleNames.Add($ruleName)
        Write-Host "OFFLINE_EGRESS_BLOCK_ACTIVE: $programPath"
    }

    $env:NO_PROXY = "127.0.0.1,localhost"
    $env:no_proxy = $env:NO_PROXY

    $probe = [System.Net.Sockets.TcpClient]::new()
    try {
        $probeTask = $probe.ConnectAsync("1.1.1.1", 443)
        $connected = $probeTask.Wait(3000) -and $probe.Connected
        if ($connected) { throw "A saída externa permaneceu disponível durante o teste offline." }
        Write-Host "OFFLINE_NETWORK_EGRESS_BLOCKED_OK"
    }
    catch {
        if ($_.Exception.Message -like "*saída externa permaneceu disponível*") { throw }
        Write-Host "OFFLINE_NETWORK_EGRESS_BLOCKED_OK"
    }
    finally {
        $probe.Dispose()
    }

    Push-Location $repoRoot
    try {
        & dotnet run --project tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj -c Release --no-build -- --local-chat-inference-smoke
        if ($LASTEXITCODE -ne 0) { throw "Smoke test de inferência local falhou com exit code $LASTEXITCODE." }
    }
    finally {
        Pop-Location
    }
}
finally {
    foreach ($ruleName in $firewallRuleNames) {
        Remove-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue | Out-Null
    }
    if ($null -eq $previousNoProxy) { Remove-Item Env:NO_PROXY -ErrorAction SilentlyContinue } else { $env:NO_PROXY = $previousNoProxy }
    if ($null -eq $previousNoProxyLower) { Remove-Item Env:no_proxy -ErrorAction SilentlyContinue } else { $env:no_proxy = $previousNoProxyLower }
}
