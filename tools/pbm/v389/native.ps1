# Run only against the trusted diagnostic package on Windows x64.
# No model, audio, network access, registry updates or additional runtimes.
[CmdletBinding()]
param(
    [string]$Package = $PSScriptRoot,
    [string]$Report = (Join-Path $PSScriptRoot 'native.json'),
    [ValidateSet('inventory','sequence','direct')][string]$Mode = 'inventory'
)
$ErrorActionPreference = 'Stop'
if ($env:OS -ne 'Windows_NT' -or ![Environment]::Is64BitProcess) {
    throw 'Run this diagnostic from a 64-bit Windows PowerShell or pwsh process.'
}
$Package = (Resolve-Path -LiteralPath $Package).ProviderPath
$dir = Join-Path $Package 'runtimes\noavx\win-x64'
$names = @('ggml-base-whisper.dll','ggml-cpu-whisper.dll','ggml-whisper.dll','whisper.dll')
if (-not ('LyraPeProbe' -as [type])) {
Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Collections.Generic;
public static class LyraPeProbe {
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true, ExactSpelling=true)]
    static extern IntPtr LoadLibraryExW(string path, IntPtr reserved, uint flags);
    [DllImport("kernel32.dll", ExactSpelling=true)]
    static extern uint SetErrorMode(uint flags);
    [DllImport("kernel32.dll", ExactSpelling=true, CharSet=CharSet.Ansi, SetLastError=true)]
    static extern IntPtr GetProcAddress(IntPtr handle, string name);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    delegate int Language([MarshalAs(UnmanagedType.LPStr)]string name);
    static IntPtr last;
    public static int Load(string path, bool siblingSearch) {
        SetErrorMode(0x8003);
        last=LoadLibraryExW(path,IntPtr.Zero,siblingSearch ? 0x900u : 0x800u);
        int error=Marshal.GetLastWin32Error();
        return last!=IntPtr.Zero ? 0 : (error==0 ? -1 : error);
    }
    public static int Portuguese() {
        IntPtr fn=GetProcAddress(last,"whisper_lang_id");
        if(fn==IntPtr.Zero) return -2;
        return ((Language)Marshal.GetDelegateForFunctionPointer(fn,typeof(Language)))("pt");
    }
    static int Offset(byte[] b,int table,int count,uint rva) {
        for(int i=0;i<count;i++) {
            int s=checked(table+40*i);
            uint va=BitConverter.ToUInt32(b,s+12);
            if(rva>=va && rva-va<BitConverter.ToUInt32(b,s+16))
                return checked((int)(BitConverter.ToUInt32(b,s+20)+(rva-va)));
        }
        throw new InvalidDataException("Import outside raw sections");
    }
    public static string[] Imports(string path) {
        byte[] b=File.ReadAllBytes(path);
        int pe=BitConverter.ToInt32(b,60);
        if(BitConverter.ToUInt16(b,0)!=0x5A4D || BitConverter.ToUInt32(b,pe)!=0x4550 ||
           BitConverter.ToUInt16(b,pe+4)!=0x8664 || BitConverter.ToUInt16(b,pe+24)!=0x20b)
            throw new InvalidDataException("Not AMD64 PE32+");
        int count=BitConverter.ToUInt16(b,pe+6);
        int table=checked(pe+24+BitConverter.ToUInt16(b,pe+20));
        uint rva=BitConverter.ToUInt32(b,pe+24+120);
        var names=new List<string>();
        if(rva==0) return names.ToArray();
        int d=Offset(b,table,count,rva);
        for(int i=0;i<1024;i++,d+=20) {
            uint name=BitConverter.ToUInt32(b,d+12);
            if(name==0) return names.ToArray();
            int start=Offset(b,table,count,name);
            int end=Array.IndexOf<byte>(b,0,start,Math.Min(260,b.Length-start));
            if(end<0) throw new InvalidDataException("Import name too long");
            names.Add(System.Text.Encoding.ASCII.GetString(b,start,end-start));
        }
        throw new InvalidDataException("Import table too large");
    }
}
'@
}
if ($Mode -ne 'inventory') {
    # Each mode runs in its own disposable child. Never unload between dependencies.
    if ($Mode -eq 'direct') { $names = @('whisper.dll') }
    foreach ($name in $names) {
        Write-Output "loading $name"
        $code = [LyraPeProbe]::Load((Join-Path $dir $name),($Mode -eq 'direct'))
        Write-Output "$name Win32=$code"
        if ($code -ne 0) { exit 1 }
    }
    # Observe the actual resolved module, even if multiple copies are present.
    try {
        $resolved=@([System.Diagnostics.Process]::GetCurrentProcess().Modules | Where-Object { $_.ModuleName -ieq 'vcomp140.dll' })
        if(!$resolved.Count){Write-Output 'VCOMP403 not-loaded'}
        foreach($m in $resolved){
            $location='other'
            if((Split-Path $m.FileName -Parent) -ieq [Environment]::SystemDirectory){$location='system32'}
            elseif((Split-Path $m.FileName -Parent) -ieq $dir){$location='noavx'}
            $digest=(Get-FileHash -LiteralPath $m.FileName -Algorithm SHA256).Hash
            Write-Output "VCOMP403 $location $digest"
        }
    } catch { Write-Output 'VCOMP403 unavailable' }
    Write-Output 'calling whisper_lang_id'
    $id = [LyraPeProbe]::Portuguese()
    Write-Output "pt=$id"
    if ($id -lt 0) { exit 2 }
    exit 0
}
$files = foreach ($name in $names) {
    $path = Join-Path $dir $name
    $item = [ordered]@{name=$name;sha256=$null;imports=@();error=$null}
    try {
        $item.sha256=(Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
        $item.imports = @(foreach ($dep in [LyraPeProbe]::Imports($path)) {
            if ($dep -notmatch '^[a-zA-Z0-9._+-]+$') { throw 'Invalid DLL name' }
            $local = Join-Path $dir $dep
            $root = Join-Path $Package $dep
            $sys = Join-Path ([Environment]::SystemDirectory) $dep
            [ordered]@{name=$dep;besideDll=(Test-Path -LiteralPath $local -PathType Leaf)
                packageRoot=(Test-Path -LiteralPath $root -PathType Leaf)
                system32=(Test-Path -LiteralPath $sys -PathType Leaf)
                apiSet=($dep -match '^(api|ext)-ms-')}
        })
    } catch { $item.error=$_.Exception.GetBaseException().GetType().Name }
    $item
}
$hostExe = if ($PSVersionTable.PSEdition -eq 'Core') { Join-Path $PSHOME 'pwsh.exe' }
           else { Join-Path $PSHOME 'powershell.exe' }
$results = foreach ($test in 'sequence','direct') {
    $info = New-Object System.Diagnostics.ProcessStartInfo
    $info.FileName=$hostExe
    $info.Arguments='-NoLogo -NoProfile -NonInteractive -File "'+$PSCommandPath+'" -Package "'+$Package.TrimEnd('\')+'" -Mode '+$test
    $info.UseShellExecute=$false
    $info.RedirectStandardOutput=$true
    $info.RedirectStandardError=$true
    $proc=[System.Diagnostics.Process]::Start($info)
    try {
        $lines=$proc.StandardOutput.ReadToEndAsync()
        $errors=$proc.StandardError.ReadToEndAsync()
        $timeout= -not $proc.WaitForExit(30000)
        if ($timeout) { $proc.Kill(); $proc.WaitForExit() }
        [ordered]@{mode=$test;timeout=$timeout;exitHex=('0x{0:X8}' -f $proc.ExitCode)
            trace=$lines.Result.Trim();hostError=($errors.Result.Length -gt 0)
            ready=(!$timeout -and $proc.ExitCode -eq 0 -and $lines.Result -match '(?m)^pt=[0-9]+\s*$')}
    } finally { $proc.Dispose() }
}
# Record only metadata for the official system runtime. No installation or DLL copying.
$openMpPath=Join-Path ([Environment]::SystemDirectory) 'vcomp140.dll'
$openMp=[ordered]@{system32=(Test-Path -LiteralPath $openMpPath -PathType Leaf)
    besideNoAvx=(Test-Path -LiteralPath (Join-Path $dir 'vcomp140.dll') -PathType Leaf)
    version=$null;sha256=$null;metadataError=$false}
if($openMp.system32){
    try {
        $openMp.version=(Get-Item -LiteralPath $openMpPath).VersionInfo.FileVersion
        $openMp.sha256=(Get-FileHash -LiteralPath $openMpPath -Algorithm SHA256).Hash
    } catch { $openMp.metadataError=$true }
}
# On Windows PowerShell 5 the intrinsics API may be absent. Null is not "unsupported".
$cpu=[ordered]@{avx=$null;avx2=$null;fma=$null;probe='not-available'}
try {
    $cpu.avx=[System.Runtime.Intrinsics.X86.Avx]::IsSupported
    $cpu.avx2=[System.Runtime.Intrinsics.X86.Avx2]::IsSupported
    $cpu.fma=[System.Runtime.Intrinsics.X86.Fma]::IsSupported
    $cpu.probe='dotnet-host'
} catch { }
$ompUsers=@(foreach($file in $files){
    if(@($file.imports | Where-Object { $_.name -ieq 'vcomp140.dll' }).Count){$file.name}
})
$failed=@($results | Where-Object { -not $_.ready })
$reason='probe-passed-no-inference'
if($failed.Count){
    $reason='unresolved-loader-or-host'
    if(@($failed | Where-Object { $_.timeout }).Count){$reason='probe-timeout'}
    elseif(@($failed | Where-Object { $_.exitHex -eq '0xC000001D' }).Count){$reason='illegal-instruction-investigate-cpu'}
    elseif(@($failed | Where-Object { $_.trace -match 'Win32=193\b' }).Count){$reason='bad-image-check-architecture'}
    elseif($ompUsers.Count -and !$openMp.system32 -and !$openMp.besideNoAvx -and
        @($failed | Where-Object { $_.trace -match 'Win32=126\b' }).Count){$reason='missing-vcomp140-candidate'}
}
Write-Host "NATIVE394 $reason OpenMP=$ompUsers"
$ctcDir=Join-Path $env:LOCALAPPDATA 'Lyravoxen\Models\CTC-PT'
$ctc=[ordered]@{
    modelPresent=(Test-Path -LiteralPath (Join-Path $ctcDir 'pytorch_model.bin'))
    optIn=(Test-Path -LiteralPath (Join-Path $ctcDir 'enabled434'))
    isolatedRuntime=(Test-Path -LiteralPath (Join-Path $ctcDir 'runtime434\Scripts\python.exe'))
    posteriorFiles=@(Get-ChildItem -LiteralPath $ctcDir -Filter '*.npz' -File -ErrorAction SilentlyContinue).Count
    inferenceVerified=$false
}
$receipt=[ordered]@{
    ctc434=$ctc
    diagnostic=$reason
    openMpImporters=$ompUsers
    cpu=$cpu
    openMp=$openMp
    logicalProcessors=[Environment]::ProcessorCount
    os=[Environment]::OSVersion.Version.ToString()
    powershell=$PSVersionTable.PSVersion.ToString()
    x64=$true
    files=@($files)
    probes=@($results)
    scope='Sequence uses ordered preload and System32. Direct uses DLL directory and System32. Static imports exclude delay loads. API sets can be virtual. Host preloaded modules may differ from the app. No inference or physical CPU certification.'
}
$receipt | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $Report -Encoding UTF8
$results | ForEach-Object { Write-Host $_.mode $_.exitHex $_.trace }
