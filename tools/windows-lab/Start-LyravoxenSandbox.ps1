# Run only from a clean test kit and an extracted Principal portable build.
[CmdletBinding()]
param([Parameter(Mandatory=$true)][string]$AppPath,[string]$EvidenceRoot=(Join-Path $env:USERPROFILE 'Documents\Lyravoxen-Lab'))
$ErrorActionPreference='Stop'
$app=(Resolve-Path -LiteralPath $AppPath).Path
$kit=$PSScriptRoot
if (-not (Test-Path -LiteralPath (Join-Path $app 'Lyravoxen.exe') -PathType Leaf)) {throw 'Informe a pasta extraída do aplicativo, não o ZIP.'}
if (-not (Test-Path -LiteralPath (Join-Path $kit 'Lyravoxen.DesktopUiSmokeTests.exe') -PathType Leaf)) {throw 'Kit de testes incompleto.'}
$manifest=Join-Path $kit 'app-manifest.json'
if (Test-Path -LiteralPath $manifest) {
  . (Join-Path $kit 'NativeLabManifest.ps1')
  $sha=(Get-Content -LiteralPath (Join-Path $kit 'source-sha.txt') -Raw).Trim()
  Test-NativeLabManifest $app $manifest $sha | Out-Null
} else { Write-Warning 'Kit antigo sem manifesto; execução apenas diagnóstica, sem identidade binária confirmada.' }
$sandbox=Join-Path $env:WINDIR 'System32\WindowsSandbox.exe'
if (-not (Test-Path -LiteralPath $sandbox)) {throw 'Windows Sandbox não está disponível/ativado. Não será instalado automaticamente.'}
$evidence=Join-Path $EvidenceRoot ([guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $evidence -Force | Out-Null
function XmlEscape([string]$value){[System.Security.SecurityElement]::Escape($value)}
$appXml=XmlEscape $app
$kitXml=XmlEscape $kit
$evidenceXml=XmlEscape $evidence
$config=@"
<Configuration>
  <Networking>Enable</Networking>
  <AudioInput>Disable</AudioInput>
  <VideoInput>Disable</VideoInput>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <PrinterRedirection>Disable</PrinterRedirection>
  <MappedFolders>
    <MappedFolder><HostFolder>$appXml</HostFolder><SandboxFolder>C:\LabInput</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$kitXml</HostFolder><SandboxFolder>C:\LabKit</SandboxFolder><ReadOnly>true</ReadOnly></MappedFolder>
    <MappedFolder><HostFolder>$evidenceXml</HostFolder><SandboxFolder>C:\LabEvidence</SandboxFolder><ReadOnly>false</ReadOnly></MappedFolder>
  </MappedFolders>
  <LogonCommand><Command>powershell.exe -NoProfile -ExecutionPolicy Bypass -File C:\LabKit\Run-InSandbox.ps1</Command></LogonCommand>
</Configuration>
"@
$wsb=Join-Path $evidence 'Lyravoxen-Lab.wsb'
Set-Content -LiteralPath $wsb -Value $config -Encoding UTF8
Write-Host "Evidências serão gravadas em $evidence. Nenhuma biblioteca pessoal será mapeada."
Start-Process -FilePath $sandbox -ArgumentList ('"{0}"' -f $wsb)
