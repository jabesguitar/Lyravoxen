# Roteiro de aceite real — WhisperX pt-BR

Status: preparado, ainda NÃO EXECUTADO com gravações reais. Este roteiro não representa medição de precisão.

## Pré-requisitos

- Windows 10/11 x64 e Lyravoxen atualizado.
- Três gravações cantadas em português brasileiro, distintas e autorizadas para teste.
- Letras exatas em UTF-8, revisadas para cada gravação.
- Internet e vários GB livres apenas para a primeira preparação do modelo.
- Não versionar áudio, letras protegidas ou resultados no Git.

## Preparação pelo aplicativo

1. Abrir Assistente IA → Biblioteca offline → Preparar IA de canto automaticamente.
2. Confirmar Python 3.11, FFmpeg, PyTorch CPU, WhisperX e o modelo português.
3. Aguardar o manifesto offline verificado.
4. Confirmar que o resultado permanece NeedsReview. Preparar o modelo não aprova sincronização.

## Preparar os casos

Criar uma pasta local fora do repositório, com três WAVs e três arquivos TXT correspondentes. O conjunto deve cobrir refrão repetido, ad-libs/backing vocals, pausas instrumentais, pronúncia/contrações e mudança de andamento. Não usar três cortes da mesma faixa como três gravações independentes.

Criar manifest.json com caminhos relativos à pasta do manifesto:

```json
{
  "cases": [
    { "id": "faixa_01", "audio": "faixa-01.wav", "lyrics_file": "faixa-01.txt" },
    { "id": "faixa_02", "audio": "faixa-02.wav", "lyrics_file": "faixa-02.txt" },
    { "id": "faixa_03", "audio": "faixa-03.wav", "lyrics_file": "faixa-03.txt" }
  ]
}
```

## Executar duas vezes por gravação

Abra PowerShell e ajuste a pasta do repositório:

```powershell
$root = Join-Path $env:USERPROFILE "Documents\Lyravoxen-AI-Acceptance"
$python = Join-Path $env:LOCALAPPDATA "Lyravoxen\whisperx-env\Scripts\python.exe"
$model = Join-Path $env:LOCALAPPDATA "Lyravoxen\WhisperXModels"
$environment = Join-Path $env:LOCALAPPDATA "Lyravoxen\whisperx-pt-environment.json"
$runner = "C:\CAMINHO\DO\REPOSITORIO\tools\whisperx-aligner\run_validation_batch.py"
if (-not (Test-Path $python)) { throw "Python WhisperX não encontrado." }
if (-not (Test-Path $model)) { throw "Cache do modelo não encontrado." }
if (-not (Test-Path $environment)) { throw "Manifesto offline não encontrado." }
if (-not (Test-Path $runner)) { throw "Ajuste o caminho do runner." }
& $python $runner --manifest (Join-Path $root "manifest.json") --python $python --model-dir $model --environment-manifest $environment --output-dir (Join-Path $root "results") --runs-per-case 2 --timeout-seconds 1200
if ($LASTEXITCODE -ne 0) { throw "Lote WhisperX falhou. Preserve logs e resultados." }
```

O runner exige três casos, confere o manifesto offline/modelo fixado, registra SHA-256 dos áudios e letras e grava predicted_words.csv por repetição. O resumo mede estabilidade entre repetições, não precisão musical.

## Anotação e avaliação independente

Dois passes humanos independentes devem marcar início/fim de cada palavra audível na voz principal. Resolver divergências por adjudicação sem ajustar a referência para coincidir com WhisperX.

CSV de referência e previsão devem conter: word,start,end,section_id,occurrence_id,layer. Os tempos são segundos relativos ao início do áudio. occurrence_id separa refrões repetidos; layer separa lead e backing vocals. O sistema não classifica automaticamente essas camadas.

Converter e avaliar cada faixa:

```powershell
$tools = "C:\CAMINHO\DO\REPOSITORIO\tools\whisperx-aligner"
& $python (Join-Path $tools "annotations_to_json.py") (Join-Path $root "annotations\faixa-01-reference.csv") (Join-Path $root "annotations\faixa-01-predicted.csv") --output (Join-Path $root "annotations\faixa-01-evaluation.json") --tolerance-ms 150
if ($LASTEXITCODE -ne 0) { throw "Conversão de anotações falhou." }
& $python (Join-Path $tools "evaluate_alignment.py") (Join-Path $root "annotations\faixa-01-evaluation.json") --output (Join-Path $root "annotations\faixa-01-report.json") --require-identities
if ($LASTEXITCODE -ne 0) { throw "Avaliação falhou." }
```

Repetir nas três faixas. 150 ms é apenas tolerância descritiva do exemplo; definir os critérios de aprovação antes de examinar os resultados.

## Relatório obrigatório

- Cobertura, omissões e palavras extras/duplicadas.
- Erro absoluto de início, fim e ponto médio: mediana e P95.
- Deslocamento entre ocorrências de refrão e drift por seção/ocorrência/camada.
- CPU, RAM e tempo observados; null significa NÃO MEDIDO.
- Timeout, cancelamento, fallback, estabilidade e versão/hash do modelo.
- Decisão humana fundamentada.

Falta de qualquer métrica significa NÃO TESTADO, nunca erro zero. Não promover perfil automaticamente. Manter NeedsReview até aprovação explícita.

## Aceite físico Windows/Holyrics

Após a avaliação acústica: testar áudio local no PC alvo; pausa/retomada/seek; troca de faixa; projeção local palavra a palavra; Quick Presentation do Holyrics, permissões e fallback por frase. Registrar versões e evidências.

## Estado

Este roteiro foi preparado e versionado. Nenhuma gravação real foi avaliada e nenhum teste físico foi executado nesta sessão. O checklist ponderado permanece 92/100 até coleta e aprovação dessas evidências.

## Hardening do runner de aceite — lote 59

Antes de iniciar o modelo, o runner agora exige caminhos relativos que permaneçam dentro da pasta do manifesto (incluindo resolução de symlinks), rejeita conteúdo de áudio duplicado entre os três casos por SHA-256 e valida cada resposta do worker: protocolo v1, engine WhisperX, idioma pt, modelo português fixado, duração finita, pelo menos duas palavras, intervalos válidos dentro da duração, ordem temporal, score entre 0 e 1 quando presente e métricas de recursos finitas. A comparação de repetibilidade não pareia tokens vazios/pontuação isolada. Esses controles evitam aceitar um lote malformado ou três cópias da mesma gravação; não medem precisão acústica.


Nota de integridade do conjunto: a checagem SHA-256 do runner rejeita duplicatas byte-a-byte, mas hashes diferentes não provam que gravações são musicalmente distintas (por exemplo, reencodificação da mesma faixa). A seleção de três gravações independentes continua exigindo confirmação humana e evidência de origem/autorização.
