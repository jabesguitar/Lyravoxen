> Protocolo: ler `AGENTS.md`, `MEMORIA_CONTINUA.md` e `RETOMADA_ATUAL.md` antes de qualquer continuação.

# Checkpoint de auditoria e execução — 09/12/2026 — Lotes 00 a 06

## Pedido do usuário
O usuário enviou a compilação Windows build #3179 (run 48221322749, commit df8ce44) e pediu avanço em mais lotes. Reafirmou que a parte de sincronismo com IA já foi refeita três vezes sem funcionar no uso real. Prioridade: corrigir o caminho funcional de playback, identidade/letra, sincronização e pré-projeção; não repetir lotes que só criam contratos, fakes ou compilações sem aceite.

## Escopo e decisões
- Branch de trabalho desta rodada: `feature/ai-sync-equipe-right`.
- Branch Principal/Original: `feature/ai-sync-original-left`; HEAD consultado: `dd213f5e09d3d6cd0deaf0f05fec861d97c5d7a9`.
- Equipe no commit `df8ce44f77a902ccde6ff1735f73f27e5a540eee`.
- Não alterar `main`, não fazer merge, não alterar Android e não redesenhar XAML/layout.
- Preservar as duas geometrias (Equipe rail direita, Principal rail esquerda), APIs/serviços já funcionando, sincronismo manual, fallback offline, biblioteca, remoto e Holyrics.
- Mudanças em código funcional devem ser aditivas, com fallback, testes e escopo mínimo. Não promover candidate/shadow ou timestamps estimados a sincronização validada.
- As propostas de lote abaixo são plano de execução, não autorização para substituir engine, remover recurso ou mudar comportamento aprovado.

## Evidência GitHub — compilação #3179
- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/48221322749
- Commit: https://github.com/jabesguitar/Lyravoxen/commit/df8ce44f77a902ccde6ff1735f73f27e5a540eee
- Branch: `feature/ai-sync-equipe-right`.
- Jobs `cloud-worker-tests` e `build`: SUCCESS.
- O commit final corrige import de namespace na suíte de regressão. O conjunto da execução inclui Lotes 00–03, mas build verde não prova sincronização acústica real.
- Artefatos atuais: `Lyravoxen-Equipe-Windows-x64-portable` ID 16246520173, 88,212,855 bytes; `Lyravoxen-Equipe-Windows-x64` ID 16246085763, 88,215,607 bytes; `Lyravoxen-Equipe-Installer-Windows-x64` ID 16244794159, 62,691,534 bytes. Todos sem expiração na leitura.
- Run #3171 / 48219992143 (diagnóstico) também terminal SUCCESS nos dois jobs.
- Run #3178 / 48221273013 foi cancelado pelo push posterior (workflow tem cancel-in-progress); não empilhar pushes enquanto houver Actions em execução.
- Ainda não baixado/executado artefato no PC do usuário.

## Lotes realizados e limites

### Lote 00 — diagnóstico ampliado
- Commit `1ae078f17122188f408cf13d0241e6365805a685`; CI #3171 SUCCESS.
- Arquivo `MainWindow.Diagnostics.cs`: cadeia de exceções Whisper (tipo/HRESULT/mensagem interna), relatório de runtime e estado do player legível.
- Estado `5` explicado como vídeo carregado/cued, mas ainda não tocando. Reporta VideoId e player pronto/carregando.
- Diagnóstico melhorado; falha de carga Whisper NÃO está corrigida até receber o erro interno real do computador afetado.

### Lote 01 — playback e eventos de identidade
- Commits `b81bd878d54bc7be615312f284a70cf1ff81fca3`, `9ab41a28edd7ffc7b069d5c9cfebfa8f4d27921c`, `cea007963620d2b56706bfdd42a38dc512092581`.
- Link manual passou a carregar com autoplay; eventos do player transmitem VideoId em ready/state/time.
- Testes de regressão em OfflineTests.
- Correção de import em `df8ce44`.
- CI #3179 cobre build e testes. Reprodução física/YouTube real ainda não verificada.

### Lote 02 — inventário Whisper/runtime
- Commit `152284c58e2cc2c5ee429bb560e2b00d8fead373`.
- Inventário de DLLs Whisper/ggml/CRT/OpenBLAS e módulos efetivamente carregados, tamanhos/versões e ISA.
- O projeto usa Whisper.net, Whisper.net.Runtime e Runtime.NoAvx 1.8.1.
- Política escolhe caminho NoAvx se faltar qualquer AVX/AVX2/FMA/F16C; isso precisa ser validado em hardware físico, sem inferir que CPU é incompatível.
- Erro reportado em captura: DLL existe, AVX sim, AVX2 não, mas Windows recusou carregar whisper.dll. Possíveis causas ABI/dependência transitiva/arquitetura/runtime; causa específica ainda desconhecida.
- Nenhum teste físico i5/Xeon/AVX2/sem AVX2 realizado nesta sessão.

### Lote 03 — identidade da faixa em playlist/rádio
- Commits `ed7aee58925f97594f4afda5a92778836ede4974`, `9ab41a28edd7ffc7b069d5c9cfebfa8f4d27921c`, `cea007963620d2b56706bfdd42a38dc512092581`.
- Novo `MainWindow.PlayerIdentity.cs` reage a mudanças de VideoId, encerra reconhecimento antigo, limpa cues e projeção de faixa anterior, recupera ficha exata e prepara letra do novo item.
- Candidato de outra gravação não recebe cues automaticamente.
- Ainda não há reconhecimento de cover/composição por melodia/harmonia. Identidade atual é VideoId + metadados/resolvedor e ficha exata.
- CI #3179 passou; playlist/radio real ainda não validada.

## Achados técnicos da auditoria da cadeia atual

### A. ASR atual não é o motor de playback instrumental
- `LiveAudioTranscriptionService` captura mix de reprodução por WASAPI loopback e executa Whisper.NET local, segmentos de 5 s, timestamps por tokens.
- `StartAutoRecognitionAsync` requer letra/cartões existentes e compara transcrição com linhas salvas.
- Isso não identifica composição/cover e não encontra automaticamente uma letra para playback instrumental quando não existe letra de referência.
- Qwen3-ASR client é separado de Qwen3 Chat e retorna shadow-only; não há ligação real no orquestrador de produção.
- WhisperX usa modelo português de fala (`jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`), não modelo treinado/validado para canto.

### B. Timestamps e pré-projeção ainda não são confiáveis
- `LiveRecognition_TranscriptReceived` usa `e.AudioStartSeconds + 0.5` como tempo estimado da frase.
- Quando linhas são puladas, `AutoSyncPlanner` cria tempos estimados; cues são marcados `NeedsReview`, não tempos observados.
- O fluxo atual envia imediatamente o bloco recém-detectado por `PublishProjectionOnly` e `QueueHolyricsUpdate`; não existe scheduler de lead ~1 s comprovado.
- Não tratar estimativa, cue de baixa evidência ou NeedsReview como timing acústico real/validado.
- O caminho atual pode ser útil para rascunho/revisão; não deve ser removido nem mudar comportamento aprovado sem autorização. Criar caminho novo separado para sincronismo de playback.

### C. Orquestrador/engines
- `AutonomousAlignmentOrchestrator`, `Qwen3AsrWorkerClient`, `WhisperXForcedAlignmentClient`, `TurboLyricsLocalService`, mVocalToolkit e recovery-window executor existem, mas são candidatos/preview/shadow.
- `VocalStemManifestValidator` só valida vocal stem; não cria stem.
- Turbo-Lyrics exige stem vocal WAV já existente; UI pede seleção manual de stem.
- N7 usa adapters injetados e trust provider; sem adapters reais confiáveis, engines não executam.
- `AsrTranscriptComparisonService` calcula WER/CER lexical, sem timestamps, WordCue ou evidência acústica.
- Qwen3 runtime permanece bloqueado: `tools/qwen3-asr/requirements-bootstrap.txt` contém só `qwen-asr==0.0.6`; não há lock transitive completo com hashes verificados. Não contornar.
- Separador vocal N8.6/N8.7 bloqueado até licença exata de código/pesos/datasets e proveniência serem avaliadas.

### D. Baseline da Principal
- Head consultado `dd213f5e09d3d6cd0deaf0f05fec861d97c5d7a9`.
- Os serviços compartilhados `LiveAudioTranscriptionService.cs`, `LiveAudioSegmentQueue.cs`, `MainWindow.AiSyncProfiles.cs` foram verificados com o mesmo blob SHA nas duas variantes.
- Lotes 01–03 ainda não foram portados para Principal. A política exige portagem seletiva depois de Equipe ficar terminal/validada e revisão das diferenças de XAML.

## Sequência dos próximos lotes — foco em função real

### Lote 04 — identificar composição/cover para playback instrumental
- Construir serviço isolado de fingerprint de gravação idêntica e reconhecimento de composição/cover (features de melodia/harmonia, CQT/chroma/HPCP, subsequence similarity/DTW ou alternativa licenciada).
- Separar identidade de gravação, identidade de composição, versão/intérprete, letra e licença. Não confundir matching de título ou hash com cover identification.
- Testar com pares autorizados da mesma música em arranjos diferentes e negativas difíceis; abster quando confiança insuficiente.
- Não integrar à projeção até existirem resultados reais e critérios predefinidos.

### Lote 05 — resolver letra e referência cantada
- Busca em biblioteca/fonte permitida, letra exata, versões cantadas candidatas e metadados de versão/licença.
- Não transferir timestamps de outra gravação para playback por title/artist. Alinhar composição e ocorrências explicitamente.
- Nenhuma API paga/serviço obrigatório; manter execução local e fallback.

### Lote 06 — alinhamento vocal e timeline
- Separador vocal local apenas após licença/modelos aprovados; auto-stem em staging, manifesto hash/proveniência e validação WAV PCM.
- Comparar engines com o mesmo áudio/letra e identificar canto, repetições, melisma, pickup, backing vocal e pausas.
- Timestamps observados versus estimados devem ser tipados separadamente; não inventar tempo para linha omitida. Fail closed com NeedsReview.
- Manter Whisper atual e sincronismo manual como fallback; sem troca de prioridade de engine.

### Lote 07 — pré-projeção calibrada
- Gerar timeline de ocorrências com evidência acústica suficiente; scheduler com buffer, medição lead alvo ~1 s, P95, máximo, drift, missed/duplicate/early lines.
- Preparar bloco seguinte de quatro linhas (ou preferência configurável) antes do fim do bloco atual; mesmo bloco para projeção própria e Holyrics.
- Sem timing confiável: bloquear projeção automática e preservar cues aprovados.

### Lote 08 — integração funcional
- Ligar o novo fluxo de forma aditiva a Ao Vivo/Próxima Música/Cadastro, com identidade e sessão compartilhadas. Manter manual/saved fallback.
- Testes end-to-end com playlist/radio e troca de faixa, YouTube direto, biblioteca offline e Holyrics.

### Lote 09 — validação acústica/hardware
- Corpus autorizado PT-BR: mínimo 3 gravações, duas anotações humanas independentes por faixa + adjudicação; playback instrumental pareado com referência cantada de arranjo diferente.
- Medir lexical WER/CER, cobertura, onset/offset word, linha, mediana/P95/máximo, drift, lead da pré-projeção, missed/repeated/early blocks; CPU/RAM/tempo.
- Sem corpus/autorização disponível, documentar harness mas manter validação real pendente e score 92/100.

## Próxima ação
Continuar pelo Lote 04 apenas após registrar o pré-lote em `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md` e roadmap, antes do código. Começar pela auditoria/licença e pelo serviço isolado de cover identification. Não alterar player/projeção/cues ativos, XAML/layout ou prioridade de engine neste primeiro sublote. Aguardar CI terminal antes de novo push; depois portar seletivamente para Principal.


## 09/12/2026 — Lote 04: auditoria do fingerprint e gate de cover recognition
- Reaproveitar, não duplicar, `LocalAudioFingerprintService` (blob `06cd3ab9ba2e1dc630ae6d7962fa936f2c16ff68`). Ele cria SHA-256 de conteúdo normalizado para identidade de gravação idêntica e calcula chroma temporal em 12/48 segmentos, hash global invariante a transposição e sequência de 48 segmentos comparável por DTW com rotações de pitch class.
- Comentários do serviço definem arrangement hash/features como descoberta de candidatos somente; não validam nem aplicam perfil.
- `SyncProfileStore.FindBestExactArrangementAsync` ainda exige igualdade exata do fingerprint de arranjo e revisão da letra; `ValidatedSyncProfileApplicator` mantém o mesmo gate. O comparador de chroma não tem chamada de produção confirmada nem teste dedicado no TimelineTests (busca de usages + inspeção dos testes não encontrou referência).
- Lote 04, sublote 04.1: criar suíte específica de semelhança musical com fixtures determinísticas para identidade exata, cover/transposição, mudança moderada de andamento, arranjo diferente e negativos difíceis (música distinta com progressão comum, silêncio, ruído, áudio curto, intro diferente). Registrar limiares e margem entre primeiro/segundo candidato; não validar perfil nem transferir timing.
- Lote 04, sublote 04.2: estender a representação para comparação subsequencial/recortes de duração diferente e variação de introdução, com abstention quando score/margem/duração/evidência insuficientes. Testes devem quantificar falso positivo/negativo; sem corpus autorizado, somente resultados sintéticos não contam como prova acústica.
- Lote 05 deve consumir apenas identidade de composição como evidência para localizar letra e referência vocal, sem herdar tempo da gravação de origem. Lote 06/07 seguem separados.
- Pesquisa/licença: Essentia, turbo-lyrics e demais candidatos estão somente documentados; não adicionar dependência/weights sem licença exata, runtime Windows e validação Intel. Não usar código AGPL ou pesos NC no produto.
- Nenhuma alteração de código neste sublote; auditoria concluiu com bloqueio de integração. Checkpoint detalhado: `docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md`.


## 09/12/2026 — Revisão dos gates dos Lotes 05–09
- Lote 05 (letra/referência): `LyricsPreviewService` pode sugerir letras e metadados, mas título/intérprete ou semelhança de arranjo não provam que a composição/versão é a correta. Manter origem/licença, composição, versão, lyric revision e occurrence map separados. Fonte sem licença clara não pode produzir projeção automática.
- Lote 06 (alinhamento): `TurboLyricsLocalService.AlignReferenceAsync` exige vocalStemWavPath e referência; parser valida saída, mas serviço entrega preview e não insere cues. `VocalStemManifestValidator` garante integridade do stem, mas não cria o stem. `WhisperX` e `WordCueAligner` não podem ser descritos como alinhadores cantados calibrados em PT-BR.
- Lote 07 (pré-projeção): `ProjectionLeadSeconds` e o bloco atual existem, mas o reconhecimento ao vivo envia bloco observado sem scheduler de lead calibrado; offset +0,5s e linhas puladas são estimativas. Criar serviço isolado de agendamento/telemetria antes de conectá-lo ao player; medir target/actual lead, late/early, duplicated/missed lines, P50/P95/max e drift. Sem dados confiáveis, fail closed.
- Lote 08 (integração): contrato esperado deve carregar sessionId/videoId/source recording/composition/lyrics revision/occurrence map e cancelar jobs imediatamente na troca de vídeo. Implementar aditivo depois de Lotes 04–07, sem alterar manual sync/fallback ou layouts.
- Lote 09 (aceite): benchmark existente exige duas anotações independentes e adjudicação; exige corpus PT-BR autorizado. Sem material, reportar blocked, não zero-error nem PASS. Corpus: mínimo 3 gravações; referência cantada e playback instrumental pareados; duas anotações humanas por áudio e adjudicação, preservando privacidade e não comitar áudio/letra/stem ao Git.
- Workable without real audio: contract validation, deterministic tests of invalidation/cancellation, synthetic signal smoke for numeric correctness only, worker lifecycle/timeout, schema/manifest/lock gates, diagnostic packaging. Not evidence of singing accuracy.
- Next code candidate (after new pre-registration): Lote 07a isolated projection scheduler + metrics model/unit tests, not yet wired to existing live projection. This avoids changing current manual/live path before the lead logic has a testable clock contract. Do not count as fully completed Lote 07.


## Pré-registro — Lote 07a: scheduler de pré-projeção isolado
- Objetivo restrito: criar serviço puro e testável que, a partir de posição absoluta do player, estado de reprodução, lista validada de cues e número de linhas, determina janela para preparar próximo bloco e mede lead observado versus alvo. Padrão de bloco: 4 linhas; alvo de preparação: ~1 s antes da primeira linha do próximo bloco, configurável.
- O scheduler não pode enviar texto ao monitor/Holyrics, alterar cues, aplicar perfil ou se conectar ao fluxo ativo nesta etapa. Entrada deve declarar fonte dos cues e recusar `NeedsReview`, tempos estimados, cue inválido ou sessão/VideoId divergente. Não inventar timestamp para linha sem evidência.
- Saída: plano imutável com sessionId/videoId, índice de bloco atual/próximo, horário de preparação (posição absoluta), lead alvo, estado e reason code. Telemetria registra target lead, actual lead, delta, early/late, missed/duplicate e drift. Sem clock válido/tocando, nenhum plano é emitido.
- Testes puros no `Lyravoxen.TimelineTests`: boundaries, pausa/buffering/cued, seek para frente/atrás, cue NeedsReview, identidade/session mismatch, bloco com menos de 4 linhas, bloco final, relógio regressivo e atraso. Fixtures sintéticas validam somente aritmética/contratos; não provam precisão musical.
- Arquivos previstos: novo `Models/ProjectionScheduleContracts.cs`, novo `Services/ValidatedProjectionScheduler.cs`, TimelineTests csproj e Program.cs. Não editar `MainWindow.xaml`, `MainWindow.xaml.cs`, `MainWindow.PlayerIdentity.cs`, Holyrics, `LiveAudioTranscriptionService` ou `AutoSyncPlanner` nesta etapa.
- Gate: cloud test + Windows build; no próximo lote, revisão manual de diff e teste físico para validar o relógio. Manter manual sync e caminho atual intactos.


## 09/12/2026 — Lote 07a codificado; CI #3180 aguardando término do teste móvel
- Código commit `5bd6c93d5a51b63e2997ec3dabf92e2beea0191e` na `feature/ai-sync-equipe-right`; arquivos novos `ProjectionScheduleContracts.cs` e `ValidatedProjectionScheduler.cs`; ampliados `Lyravoxen.TimelineTests.csproj` e `Program.cs`. Um único commit atômico, sem cancelar workflows prévios.
- Serviço é puro e não está ligado ao player/monitor/Holyrics. Exige SessionId/VideoId/revisão da letra exatos, profile Validated, timing source AcousticObserved e estado Playing; rejeita pause/buffering/cued, NeedsReview, Estimated, relógio inválido, identidade divergente e ausência de bloco seguinte. Mede lead previsto/real e sinaliza preparo antecipado/atrasado/alvo perdido.
- 16 assertions novas foram incluídas para janela, estado, identidade, letra, revisão, timestamp estimado, bloco final e telemetria. Sintéticas apenas validam aritmética e gates, não sincronismo musical.
- CI #3180 / run `48223658655` no SHA acima: no último estado consultado, `cloud-worker-tests` IN_PROGRESS; 16 de 21 steps concluídos com sucesso, incluindo Test offline media service, C# static checks, AI tech parity, assets, WhisperX, Qwen, Cloudflare Worker, Chromium e public request form. Step `Test mobile remote page` ainda IN_PROGRESS; steps de post-job pendentes. Job Windows build ainda não iniciou. Não declarar CI ou lote aprovado até run COMPLETED/SUCCESS e artefatos.
- Logs do step móvel retornam BlobNotFound no endpoint temporário, portanto não foi possível inspecionar output. Não assumir travamento nem falha.
- Revisão estática do scheduler identificou pendência antes de aprovar: lote atual agrupa contagem de linhas sem impor fronteiras de SectionId/OccurrenceIndex. Próximo ajuste deve impedir que bloco avance para seção/ocorrência seguinte e acrescentar teste de refrão repetido. Não fazer novo push enquanto #3180 estiver ativo para evitar cancel-in-progress; fazer correção consolidada depois do término/diagnóstico.
- Não editados MainWindow, XAML, PlayerIdentity, LiveAudioTranscriptionService, AutoSyncPlanner, Holyrics ou perfil ativo. Sincronismo manual e fallback permanecem inalterados. Score acústico oficial continua 92/100.
- Próxima ação após CI #3180: (1) fechar/ler resultado cloud e build; (2) patch único para seção/ocorrência no scheduler e teste; (3) CI novo; (4) depois definir portagem seletiva para Principal. Lotes 04–06 e 08–09 ainda pendentes conforme este checkpoint.


## 09/12/2026 — Esclarecimento do usuário e correção de escopo do Lote 07
- Configuração de bloco é variável de 1 a 10 linhas; quatro linhas era apenas exemplo. Não codificar quatro como regra ou default imposto. LinesPerBlock deve respeitar a configuração ativa (validação 1–10).
- Preparação é contínua: o próximo bloco deve estar pronto antes do seu início vocal, sem repetir o bloco anterior; preservar repetições musicais reais como novas ocorrências. O agrupamento não pode cruzar SectionId/OccurrenceIndex.
- O scheduler existente é isolado e ainda não integrado ao player. Antes de considerar 07a concluído, corrigir fronteiras de seção/ocorrência e cobrir refrões repetidos. Depois desenhar o ciclo de buffer/estado para preparar sucessivamente o bloco seguinte, e somente integrar após alinhamento acústico válido.
- Pesquisa pública inicial identificou singhouse/singhouse, AutoKaraoke, Ax-Easy Lyricist Sync Desktop e Open Karaoke. São referências, não dependências aprovadas; revisar licença por componente, pesos, runtime e requisitos de hardware.
- O usuário solicitou pesquisa ampla e engenharia reversa, mas não é necessário nem aceitável recorrer à Dark Web, vazamentos, bypass de proteção ou material sem proveniência. Restringir-se a fontes públicas e métodos lícitos.
- Run #3180 / 48223658655: COMPLETED/SUCCESS; ambos jobs cloud-worker-tests e build Windows concluídos. Artefatos Equipe confirmados: portable 16247365831, x64 16246774292, installer 16246682315. CI não prova sincronismo acústico.
- Próxima sequência: corrigir scheduler + testes de fronteira; CI; depois Lote 04.1 com suíte de identidade/cover e negativos difíceis, sem alterar player/layout/engine ativa. Score acústico permanece 92/100.


## Pesquisa técnica complementar (09/12/2026)
- Ver relatório detalhado em docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md.
- Candidato prioritário de alinhamento em mix vocal: w2v-BERT 2.0 Music Lyrics CTC (MIT) com export ONNX INT8 CPU (cerca de 587 MB); treinamento não documentado, sem avaliação PT-BR específica e offsets de palavras não confiáveis. Ainda não aprovado para incorporação.
- Turbo-Lyrics (MIT) tem caminho CPU e modelo CTC português Apache-2.0, mas requer stem vocal e o modelo português é treinado para fala, não especificamente canto.
- Qwen3-ASR Apache-2.0 suporta português e música com canto, mas sem benchmark PT-BR cantado; ForcedAligner é de fala.
- Sylla-600M é GPL-3.0, sem resultado PT-BR e com corpus de gravações comerciais não distribuído; apenas referência de pesquisa.
- Essentia é AGPLv3 para uso não comercial e modelos CC BY-NC-SA; CoversBR oferece metadados/features, não áudio, sob CC BY-NC-SA. Não incluir esses componentes/dados na distribuição sem licenças compatíveis.


## 09/12/2026 — Resultado de 07a e abertura do Lote 04.1
- #3181 (`48224979156`, SHA `6753927a1ba7525c4c177a9a6f7b9c6bd37fffe2`) e #3182 (`48225804868`, SHA `f2157dda10c772a11ae4f15034d069423d514209`) COMPLETED/SUCCESS. Artefatos x64/portable/installer confirmados e registrados em RETOMADA_ATUAL.md.
- 07a: CI passou com linhas configuráveis 1–10, fronteiras de SectionId/OccurrenceIndex, bloco seguinte de nova seção/ocorrência e índice local reiniciado em 0. Ainda sem ligação ao player ou timing acústico real.
- Lote 04.1 inicial: comparador cromático isolado para teste puro; silêncio e payload inválido rejeitados; testes sintéticos de igualdade, transposição e sequência não relacionada. Não é aceite de cover e não há thresholds de produção.
- Pesquisa e licenças documentadas em `docs/AI_SYNC_EXTERNAL_TECH_RESEARCH_2026-12-09.md`.
- Próximo: CI do commit 04.1, depois negativos difíceis, score/margem top-1/top-2 e abstention; Lote 04.2 acrescenta subsequência/intro variável e mapa temporal. Score acústico permanece 92/100.
