# No installation or model download. Isolate the native process from the UI.
$ErrorActionPreference='Stop'
$probe=Join-Path $PSScriptRoot 'probe412'
$model=Join-Path $env:LOCALAPPDATA 'Lyravoxen\Models\ggml-base.bin'
$report=Join-Path $PSScriptRoot 'inference412.json'
$result=[ordered]@{ready=$false;model=(Test-Path -LiteralPath $model);kind='synthetic_pt_speech';state='checking'}
try {
    if(!$result.model){throw 'model_missing'}
    foreach($name in 'ggml-base-whisper.dll','ggml-cpu-whisper.dll','ggml-whisper.dll','whisper.dll'){
        $file='runtimes\noavx\win-x64\'+$name
        if((Get-FileHash (Join-Path $PSScriptRoot $file)).Hash -ne (Get-FileHash (Join-Path $probe $file)).Hash){throw 'native_mismatch'}
    }
    $result.state='running'
    $info=New-Object System.Diagnostics.ProcessStartInfo
    $info.FileName=Join-Path $probe 'speech.exe'
    $info.WorkingDirectory=$probe
    $info.Arguments='pt.wav "'+$model+'"'
    $info.UseShellExecute=$false
    $info.RedirectStandardOutput=$true
    $info.RedirectStandardError=$true
    $proc=[Diagnostics.Process]::Start($info)
    $out=$proc.StandardOutput.ReadToEndAsync()
    $err=$proc.StandardError.ReadToEndAsync()
    if(!$proc.WaitForExit(180000)){$proc.Kill();throw 'timeout'}
    $result.exit=$proc.ExitCode
    if($proc.ExitCode -ne 0 -or $out.Result -notmatch 'ASR390 CpuNoAvx tokens=(\d+) hits=(\d+)'){throw 'inference_failed'}
    $result.tokens=[int]$Matches[1]
    $result.hits=[int]$Matches[2]
    $result.ready=$true
    $result.state='recognized'
} catch {$result.state=$_.Exception.Message;throw}
finally {$result|ConvertTo-Json|Set-Content -LiteralPath $report -Encoding UTF8;Write-Host ($result|ConvertTo-Json -Compress)}
