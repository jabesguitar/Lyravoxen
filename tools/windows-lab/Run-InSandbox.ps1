# Runs only inside the explicitly launched Windows Sandbox.
$ErrorActionPreference='Stop'
$target=Join-Path $env:TEMP ('Lyravoxen-Lab-'+[guid]::NewGuid().ToString('N'))
$evidence='C:\LabEvidence'
try {
  New-Item -ItemType Directory -Path $target | Out-Null
  Copy-Item -Path 'C:\LabInput\*' -Destination $target -Recurse -Force
  $manifest='C:\LabKit\app-manifest.json'
  if (Test-Path -LiteralPath $manifest) {
    . 'C:\LabKit\NativeLabManifest.ps1'
    $sha=(Get-Content -LiteralPath 'C:\LabKit\source-sha.txt' -Raw).Trim()
    $identity=Test-NativeLabManifest $target $manifest $sha
  } else { $identity=[pscustomobject]@{manifestVerified=$false;note='Legacy kit, unverified package identity.'} }
  $identity | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $evidence 'app-integrity.json') -Encoding UTF8
  $test='C:\LabKit\Lyravoxen.DesktopUiSmokeTests.exe'
  $app=Join-Path $target 'Lyravoxen.exe'
  $args=@(('"{0}"' -f $app),'--youtube-lab',$evidence)
  $p=Start-Process -FilePath $test -ArgumentList $args -Wait -PassThru -RedirectStandardOutput (Join-Path $evidence 'lab.stdout.txt') -RedirectStandardError (Join-Path $evidence 'lab.stderr.txt')
  @{exitCode=$p.ExitCode; finishedUtc=[DateTime]::UtcNow.ToString('o'); note='Clock diagnostic only, not acoustic acceptance.'} | ConvertTo-Json | Set-Content (Join-Path $evidence 'lab-exit.json') -Encoding UTF8
} catch {
  @{errorType=$_.Exception.GetType().Name; finishedUtc=[DateTime]::UtcNow.ToString('o')} | ConvertTo-Json | Set-Content (Join-Path $evidence 'lab-exit.json') -Encoding UTF8
  throw
}
