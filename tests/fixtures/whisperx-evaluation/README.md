# Fixtures locais de avaliação WhisperX

Os áudios e suas letras integrais não devem ser commitados. Coloque cada conjunto de teste em pasta local fora do repositório e use IDs anonimizados.

Cada arquivo JSON de entrada do avaliador deve conter:
- `tolerance_ms`: tolerância provisória de análise, não critério de aprovação;
- `reference`: palavras anotadas manualmente, cada uma com `word/start/end`;
- `predicted`: palavras devolvidas pelo WhisperX, no mesmo formato;
- `resources`: `cpu_percent`, `ram_mb` e `elapsed_seconds`, quando coletados.

## Identidade de seção, ocorrência e camada

Para evitar cruzar dois refrões idênticos, inclua os mesmos identificadores em cada palavra correspondente da referência e da previsão:
- `section_id`: seção musical, por exemplo `chorus`;
- `occurrence_id`: ocorrência concreta, por exemplo `chorus_01` ou `chorus_02`;
- `layer`: camada vocal, por exemplo `lead`, `backing_1` ou `adlib`.

O avaliador agrupa por essa tripla antes de executar o pareamento sequencial. Identificadores ausentes usam a sequência legada vazia; se a referência tiver IDs e a previsão não tiver, não haverá pareamento cruzado — isso é intencional e deve ser corrigido na preparação dos dados. Não classifique automaticamente palavras extras como ad-libs: revise a camada e a anotação.

## Exemplo sintético (não é dado de avaliação nem evidencia precisão)

```json
{
  "tolerance_ms": 150,
  "reference": [
    {"word":"amém","start":10.0,"end":10.4,"section_id":"chorus","occurrence_id":"chorus_01","layer":"lead"},
    {"word":"amém","start":42.0,"end":42.4,"section_id":"chorus","occurrence_id":"chorus_02","layer":"lead"}
  ],
  "predicted": [
    {"word":"amém","start":42.1,"end":42.5,"section_id":"chorus","occurrence_id":"chorus_02","layer":"lead"}
  ],
  "resources": {"cpu_percent": 0, "ram_mb": 0, "elapsed_seconds": 0}
}
```

Saída esperada para o exemplo: a palavra da ocorrência `chorus_02` é pareada; `chorus_01` permanece omitida. O avaliador também informa erro absoluto de início, fim e ponto médio, mediana/P95 e métricas por grupo.

Execute:
`python tools/whisperx-aligner/evaluate_alignment.py entrada.json --output relatorio.json`

Não interpretar a tolerância como aprovação automática. O relatório não declara precisão musical; a referência deve ser independente, revisada e cobrir pelo menos três gravações autorizadas.

## Anotação em planilha CSV

Para facilitar a anotação independente, crie dois CSVs locais, um para referência manual e outro para previsão WhisperX, com cabeçalho:

`word,start,end,section_id,occurrence_id,layer`

Use segundos decimais e IDs idênticos para cada ocorrência/camada nos dois arquivos. Os arquivos devem permanecer fora do Git. Converta para JSON com:

```powershell
python tools/whisperx-aligner/annotations_to_json.py reference.csv predicted.csv --output evaluation.json --tolerance-ms 150 --cpu-percent 35.2 --ram-mb 812 --elapsed-seconds 46.7
python tools/whisperx-aligner/evaluate_alignment.py evaluation.json --output report.json
```

Os argumentos de recurso são opcionais; omita-os se não foram medidos. Nunca preencha zeros para métricas ausentes.

## Execução em lote das gravações autorizadas

Crie localmente um \`manifest.json\` fora do repositório, com caminhos relativos ao próprio manifesto:

\`\`\`json
{
  "cases": [
    {"id":"faixa_01","audio":"audio/faixa_01.wav","lyrics_file":"lyrics/faixa_01.txt"},
    {"id":"faixa_02","audio":"audio/faixa_02.wav","lyrics_file":"lyrics/faixa_02.txt"},
    {"id":"faixa_03","audio":"audio/faixa_03.wav","lyrics_file":"lyrics/faixa_03.txt"}
  ]
}
\`\`\`

Execute duas vezes cada gravação, sempre offline, com a ferramenta do repositório:

\`\`\`powershell
$root = "$env:LOCALAPPDATA\\Lyravoxen"
$python = "$root\\whisperx-env\\Scripts\\python.exe"
python tools/whisperx-aligner/run_validation_batch.py \`
  --manifest "D:\\LyravoxenValidation\\manifest.json" \`
  --python $python \`
  --model-dir "$root\\WhisperXModels" \`
  --environment-manifest "$root\\whisperx-pt-environment.json" \`
  --output-dir "D:\\LyravoxenValidation\\results" \`
  --runs-per-case 2
\`\`\`

Cada execução gera \`worker_response.json\` e \`predicted_words.csv\` com timestamps e camada lead. Preencha manualmente \`section_id\` e \`occurrence_id\` para refrões repetidos; anote backing vocals/ad-libs como camadas separadas. Depois converta o CSV junto da referência manual com \`annotations_to_json.py\` e rode \`evaluate_alignment.py\`. Saídas contêm palavras derivadas da gravação/letra: mantenha tudo fora do Git.

O `batch_summary.json` registra o SHA-256 de cada áudio, duração reportada pelo worker, quantidade de palavras, recursos medidos e cada repetição. CPU/RAM ausentes continuam null; RAM é RSS ao final, não pico. Compare as duas execuções para detectar variação antes de agregar resultados.

O resumo também registra SHA-256 do arquivo de letra usado em cada execução e interrompe o lote se áudio ou letra mudar entre a primeira e a última repetição. Isso preserva a comparabilidade do par áudio/letra sem armazenar o conteúdo textual no resumo.

O passo `-OfflineVerify` grava `%LOCALAPPDATA%\Lyravoxen\whisperx-pt-environment.json` com timestamp UTC, Python, PyTorch, WhisperX, identificador do alinhador e caminho do cache. Para calcular SHA-256 consolidado dos arquivos do modelo (pode levar algum tempo), execute `-OfflineVerify -HashModelFiles`; o manifesto inclui hash da pasta, quantidade de arquivos e bytes totais. Guarde o manifesto junto dos relatórios de avaliação, fora do repositório se contiver caminhos locais.

O runner exige o manifesto gerado por `prepare_whisperx_pt.ps1 -OfflineVerify` e recusa execução se ele não confirmar `verified_offline` e o ID fixado do modelo pt. Assim, a avaliação em lote não pode iniciar com cache/modelo não verificado.

O resumo também compara cada repetição com a primeira: estabilidade da sequência de palavras, omissões/extras e jitter absoluto de início/fim/ponto médio (mediana, P95 e máximo). Isso mede repetibilidade do worker, não precisão; só a comparação com referência manual independente mede erro musical.

O avaliador calcula também o drift linear assinado do erro de ponto médio ao longo do tempo (ms/min), globalmente e por seção/ocorrência/camada. O drift indica tendência de adiantar/atrasar progressivamente; não substitui mediana/P95 nem análise de mudanças locais de andamento. Com menos de duas palavras pareadas no grupo, o drift fica null.

Use os arquivos `manifest.example.json` e `annotations.example.csv` desta pasta como modelos. Copie-os para sua pasta local de validação, substitua os caminhos pelos arquivos autorizados e preencha as anotações manuais. Não coloque os áudios reais nesta pasta versionada.

## Importação direta de anotações ELAN (EAF)

O conversor aceita CSV e arquivos ELAN `.eaf`. Para EAF, cada arquivo deve conter um tier com anotações de palavras do tipo `ALIGNABLE_ANNOTATION`, com valores de tempo definidos. Os valores EAF em milissegundos são convertidos para segundos.

Se houver mais de um tier temporal, selecione explicitamente o tier de palavras em cada arquivo:

```powershell
python tools/whisperx-aligner/annotations_to_json.py reference_annotator_a.eaf predicted_annotator_b.eaf `
  --reference-tier words `
  --predicted-tier words `
  --output evaluation.json
python tools/whisperx-aligner/evaluate_alignment.py evaluation.json --require-identities --output report.json
```

Se cada EAF tiver apenas um tier temporal, a seleção é automática. Tiers não são combinados silenciosamente. O nome do tier não é convertido em `section_id`, `occurrence_id` ou `layer`; essas identidades precisam ser anotadas explicitamente e consistentes nos dois conjuntos. O importador não inventa identidades para refrões repetidos ou backing vocals.

Anotações sem tempo resolvido, intervalos inválidos, tiers ausentes/ambíguos e declarações DTD/entities são rejeitados. Anotações EAF que não sejam alignable não são convertidas em timestamps de palavra. O EAF original deve permanecer com o áudio correspondente no ambiente local; não comite mídia, letras protegidas ou arquivos de anotação privados.

