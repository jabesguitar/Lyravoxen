# Inventário de corpora públicos para destravar testes sem contato externo — 13/12/2026

## Decisão
Não é correto dizer que a única rota é enviar e-mail a uma faculdade ou empresa. Existem repositórios públicos com áudio de canto, stems, anotações e faixas de acompanhamento. Este inventário separa o que pode ser baixado diretamente do que realmente satisfaz o gate 6/9.

## Candidato brasileiro prioritário — UFRGS MSingers

- Página de projeto citada no artigo: http://inf.ufrgs.br/~rschramm/projects/msingers/
- Artigo/anais oficial SBCM 2017: https://compmus.ime.usp.br/sbcm/2017/assets/SBCM2017Proceedings-PrePrint.pdf
- O artigo descreve 114 arquivos WAV gravados em 44.1 kHz/24-bit, dez trechos de obras brasileiras, vozes SATB gravadas separadamente, mixdown do conjunto, partituras, pitch tracks e transcrições melódicas. O artigo identifica músicas brasileiras populares e corais.
- Utilidade: teste real de ingestão de canto brasileiro, extração de âncoras/contornos vocais, alinhamento entre vozes e mixdown, leitura de WAV e avaliação com referência musical.
- Limite: a documentação consultada descreve mixdown coral e faixas vocais individuais, não um par vocal solo + instrumental correspondente exportado da mesma sessão. Não há comprovação de letra anotada em palavras nem de autorização para uso comercial do produto. Portanto, não qualifica automaticamente como os três pares exigidos pelo gate 6/9.
- A URL do projeto foi localizada no artigo, mas sua disponibilidade atual e licença específica dos arquivos ainda precisam ser verificadas antes do uso. Não presumir que publicação acadêmica equivale a licença comercial.

## Repositórios de acesso público úteis para engenharia

### MUSDB18-HQ
- Página oficial: https://sigsep.github.io/datasets/musdb.html
- Registro Zenodo: https://zenodo.org/records/3338373
- 150 faixas completas com stems isolados, incluindo vocal e acompanhamento; MUSDB18-HQ disponibiliza WAV sem compressão, 44.1 kHz.
- Limite: a própria página oficial informa que o acesso é controlado/solicitado e o material é para fins acadêmicos; o conjunto agrega fontes com licenças diferentes, incluindo NC-SA. Não usar no produto comercial nem declarar elegibilidade 6/9 sem autorização por faixa.
- Utilidade imediata: benchmark de engenharia/integração em ambiente de pesquisa autorizado, caso o acesso seja concedido e os termos sejam compatíveis.

### MoisesDB
- Repositório: https://github.com/moises-ai/moises-db
- 240 músicas com mix e stems; licença indicada como CC BY-NC-SA 4.0.
- Limite: uso não comercial e share-alike; não usar no produto comercial sem licença adicional expressa.
- Utilidade: estudo e testes não comerciais de leitura de stems, não validação de produção do Lyravoxen.

### MedleyDB
- Projeto: https://medleydb.weebly.com/
- Registros: https://zenodo.org/records/1649325 e https://zenodo.org/records/1715175
- Multitracks, mix e anotações; CC BY-NC-SA 4.0, com acesso/condições por registro.
- Limite: não comercial; não assumir que todas as faixas são canto PT-BR.

### DAMP-VSEP
- Registro: https://zenodo.org/records/3520973
- Descreve performances com backing tracks, vocais isolados e mistura, em 36 idiomas e 155 países.
- Limite: arquivos marcados como restritos e sujeitos a Research Data License Agreement; não tratar como download livre nem usar no produto sem autorização compatível. Idioma PT-BR não está confirmado.

### DAMP-S-AG — Amazing Grace
- Registro: https://zenodo.org/records/3596940
- Dataset aberto com 17.582 performances vocais sobre a mesma faixa de acompanhamento.
- Limite: não é um conjunto de três músicas PT-BR com stems vocal/instrumental pareados por sessão; requer leitura/aceite da Research Data License Agreement. Serve para análise de performances sobre backing track, não como ground truth de três faixas distintas.

### ChoralSynth
- Registro: https://zenodo.org/records/10137883
- 20 peças corais sintéticas, multitrack, MusicXML/MIDI, posições de batida e metadados de idioma; CC BY-SA 4.0.
- Limite: áudio sintetizado, não gravação humana; não é prova acústica de canto real nem corpus PT-BR garantido. Útil apenas para testes determinísticos de ingestão/tempo/score.

### VocalSet / Annotated VocalSet / vocadito
- VocalSet: https://zenodo.org/records/1193957 — canto a cappella, CC BY 4.0.
- Annotated VocalSet: https://zenodo.org/records/7061507 — F0, onset/offset, notas e letras.
- vocadito: https://zenodo.org/records/5578259 — 40 excertos, 7 idiomas, anotações de F0, notas por dois anotadores e letras.
- Limite: não fornecem pares instrumentais da mesma gravação e não há confirmação de PT-BR nos itens consultados. Úteis para testar alinhamento de letra/voz e parser de anotação, não transferência vocal→instrumental.

## Uso recomendado imediato
1. Obter e inspecionar primeiro o UFRGS MSingers, porque é o candidato com repertório brasileiro e faixas vocais separadas, além de referência de pitch/partitura.
2. Usar ChoralSynth, VocalSet/Annotated VocalSet e vocadito apenas nos seus escopos corretos para validar parser, temporização e ferramentas de análise; marcar claramente sintético/a cappella e não misturar com o benchmark de produto.
3. Verificar por faixa a licença e o tipo de acesso antes de baixar/usar qualquer material. Acesso público não significa direito comercial.
4. Para transferência vocal→instrumental com pares reais, MUSDB18-HQ é um candidato técnico de stems completos, mas é acadêmico/restrito e não substitui PT-BR autorizado. DAMP-VSEP tem estrutura pareada, mas também é restrito.
5. Não alterar o gate 6/9: ele exige três músicas distintas PT-BR autorizadas, pares vocais/instrumentais reais, letras e direitos, dupla anotação independente, adjudicação, holdout por identidade musical e execução real no Principal. Estes datasets podem acelerar a engenharia preparatória, mas não se deve promovê-los artificialmente a corpus elegível.

## Fontes
- SBCM 2017 proceedings, artigo MSingers, pp. 156–157: https://compmus.ime.usp.br/sbcm/2017/assets/SBCM2017Proceedings-PrePrint.pdf
- SigSep MUSDB18: https://sigsep.github.io/datasets/musdb.html
- Zenodo DAMP-VSEP: https://zenodo.org/records/3520973
- Zenodo DAMP-S-AG: https://zenodo.org/records/3596940
- Zenodo ChoralSynth: https://zenodo.org/records/10137883
- Zenodo VocalSet: https://zenodo.org/records/1193957
- Zenodo Annotated VocalSet: https://zenodo.org/records/7061507
- Zenodo vocadito: https://zenodo.org/records/5578259
- MoisesDB: https://github.com/moises-ai/moises-db


## JaCRC — nova fonte pública pareada consultada em 13/12/2026
- Zenodo: https://zenodo.org/records/6536490; ficheiro de gravações ~7,1 GB, CSV 54,6 kB, ZIP de anotações 3,2 MB.
- 314 gravações de canto a cappella no conjunto e 76 gravações jinghu correspondentes. Metadata usa 'accompaniment=yes'; README define o sufixo '-jh'. 217 gravações com segmentação manual; 142 frase/sílaba, 81 fonema; 156 arquivos de letra; 67 também guardam offsets de linhas na partitura.
- Gravações criadas para JaCRC são CC BY 4.0, exceto origem SVAD, que requer licença própria. Os 15 itens de origem comercial não estão no áudio público e não são recuperados.
- Limites: idioma chinês Jingju; jinghu captado em sala diferente; não é playback de banda nem garante clock comum; anotação do conjunto não substitui duas anotações cegas + adjudicação. Não qualifica o gate PT-BR 6/9.
- Indexador criado: 'tools/whisperx-aligner/index_jacrc_public_pairs.py'. Verifica metadados e, opcionalmente, WAV PCM/hash/duração/sample rate. 9 testes offline foram executados e passaram; integração ao workflow Windows build.
- Documento de rota: 'docs/JACRC_PUBLIC_BENCHMARK_ROUTE_2026-12-13.md'.
- CoVox foi confirmado como CC BY-NC-SA para uso não comercial, com 1.320 vocalizações PT-BR e sem instrumental pareado. URSing possui vocal+mix pareados (65 músicas), idioma não confirmado. MIR-1K segue restrito no Zenodo.
- Nenhum áudio foi baixado/processado nesta sessão; o download binário falhou por DNS no executor local. 5/9 permanece inalterado.

## Estado
- Inventário público pesquisado e registrado; nenhuma instituição/empresa foi contatada.
- Nenhum arquivo de áudio foi baixado ou incorporado nesta etapa.
- Progresso funcional permanece 5/9; inventário e testes preparatórios não equivalem ao gate acústico real.
