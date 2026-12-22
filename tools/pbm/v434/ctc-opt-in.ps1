# Explicit optional preparation. Never called during playback or by startup.
$ErrorActionPreference='Stop'
$root=Join-Path $env:LOCALAPPDATA 'Lyravoxen\Models\CTC-PT'
if((Read-Host 'Preparar CTC-PT opcional usando Python 3.11 x64, PyTorch CPU e modelo local (vários GB)? Digite SIM') -cne 'SIM'){return}
function Invoke-CheckedPython($program, [string[]]$arguments) {
    & $program @arguments
    if($LASTEXITCODE -ne 0){throw "Python exit $LASTEXITCODE"}
}
New-Item -ItemType Directory -Force -Path $root | Out-Null
$runtime=Join-Path $root runtime434
$runner=Join-Path $runtime 'Scripts\python.exe'
if(!(Test-Path -LiteralPath $runner)){
    Invoke-CheckedPython 'py.exe' @('-3.11','-m','venv',$runtime)
}
Invoke-CheckedPython $runner @('-I','-c','import struct,sys;assert struct.calcsize("P")==8 and sys.version_info[:2]==(3,11)')
Invoke-CheckedPython $runner @('-I','-m','pip','install','--only-binary=:all:','--index-url','https://download.pytorch.org/whl/cpu','torch==2.8.0')
Invoke-CheckedPython $runner @('-I','-m','pip','install','--only-binary=:all:','numpy==1.26.4','transformers==4.57.6')
$files=@{
 'config.json'='ea1d581f043b854671b11d6b7db606e1ec5aafbfdd6b964c3f2f5975e335761c'
 'vocab.json'='66b0813833e1536fb028f675e10ceda8254e6ee400d8cfd48359f39982190696'
 'pytorch_model.bin'='c244caf8395a0c333bdc877e7b62ce5efea12ad8cfec0851c0fe6efb844b834e'
}
foreach($name in $files.Keys){
    $dest=Join-Path $root $name
    if(Test-Path -LiteralPath $dest){
        if((Get-FileHash -LiteralPath $dest).Hash -ne $files[$name]){throw "Divergencia em $name. Arquivo preservado."}
        continue
    }
    $temp=Join-Path $root ([guid]::NewGuid().ToString())
    try{
        Invoke-WebRequest -UseBasicParsing -Uri ("https://huggingface.co/jonatasgrosman/wav2vec2-large-xlsr-53-portuguese/resolve/main/"+$name) -OutFile $temp
        if((Get-FileHash $temp).Hash -ne $files[$name]){throw "SHA256 $name"}
        Move-Item -LiteralPath $temp -Destination $dest
    }finally{if(Test-Path $temp){Remove-Item -LiteralPath $temp}}
}
$env:HF_HUB_OFFLINE='1'
Invoke-CheckedPython $runner @('-I','-c',"import sys,torch;from transformers import Wav2Vec2ForCTC; m=Wav2Vec2ForCTC.from_pretrained(sys.argv[1],local_files_only=True,weights_only=True).eval();assert torch.isfinite(m(torch.zeros(1,16000)).logits).all()",$root)
Set-Content -Path (Join-Path $root enabled434) -Value 'opt-in' -Encoding ascii
Write-Host 'CTC-PT preparado. Inferencia CPU confirmada com silencio, sem qualificacao musical.'
