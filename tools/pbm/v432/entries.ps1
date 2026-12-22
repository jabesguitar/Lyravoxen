using namespace System.Windows.Automation
$ErrorActionPreference='Stop'
Add-Type -AssemblyName UIAutomationClient,UIAutomationTypes,PresentationCore
$clock=[Diagnostics.Stopwatch]::StartNew()
$dir=$env:LYRAVOXEN_YOUTUBE_LAB_DIR
function Record-Stage($label) {
    $line="UI432 $env:ENTRY_ROUTE $env:ENTRY_ID $($clock.ElapsedMilliseconds)ms $label"
    Write-Host $line
    Add-Content -Encoding UTF8 -Path "$dir/steps.txt" -Value $line
}
function Wait-Element($parent,$property,$value,$timeout=15) {
    $end=$clock.Elapsed.TotalSeconds+$timeout
    $condition=[PropertyCondition]::new($property,$value)
    do {
        $item=$parent.FindFirst([TreeScope]::Descendants,$condition)
        if($item -and $item.Current.IsEnabled){return $item}
        Start-Sleep -Milliseconds 300
    } while($clock.Elapsed.TotalSeconds -lt $end)
    throw "indisponivel $value"
}
function Find-Control($key) {Wait-Element $main ([AutomationElement]::AutomationIdProperty) $key}
function Invoke-Control($item,$stage) {
    $item.GetCurrentPattern([InvokePattern]::Pattern).Invoke()
    Record-Stage $stage
    Start-Sleep -Milliseconds 500
}
function Select-Workspace($key) {
    (Find-Control $key).GetCurrentPattern([SelectionItemPattern]::Pattern).Select()
    Start-Sleep -Milliseconds 450
    if(!(Find-Control $key).GetCurrentPattern([SelectionItemPattern]::Pattern).Current.IsSelected){throw $key}
    Record-Stage $key
}
function Invoke-Named($name) {
    Invoke-Control (Wait-Element $main ([AutomationElement]::NameProperty) $name) $name
}
function Wait-MediaControl($type,$regex) {
    $end=$clock.Elapsed.TotalSeconds+17
    do {
        $all=$main.FindAll([TreeScope]::Descendants,[PropertyCondition]::new([AutomationElement]::ControlTypeProperty,$type))
        foreach($element in $all){
            if($element.Current.Name -match $regex -and $element.Current.IsEnabled){return $element}
        }
        Start-Sleep -Milliseconds 600
    } while($clock.Elapsed.TotalSeconds -lt $end)
    throw "sem controle acessivel $regex"
}
try {
    $process=Get-Process -Id $env:ENTRY_PROCESS
    for($i=0;$i -lt 80;$i++){
        $process.Refresh()
        if($process.MainWindowHandle -ne [IntPtr]::Zero -and (Test-Path "$dir/player-ready.txt")){break}
        Start-Sleep -Milliseconds 300
    }
    $main=[AutomationElement]::FromHandle($process.MainWindowHandle)
    Record-Stage "janela playerReady=$(Test-Path "$dir/player-ready.txt")"
    if($env:ENTRY_ROUTE -eq 'pedidos'){
        $button=Find-Control 'RequestsButton'
        for($i=0;$i -lt 40 -and $button.Current.Name -notmatch '\(1\)';$i++){Start-Sleep -Milliseconds 300}
        Record-Stage $button.Current.Name
        Invoke-Control $button 'Pedidos'
        $dialog=Wait-Element ([AutomationElement]::RootElement) ([AutomationElement]::NameProperty) 'Lyravoxen — Pedidos recebidos'
        if($dialog.Current.ProcessId -ne $process.Id){throw 'janela externa'}
        $prepare=Wait-Element $dialog ([AutomationElement]::NameProperty) '▶ Preparar próxima'
        Record-Stage 'pedido recebido'
        Invoke-Control $prepare 'Preparar próxima'
        $dialog.GetCurrentPattern([WindowPattern]::Pattern).Close()
    } elseif($env:ENTRY_ROUTE -eq 'proxima'){
        Select-Workspace 'NextMusicTab'
        (Find-Control 'YoutubeSearchBox').GetCurrentPattern([ValuePattern]::Pattern).SetValue("Chuva de Verão Cícero Nogueira playback $env:ENTRY_ID")
        Invoke-Named '⌕ Pesquisar'
        $hit=Wait-MediaControl ([ControlType]::Hyperlink) 'chuva de ver.o'
        Invoke-Control $hit 'abrir resultado'
        Start-Sleep -Seconds 3
        try {$null=Wait-MediaControl ([ControlType]::Button) '^(Pause|Pausar)( |$)'}
        catch {
            Invoke-Control (Wait-MediaControl ([ControlType]::Button) '^(Play|Reproduzir)( |$)') 'Reproduzir'
            $null=Wait-MediaControl ([ControlType]::Button) '^(Pause|Pausar)( |$)'
        }
        Record-Stage 'controle de pausa visível'
        Invoke-Named 'Copiar link'
        if((Get-Clipboard -Raw) -cnotmatch ("^https://(www\.)?youtube\.com/watch\?v="+$env:ENTRY_ID+"(&|$)")){throw 'link divergente'}
        Invoke-Named '▶ Preparar próxima'
        Start-Sleep -Seconds 6
        Invoke-Named '✓ Confirmar'
    }
    Select-Workspace 'LiveWorkspaceTab'
    if($env:ENTRY_ROUTE -eq 'aovivo'){
        (Find-Control 'YoutubeUrlBox').GetCurrentPattern([ValuePattern]::Pattern).SetValue("https://www.youtube.com/watch?v=$env:ENTRY_ID")
        Invoke-Control (Find-Control 'LoadYoutubeButton') 'Carregar YouTube'
        Invoke-Control (Wait-MediaControl ([ControlType]::Button) '^(Play|Reproduzir)( |$)') 'Reproduzir'
    }else{
        Invoke-Control (Find-Control 'PlayNextButton') 'Tocar próxima'
    }
    for($i=0;$i -lt 55;$i++){
        Start-Sleep -Seconds 1
        if((Test-Path "$dir/player-samples.jsonl") -and (Select-String -Quiet -Path "$dir/player-samples.jsonl" -SimpleMatch '"kind":"error"')){break}
    }
    Record-Stage 'fim observação'
    exit 0
}catch{
    Record-Stage ("interrompido "+$_.Exception.Message+" linha "+$_.InvocationInfo.ScriptLineNumber)
    exit 2
}
