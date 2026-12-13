# JaCRC — benchmark público preparatório — 13/12/2026

## Fonte confirmada

O registro oficial Zenodo da Jingju a Cappella Recordings Collection (JaCRC) disponibiliza metadados, áudio e anotações:
- Registro: https://zenodo.org/records/6536490
- Metadados: https://zenodo.org/records/6536490/files/JaCRC-recordings-info.csv?download=1
- Anotações: https://zenodo.org/records/6536490/files/JaCRC-annotations.zip?download=1
- Gravações: https://zenodo.org/records/6536490/files/JaCRC-recordings.zip?download=1
- README: https://zenodo.org/records/6536490/files/README.txt?download=1

A descrição oficial informa 314 gravações de canto a cappella e 76 gravações de acompanhamento jinghu correspondentes. Os intérpretes cantaram com jinghu tocado ao vivo em outra sala, e os acompanhamentos foram gravados também. Existem 217 gravações com segmentação manual; 142 ao nível de frase/sílaba, 81 também ao nível de fonema; 156 arquivos de letra, sendo 67 com offsets de linhas na partitura. O README informa que 'accompaniment=yes' assinala os pares disponíveis e que '-jh' identifica o arquivo de acompanhamento.

## Direitos

As gravações criadas para o JaCRC são CC BY 4.0, exceto as originadas do Singing Voice Audio Dataset (source='SVAD'), cuja licença de origem deve ser conferida separadamente. Quinze gravações de origem comercial não estão incluídas no pacote de áudio por questões de direitos e só podem ser compartilhadas para pesquisa sob contato; o indexador as exclui e não tenta recuperá-las.

## Utilidade técnica e limites

JaCRC permite testar ingestão de pares reais de canto e acompanhamento ao vivo, metadados, leitura de WAV, verificação de hashes, importação de TextGrid e estimação de offset/drift. Entretanto:
- É Jingju em chinês, não PT-BR.
- Jinghu é um acompanhamento instrumental isolado, mas não um arranjo completo de playback.
- Foi captado em sala diferente; não presumir relógio de amostragem comum, offset zero ou alinhamento sample-a-sample.
- As anotações existentes não substituem duas anotações cegas independentes e uma adjudicação separada, como exige o protocolo Lyravoxen.
- Não cumpre gate 6/9, mesmo quando os arquivos estiverem acessíveis.

## Implementação no Lyravoxen

Foi adicionado 'tools/whisperx-aligner/index_jacrc_public_pairs.py'. O indexador:
1. Lê o CSV semicolon-separated e exige o schema conhecido.
2. Seleciona apenas linhas 'accompaniment=yes' com gravação de áudio acessível; separa SVAD para revisão de licença e exclui fontes comerciais não disponíveis.
3. Deriva o nome do arquivo de jinghu com o sufixo '-jh' definido pelo README.
4. No modo metadata-only, não afirma que o áudio foi encontrado.
5. Com '--dataset-root', valida ambos os WAVs PCM, calcula SHA-256, duração, sample rate e delta de duração.
6. Sempre mantém 'acoustic_alignment_executed=false' e 'gate_6_eligible=false'.

Com o dataset extraído localmente:
```powershell
python tools/whisperx-aligner/index_jacrc_public_pairs.py --metadata "CAMINHO\JaCRC-recordings-info.csv" --output "$env:LOCALAPPDATA\Lyravoxen\ResearchData\JaCRC\metadata-index.json"
python tools/whisperx-aligner/index_jacrc_public_pairs.py --metadata "CAMINHO\JaCRC-recordings-info.csv" --dataset-root "CAMINHO\DO\DATASET" --output "$env:LOCALAPPDATA\Lyravoxen\ResearchData\JaCRC\audio-index.json"
```

O indexador não baixa o dataset, não move nem altera os áudios e não os envia ao GitHub. O ZIP de gravações tem cerca de 7,1 GB.

## Bases complementares

- URSing: 65 canções com vocal solo isolado e mix com acompanhamento; ZIP de 16,8 GB. O idioma PT-BR não está confirmado. https://zenodo.org/records/6404999
- CoVox: 1.320 vocalizações de 22 cantoras brasileiras, seis melodias em português brasileiro e letras originais; não tem instrumental pareado. As participantes consentiram com compartilhamento não comercial e licença CC BY-NC-SA; não usar em finalidade comercial sem autorização adicional. https://osf.io/cgexn/ e https://link.springer.com/article/10.3758/s13428-025-02664-9
- MIR-1K: 1.000 clipes com canais separados para voz/acompanhamento e anotações, mas os arquivos no Zenodo estão restritos e requerem pedido ao autor. https://zenodo.org/records/3532216

## Resultado desta etapa

- Indexador implementado.
- 9 testes offline com fixtures passaram localmente; cobrem correspondência de nome, flags de anotação, classificação de licença, exclusões, path traversal, WAV PCM, hash e rejeição de arquivo ausente.
- Testes unitários não são processamento do corpus nem validação acústica real.
- Nesta sessão, a leitura Web do README e dos metadados foi possível, mas o download binário falhou por indisponibilidade de resolução DNS no executor local. Portanto, nenhum WAV foi baixado ou executado no alinhador.
- Marco funcional segue 5/9.
