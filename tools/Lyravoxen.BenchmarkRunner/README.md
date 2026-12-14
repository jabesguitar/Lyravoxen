# Lyravoxen Benchmark Runner

Ferramenta Windows local para medir o produtor acústico vocal → instrumental no equipamento físico.

## Uso

1. Baixe o artefato **Lyravoxen-BenchmarkRunner-Windows-x64** da execução GitHub Actions mais recente.
2. Extraia a pasta e execute `Lyravoxen.BenchmarkRunner.exe`. Sem argumentos, escolha **Sim** para executar todas as gravações Holdout ou **Não** para selecionar manualmente um par vocal/instrumental. O parâmetro `--self-test` é reservado ao smoke test automatizado do CI.
3. No modo manual, selecione os WAVs vocal e instrumental nas janelas abertas.
4. A ferramenta procura o par exato por SHA-256 no corpus local:
   `%LOCALAPPDATA%\\Lyravoxen\\ResearchData\\PTBR\\authorized-corpus-manifest.json`.
5. Ela exige direitos completos e uma anotação adjudicada; executa três rodadas sequenciais (1 primeira execução + 2 aquecidas).
6. Os relatórios são gravados em `Documents\\Lyravoxen\\BenchmarkRuns\\<timestamp>`.

Também aceita argumentos:
```text
Lyravoxen.BenchmarkRunner.exe --vocal "C:\\dados\\vocal.wav" --instrumental "C:\\dados\\instrumental.wav" --corpus-root "C:\\dados\\PTBR" --output "C:\\dados\\resultado"
Lyravoxen.BenchmarkRunner.exe --holdout --corpus-root "C:\\dados\\PTBR"
```

## Arquivos de saída

- `hardware-runs.json`
- `hardware-runs.csv`
- `alignment-evaluation.csv`
- `summary.json`
- `summary.md`
- `holdout-batch-summary.json`, `holdout-batch-summary.md` e `holdout-batch-index.csv` (modo `--holdout`)

Os relatórios contêm hashes, identificação do corpus, resultados do produtor e telemetria do computador. **Os arquivos de áudio não são copiados, enviados ou incluídos.** A ferramenta não acessa rede, Dropbox, nem modifica o projeto ou o banco de cues.

## Limites

- O benchmark executa o produtor cromático local em processo; não representa WhisperX nem um modelo neural externo.
- A primeira rodada é a primeira execução deste processo; o cache de arquivos do Windows não é limpo.
- A telemetria de memória é amostrada a cada 50 ms e pode perder transientes menores.
- A ferramenta também avalia cada resultado contra a anotação adjudicada: coverage, omissões/extras, P50/P95/máximo de erro do alvo, drift por minuto e métricas por ocorrência. Os detalhes completos ficam em `summary.json` e o resumo tabular em `alignment-evaluation.csv`.
- A avaliação é estritamente diagnóstica: `DiagnosticOnly=true`, `RequiresHumanReview=true`, `CanApplyAutomatically=false` e `IsAcousticAcceptanceEvidence=false`. No modo single, o split não é verificado. No modo `--holdout`, o manifesto completo é validado e somente entradas `Holdout` são executadas; `HoldoutPartitionManifestValidated=true` significa apenas validação da partição no manifesto, não aceitação acústica. Trust do host permanece não estabelecido; nenhum cue/mapa é promovido. Não satisfaz os gates 6/9, 7/9 ou 8/9 sozinha.
- Execute o mesmo corpus e versão nos Intel i5 e Xeon; compare pelo menos três rodadas por equipamento. Compartilhe somente os relatórios, nunca os áudios.


## Batch Holdout

Use `Lyravoxen.BenchmarkRunner.exe --holdout` para executar automaticamente todas as gravações marcadas como `Holdout` no manifesto local. Ao dar duplo clique sem argumentos, escolha **Sim** para esse modo ou **Não** para selecionar um par manualmente. Também pode informar `--corpus-root` e `--output`.

Antes de iniciar, valida o manifesto inteiro: pelo menos três gravações, partições Train/Calibration/Holdout, separação por identidade de música, dois anotadores independentes e uma adjudicação por gravação, hashes dos assets e evidências de direitos/consentimento no schema v2. Se qualquer requisito falhar, não processa áudio e grava os erros no relatório do lote.

Somente entradas Holdout são processadas. Cada gravação recebe três execuções sequenciais e uma subpasta com seus relatórios individuais, incluindo `alignment-evaluation.csv`, `summary.json` e `summary.md`. A raiz do lote recebe `holdout-batch-summary.json`, `holdout-batch-summary.md` e `holdout-batch-index.csv`.

`HoldoutPartitionManifestValidated=true` confirma apenas que o manifesto passou pela validação e que o lote processou exclusivamente entradas Holdout. Não significa aceitação: o host continua sem trust provisionado e todos os resultados permanecem diagnósticos. Nenhum áudio é copiado ou enviado.

## Classificação de saída

Código 0: três rodadas com candidatos e avaliações comparáveis; significa somente medição diagnóstica, não aprovação de limiares. Código 5: relatórios gravados, mas medição insuficiente em uma ou mais rodadas. No holdout, uma gravação com código 5 é marcada `insufficient_measurement`, não contada como concluída; o lote retorna 4 se qualquer gravação falhar. Não alterar limiares para obter código 0. O workflow de publicação do runner permanece pausado; não prometer artefato recente sem conferir Actions. Para uso autorizado, compilar o projeto existente localmente com .NET 8 Windows.
