# Optional, interactive repair only. Never executed by the launcher.
$ErrorActionPreference='Stop'
$folder=New-Item -Type Directory -Path (Join-Path $env:TEMP ([guid]::NewGuid().ToString()))
try {
    $path=Join-Path $folder.FullName 'vc_redist.x64.exe'
    Invoke-WebRequest -UseBasicParsing -Uri 'https://aka.ms/vc14/vc_redist.x64.exe' -OutFile $path
    $sig=Get-AuthenticodeSignature -FilePath $path
    if($sig.Status -ne 'Valid' -or $sig.SignerCertificate.Subject -notmatch '(^|, )O=Microsoft Corporation(,|$)'){throw 'Invalid Microsoft signature'}
    Write-Host $sig.SignerCertificate.Subject (Get-FileHash $path).Hash
    if((Read-Host 'Open Microsoft x64 setup for installation/repair? Type SIM') -eq 'SIM'){
        $process=Start-Process -FilePath $path -PassThru -Wait
        Write-Host 'Setup result' $process.ExitCode
        if($process.ExitCode -notin 0,3010){throw 'Setup incomplete'}
        if($process.ExitCode -eq 3010){Write-Host 'Restart required';return}
        & "$PSScriptRoot/native.ps1"
        $check=Get-Content "$PSScriptRoot/native.json" -Raw | ConvertFrom-Json
        if(@($check.probes|Where-Object ready).Count -ne 2){throw 'NoAVX not ready'}
        & "$PSScriptRoot/verify.ps1"
    }
} finally { Remove-Item $folder.FullName -Force -Recurse }
