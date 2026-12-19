# Original-signal-only Windows process loopback qualification.
# The two source processes are created by this script; no external PID accepted.
param([string]$Output=(Join-Path $PSScriptRoot 'probe-result.json'))
$ErrorActionPreference='Stop'
$sample=Join-Path $PSScriptRoot 'ApplicationLoopback.exe'
if(!(Test-Path $sample)){throw 'ApplicationLoopback.exe missing'}
$dir=Join-Path ([IO.Path]::GetTempPath()) ('LyravoxenProbe-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $dir | Out-Null
$children=@()
$cases=@()
$result=[ordered]@{schema='lyravoxen-process-probe-v224';os=[Environment]::OSVersion.VersionString;build=(Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\Windows NT\CurrentVersion').CurrentBuildNumber;source='generated tones only';driverVerified=$false;youtubeTest=$false;projectionAuthority=$false;status='unverified'}
try{
  @'
param([int]$Hz,[string]$Ready)
$ErrorActionPreference='Stop'
Add-Type -TypeDefinition @"
using System;
using System.IO;
using System.Media;
public static class Tone {
 public static void Play(int hz,string ready){
  const int rate=44100, count=rate*40;
  using(var m=new MemoryStream()){
   using(var w=new BinaryWriter(m,System.Text.Encoding.ASCII,true)){
    w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));w.Write(36+count*2);
    w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));w.Write(16);w.Write((short)1);w.Write((short)1);
    w.Write(rate);w.Write(rate*2);w.Write((short)2);w.Write((short)16);
    w.Write(System.Text.Encoding.ASCII.GetBytes("data"));w.Write(count*2);
    for(int i=0;i<count;i++)w.Write((short)(32767*.09*Math.Sin(2*Math.PI*hz*i/rate)));
   }
   m.Position=0;
   using(var player=new SoundPlayer(m)){player.Load();File.WriteAllText(ready,"ready");player.PlaySync();}
  }
 }
}
"@
[Tone]::Play($Hz,$Ready)
'@ | Set-Content (Join-Path $dir 'tone.ps1') -Encoding UTF8
  Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Collections.Generic;
public static class ProbeMetric {
 public static double[] Analyze(string file,int expected,int other){
  using(var r=new BinaryReader(File.OpenRead(file))){
   if(new string(r.ReadChars(4))!="RIFF")throw new InvalidDataException("RIFF");
   r.ReadUInt32();if(new string(r.ReadChars(4))!="WAVE")throw new InvalidDataException("WAVE");
   int rate=0,channels=0,bits=0,fmt=0;long start=0;uint bytes=0;
   while(r.BaseStream.Position+8<=r.BaseStream.Length){
    string key=new string(r.ReadChars(4));uint size=r.ReadUInt32();long pos=r.BaseStream.Position;
    if(pos+size>r.BaseStream.Length)throw new InvalidDataException("chunk");
    if(key=="fmt "){fmt=r.ReadUInt16();channels=r.ReadUInt16();rate=r.ReadInt32();r.ReadInt32();r.ReadUInt16();bits=r.ReadUInt16();}
    if(key=="data"){start=pos;bytes=size;break;}
    r.BaseStream.Position=pos+size+(size%2);
   }
   if(fmt!=1||bits!=16||channels<1||channels>2||rate!=44100||start==0)throw new InvalidDataException("format");
   long n=bytes/(2*channels);if(n>rate*12)throw new InvalidDataException("limit");
   r.BaseStream.Position=start;
   int good=0,windows=0;double sumR=0,sumA=0,sumB=0;
   for(long offset=0;offset+rate<=n;offset+=rate){
    double power=0,ar=0,ai=0,br=0,bi=0;
    for(int i=0;i<rate;i++){
     double x=0;for(int c=0;c<channels;c++)x+=r.ReadInt16()/32768.0/channels;
     power+=x*x;
     double a=2*Math.PI*expected*i/rate,b=2*Math.PI*other*i/rate;
     ar+=x*Math.Cos(a);ai+=x*Math.Sin(a);br+=x*Math.Cos(b);bi+=x*Math.Sin(b);
    }
    double rms=Math.Sqrt(power/rate),target=2*Math.Sqrt(ar*ar+ai*ai)/rate,foreign=2*Math.Sqrt(br*br+bi*bi)/rate;
    windows++;sumR+=rms;sumA+=target;sumB+=foreign;
    if(rms>=.004&&target>=.003&&foreign<=Math.Max(.0005,target*.05))good++;
   }
   return new[]{(double)windows,(double)good,windows==0?0:sumR/windows,windows==0?0:sumA/windows,windows==0?0:sumB/windows};
  }
 }
}
'@
  foreach($hz in @(440,1000)){
    $ready=Join-Path $dir "ready-$hz"
    $script=Join-Path $dir 'tone.ps1'
    $child=Start-Process "$env:WINDIR\System32\WindowsPowerShell\v1.0\powershell.exe" -ArgumentList "-NoProfile -File `"$script`" -Hz $hz -Ready `"$ready`"" -PassThru -WindowStyle Hidden
    $children+=@([pscustomobject]@{Hz=$hz;Process=$child;Ready=$ready})
  }
  $deadline=[DateTime]::UtcNow.AddSeconds(20)
  while(@($children|Where-Object{!(Test-Path $_.Ready)}).Count -gt 0 -and [DateTime]::UtcNow -lt $deadline){Start-Sleep -Milliseconds 200}
  if(@($children|Where-Object{!(Test-Path $_.Ready) -or $_.Process.HasExited}).Count -gt 0){throw 'original source unavailable'}
  Start-Sleep -Milliseconds 750
  foreach($source in $children){
    $other=if($source.Hz -eq 440){1000}else{440}
    if(@($children|Where-Object{$_.Process.HasExited}).Count -gt 0){throw 'source exited before capture'}
    $wav=Join-Path $dir "probe-$($source.Hz).wav"
    # Only own child PIDs; separate capture process for each case.
    $stdout=Join-Path $dir "stdout-$($source.Hz).txt"
    $stderr=Join-Path $dir "stderr-$($source.Hz).txt"
    $capture=Start-Process -FilePath $sample -ArgumentList "$($source.Process.Id) includetree `"$wav`"" -RedirectStandardOutput $stdout -RedirectStandardError $stderr -PassThru -WindowStyle Hidden
    if(!$capture.WaitForExit(18000)){Stop-Process -Id $capture.Id -Force -ErrorAction SilentlyContinue;throw 'capture timeout'}
    $capture.Refresh()
    $exit=$capture.ExitCode
    $log=(Get-Content $stdout,$stderr -Raw -ErrorAction SilentlyContinue | Out-String)
    $case=[ordered]@{hz=$source.Hz;otherHz=$other;exit=$exit;sampleCompleted=($exit -eq 0 -and $log -match 'Capturing 10 seconds' -and $log -match 'Finished\.' -and $log -notmatch 'Failed');metrics=$null;passed=$false}
    if($case.sampleCompleted -and (Test-Path $wav)){
      $m=[ProbeMetric]::Analyze($wav,$source.Hz,$other)
      $case.metrics=[ordered]@{windows=$m[0];isolatedWindows=$m[1];meanRms=$m[2];meanTargetAmplitude=$m[3];meanOtherAmplitude=$m[4]}
      $case.passed=($m[0] -ge 5 -and $m[1] -ge 5 -and $m[1] -ge .8*$m[0])
    }else{$case.diagnostic=$log.Substring(0,[Math]::Min($log.Length,1000))}
    $cases+=@($case)
  }
  $result.driverVerified=(@($cases|Where-Object{$_.passed}).Count -eq 2)
  $result.status=if($result.driverVerified){'isolated_original_signals'}else{'not_qualified'}
}catch{$result.status='unavailable';$result.error=$_.Exception.Message}
finally{
  foreach($s in $children){if(!$s.Process.HasExited){Stop-Process -Id $s.Process.Id -Force -ErrorAction SilentlyContinue}}
  Remove-Item $dir -Recurse -Force -ErrorAction SilentlyContinue
  $result.cases=$cases
  $result.temporaryFilesRemoved=!(Test-Path $dir)
  $json=$result|ConvertTo-Json -Depth 8
  Set-Content -LiteralPath $Output -Value $json -Encoding UTF8
  Write-Output "V224_PROCESS_PROBE $($result|ConvertTo-Json -Depth 8 -Compress)"
}
