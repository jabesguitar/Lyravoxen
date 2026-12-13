# Lyravoxen Benchmark Runner

Ferramenta Windows local para medir o produtor acústico vocal → instrumental no equipamento físico.

## Uso

1. Baixe o artefato **Lyravoxen-BenchmarkRunner-Windows-x64** da execução GitHub Actions mais recente.
2. Extraia a pasta e execute `Lyravoxen.BenchmarkRunner.exe`. O parâmetro `--self-test` é reservado ao smoke test automatizado do CI.
3. Selecione os WAVs vocal e instrumental nas janelas abertas.
4. A ferramenta procura o par exato por SHA-256 no corpus local:
   `%LOCALAPPDATA%\\Lyravoxen\\ResearchData\\PTBR\\authorized-corpus-manifest.json`.
5. Ela exige direitos completos e uma anotação adjudicada; executa três rodadas sequenciais (1 primeira execução + 2 aquecidas).
6. Os relatórios são gravados em `Documents\\Lyravoxen\\BenchmarkRuns\\<timestamp>`.

Também aceita argumentos:
```text
Lyravoxen.BenchmarkRunner.exe --vocal "C:\\dados\\vocal.wav" --instrumental "C:\\dados\\instrumental.wav" --corpus-root "C:\\dados\\PTBR" --output "C:\\dados\\resultado"
```

## Arquivos de saída

- `hardware-runs.json`
- `hardware-runs.csv`
- `summary.json`
- `summary.md`

Os relatórios contêm hashes, identificação do corpus, resultados do produtor e telemetria do computador. **Os arquivos de áudio não são copiados, enviados ou incluídos.** A ferramenta não acessa rede, Dropbox, nem modifica o projeto ou o banco de cues.

## Limites

- O benchmark executa o produtor cromático local em processo; não representa WhisperX nem um modelo neural externo.
- A primeira rodada é a primeira execução deste processo; o cache de arquivos do Windows não é limpo.
- A telemetria de memória é amostrada a cada 50 ms e pode perder transientes menores.
- A ferramenta mede desempenho do produtor e não calcula cobertura, omissões/extras nem P50/P95/máximo de erro temporal; portanto não valida precisão acústica.
- A ferramenta é diagnóstica: trust do host permanece não estabelecido, `NeedsReview` permanece ativo e nenhum cue/mapa é promovido. Não satisfaz os gates 6/9 ou 8/9 sozinha.
- Execute o mesmo corpus e versão nos Intel i5 e Xeon; compare pelo menos três rodadas por equipamento. Compartilhe somente os relatórios, nunca os áudios.
