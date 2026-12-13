# Mapa de datasets públicos para sincronização vocal — 13/12/2026

## Decisão executiva

Nenhum corpus público verificado nesta pesquisa reúne, ao mesmo tempo, três músicas brasileiras em português, gravações vocais humanas isoladas, o instrumental correspondente da mesma sessão, letras com direitos, duas anotações humanas cegas independentes e adjudicação. Portanto, nenhum dos conjuntos abaixo autoriza declarar o marco 6/9.

A busca pelo Dropbox conectado foi feita apenas como pesquisa opcional de arquivos do usuário. A raiz e as buscas por WAV, MP3, Lyravoxen e letras/stems retornaram zero resultados. O Dropbox não será integrado ao Lyravoxen; não haverá SDK, login, assinatura nem dependência de runtime.

## Candidatos PT-BR mais relevantes

### 1. MSingers — UFRGS (candidato prioritário para inspeção de acesso)

- Artigo: https://compmus.ime.usp.br/sbcm/2017/papers/sbcm-2017-24.pdf
- Página de projeto citada pelos autores: http://inf.ufrgs.br/~rschramm/projects/msingers/
- O artigo descreve 114 arquivos WAV, 44,1 kHz/24-bit, com gravações de quartetos vocais de repertório popular brasileiro. Há mixdown do conjunto, partes vocais individuais, pitch tracks frame-level, notas MIDI e partituras.
- As sessões envolveram sete estudantes de música; a descrição reporta uma soprano profissional e participantes com experiência prévia variável.
- Utilidade: teste com vozes humanas reais de repertório brasileiro, stems vocais SATB e mistura correspondente; pode avaliar detecção de pitch em vozes concorrentes e transferência de referências vocais para um mix coral.
- Limites: a mistura é do conjunto vocal, não um stem instrumental de acompanhamento. O artigo menciona uma base de piano ouvida pelos cantores como referência em parte das gravações, mas não descreve um stem de piano exportado como par de playback. Não há licença de redistribuição/uso comercial explicitada no artigo consultado.
- Estado de acesso: as URLs de projeto citadas no artigo não abriram nesta sessão; nenhum áudio foi baixado. Não assumir que o termo “open dataset” equivale a licença comercial. Manter como candidato pendente de verificação de acesso e direitos.

### 2. CoVox — canto brasileiro com letra, sem instrumental

- Artigo: https://link.springer.com/article/10.3758/s13428-025-02664-9
- Acesso público: https://osf.io/cgexn/
- 1.320 vocalizações de 22 cantoras brasileiras, seis melodias em português brasileiro, letras originais, três estilos cantados e duas formas de fala.
- A licença/consentimento publicado é CC BY-NC-SA, para compartilhamento não comercial.
- Utilidade: testes de ingestão, voz cantada PT-BR, características fonéticas, robustez entre cantoras/estilos e comportamento de letras.
- Limites: vocal-only, sem instrumental pareado; não usar em atividade comercial sem autorização adicional.

### 3. DataverseNO — vogais cantadas e faladas em português brasileiro

- DOI: https://doi.org/10.18710/3PKATY
- Dataset: https://dataverse.no/dataset.xhtml?persistentId=doi:10.18710/3PKATY
- A página publica 900 arquivos de áudio WAV, 10 participantes, vogais tônicas/pré-tônicas/pós-tônicas cantadas e faladas, com licença CC0 1.0.
- Utilidade: teste leve e publicamente licenciável de análise fonética de voz cantada, duração de vogais, estabilidade de F0 e distinção fala/canto.
- Limites: são estímulos de vogais isoladas, não canções completas, não têm letras corridas nem instrumental. Não contam como sincronismo de letras nem como par vocal/instrumental.

### 4. MPB Corpus v1.1 — dados musicais derivados, sem áudio original

- Registro: https://zenodo.org/records/22737013
- Contém dados analíticos derivados de 500 canções de artistas de MPB, incluindo contorno melódico, ritmo melódico e conteúdo harmônico.
- O registro informa expressamente que não distribui os áudios nem partituras originais protegidos.
- Utilidade: referência musicológica/estrutural; não serve para executar ou medir alinhamento acústico.

## Bases humanas estrangeiras para pesquisa de engenharia, não para aceite PT-BR

### JaCRC — Jingju vocal + acompanhamento jinghu

- https://zenodo.org/records/6536490
- 76 gravações de acompanhamento jinghu correspondentes a vozes; metadata usa `accompaniment=yes` e o README documenta o sufixo `-jh`.
- Existem anotações de frase/sílaba/fonema e arquivos de letra. As gravações novas são CC BY 4.0; origem SVAD requer análise de licença separada.
- Canto Jingju chinês, acompanhamento jinghu captado em outra sala. Não assumir relógio comum/offset zero; não é playback completo e não é PT-BR.
- Indexador Lyravoxen já adicionado para mapear pares e, quando os arquivos forem extraídos localmente, validar PCM, hashes, duração e taxa. O indexador não executa o alinhamento.

### ESMUC Choir Dataset

- https://zenodo.org/records/5848990
- 12 cantores; canais individuais gravados simultaneamente e microfones estéreo de sala; 3 obras, aproximadamente 31 minutos; anotações corrigidas de F0 e notas; 44,1 kHz.
- Licença CC BY-NC 4.0. Apenas benchmark não comercial, condicionado a revisão dos termos. Não é PT-BR e não oferece um instrumental correspondente.

### Dagstuhl ChoirSet

- https://zenodo.org/records/4618287
- Multitrack de coro humano a cappella, com vozes individuais captadas por microfones próximos e mix estéreo de sala; inclui anotações de F0, batidas e representações de partitura sincronizadas.
- A página de AudioLabs informa CC BY-NC-SA 4.0. Somente pesquisa não comercial; não usar para redistribuição ou produto comercial sem direitos adicionais.
- Não é PT-BR nem contém instrumental de playback.

## Benchmark sintético de alta cobertura

### PawChorale

- Projeto: https://pawchorale.github.io/
- Zenodo: https://zenodo.org/records/21777039
- 200 obras, áudio mestre, partes vocais SATB isoladas, MIDI por parte e de mistura, MusicXML e manifests. O paper do ISMIR 2026 classifica o conjunto como sintético: as partes são renderizadas com ACE Studio a partir de partituras/MIDI.
- O manifesto de direitos atual lista 25 obras com marcador Public Domain, 3 com CC BY-NC e 172 com termos CPDL. O aviso de direitos exige respeitar a licença de cada edição e confirmar status territorial de domínio público. A documentação antiga do diretório de direitos tem contagens diferentes; tratar qualquer seleção com cautela.
- Utilidade: regressão de alinhamento áudio–MIDI de partes vocais com mistura coral, com centenas de milhares de notas e estrutura controlada. Não comprova robustez de voz humana e não possui instrumental de playback independente.
- Não contar como corpus humano PT-BR nem como gate 6/9.

## Bases não utilizadas por restrição ou escopo

- MUSDB18-HQ: acesso controlado/uso acadêmico e licenças diferentes por fonte. Não presumir liberação comercial.
- DAMP-VSEP e MIR-1K: registros consultados indicam arquivos restritos ou solicitação de acesso; não tratar como download aberto.
- ESMUC/Dagstuhl/CoVox: restrições não comerciais, manter separados de qualquer benchmark de produto que requeira clearance comercial.
- Dados sintéticos, stems separados por IA, mocks, fixtures e compilações nunca substituem stems originais de uma sessão nem dupla anotação independente.

## Próximas ações técnicas já definidas

1. Preservar o indexador JaCRC e conferir o Windows build #3958 antes de qualquer novo build.
2. Tentar resolver o acesso aberto ao MSingers por fontes públicas/cópias institucionais, sem pedir ao usuário que contate pesquisadores. Antes do uso, localizar termos de redistribuição e uso.
3. Usar DataverseNO apenas como teste fonético de apoio, caso um executor de download/processamento esteja disponível; não atribuir ao conjunto uma função de alinhamento de canções.
4. Se necessário para pesquisa não comercial, avaliar ESMUC/Dagstuhl sem incorporar áudio ao produto e sem promover resultados ao gate PT-BR.
5. Continuar buscando três pares PT-BR realmente vocais/instrumentais, mas não baixar/usar material cuja licença não cubra processamento e avaliação.

## Estado comprovado nesta sessão

- Dropbox: pesquisa read-only sem resultados; nenhuma dependência de Dropbox criada no aplicativo.
- Commit de código do indexador JaCRC: `1bf9151f33c08e8e3a18f7d2bacda8607a2b3513`.
- Windows build #3958 / run `49064896259`: testes cloud-worker e de intake, Playwright e motor Sync Engine em Ubuntu/Windows passaram; build Windows Principal estava na etapa final do instalador quando o documento foi preparado. Consultar Actions para estado terminal antes de declarar o run completo.
- 9 testes offline locais do indexador JaCRC passaram.
- Nenhum WAV público foi baixado/processado pelo motor nesta sessão.
- Progresso funcional permanece 5/9.


## Novidade — stem packages de canto brasileiro real no ccMixter (13/12/2026)

### Tamy — Cidade Sol
- Vocal isolado: perfil da artista lista `Cidade Sol (Vocals)`; perfil e fontes: https://ccmixter.org/people/tamy
- Faixas de acompanhamento: https://ccmixter.org/files/tamy/10305
- O pacote instrumental expõe WAVs de guitarra e percussão (3 takes de guitarra e vários loops/percussões) e está marcado CC BY-NC 3.0.
- Curve Music lista vocal em MP3 2,19 MB / FLAC 10,41 MB, pacote Gtr./Perc. 5,47 MB e, para sessões brutas, ZIPs de 41 MB (vocais) e 29,4 MB (guitarra/percussão): https://ccmixter.org/curve
- Tamy é descrita oficialmente como cantora/compositora brasileira de Vitória/ES, com repertório MPB/Bossa Nova.
- Adequação: candidato forte para experiência não comercial com voz humana brasileira e instrumentos isolados da mesma fonte musical. Não usar comercialmente nem embutir no produto sem licença adicional. Os arquivos físicos e a sincronização ainda precisam ser verificados.

### Tamy — Que Pena / Tanto Faz
- Voz isolada: https://ccmixter.org/files/tamy/10304 — duração 4:00, BPM 145, 44 kHz mono, VBR, CC BY-NC 3.0.
- Guitarra/percussão: https://ccmixter.org/files/tamy/10303 — guitarra acústica e arquivos de beat/hat FX em WAV, CC BY-NC 3.0.
- Ambas são fontes oficiais do pacote Curve Music com voz e instrumentos separados.
- Adequação: segundo pacote real PT-BR para pesquisa. O título reúne “Que Pena / Tanto Faz”; tratar como gravação contínua/medley até confirmar separação das composições e fronteiras. Não contar automaticamente como duas músicas distintas.

### Terceira possível referência — Zone / Manola Micalizzi
- Voz isolada: https://ccmixter.org/files/zone/10309 — 5:10, 44 kHz estéreo, CC BY-NC 3.0.
- Um remix publicado oferece stems de bandoneon, baixo, flauta synth, guitarra, marimba e percussão: https://ccmixter.org/files/Reiswerk/59945.
- A página do álbum cita a faixa “Penso em mim” com Manola, mas a página do pell não prova que o vocal de 5:10 seja PT-BR nem que os stems do remix correspondam ao instrumental original da mesma sessão. Manter como candidato pendente, sem contá-lo como par PT-BR elegível.

### Limites legais e qualidade
- As páginas Tamy/Zone indicam CC BY-NC 3.0. Isso permite apenas uso compatível com a restrição não comercial e atribuição. Não presumir uso comercial do Lyravoxen, treino de modelo, redistribuição ou incorporação no instalador.
- A licença dos arquivos não substitui revisão de direitos sobre composição/letra, nem as duas anotações cegas independentes e a adjudicação.
- O material não foi baixado nem processado nesta sessão. Ainda falta verificar os arquivos físicos, hashes/WAV, alinhamento temporal, letra/idioma e escopo dos direitos.
- “Music Unites Us” (https://ccmixter.org/files/Coruscate/69760) foi excluída: o autor descreve vocais/arranjo em português gerados com Suno e letras portuguesas criadas por IA; não é canto humano ground truth, embora o arquivo esteja marcado CC BY 4.0.
- “Team BRAPA Public Corpus” aparece em inventário público como PT-BR com labels fonêmicos, mas usa Custom ToS e link Drive `BRAPINHA_v101.7z`. Não usar até a licença integral ser examinada; não há evidência pública de backing stems pareados.
- GTSinger não é PT-BR (a versão pública lista chinês, inglês, francês, alemão, italiano, japonês, coreano, russo e espanhol) e possui CC BY-NC-SA 4.0. É canto humano anotado para pesquisa, mas sem elegibilidade PT-BR/comercial.

## Decisão de uso
Os pacotes de Tamy são os candidatos mais imediatos para uma primeira validação exploratória real, exclusivamente sob CC BY-NC e com atribuição. Podem servir para teste local de leitura de áudio/extração de candidatos/robustez temporal, mas **não** elevam o marco 6/9 nem provam sincronismo de playback até os dois arquivos do par serem fisicamente verificados e comparados contra anotações independentes.



## 13/12/2026 — confirmação ccMixter download 403 e Qwen timestamp route
- O endpoint oficial ccMixter API `https://ccmixter.org/api/query?ids=10306,10305,10304,10303,10309,10308&f=json&dataview=links_dl` retornou metadados para os uploads Tamy/Zone (9 assets). Todas as URLs `download_url` testadas retornaram HTTP 403 Forbidden (9/9). Nenhum WAV/FLAC/ZIP foi obtido; ffprobe, unzip, SHA de áudio, idioma e offset/drift não foram executados. Não contornar 403.
- Os leads permanecem CC BY-NC 3.0/4.0 nas páginas e somente para pesquisa não comercial com atribuição; ainda requer revisão por asset e direitos da composição/letra.
- Qwen3-ASR-0.6B (Apache-2.0, 0.6B) tem Português e declara Singing Voice/Songs with BGM. Modelo pinado no Lyravoxen: `deba00eb976b8daf9805ffd5d0fdcd7cafbb21b2`; arquivo principal `model.safetensors` 1.876.091.704 bytes, SHA256 `79d6cbd4c98c7bbffe9db2edac07f56cd6637d0d5944b27f6c2b8353840323ea`.
- Qwen3-ForcedAligner-0.6B (Apache-2.0, rev `c7cbfc2048c462b0d63a45797104fc9db3ad62b7`) tem Portuguese mas declara modalidade Speech-only. qwen-asr 0.0.6 expõe `transcribe(return_time_stamps=True)`; timestamps devem permanecer experimentais/candidate-only/shadow-only/human review para canto.
- Um agente produziu patch experimental no worktree base #3960: manifest opcional de aligner com hashes, CLI --timestamps opt-in, output candidate, 9 testes adicionais (13 total PASS). O patch perdeu-se ao encerrar a sessão e não está na branch. Uma nova tarefa está reconstruindo o diff em partes. Nenhum modelo/áudio foi baixado; nenhuma inferência executada. Não considerar o patch ainda integrado.
- #3960 / run `49067005223` provou CI, build Windows Principal, FlaUI e o mecanismo de checkpoint, não alinhamento de canto.

## Atualização de compatibilidade Qwen — 13/12/2026
- A rota `qwen-asr==0.0.6` fixa `transformers==4.57.6`; o checkpoint nativo Qwen3-ASR `.hf` requer Transformers >=5.13.0. Esse conflito impede tratar o wrapper antigo como instalação garantida para Qwen3.
- `nagisa==0.2.11` possui relato de falha no Windows quando o caminho de instalação contém caracteres Unicode. Deve ser testado/evitado ao selecionar runtime.
- Preferir avaliação do runtime nativo Transformers para Qwen3-ASR-0.6B-HF (Português, canto/BGM) e manter Qwen3-ForcedAligner-0.6B-HF opcional; o ForcedAligner declara Speech-only. Timestamps em canto só candidate-only/shadow-only/human review.
- Não há patch de timestamps integrado nem inferência real. Não baixar pesos até confirmar pin imutável, licença, arquivos, memória e compatibilidade CPU/Windows.