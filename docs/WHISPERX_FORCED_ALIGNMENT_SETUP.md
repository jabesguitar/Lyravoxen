# WhisperX Forced Alignment — optional local setup

Status: experimental, opt-in, CPU-only, Portuguese language code `pt`. This worker is not required by the base Lyravoxen installer.

## Safety and behavior

- The Python environment and alignment model are installed separately by the operator. The app does not bundle Python, PyTorch, WhisperX or model weights.
- The worker receives a local audio file and the exact lyric text entered in Lyravoxen.
- Runtime environment forces Hugging Face and Transformers offline mode. Missing model files cause a clear failure; there is no automatic model download.
- The worker is launched as a child process with a configurable timeout, low process priority, two CPU threads and process-tree cancellation.
- Output must pass protocol, word-count, duration, ordering, overlap and lexical-coverage checks.
- Acoustic alignment score is stored separately from lexical coverage. Neither is treated as a probability.
- Results are always saved as NeedsReview. The worker never approves or applies a profile automatically.
- The automatic hook runs only when the current item has an accessible local audio file. YouTube streams without a local file continue using the existing ASR/tap-sync path.

## Install the optional environment

Use a dedicated Python 3.10/3.11 64-bit virtual environment. Install CPU PyTorch first, then WhisperX:

```powershell
py -3.11 -m venv "$env:LOCALAPPDATA\Lyravoxen\whisperx-env"
& "$env:LOCALAPPDATA\Lyravoxen\whisperx-env\Scripts\python.exe" -m pip install --upgrade pip
& "$env:LOCALAPPDATA\Lyravoxen\whisperx-env\Scripts\python.exe" -m pip install torch torchaudio --index-url https://download.pytorch.org/whl/cpu
& "$env:LOCALAPPDATA\Lyravoxen\whisperx-env\Scripts\python.exe" -m pip install whisperx
```

Install FFmpeg separately and make sure `ffmpeg.exe` is available in PATH.

## Cache the Portuguese alignment model explicitly

Choose a model directory with enough free space. The following command is an explicit, one-time model preparation action and may access the internet to cache the Portuguese alignment model:

```powershell
$python = "$env:LOCALAPPDATA\Lyravoxen\whisperx-env\Scripts\python.exe"
$modelDir = "$env:LOCALAPPDATA\Lyravoxen\WhisperXModels"
New-Item -ItemType Directory -Force -Path $modelDir | Out-Null
& $python -c "import whisperx; whisperx.load_align_model(language_code='pt', device='cpu', model_dir=r'$modelDir')"
```

Review the license and terms of the selected pretrained alignment model separately from the WhisperX software license. Do not redistribute model weights unless their terms permit it.

## Enable the backend

Create or edit:

`%APPDATA%\Lyravoxen\whisperx-alignment.json`

Example:

```json
{
  "enabled": true,
  "pythonExecutable": "C:\\Users\\YOUR_USER\\AppData\\Local\\Lyravoxen\\whisperx-env\\Scripts\\python.exe",
  "modelDirectory": "C:\\Users\\YOUR_USER\\AppData\\Local\\Lyravoxen\\WhisperXModels",
  "timeoutMinutes": 20
}
```

Replace the example paths with the actual paths on the computer. To disable the backend, set `enabled` to `false` or remove the configuration file.

## Runtime flow

When automatic recognition is stopped for a local audio item with lyric text, Lyravoxen checks this configuration. If enabled, it tries the local WhisperX worker before saving the word-level draft. A successful result replaces the experimental ASR token timestamps, stores per-word alignment scores and lexical coverage, and remains NeedsReview. If the worker is missing, times out, returns incomplete data or fails validation, the original ASR draft is retained.

The first test with a real Portuguese singing recording must be reviewed manually for repeated choruses, ad-libs, instrumental breaks, backing vocals, tempo changes and pronunciation variants. A green CI run validates the protocol and guards, not musical accuracy.

## Automated Windows preparation and offline verification

The repository now provides `tools/whisperx-aligner/prepare_whisperx_pt.ps1` and `verify_model.py`. Run PowerShell from the repository:

```powershell
# Create the dedicated venv and install CPU PyTorch + WhisperX
.\tools\whisperx-aligner\prepare_whisperx_pt.ps1 -Install

# One-time explicit model cache step; may access the network
.\tools\whisperx-aligner\prepare_whisperx_pt.ps1 -PreparePortugueseModel

# Verify model loading with Hugging Face/Transformers offline flags
.\tools\whisperx-aligner\prepare_whisperx_pt.ps1 -OfflineVerify
```

The script is opt-in: without switches it only diagnoses prerequisites. It does not enable the app backend or change the app configuration. Confirm FFmpeg is installed and on PATH. Review model license/terms and available disk space before preparation. A successful offline check proves the cached model can load without network access; it does not prove alignment accuracy on singing.

## Telemetria de execução do worker

O worker local agora devolve `resources.cpu_percent`, `resources.ram_mb` e `resources.elapsed_seconds`. CPU é estimativa média do tempo de CPU do processo dividido pelo tempo decorrido; RAM é RSS observado após alinhamento (não pico de memória). `psutil` é instalado pelo script de preparação; se a telemetria de CPU/RAM não estiver disponível, esses campos permanecem null e não devem ser tratados como zero. O cliente C# preserva os três campos em `WhisperXAlignmentResult.Resources` e rejeita valores negativos/não finitos.

## Identidade explícita do modelo de alinhamento pt

Worker e verificador agora fixam o modelo de alinhamento português `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`, em vez de depender apenas do mapeamento padrão mutável do WhisperX. O repositório oficial WhisperX lista esse modelo para o código de idioma `pt`. A preparação deve registrar a versão/hash dos pesos realmente baixados, a licença e a data; a disponibilidade do modelo não é prova de qualidade em canto. Fonte de implementação: https://github.com/m-bain/whisperX/blob/main/whisperx/alignment.py

O passo `-OfflineVerify` grava `%LOCALAPPDATA%\Lyravoxen\whisperx-pt-environment.json` com timestamp UTC, Python, PyTorch, WhisperX, identificador do alinhador e caminho do cache. Para calcular SHA-256 consolidado dos arquivos do modelo (pode levar algum tempo), execute `-OfflineVerify -HashModelFiles`; o manifesto inclui hash da pasta, quantidade de arquivos e bytes totais. Guarde o manifesto junto dos relatórios de avaliação, fora do repositório se contiver caminhos locais.
## Fluxo recomendado atual — preparação pelo aplicativo

O procedimento manual descrito nas seções históricas acima foi mantido apenas como referência técnica/diagnóstico. Para uso normal, NÃO é necessário abrir PowerShell, editar JSON nem executar comandos manualmente.

Use Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente. O app inicia o script incluído no pacote, instala Python 3.11/FFmpeg via WinGet quando necessário, prepara o ambiente virtual, instala PyTorch CPU/WhisperX/psutil, valida dependências com `pip check`, executa smoke import de torch/whisperx/psutil e confirma que PyTorch é CPU-only. Em seguida prepara o modelo pt fixado, gera o manifesto com hash e exige verificação offline antes de gravar `enabled=true`.

A preparação pode exigir internet e vários GB livres na primeira execução. Se o processo for interrompido, o mesmo assistente pode ser executado novamente para reparar o ambiente virtual. O estado de prontidão rejeita manifesto ausente/malformado, idioma ou dispositivo incorretos, modelo diferente, cache divergente, modo não offline ou FFmpeg ausente. Todo alinhamento continua NeedsReview.

## Setup integrado no instalável e no portable (Lote 44)

Não é mais necessário abrir PowerShell ou copiar comandos manualmente. Nos pacotes Windows, abra Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente e confirme a preparação. O aplicativo executa o script empacotado, exibe o andamento textual, permite cancelar e só habilita o worker após verificar o modelo em modo offline.

A preparação tenta instalar Python 3.11 e FFmpeg para o usuário via WinGet quando não encontrados. Depois cria o ambiente isolado, instala PyTorch CPU, WhisperX e psutil, prepara o modelo pt fixado e gera o manifesto whisperx-pt-environment.json com hash. A primeira execução exige internet e espaço em disco de vários GB; o modelo é baixado na máquina do usuário, não embutido nos pacotes.

- Instalável: ambiente em %LOCALAPPDATA%\Lyravoxen; configuração em %APPDATA%\Lyravoxen\whisperx-alignment.json.
- Portable: o ZIP contém lyravoxen.portable; se a pasta for gravável, ambiente e configuração ficam em data/ai-runtime. Se não for gravável, o ambiente usa %LOCALAPPDATA%\Lyravoxen.
- Pré-requisito automático: WinGet/App Installer. Se estiver ausente ou indisponível, a interface informa o motivo; esse cenário ainda precisa de validação em máquinas Windows 10/11 reais.
- A preparação verifica disponibilidade do ambiente, não precisão musical. Todo resultado continua NeedsReview.
O assistente também registra o caminho absoluto de ffmpeg.exe em ffmpeg.path e o cliente injeta esse diretório no PATH do worker. Isso permite usar o FFmpeg instalado pelo WinGet mesmo que o processo principal do Lyravoxen tenha iniciado antes da instalação.
Ajuste do provisionamento FFmpeg: usar o pacote WinGet Gyan.FFmpeg (sem --scope explícito), cujo manifesto cria o alias de comando ffmpeg. O pacote Gyan.FFmpeg.Shared não é mais usado. A instalação segue via WinGet com validação do executável localizado.


## Estado do pacote final — 2026-12-06

O Run #2332 / `47728745464` compilou e publicou com sucesso o instalador Windows x64 (`16021320963`), o build x64 (`16020557142`) e o portable ZIP (`16020267588`). O workflow verificou explicitamente a presença dos assets `align.py`, `prepare_whisperx_pt.ps1` e `verify_model.py` no pacote. A preparação do WhisperX/modelo não é parte do build e deve ser feita uma vez no PC de teste; requer internet para instalação/cache inicial e espaço livre de vários GB. Depois execute `-OfflineVerify -HashModelFiles`; somente então o runner aceita o manifesto offline.

A compilação CI não executa alinhamento de canto nem valida precisão acústica. O motor permanece experimental/opt-in e os resultados permanecem NeedsReview.


## Manifesto de integridade do worker — 09/12/2026

No modo `-OfflineVerify -HashModelFiles`, o script agora passa `--worker-script <align.py>` ao `verify_model.py`. O manifesto inclui `worker_script_sha256` além de `model_directory_sha256`, `model_file_count` e `model_total_bytes`. A classe `WhisperXRuntimeAttestationValidator` compara os hashes/contagem/bytes com o payload local e rejeita alterações ou diretório vazio.

Este é um verificador de integridade local e falha fechada; não é manifesto assinado, não substitui a verificação de licença/proveniência independente, não é trust provider de produção e não calibra precisão acústica. O caminho WhisperX existente permanece opcional e em revisão humana.
