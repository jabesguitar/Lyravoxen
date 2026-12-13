# Pesquisa de corpora de canto PT-BR e candidatos de ground truth — 2026-12-12

## Objetivo

Mapear fontes públicas que possam ajudar a construir um corpus autorizado para validar o alinhamento acústico de canto, a transferência de referência vocal para playback instrumental e a medição de erro temporal. Esta nota é **pesquisa exploratória**: não autoriza baixar, incorporar, treinar, redistribuir ou usar qualquer gravação no Lyravoxen.

## Conclusão executiva

Não foi confirmado nesta pesquisa um corpus público PT-BR que, sozinho, forneça gravações de louvor/gospel, stems vocal/instrumental independentes, letras, timestamps palavra-a-palavra, proveniência e direitos suficientes para validar o fluxo completo do Lyravoxen.

O melhor candidato específico para pesquisa acústica de canto em português brasileiro é **CoVox**, mas a licença descrita é CC BY-NC-SA e o conjunto contém seis canções brasileiras; a licença das gravações não substitui automaticamente a liberação dos direitos das composições. Serve, no máximo, como candidato de estudo não comercial após revisão jurídica e de escopo. Não é um corpus de louvor nem substitui o corpus autorizado do projeto.

## Candidatos avaliados

### 1. MSINGERS / UFRGS — maior aderência técnica para canto coral brasileiro; licença ainda não verificada

- Artigo: https://compmus.ime.usp.br/sbcm/2017/papers/sbcm-2017-24.pdf
- Página de dados indicada no artigo: http://inf.ufrgs.br/~rschramm/projects/msingers/
- O artigo descreve 10 excertos de obras corais brasileiras, quartetos vocais SATB, 114 arquivos de áudio, WAV 44,1 kHz/24-bit, mix do conjunto e gravações separadas por voz, além de partituras e trilhas de pitch geradas com pYIN.
- Utilidade potencial: referência PT-BR/brasileira para detecção multi-pitch, atribuição de vozes, comparação de pitch por stem e avaliação de vazamento entre partes. É o candidato de maior aderência técnica para a dimensão coral/multi-voz.
- Limites: o ground truth de pitch descrito é automático (pYIN), não anotação humana de palavra-início/fim; o artigo não confirma alinhamento lexical palavra-a-palavra nem stem instrumental de playback separado. A URL histórica de dados não pôde ser confirmada como acessível nesta pesquisa e a licença/termos de uso dos áudios não estão explicitados no artigo consultado.
- Status: **não baixar nem incorporar** até confirmar acesso atual, licença escrita, direitos das obras e autorização dos intérpretes. Não tratar “open dataset” como licença comercial ou permissão irrestrita.

### 2. CoVox — candidato PT-BR para estudo acústico não comercial

- Fonte: https://osf.io/cgexn/
- Artigo: https://doi.org/10.3758/s13428-025-02664-9
- Descrição pública: 1.320 vocalizações de 22 cantoras brasileiras, com três estilos de canto (canção de ninar, pop e ópera) e duas condições de fala; material em português brasileiro.
- As gravações foram feitas em estúdio, em AIFF, 24 bits/44,1 kHz; o estudo descreve seis canções brasileiras, incluindo repertório folclórico, MPB e música de concerto.
- Os participantes consentiram com compartilhamento anônimo para fins não comerciais sob CC BY-NC-SA. Portanto, **não presumir uso comercial ou redistribuição livre**. A licença das gravações não elimina a necessidade de verificar direitos autorais das composições.
- Utilidade potencial: variação de timbre/estilo, fonética cantada PT-BR e robustez acústica. A descrição consultada não confirma timestamps palavra-a-palavra nem stems instrumentais independentes. Não é ground truth suficiente para validar transferência vocal→instrumental.
- Status: candidato de pesquisa não aprovado; requer revisão de licença, composição, escopo de uso e estrutura de anotações.

### 3. JamendoLyrics MultiLang — bom benchmark de alinhamento, mas não PT-BR

- Fonte: https://huggingface.co/datasets/jamendolyrics/jamendolyrics
- Artigo: https://arxiv.org/abs/2306.07744
- 79 canções, com letras alinhadas palavra-a-palavra e linha-a-linha, timestamps de início/fim.
- Os subconjuntos de idioma publicados são inglês, francês, alemão e espanhol; **português não aparece entre os idiomas listados**.
- Utilidade potencial: avaliar estrutura do parser e comportamento de alinhamento multi-idioma, caso os termos de uso/licença sejam aceitos; não usar como validação PT-BR.
- Status: referência metodológica; não é corpus PT-BR.

### 4. Vocadito — ground truth vocal pequeno, idioma PT-BR não confirmado

- Fonte: https://zenodo.org/records/5557945
- Artigo: https://arxiv.org/abs/2110.05580
- 40 excertos curtos de canto solo/monofônico, em sete idiomas, com F0 por frame, duas versões independentes de anotação de notas, letras e idioma; licença CC BY 4.0.
- A descrição consultada não confirma que PT-BR esteja entre os sete idiomas. As letras são fornecidas, mas a documentação não confirma timestamps palavra-a-palavra.
- Utilidade potencial: avaliação de F0/nota e comparação entre anotações humanas; somente após verificar metadados de idioma e a versão/termos efetivos.
- Status: candidato auxiliar, não corpus principal de alinhamento lexical.

### 5. DAMP-S-AG / Amazing Grace — stress test de várias vozes sobre o mesmo playback; inglês e acesso condicionado

- Fonte: https://zenodo.org/records/3596940
- 17.582 performances solo de diferentes cantores sobre uma mesma faixa instrumental de apoio (*Amazing Grace*); gravações de usuários Smule, 18,8 GB.
- Utilidade potencial: estudar variação entre intérpretes sobre um playback fixo, robustez de alinhamento e distribuição de erros por cantor.
- Limites: idioma listado é inglês; não é PT-BR. O registro exige leitura e aceitação do Smule Research Data License Agreement. Não presumir autorização de uso fora do escopo do acordo. A página consultada não confirma timestamps de letra palavra-a-palavra.
- Status: benchmark cruzado potencial, condicionado à leitura do acordo; não incorporar ao corpus PT-BR.

### 6. MPB Corpus — representação musical, sem áudio no recurso descrito

- Fonte: https://github.com/ProjetoMPB/mpb-corpus
- Artigo: https://doi.org/10.5334/tismir.357
- 500 peças de MPB representadas por contorno melódico, ritmo melódico, harmonia e relações melodia-harmonia; licença CC BY 4.0.
- A descrição pública consultada apresenta representações musicais estruturadas, não gravações de áudio.
- Utilidade potencial: contexto musical/simbólico, análise de melodia e harmonia; não serve como corpus de áudio nem ground truth de sincronismo vocal.
- Status: recurso complementar de musicologia, não corpus acústico.

### 7. TAGARELA, mTEDx e corpora gerais de fala PT-BR — não equivalem a canto

- Inventário de corpora de fala PT-BR: https://lucashueda.github.io/brazilian-portuguese-speech-datasets/
- TAGARELA e mTEDx fornecem fala/transcrição, não performances cantadas controladas com anotações musicais.
- Utilidade potencial: testes auxiliares de normalização linguística, fonemas e reconhecimento de fala. Não devem entrar no conjunto de avaliação acústica de canto nem ser tratados como substitutos de gravações cantadas.
- Status: apoio linguístico, fora do corpus de ground truth de canto.

## Critérios mínimos para aceitar um item no corpus Lyravoxen

1. Direitos documentados para gravação, composição/letra, execução, stem vocal, playback instrumental e processamento por IA; explicitar se o uso permite pesquisa, uso comercial, distribuição e derivados.
2. Consentimento verificável dos intérpretes e autorização do titular da gravação; não inferir autorização apenas porque o arquivo é público.
3. Identificadores estáveis para música/arranjo, intérprete, sessão, stem, letra/revisão, idioma/dialeto, taxa de amostragem, canais e duração.
4. SHA-256 dos arquivos originais e derivados; proveniência entre vocal, instrumental e mix; verificação de independência entre fontes.
5. Anotação dupla independente de palavras, início/fim, ocorrências repetidas, seções, pausas e eventos musicais; adjudicação documentada e versão imutável do ground truth.
6. Separação train/validation/holdout por música e, quando possível, por intérprete; evitar vazamento de takes, versões e arranjos entre divisões.
7. Holdout real para P50/P95/máximo de erro temporal, drift por seção, deriva acumulada, falsos alinhamentos e taxa de abstenção.
8. Manter qualquer candidato sem direito de produção em uma área de pesquisa isolada; nunca assinar ou promover seus resultados como evidência de produção.

## Decisões e pendências

- Nenhum dataset externo foi baixado ou incorporado nesta etapa.
- Nenhuma licença foi aceita em nome do usuário e nenhum candidato foi aprovado para uso no produto.
- CoVox é o primeiro candidato a passar por revisão de escopo não comercial e direitos das composições; não presumir liberação para produção.
- JamendoLyrics pode ajudar a testar o formato de alinhamento, mas não oferece PT-BR no conjunto de idiomas listado.
- O corpus principal do projeto continua dependendo de gravações autorizadas, idealmente com vocal e instrumental correspondentes, anotação dupla e holdout independente.
- O score acústico oficial não muda com esta pesquisa.

## Fontes consultadas

- CoVox, artigo e condições de consentimento/licença: https://doi.org/10.3758/s13428-025-02664-9 e https://osf.io/cgexn/
- JamendoLyrics, dataset card e idiomas/timestamps: https://huggingface.co/datasets/jamendolyrics/jamendolyrics
- Vocadito, Zenodo e artigo: https://zenodo.org/records/5557945 e https://arxiv.org/abs/2110.05580
- MPB Corpus: https://github.com/ProjetoMPB/mpb-corpus e https://doi.org/10.5334/tismir.357
- Inventário de fala PT-BR: https://lucashueda.github.io/brazilian-portuguese-speech-datasets/


## Atualização da pesquisa de corpus — 13/12/2026

- A lista pública de datasets de canto identifica somente CoVox e Team BRAPA Public Corpus na seção Brazilian Portuguese. CoVox aparece com licença CC-BY-NC-SA e sem rótulo fonema-level; Team BRAPA aparece com rótulo fonema-level, porém Custom ToS. Fonte: https://github-wiki-see.page/m/openvpi/MakeDiffSinger/wiki/Public-datasets
- O link do Team BRAPA aponta para `BRAPINHA_v101.7z` no Google Drive e exige login. A existência do arquivo não comprova que contenha três pares vocais/instrumentais correspondentes, playback instrumental ou os direitos necessários para o uso pretendido. Não baixar/integrar sem obter e revisar os termos.
- Contato público do Team BRAPA: contato@teambrapa.com.br; página da equipe: https://github.com/Team-BRAPA
- CoVox continua limitado pela licença NC-SA e ausência de instrumental pareado confirmado. MSingers continua sem licença verificada e sem prova de playback instrumental.
- Resultado: nenhum corpus público elegível confirmado para 6/9. Próxima ação externa: solicitar aos autores do Team BRAPA os termos completos, a estrutura do arquivo, confirmação de stems correspondentes e permissão explícita de uso/redistribuição; alternativa é três pares próprios com cessão/consentimento escritos.
