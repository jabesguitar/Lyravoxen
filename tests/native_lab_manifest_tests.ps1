$ErrorActionPreference = 'Stop'
. "$PSScriptRoot/../tools/windows-lab/NativeLabManifest.ps1"
$root = Join-Path ([IO.Path]::GetTempPath()) ('lyravoxen-manifest-' + [guid]::NewGuid().ToString('N'))
$sha = '0123456789abcdef0123456789abcdef01234567'
try {
    $app = Join-Path $root 'app'
    New-Item -ItemType Directory -Path $app -Force | Out-Null
    [IO.File]::WriteAllBytes((Join-Path $app 'Lyravoxen.exe'),[byte[]]@(1,2,3))
    [IO.File]::WriteAllBytes((Join-Path $app 'Lyravoxen.dll'),[byte[]]@(4,5,6))
    $nested = Join-Path $app 'nested'
    New-Item -ItemType Directory -Path $nested | Out-Null
    [IO.File]::WriteAllBytes((Join-Path $nested 'sample.bin'),[byte[]]@(7,8))
    $manifest = Join-Path $root 'manifest.json'
    New-NativeLabManifest $app $sha '42' $manifest
    $result = Test-NativeLabManifest $app $manifest $sha
    if (!$result.manifestVerified -or $result.fileCount -ne 3) { throw 'Positive manifest fixture failed.' }
    function Require-Rejected([scriptblock]$operation) {
        $rejected = $false
        try { & $operation | Out-Null } catch { $rejected = $true }
        if (!$rejected) { throw 'Invalid package was accepted.' }
    }
    Require-Rejected { Test-NativeLabManifest $app $manifest ('a' * 40) }
    [IO.File]::WriteAllBytes((Join-Path $app 'Lyravoxen.dll'),[byte[]]@(9,5,6))
    Require-Rejected { Test-NativeLabManifest $app $manifest $sha }
    [IO.File]::WriteAllBytes((Join-Path $app 'Lyravoxen.dll'),[byte[]]@(4,5,6))
    $extra = Join-Path $app 'extra.bin'
    [IO.File]::WriteAllBytes($extra,[byte[]]@(0))
    Require-Rejected { Test-NativeLabManifest $app $manifest $sha }
    Remove-Item -LiteralPath $extra
    Remove-Item -LiteralPath (Join-Path $nested 'sample.bin')
    Require-Rejected { Test-NativeLabManifest $app $manifest $sha }
    [IO.File]::WriteAllBytes((Join-Path $nested 'sample.bin'),[byte[]]@(7,8))
    $record = Get-Content -LiteralPath $manifest -Raw | ConvertFrom-Json
    $record.files = @($record.files) + @($record.files[0])
    $record | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $manifest -Encoding UTF8
    Require-Rejected { Test-NativeLabManifest $app $manifest $sha }
    Write-Host 'PASS: exact package inventory, SHA mismatch, changed same-length bytes, extra/missing files, duplicate path.'
}
finally { if (Test-Path -LiteralPath $root) { Remove-Item -LiteralPath $root -Recurse -Force } }
