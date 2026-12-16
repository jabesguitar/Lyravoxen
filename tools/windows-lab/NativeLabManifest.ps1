# Shared by hosted CI and the isolated Windows Sandbox; PowerShell 5.1 compatible.
function Get-NativeLabFileInventory([string]$AppPath) {
    $root = (Resolve-Path -LiteralPath $AppPath -ErrorAction Stop).Path.TrimEnd([char[]]@([char]92,[char]47))
    $rootInfo = Get-Item -LiteralPath $root -Force -ErrorAction Stop
    if (!$rootInfo.PSIsContainer -or ($rootInfo.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw 'Expected an ordinary application directory.'
    }
    $queue = New-Object 'System.Collections.Generic.Queue[string]'
    $queue.Enqueue($root)
    $files = New-Object 'System.Collections.Generic.List[object]'
    while ($queue.Count -gt 0) {
        foreach ($item in (Get-ChildItem -LiteralPath ($queue.Dequeue()) -Force -ErrorAction Stop)) {
            if ($item.Attributes -band [IO.FileAttributes]::ReparsePoint) { throw 'Application contains a reparse point.' }
            if ($item.PSIsContainer) { $queue.Enqueue($item.FullName); continue }
            if ($files.Count -ge 8192) { throw 'Application file inventory exceeds diagnostic limit.' }
            $relative = $item.FullName.Substring($root.Length + 1).Replace([char]92,[char]47)
            $files.Add([pscustomobject]@{
                path = $relative
                bytes = [long]$item.Length
                sha256 = (Get-FileHash -LiteralPath $item.FullName -Algorithm SHA256 -ErrorAction Stop).Hash.ToLowerInvariant()
            })
        }
    }
    if (!($files | Where-Object { $_.path -ceq 'Lyravoxen.exe' }) -or
        !($files | Where-Object { $_.path -ceq 'Lyravoxen.dll' })) { throw 'Expected published Principal executable and assembly.' }
    return @($files | Sort-Object path)
}
function New-NativeLabManifest([string]$AppPath, [string]$SourceSha, [string]$SourceRunId, [string]$ManifestPath) {
    if ($SourceSha -cnotmatch '^[0-9a-f]{40}$' -or $SourceRunId -notmatch '^[0-9]+$') {
        throw 'Expected explicit source SHA and workflow run ID.'
    }
    $files = @(Get-NativeLabFileInventory $AppPath)
    $record = [ordered]@{ schema = 1; sourceSha = $SourceSha; sourceRunId = $SourceRunId; files = $files }
    $record | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $ManifestPath -Encoding UTF8 -ErrorAction Stop
}
function Test-NativeLabManifest([string]$AppPath, [string]$ManifestPath, [string]$ExpectedSourceSha) {
    $file = Get-Item -LiteralPath $ManifestPath -Force -ErrorAction Stop
    if ($file.PSIsContainer -or ($file.Attributes -band [IO.FileAttributes]::ReparsePoint) -or
        $file.Length -gt 4194304) { throw 'Invalid lab manifest.' }
    $record = Get-Content -LiteralPath $ManifestPath -Raw -ErrorAction Stop | ConvertFrom-Json -ErrorAction Stop
    if ($record.schema -ne 1 -or $record.sourceSha -cnotmatch '^[0-9a-f]{40}$' -or
        $record.sourceRunId -notmatch '^[0-9]+$' -or $record.sourceSha -cne $ExpectedSourceSha -or
        $null -eq $record.files -or @($record.files).Count -gt 8192) { throw 'Manifest source/schema mismatch.' }
    $expected = @{}
    foreach ($entry in $record.files) {
        if ([string]::IsNullOrWhiteSpace($entry.path) -or $expected.ContainsKey($entry.path) -or
            $entry.sha256 -cnotmatch '^[0-9a-f]{64}$' -or $entry.bytes -lt 0) { throw 'Invalid or duplicate manifest file.' }
        $expected.Add($entry.path,$entry)
    }
    $actual = @(Get-NativeLabFileInventory $AppPath)
    if ($actual.Count -ne $expected.Count) { throw 'Published package file count differs from manifest.' }
    foreach ($entry in $actual) {
        if (!$expected.ContainsKey($entry.path)) { throw 'Published package path missing from manifest.' }
        $old = $expected[$entry.path]
        if ($old.path -cne $entry.path -or $old.bytes -ne $entry.bytes -or $old.sha256 -cne $entry.sha256) {
            throw ('Published package differs: ' + $entry.path)
        }
    }
    return [pscustomobject]@{ manifestVerified = $true; sourceSha = $record.sourceSha; sourceRunId = $record.sourceRunId;
        fileCount = $actual.Count; manifestSha256 = (Get-FileHash -LiteralPath $ManifestPath -Algorithm SHA256).Hash.ToLowerInvariant() }
}
