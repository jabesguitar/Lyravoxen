# Lyravoxen AI Lyrics Sync Engine — weighted completion checklist

Updated: 2026-12-06
Branch: `feature/ai-lyrics-sync-engine`
Scope: Windows Desktop only. `main` read-only; Android/APK untouched.

This is the calculation source. Weights total exactly 100 points. Partial credit is awarded only for code present and connected to a real path; validation credit requires actual Windows CI evidence.

| Work package | Weight | Earned | Evidence / remaining work |
|---|---:|---:|---|
| Shared coordinator, deduplication, priority queue and bounded workers | 14 | 14 | Live/next/requests/remote routes, deduplication, promotion, bounded workers and reference-counted queued cancellation |
| Offline/Hybrid/Online policy and local-first lyric discovery | 7 | 7 | Persisted mode, strict Offline path and current library lyrics overriding stale cache |
| Persistent preparation cache and provenance | 7 | 7 | Atomic JSON cache keyed by video, mode and engine version, source and expiry |
| Per-song status feed and Windows UI surfaces | 7 | 7 | Per-track feed, 200-item retention, live alignment, cache save and profile-save states |
| Local audio-content fingerprint | 11 | 11 | Streaming constant-memory exact hash plus 12-segment coarse identity and 48-segment fine chroma sequence; bounded DTW handles global transposition, local tempo changes and tested section removal; candidate-only, never auto-applies |
| Safe Validated profile application | 9 | 9 | Exact local SHA-256 path plus separate YouTube source-ID path requiring same video ID, duration within 0.5s, composition, lyrics revision, 90% average/82% per-word gates and explicit operator approval; no title/artist or cross-video fallback |
| Sung-word alignment | 19 | 13 | Existing Whisper token/lexical timeline pipeline plus optional local WhisperX CPU worker, versioned JSON protocol, offline model execution, timeout/cancellation, app integration, separate acoustic score and fail-closed NeedsReview; 6 points remain for real pt-BR singing/model accuracy validation |
| Whisper model lifecycle manager | 6 | 6 | Consent, byte/percent progress, cancellation, retry, pinned model source, size and SHA-256 verification |
| All entry routes and remote/queue/history/library integration | 6 | 6 | Ao Vivo/LoadVideo, Próxima, Pedidos, remote req/lib/url queue, history selection and local MP3/WAV all enter the shared coordinator; route audit completed |
| Playback clock, seek/pause, projection and Holyrics integration | 4 | 4 | Stateless word clock and local active-word highlighting plus Holyrics QuickPresentation slides (one phrase slide per word), StyledText highlight and ActionGoToIndex updates for local/YouTube playback; optional permission/version fallback to phrase-level |
| Windows build, automated execution and acceptance matrix | 10 | 8 | Windows build, tests, portable ZIP and installer have passed in prior CI; two points reserved for final real-PC/live/projection acceptance |
| **TOTAL** | **100** | **92** | **8 weighted points remain** |

## Current percentage

- Implementation and CI coverage: **92%**
- Remaining weighted work: **8%**
- This is the weighted AI synchronization engine scope only, not the percentage of the entire Lyravoxen application.

## Calculation corrections

The previous 82% figure was superseded because its category weights totaled 108 rather than 100. The corrected 76% figure was then increased only for subsequently implemented and tested local profile review and word-level projection playback. The current weights above sum exactly 100.

## Safe profile approval

A new WordCue draft remains `NeedsReview`. The Windows manual-sync tab offers explicit approval for two separate identity paths:

1. **Local file:** exact normalized audio SHA-256, exact composition key, exact non-empty lyrics revision, at least 90% average lexical similarity, at least 82% per word, valid word timeline and operator confirmation after viewing a timestamped sample of the first 12 words.
2. **YouTube source without local file:** exact parsed YouTube video ID, player duration within 0.5 seconds, exact composition key, exact non-empty lyrics revision, the same confidence/timeline gates and explicit operator confirmation. The profile must not contain a local audio fingerprint.

A Validated YouTube profile is reused only for the same source ID and duration and the exact lyrics revision. No match is made by title, artist, similar arrangement or another video ID. The video ID is a stable source identifier, not a cryptographic audio hash; an in-place replacement preserving both ID and duration is not detected. If any check fails or the operator declines, the draft remains `NeedsReview`.

## Playback behavior

For an exact `Validated` local profile, a stateless absolute-clock lookup selects the active word and highlights it in the local ProjectionWindow. It naturally supports pause and backward/forward seek. Holyrics still receives phrase-level cues; word-level Holyrics projection remains open.

## Fingerprint limitations

The local exact audio-content hash remains SHA-256 over normalized decoded audio samples and tolerates gain changes. A separate 48-segment chroma feature sequence with bounded DTW now surfaces transposed/local-tempo/section-edited arrangement candidates; it is candidate-only and never substitutes for exact SHA-256 identity. YouTube source-ID reuse is a separate exact video ID + duration path, not an audio hash.

## Evidence status

- Windows CI #1676 completed build, regression tests, portable ZIP and installer successfully.
- Windows CI #1678 completed build/tests after cancellation work.
- Windows CI #1679 completed successfully after fingerprint-worker serialization.
- Windows CI #1683 passed build/tests for live status publication.
- Windows CI #1691 passed build/tests and packaging for word-level local projection and local fingerprint persistence.
- Windows CI #1695 passed build/tests for explicit safe profile approval and confidence gates.
- Windows CI #1697 passed build/tests after stale-track guards; #1698 passed build/tests and portable packaging with timestamped review sample, installer was still running at the last check.
- CI #1699 validates fail-closed behavior when lyrics revision is missing.
- No local .NET SDK is available in the chat environment; compilation/test claims refer to Windows GitHub Actions.
- Two validation points remain reserved for final manual Windows playback, physical audio capture and Holyrics/projection acceptance.


## Additional regression coverage — Whisper model quarantine

A no-network test verifies that a model with the expected byte length but invalid content hash is quarantined and rejected. This strengthens the existing model lifecycle package; it does not change earned weight or the 79/21 weighted total.

## Local audio preparation through the shared coordinator

The latest coordinator route now performs local MP3/WAV fingerprinting, composition candidate lookup, lyrics revision calculation and exact Validated profile lookup. The live local-audio path consumes the returned result; the strict identity and stale-track safeguards remain in place.


## Latest CI evidence — batch 16/17

- CI #1706: completed successfully — Windows publish, full console regression suite, portable ZIP, Inno Setup installer build and artifact uploads.
- CI #1707: Windows publish, full console regression suite (including silent-audio spool cleanup), portable ZIP and artifacts passed; installer build/upload was still running at the last check.
- Two manual acceptance points remain reserved for real PC playback, physical audio capture and Holyrics/projection smoke test. Weighted total remains 81/100.


## CI #1707 final result

CI #1707 completed successfully: Windows publish, full console tests, portable ZIP, Inno Setup installer generation and artifact uploads. The manual Windows playback/audio/Holyrics acceptance points remain reserved.


## Atualização de estabilidade — CI #1735–#1738

Os quatro runs falharam após o publish da aplicação, na etapa de testes: #1735 WordCue→LyricCue; #1736/#1737 CS0128 por variável de teste duplicada; #1738 retenção do status feed (teste esperava 200, código mantinha 250). Correção aplicada no commit `ea30d0608ccb7b3c1d3d9a446bbf9bc854e1fffe`, alinhando o limite a 200 e removendo constante morta. O run subsequente ainda precisa confirmar a correção. **Percentual funcional permanece 87/100**, sem crédito de conclusão por mera correção de regressão.


## CI #1739 — regressão de retenção corrigida

Run 47684066288 (#1739) validou com sucesso Restore, Windows publish, `Test cue timeline`, pacote portátil ZIP e uploads do executável e ZIP. O teste de retenção passou com limite de 200 entradas. Inno Setup foi instalado; no último acompanhamento, a etapa Build Windows installer ainda estava em andamento, portanto o resultado terminal/artefato do instalador não está confirmado. O percentual funcional permanece **87/100**; corrigir a regressão e passar CI valida estabilidade, não acrescenta escopo funcional.


## CI #1739 — resultado final (2026-12-06)

Run `47684066288` concluído com `success`. Windows Restore, publish/build, suíte `Test cue timeline`, pacote ZIP portátil, upload do executável, upload do ZIP, instalação do Inno Setup, geração do instalador Windows e upload do instalador passaram. A regressão de retenção do status feed em 200 entradas está validada. O percentual funcional permanece **87/100 (13 pontos restantes)**: correção de regressão e validação CI não acrescentam pontos funcionais. Aceite manual em PC/projeção continua pendente.


## Lote 27 — fingerprint temporal fino com DTW (2026-12-06)

A fingerprint local mantém o SHA-256 normalizado como identidade exata e acrescenta ArrangementFeatures, uma sequência cromática de 48 segmentos. Um DTW limitado compara sequências com uma única rotação global de semitons e tolera variações locais de andamento e uma seção intermediária removida. O recurso só descobre perfis candidatos da mesma composição; não altera a regra de aplicação, que continua exigindo fingerprint SHA-256 exato, revisão exata da letra e aprovação humana.

Validações sintéticas adicionadas:
- Progressão harmônica transposta: reconhecida como candidata.
- Mudança local de duração entre seções: reconhecida.
- Remoção de seção intermediária: reconhecida como candidata.
- Progressão em ordem invertida: rejeitada como candidato forte.
- Integração do coordenador: perfil de gravação alternativa aparece apenas em ArrangementCandidates; perfil exato Validated continua sendo escolhido somente por SHA-256 e revisão de letra.
- Compatibilidade: assinaturas antigas chroma-temporal-v2 ainda podem gerar candidato por igualdade exata; não são convertidas em identidade exata.

CI #1780 (47686005874) concluiu build, suíte Test cue timeline, ZIP portátil, instalador e uploads com success. CI #1785 (47686193761) também concluiu com success: Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads passaram, incluindo os testes de mudança local de andamento e remoção de seção. CI #1786 passou Restore, Build e Test cue timeline com a regressão adicional de cópia de ArrangementFeatures nos snapshots; empacotamento/instalador ainda estava em execução na última verificação.

O item de fingerprint passa de 10/11 para 11/11. O total ponderado sobe de **87/100 para 88/100**; restam **12 pontos**. Não há crédito adicional para forced alignment, perfil remoto/YouTube, projeção palavra-a-palavra no Holyrics ou aceite físico em Windows.


## Lote 29 — identidade exata de origem YouTube (2026-12-06)

Perfis de sincronização agora podem ser aprovados e reutilizados para um vídeo YouTube sem arquivo local, em um caminho separado do SHA-256 local. O perfil grava SourceVideoId e SourceDurationSeconds. Aprovação e aplicação exigem mesmo ID, duração dentro de 0,5 segundo, composição exata, revisão exata da letra, 90% de similaridade lexical média, 82% por palavra, timeline válida e confirmação do operador. O perfil sem fingerprint local não pode usar o caminho de arquivo; não há fallback por título, artista ou vídeo semelhante.

Testes adicionados para ID diferente, duração diferente, revisão de letra diferente, lookup exato e rejeição de aplicação a outro ID. O Windows CI #1821 (47687330074) passou Restore, Build e Test cue timeline; ZIP/installer ainda estava em execução na última verificação. Runs #1818 e #1816 também passaram Build/Test para a integração e os testes de validação. O workflow completo deve ser conferido antes de fechar.

A categoria Safe Validated profile application sobe de 8/9 para 9/9. O total ponderado passa de **88/100 para 89/100**, restando **11 pontos**. Limitação explícita: ID de vídeo + duração não é hash criptográfico do áudio e não detecta alteração de mídia feita no mesmo ID mantendo a duração.


## Lote 30 — projeção palavra-a-palavra no Holyrics (2026-12-06)

A integração Holyrics agora transforma uma timeline WordCue Validated em uma Quick Presentation com um slide por palavra. Cada slide preserva a frase e destaca a palavra ativa em ciano/negrito com StyledText; ActionGoToIndex move o slide conforme os timestamps do áudio local ou do player YouTube. O adaptador não cria nem corrige timestamps: só consome palavras já validadas.

ActionGoToIndex é permissão opcional, para não quebrar a projeção por frase existente. O recurso requer Holyrics API Server Local v2.23+ para o array de slides; se a permissão faltar, a versão não suportar o formato ou a navegação falhar, o app volta à projeção por frase. O fim da reprodução fecha a apresentação rápida. O modo de projeção manual pode substituir a sequência automática.

O builder foi testado para slide por palavra, mapeamento de índice, destaque StyledText, escape de texto e rejeição de cues fora de ordem. CI #1846 (47688160561) concluiu **completed / success**, incluindo Restore, Build, Test cue timeline, ZIP portátil, instalador e uploads. Também passaram #1838 e #1835. A aceitação física no Holyrics do usuário continua reservada no plano manual.

A categoria Playback clock, seek/pause, projection and Holyrics integration sobe de 3/4 para 4/4. Total ponderado: **90/100**, restam **10 pontos** — 8 para forced alignment musical validado e 2 para aceite físico em PC/projeção.


### Lote 31 — avaliação independente de alinhamento pt-BR (2026-12-06)

Preparação metodológica adicionada; nenhuma precisão musical foi medida.

- Criado `tools/whisperx-aligner/evaluate_alignment.py`: lê JSON de referência manual independente e predição, pareia palavras por sequência, calcula cobertura, omissões, predições sem par, erro absoluto de ponto médio, mediana/P95 e tolerância descritiva. Também registra métricas de CPU/RAM/duração fornecidas pelo operador.
- Criado `docs/WHISPERX_MUSICAL_VALIDATION_PROTOCOL.md`: exige ao menos três gravações autorizadas, anotação independente, identificação de ocorrência de refrão, camadas separadas para voz principal/backing vocals, e avaliação de ad-libs, instrumental, pronúncia e andamento.
- Criado `tests/fixtures/whisperx-evaluation/README.md`: documenta o formato de dados e proíbe versionar áudios/letras protegidas ou dados pessoais.
- Limitação explicitada: pareamento LCS por texto não desambigua refrões idênticos sozinho; occurrence_id/section_id exige auditoria separada. Não inferir ad-lib a partir de palavra sem par.
- Não foram usadas gravações reais nem modelos WhisperX nesta execução. Não há métricas de erro/CPU/RAM/duração observadas. Os 6 pontos de validação musical permanecem pendentes.
- A execução do avaliador deve ser coberta por CI no próximo Windows build; nenhuma precisão musical ou ponto ponderado foi reivindicado neste lote.

## Lote 28 — crédito de infraestrutura WhisperX

Após o run #1809 (47686919441) concluir success em Restore, Build, Test cue timeline, ZIP, instalador e uploads, foram atribuídos **2 pontos** à infraestrutura efetivamente implementada e testada:
- 1 ponto: worker local WhisperX CPU, protocolo JSON versionado, configuração explícita, modo offline, sem download automático, timeout e cancelamento.
- 1 ponto: integração no fluxo local, validação estrita do payload/timeline, AlignmentScore separado de cobertura lexical, fallback ASR e status sempre NeedsReview.

Os **6 pontos restantes** dentro da categoria Sung-word alignment dependem de executar o modelo instalado com gravação real de canto pt-BR e medir qualidade musical (refrões repetidos, ad-libs, instrumental, pronúncia e mudanças de andamento). Não afirmar que precisão musical foi validada.


## Lote 32 — validação defensiva do avaliador (2026-12-06)

O avaliador rejeita elementos de referência/previsão malformados, timestamps não numéricos/não finitos, root/resources inválidos e tolerância negativa/não finita. CLI smoke test com fixture sintética passou, incluindo caminhos inválidos (exit code 2). Essa validação da ferramenta não acrescenta pontos funcionais nem substitui o teste com gravações reais; o total fica 92/100 até evidência musical e física.


## Atualização Lote 33 — integração CI do avaliador
- Teste CLI Python integrado à suíte TimelineTests e cópia do script para output de testes.
- Verificações sintéticas de métricas e rejeição de tolerância inválida.
- CI #1880 / Run `47689793580` ainda in_progress na última leitura; conferir conclusão depois.
- Sem avanço ponderado, continua 92/100.


## Correção CI #1880 e lote 33 — 2026-12-06

- CI #1880 (Run `47689793580`, commit `c94da7310136efde64d1d2127f90d1db2eb2b3b7`) compilou o app Windows com sucesso, mas falhou em `Test cue timeline`: os novos testes CLI usavam `ProcessStartInfo`/ `Process` sem `using System.Diagnostics;`.
- Corrigido o import em `tests/Lyravoxen.TimelineTests/Program.cs`.
- Corrigido `tools/whisperx-aligner/evaluate_alignment.py` para checar tipo de item antes de acessá-lo e exigir raiz JSON objeto; evita AttributeError com fixture malformada.
- Acrescentados casos CI para raiz array, item null e timestamp textual não numérico; devem retornar exit code 2.
- Execução local independente do script Python com fixture sintética e três tolerâncias inválidas + três payloads malformados: PASS. Fixture artificial: 2 pareamentos, 1 omissão, 0 extras, mediana do erro de ponto médio 70 ms, P95 74,5 ms. Esses valores são sintéticos e não medem WhisperX nem canto.
- Aguardar o novo CI para confirmar build/testes Windows. Checklist funcional permanece 92/100; sem áudio autorizado/ref manual, os 6 pontos musicais continuam pendentes; sem máquina/Holyrics físico, 2 pontos finais pendentes.


## CI #1889 — integração do avaliador concluída em teste Windows (2026-12-06)

- Run `47689995404`, commit testado `a89fbc9c76cb834e396da8f424d08f8bf42c2bb9`.
- Restore, Build do aplicativo, Test cue timeline (inclui CLI de avaliação com fixture sintética e rejeição de payloads/tolerâncias inválidos), ZIP portátil, upload do build e ZIP, Inno Setup, Build Windows installer e upload do instalador foram observados concluídos com success.
- Corrigida a falha do run #1880: import `System.Diagnostics` ausente nos testes. O avaliador também rejeita JSON malformado antes de acessar campos.
- Este CI valida compilação/testes/empacotamento e a ferramenta de análise com entradas sintéticas. Não executa WhisperX nem mede áudio cantado.
- A checklist permanece em **92/100**; os 6 pontos musicais dependem de gravações autorizadas e referência independente; os 2 pontos finais dependem de aceite físico Windows/Holyrics/projeção.


## Correção CI #1891 e verificação pendente #1905 (2026-12-06)

- CI #1891 / Run `47690075697` falhou em `Test cue timeline` porque o bloco para JSON malformado referenciava variável fora de escopo `evaluatorScript` em vez de `pythonScript`.
- Corrigido em `90a927826a9df790265a814a376bd3c95395657b`. Casos continuam verificando item nulo, raiz array e tempo textual não numérico com exit code 2.
- CI #1905 / Run `47690228901` foi iniciado para o commit corrigido; no momento do registro estava em checkout. Não afirmar sucesso até terminar Restore, Build, Test cue timeline, ZIP e instalador.
- CI #1889 / Run `47689995404` é evidência verde completa para o commit anterior `a89fbc9...`, com todos os passos inclusive installer upload e três artifacts disponíveis.
- Peso permanece 92/100. Não houve áudio real de canto pt-BR nem aceite físico nesta sessão.

## Verificação local do avaliador e preparação de modelo pt (2026-12-06)

- `tools/whisperx-aligner/evaluate_alignment.py` foi executado localmente com fixture sintética: PASS; 2 pareadas, 1 omitida, 0 extras, mediana 70 ms e P95 74,5 ms. Esses valores são artificiais e não medem música nem WhisperX.
- Foram rejeitadas seis entradas inválidas com exit code 2: tolerâncias -1/NaN/Infinity, raiz JSON array, elemento null e timestamp não numérico.
- O guia `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` detalha Python 3.11, PyTorch CPU, WhisperX, FFmpeg, cache explícito do modelo `pt` e execução offline. O hook WhisperX é para áudio local; streams YouTube sem arquivo local continuam no caminho ASR/marcação.
- CI #1905 / Run `47690228901` passou Build e estava em Test cue timeline na última consulta; confirmar resultado terminal.
- A checklist continua em 92/100: 6 pontos musicais dependem de gravações autorizadas e referência manual independente; 2 pontos dependem de aceite físico.

## HEAD corrigido e CI #1919 (2026-12-06)

- O log #1905 referia-se a commit `90a9278...` anterior ao import de Diagnostics; foi verificado que a árvore posterior continha código com ordem de commits incorreta.
- Corrigido diretamente no HEAD atual `5385db378c033bd4ca79472ead1b321d9576ed20`: `using System.Diagnostics;` no topo e uso de `pythonScript` em todos os casos malformados.
- CI #1919 / Run `47690435999` foi iniciado especificamente no SHA `5385db3...`; confirmar estado final e logs dessa execução.
- CI #1889 / Run `47689995404` permanece concluído com sucesso e artefatos; valida o código/teste anterior à extensão dos casos malformados.
- Percentual ponderado permanece 92/100. Testes sintéticos não contam como validação musical e não concedem pontos.


## Run Windows #1919 — validação do HEAD de código corrigido (2026-12-06)

- Run ID: `47690435999`
- SHA de código testado: `5385db378c033bd4ca79472ead1b321d9576ed20`
- Build Windows: success.
- Test cue timeline: success, incluindo execução do avaliador Python com fixture sintética e validação de tolerâncias inválidas e estruturas JSON malformadas.
- ZIP portátil: success.
- Upload Windows x64: success; artifact ID `16005410631`.
- Upload ZIP portátil: success; artifact ID `16004816769`.
- Inno Setup: success; build do instalador estava em execução na última consulta. Confirmar upload/resultado final para declarar o workflow inteiro success.
- O CI #1919 valida a árvore de código-testes, não executa WhisperX nem avalia canto. Checklist permanece 92/100.

## CI #1919 — concluído com sucesso e artefatos completos (2026-12-06)

- Run ID `47690435999`, run #1919, SHA de código `5385db378c033bd4ca79472ead1b321d9576ed20`.
- Todas as etapas concluídas com success: Restore, Build, Test cue timeline, ZIP portátil, upload Windows x64, upload ZIP, instalação Inno Setup, Build Windows installer e upload do instalador.
- Artefato app x64: ID `16005410631`, 75,76 MB, SHA256 `5c37fb9e2e7b07f3adfdeb73a3e6e969b7b6274412d761d818c9eb6d0989b174`.
- Artefato ZIP portátil: ID `16004816769`, 75,80 MB, SHA256 `75b7f6ca7e70cfb739b75ae16c369ca5af351805f8b3bdcf59710d3671c8b9f5`.
- Artefato instalador: ID `16004882335`, 53,28 MB, SHA256 `30f0d82de48987e7164547a41428797a5e6287d9e3e7f13fb62a94e17d0cc5b5`.
- Esse CI valida a árvore de código/testes e pacote Windows. O teste do avaliador usa dados sintéticos e não executa WhisperX nem mede alinhamento acústico real.
- Checklist ponderada permanece 92/100. Próximos 6 pontos precisam de pelo menos três gravações autorizadas pt-BR com anotação independente; 2 pontos finais dependem de teste físico Windows/Holyrics/projeção.


## Lote 35 — correção do registro CI #1919 (2026-12-06)

Confirmação terminal do Run #1919 / `47690435999`, SHA testado `5385db378c033bd4ca79472ead1b321d9576ed20`: `completed / success`. Todas as etapas passaram, inclusive installer build/upload. IDs: app x64 `16005410631`; ZIP portátil `16004816769`; instalador `16004882335`. Corrige a nota intermediária que dizia para ainda confirmar o installer. O CI testa build e fixtures sintéticas, não execução WhisperX real nem áudio cantado.

## Lotes 36–40 — expansão da validação e preparação WhisperX (2026-12-06)

- Avaliador `tools/whisperx-aligner/evaluate_alignment.py` ampliado para parear por `section_id + occurrence_id + layer`, isolando refrões repetidos e camadas vocais; grupos que só aparecem na previsão também são reportados como extras.
- Métricas separadas para erro absoluto de início, fim e ponto médio, com mediana e P95; validação de recursos CPU/RAM/duração e identidades.
- Adicionado `tools/whisperx-aligner/verify_model.py` para preparar/carregar alinhador `pt` em CPU e verificar modo offline.
- Adicionado `tools/whisperx-aligner/prepare_whisperx_pt.ps1` com instalação opt-in de venv, PyTorch CPU e WhisperX, preparação explícita do modelo e verificação offline. O script não habilita o backend do app.
- README de fixtures e protocolo atualizados com IDs de seção/ocorrência/camada.
- Testes C# adicionados para refrão repetido e separação lead/backing, além de verificar cópia/CLI do helper de modelo.
- CI #1950–#1957 falharam em commits intermediários por assertion antiga que esperava o campo `median_absolute_midpoint_error_ms`; schema novo usa `metrics.midpoint.median_absolute_error_ms`. Corrigido no commit `c775c675306ec2b6608397dc27c2e7b5a62f7ccc`.
- CI #1961 / Run `47691882283` está validando o commit com assertion atualizada. Consultar resultado terminal antes de declarar camada verde.
- Nenhum áudio real foi processado; não houve mudança de pontuação ponderada. Checklist permanece 92/100 até evidência com três gravações autorizadas e aceite físico.


## Lotes 41–43 — telemetria de execução e contrato C# (2026-12-06)

- Worker WhisperX agora mede duração de parede e calcula CPU média do processo e RSS RAM após alinhamento via `psutil`; se indisponível, CPU/RAM ficam null. RAM não é pico.
- Script de setup instala `psutil` junto com WhisperX.
- Contrato C# adiciona `WhisperXAlignmentResources` e preserva CPU/RAM/elapsed em `WhisperXAlignmentResult.Resources`; parser rejeita estrutura errada, números negativos ou não finitos.
- Testes C# cobrem valores de telemetria e rejeição de CPU negativa.
- O CI ainda está executando as revisões mais recentes; acompanhar run #1973 / `47692071078` e #1969 / `47691986429` (o segundo cobre o avaliador occurrence-aware, sem telemetria).
- Não foram processadas gravações reais; 92/100 permanece inalterado.

## Lotes 44–45 — telemetria ligada ao perfil persistente (2026-12-06)

- Confirmada a chamada real do WhisperX em `MainWindow.xaml.cs`; o resultado estava sendo usado para palavras, mas os recursos retornados não eram persistidos.
- Adicionados campos opcionais `AlignmentCpuPercent`, `AlignmentRamMb`, `AlignmentElapsedSeconds` ao `SyncProfile`, sem invalidar perfis antigos (campos opcionais/aditivos).
- MainWindow transfere os recursos do resultado WhisperX para o perfil `NeedsReview` e escreve resumo no log local.
- Teste de persistência salva e recarrega perfil com CPU/RSS/duração e compara valores.
- CI #1988 / Run `47692337700` valida esse teste; aguardar conclusão. Outros runs anteriores validaram camadas parciais: #1969 passou avaliador occurrence-aware; #1973/#1974 passaram Build/Test com telemetria C# antes do teste final de persistência.
- Sem gravações reais, a checklist permanece 92/100.

## CI #1988 — validação completa da telemetria persistente (2026-12-06)

- Run `47692337700`, SHA testado `b4a9c0b76541ea69c5b9ed107c5a52d8cc561c4b`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP e installer upload.
- Testes passaram para parser de recursos, persistência round-trip de CPU/RSS/duração em SyncProfile, e toda a suíte de regressão.
- Artefatos: app x64 ID `16004858215` (75.761.780 bytes, SHA256 `5c44b0eba3fa54d620674e186fa24db7bdbc7b6b816c6460b79a6e898d13333e`); ZIP ID `16004703680` (75.796.841 bytes, SHA256 `bb4f36ce9a1cfa4b0d6e9cb68f85056ea9e64ff730f0a66c8b1d47c3958792e5`); instalador ID `16005222717` (53.287.705 bytes, SHA256 `609ae72b2999d427e2ff409f709a95f8bd143abe232171a399c101b9b9ea8402`).
- O run #1988 valida o commit de telemetria persistente; alterações subsequentes de docs e conversor CSV continuam a exigir CI próprio.
- Sem gravações musicais reais; checklist permanece 92/100.

## CI #2000 — regressão de recursos e build Windows completo

- Run `47692490019`, SHA `b5f7ddf9dfabc07473658b50370b2707057718e4`: completed/success, incluindo build, Test cue timeline, ZIP e instalador.
- Testes incluem rejeição de métricas de recursos inválidas no avaliador (RAM negativa), além de persistência de recursos no perfil.
- Artefatos: app x64 ID `16005364522`, ZIP ID `16005617799`, installer ID `16005961159`. Hashes SHA256: app `94d86e1f6ce1c7c52293809d720345ad2ed834ea4dc1286f1c69178b656a75e7`; ZIP `79296e8886b30c593d38028e9a8ee621d0ab26bbc1d8f679654ae36b178b0672`; installer `f0fc2fb7b7daca56e9542ac7826c6cfcb29887b9b7bdb54bdf645ef65293e60d`.
- CI #2004 / Run `47692604985`, SHA `1a1d6cfd66d1090a27eef53f493ce8caecc1a415`: Build e Test cue timeline passaram, incluindo conversão CSV -> JSON -> avaliador com refrão repetido e camada backing. ZIP e uploads passaram; Inno Setup estava em execução na última leitura.
- CI #2012 / Run `47692711113` valida ajuste do script PowerShell que limpa flags offline herdadas somente durante preparação explícita do modelo pt; aguardar resultado.
- Nenhum áudio real processado. Checklist permanece 92/100.

## Lotes 46–50 — preparação reproduzível e execução em lote (2026-12-06)

- Modelo de alinhamento pt fixado explicitamente em worker e verificador: `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`; não depende mais apenas do mapeamento padrão do WhisperX.
- `verify_model.py` agora grava manifesto de ambiente com data UTC, Python, PyTorch, WhisperX, modelo, caminho e idioma; opção `--hash-model-files` calcula SHA-256 consolidado da pasta, quantidade de arquivos e bytes.
- PowerShell `prepare_whisperx_pt.ps1` grava o manifesto durante `-OfflineVerify` e aceita `-HashModelFiles`; `-PreparePortugueseModel` remove temporariamente flags offline herdadas para permitir o download explícito e restaura as flags ao terminar.
- Novo `run_validation_batch.py`: exige pelo menos três gravações autorizadas, roda cada faixa de 1 a 5 vezes, usa worker offline, salva resposta bruta/CSV e summary; registra SHA-256 de áudio e letra, duração, recursos e detecta alteração de arquivos entre repetições.
- CSV de previsão fica com layer=lead inicial; anotador humano deve preencher section_id/occurrence_id e separar backing/ad-libs. Nenhuma classificação automática é inferida.
- Testes C# usam worker Python simulado para executar o batch runner com três casos e duas repetições, sem alegar validação acústica.
- CI #2030 / Run `47693066041` completed/success: build, Test cue timeline (inclui batch runner com worker fake), ZIP e installer upload.
- CI #2037 / Run `47693291416`: Build/Test cue timeline passaram com regra de três gravações; instalador/upload estava em andamento na última consulta.
- CI #2038 / `47693326691`, #2039 / `47693331343` e #2041 / `47693349412`: Build/Test cue timeline passaram com modelo pt fixado; empacotamento/installer em andamento.
- CI #2050 / `47693476928` valida a última atualização de CLI do manifesto do modelo; confirmar conclusão.
- O avaliador sintético, o worker fake e o CI não substituem gravações autorizadas. Pontuação ponderada permanece 92/100.

## Lote 51 — identidade do modelo preservada por perfil (2026-12-06)

- Worker inclui `alignment_model` no protocolo com o ID exato `jonatasgrosman/wav2vec2-large-xlsr-53-portuguese`.
- Cliente C# lê o ID e rejeita um modelo não aprovado; respostas antigas sem o campo continuam compatíveis com string vazia, mas não são consideradas evidência de modelo fixado.
- `SyncProfile.AlignmentModel` persiste o identificador exato junto de CPU/RSS/duração e palavras; MainWindow preenche ao salvar NeedsReview e registra no log.
- Testes verificam parse do ID, rejeição de modelo inesperado e persistência round-trip no perfil.
- CI #2069 / Run `47693779897` foi iniciado para o commit de validação do modelo; aguardar Build/Test cue timeline e installer.
- Sem execução de áudio cantado real; checklist continua 92/100.

## Correção de fixtures do gate de manifesto — CI #2080–#2084

- #2080 / `47693946232` falhou porque o fake runner não passava `--environment-manifest`, que passou a ser obrigatório.
- #2083 / `47694000932` falhou porque o manifesto sintético não incluía `device=cpu` nem `model_directory`, campos agora exigidos para garantir que o diretório realmente usado seja o mesmo verificado offline.
- Atualizados o fixture C# e o manifesto sintético com o caminho real do diretório temporário e CPU. Não foi falha do worker nem do motor; foram testes de contrato que revelaram fixtures desatualizadas.
- #2084 / `47694024147`: Build e Test cue timeline passaram; ZIP e uploads app/ZIP concluídos; instalador estava em compilação na última consulta.
- O runner agora valida status verified_offline, offline=true, idioma pt, device cpu, ID do modelo e caminho exato do cache.
- Sem áudio cantado real; 92/100 permanece.

## CI #2084 — SUCCESS completo com gate de manifesto offline

- Run `47694024147`, SHA testado `864de56c3bb6ac0035b800aa163a7f93612d3cdc`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP, app upload, Inno Setup, installer build e installer upload.
- A suíte passou com manifesto fake contendo `verified_offline`, `offline=true`, idioma pt, device cpu, modelo fixado e caminho do model directory correspondente.
- Artefatos: app x64 ID `16005853467` (75.762.200 bytes, SHA256 `40f0f4e95a8ab7d964a0fe5997f69808776ffdb488490926deaa5293f98473ee`); ZIP portátil ID `16005874832` (75.797.372 bytes, SHA256 `d3b5257f14402a0dbd458e1319fa25a831910373460acd571e9720fb276da051`); instalador ID `16006615593` (53.286.682 bytes, SHA256 `53a019d146eb96688714e913799b78bd1a3e7346f38dad436de1f7d6cc117608`).
- Este CI valida software, runner e fixtures. Não baixa modelo real nem executa canto pt-BR. Checklist permanece 92/100.

## Lotes 53–54 — repetibilidade e tendência de drift

- `run_validation_batch.py` compara cada repetição com a primeira: estabilidade da sequência, omissões/extras e jitter absoluto de início/fim/ponto médio (mediana, P95 e máximo).
- `evaluate_alignment.py` calcula drift linear assinado do erro de ponto médio em ms/min, global e por seção/ocorrência/camada; null quando não há duas palavras pareadas.
- Teste com worker fake executa três casos e duas repetições idênticas, verifica sequência estável e jitter 0.
- CI #2107 / Run `47694372578`: Build e Test cue timeline passaram; ZIP estava sendo gerado na última leitura.
- A métrica de drift foi adicionada depois do run #2107 e aguarda a execução CI subsequente; consultar a lista atual de Actions para o ID e resultado exatos.
- Repetibilidade não é precisão. Sem gravações autorizadas/referência independente, os 6 pontos musicais continuam pendentes; total 92/100.

## Correção de grupos sem pareamentos no drift — CI #2110–#2128

- CI #2110–#2115 falharam após adicionar drift por grupo: um grupo presente somente na previsão (backing vocal extra) não tinha as chaves `reference_midpoints` e `signed_midpoint` no dicionário padrão, gerando KeyError.
- Corrigido em `801853ab059d848566e6ed19fc91817964143f27`: grupos sem palavras pareadas agora recebem arrays vazios e métricas null, mantendo extras visíveis sem interromper o relatório.
- O cenário de regressão é o teste do refrão repetido com backing-only group; CI #2128 / Run `47694615848` valida a correção, ainda em preparação/checkout na última leitura.
- Nenhuma gravação real processada; 92/100.

## CI #2128 — drift por grupo corrigido e validado

- Run `47694615848`, SHA `801853ab059d848566e6ed19fc91817964143f27`: Build e Test cue timeline passaram, incluindo grupo backing-only sem correspondência e cálculo de drift null para grupos vazios.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup estava sendo instalado na última consulta.
- Artefatos parciais: app x64 ID `16006233132`, ZIP portátil ID `16006447318`; installer ainda não havia sido gerado nessa leitura.
- CI #2135 / Run `47694689019` está validando a atualização de fingerprint exato dos bytes da letra e alterações documentais subsequentes.
- Nenhuma gravação real foi processada; checklist permanece 92/100.

## CI #2135 — batch runner com fingerprint exato e repetibilidade

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: Build e Test cue timeline passaram, incluindo runner em lote com três casos, duas execuções, manifesto offline, worker fake, SHA-256 do áudio e dos bytes exatos da letra, e comparação de sequência/jitter.
- ZIP portátil e uploads app/ZIP concluídos; Inno Setup passou; instalador estava em compilação na última consulta.
- Artefatos parciais: app ID `16006786222`, ZIP ID `16007190349`.
- O run também inclui correção do avaliador para drift por grupo vazio.
- Sem áudio WhisperX real; 92/100.

## CI #2135 — SUCCESS completo e artefatos finais

- Run `47694689019`, SHA testado `dea3099dcb647e3dcd579c1709fc42747c8b048b`: completed/success em todas as etapas, incluindo Build, Test cue timeline, ZIP, app, Inno Setup, instalador e uploads.
- App x64: ID `16006786222`, 75.762.176 bytes, SHA256 `2c2ef7f3f541d13a336f58d12491b3052ada008e09540d8ca7b9a1c278dfc4ef`.
- ZIP portátil: ID `16007190349`, 75.797.385 bytes, SHA256 `412c8efa8498fd330e8f15888f399706ba8e6b4ac476a1e03018ca1d40b706f3`.
- Instalador: ID `16007245199`, 53.280.258 bytes, SHA256 `8fba6dd522c24bc0554c97ceb0042998b805ff3faf258993b83915971bbc0e47`.
- O CI valida repetibilidade com worker fake, hashes de entrada e métricas de drift com fixtures; não executa o modelo WhisperX real nem gravações cantadas. Checklist permanece 92/100.


## Continuidade acelerada — lote 56/57 (2026-12-06)

- Branch: `feature/ai-lyrics-sync-engine`; manter `main` somente leitura. Escopo Windows Desktop; não misturar Android.
- CI do lote 55: Windows build #2216, run `47698518892`, commit `d7df949d269a13ec6cdb4550b05e139adc3870a7`, completed/success. Todas as etapas passaram: validação PowerShell, Restore, Build, assets, Test cue timeline, portable ZIP, installer e uploads.
- Lote 56: extraída a validação do manifesto para `WhisperXSetupService.IsValidOfflineManifest`, agora testável isoladamente. `IsPrepared` usa essa validação e falha fechado para JSON ausente/malformado, status incorreto, offline=false, idioma/device/modelo diferentes ou diretório de cache divergente.
- Lote 56: `PrepareAsync` revalida `IsPrepared` antes de escrever `enabled=true`, evitando ativar backend por mero exit code zero/arquivos presentes.
- Lote 56: adicionada matriz automatizada para manifesto válido e inválidos (offline false, idioma errado, device errado, modelo errado, diretório diferente, JSON malformado e arquivo ausente).
- Lote 57: `prepare_whisperx_pt.ps1` agora executa `pip check` e smoke import de torch/whisperx/psutil, exigindo PyTorch CPU (`torch.version.cuda is None`) antes de continuar para preparar/verificar o modelo. O script mantém reexecução de pip como recuperação de venv parcial.
- Lote 57: teste de contrato confirma que o bootstrap contém `pip check`, import smoke e validação de PyTorch CPU.
- Commits recentes: `9846c19c793c839602e1dac4a9399ab4043d771c` (gate activation), `77a6a7662e5c74df63c77087e91fa09d85dc1cc3` (manifest validator), `ebaf7a79e01a89c947d289af708a5e15d41cfa08` (matrix tests), `14b863a5798e5108befee519f9b7377b41cafdcc` (bootstrap smoke), `7d5c470238a5dd6a8910302b80bd4048fc0be097` (bootstrap test). Confirmar HEAD e CI mais recente antes de novas alterações.
- Nota histórica substituída: CI #2222 `47699284267` no SHA `7d5c470...` concluiu completed/success integral, inclusive instalador e upload.
- Percentual ponderado oficial continua 92/100. Não atribuir pontos por testes sintéticos de contrato. Restam 6 pontos de alinhamento musical que exigem ao menos três gravações pt-BR autorizadas e referências manuais independentes; 2 pontos exigem teste real em PC Windows com áudio/projeção/Holyrics.
- Bloqueio para 100% de aceitação: nesta sessão não há gravações cantadas reais nem acesso ao PC/Holyrics do usuário. CI verde não mede precisão acústica nem substitui teste físico.
- Próxima ação: consultar run #2220 e o run associado ao último SHA; corrigir qualquer falha; depois preparar uma execução guiada local de avaliação com 3 arquivos autorizados do usuário, usando `run_validation_batch.py`, `annotations_to_json.py` e `evaluate_alignment.py`. Após isso realizar smoke test real no PC/projeção.


## Atualização de evidências — lote 56/57 e CI #2222 (2026-12-06)

- Run #2216 `47698518892`, SHA `d7df949d269a13ec6cdb4550b05e139adc3870a7`: completed/success integral. Validou lote 55.
- Lotes seguintes: `WhisperXSetupService.IsValidOfflineManifest` tornou-se função isolada e testável; a matriz testa manifesto correto e seis classes de falha. `PrepareAsync` só grava `enabled=true` após `IsPrepared` validar manifesto offline/modelo/cache/FFmpeg.
- O setup PowerShell agora verifica `pip check` e faz smoke import de `torch`, `whisperx` e `psutil`, exigindo `torch.version.cuda is None` antes de prosseguir.
- O CI #2222 `47699284267`, SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`, concluiu completed/success integral: Restore, Build, assets, Test cue timeline, portable, app, Inno Setup, instalador e uploads.
- Artefatos #2222: app `16009075064`; portable `16007913787`; instalador `16008712324`.
- Criado `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`, roteiro operacional para 3 gravações pt-BR autorizadas, repetição duas vezes, anotação independente por seção/ocorrência/camada, avaliação mediana/P95/drift e aceite físico Windows/Holyrics. Roteiro não é evidência de execução.
- Atualizado `docs/WHISPERX_FORCED_ALIGNMENT_SETUP.md` para deixar o fluxo integrado no app como procedimento recomendado; os comandos manuais históricos ficam apenas como referência.
- Progresso ponderado oficial permanece 92/100. Nenhum ponto novo atribuído: 6 dependem de gravações reais pt-BR com referência independente; 2 dependem de PC físico/projeção/Holyrics. Não confundir CI/fixtures com precisão acústica.
- HEAD após commits documentais/runbook deve ser consultado antes de prosseguir; `main` permanece intocada.


## CI #2222 — conclusão integral (2026-12-06)

- Run `47699284267`, SHA testado `7d5c470238a5dd6a8910302b80bd4048fc0be097`, branch `feature/ai-lyrics-sync-engine`: completed/success.
- Passaram: PowerShell parser, Restore, Windows Build, verificação dos assets, Test cue timeline (incluindo a matriz de manifesto e smoke-check do setup), portable ZIP, upload do app, upload do portable, Inno Setup, geração e upload do instalador.
- Artefatos: Windows x64 `16009075064` (75,772,104 bytes); portable ZIP `16007913787` (75,806,707 bytes); instalador `16008712324` (53,298,777 bytes).
- Run #2216 `47698518892` também permanece completed/success, validando o primeiro lote de readiness fail-closed.
- CI #2222 não executou o modelo WhisperX real com canto pt-BR; os testes de áudio usam fixtures/worker fake para validar protocolo, fluxo e métricas determinísticas. Não equivale a precisão acústica.
- Checklist ponderado permanece 92/100. Não aumentar a pontuação por estabilidade de build ou testes sintéticos. Restam os 6 pontos de validação com 3 gravações reais e referência independente, e 2 pontos de aceite físico no PC/Holyrics/projeção.
- Próxima ação para fechar os 8 pontos: usuário executar o roteiro `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md` com três gravações autorizadas e fornecer relatórios anonimizados; depois realizar teste físico no PC/projeção. Se algum critério falhar, corrigir motor e repetir lote antes de aprovar.


## Verificação final de continuidade — HEAD documental (2026-12-06)

- HEAD da branch `feature/ai-lyrics-sync-engine`: `78fe21bd6a272dd868509ee4306500176c0e4057`.
- HEAD de `main` observado: `af1707305fc6851628fcf070f5a19b26b2471134`; não foi alterado por esta sessão.
- CI #2222 `47699284267` completed/success no SHA `7d5c470238a5dd6a8910302b80bd4048fc0be097`; app, portable e instalador publicados.
- Checklist ponderado permanece 92/100. A conclusão dos 8 pontos exige evidência externa: 3 gravações reais autorizadas com referência independente (6 pontos) e teste físico Windows/Holyrics/projeção (2 pontos). Não há como substituir essas evidências por commits, testes fake ou CI.
- Roteiro: `docs/WHISPERX_PTBR_ACCEPTANCE_RUNBOOK.md`.


## Lote 58 — identidade obrigatória no aceite final (2026-12-06)

- Reauditoria do avaliador encontrou que section_id, occurrence_id e layer eram aceitos como opcionais por compatibilidade histórica.
- Isso permitia executar avaliação final sem separar explicitamente refrões repetidos e camadas vocais.
- Adicionado modo fail-closed --require-identities: exige os três campos em toda palavra da referência e da previsão e rejeita previsão vazia.
- Teste Windows integrado: pipeline CSV→JSON→avaliador usa modo estrito; fixture incompleta precisa terminar com exit code 2.
- Runbook e protocolo atualizados para exigir o modo estrito na aceitação musical.
- Não altera pesos nem percentual: permanece 92/100. É hardening do aceite, não evidência de precisão acústica.
- Próxima ação: validar o commit no Windows CI; depois executar as três gravações autorizadas e o aceite físico.


## Estado de execução do lote 58 — correção e CI (2026-12-06)

- Primeiro CI do lote 58: Windows build #2250, run 47699987263, falhou em Test cue timeline por erro de sintaxe Python no novo modo --require-identities (f-string incompleta). Build do aplicativo havia passado; empacotamento foi pulado após falha nos testes.
- Correção aplicada em evaluate_alignment.py no commit ffb9a034ddb640c38d9f3e543e482a8962048f32; a mensagem de erro agora é montada por concatenação segura.
- Teste integrado ajustado no commit c5e12be21c51ac87e1851312fa6f70506b159f73 para confirmar exit code 2, saída padrão vazia e diagnóstico occurrence_id na saída de erro.
- CI #2258 / run 47700130813 valida o commit da correção; CI #2259 / run 47700139313 valida a correção mais o teste final. Ambos estavam in_progress na última consulta; não declarar o lote verde até resultado terminal.
- HEAD de código conhecido: c5e12be21c51ac87e1851312fa6f70506b159f73. HEAD documental anterior ao registro desta atualização: cbc54994e7922ab97825265787a1bbe88d2285a9.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.
- Progresso ponderado permanece 92/100. O hardening não atribui pontos de precisão musical nem aceite físico.


## Fechamento do lote 58 — CI #2259 aprovado (2026-12-06)

- Correção do avaliador e teste final integrados no commit de código c5e12be21c51ac87e1851312fa6f70506b159f73.
- CI Windows #2259, run 47700139313: completed/success. Passaram PowerShell setup validation, Restore, Build, verificação de assets WhisperX, Test cue timeline, portable ZIP, upload Windows x64, upload portable, Inno Setup, geração e upload do instalador.
- Artefatos #2259: Windows x64 16008399864 (75,772,104 bytes; SHA-256 46a63c7dfdba217a1eee4955d47b6c412eb7bf3a441d4145fcfac7aeb9fdd44d); portable ZIP 16008523189 (75,806,641 bytes; SHA-256 f80ff0b604f15c2577b7bc75d1e4997138f5a0da1722b047b210a0296000d89d); instalador 16009275522 (53,293,101 bytes; SHA-256 d5fffc401c051d445fd281b086de3b8846fc533dd0c2c677097b2cc1bdceb5e4).
- CI #2258, run 47700130813, também completed/success no commit de correção ffb9a034ddb640c38d9f3e543e482a8962048f32.
- CI #2250, run 47699987263, permanece registrado como falha inicial corrigida: erro de sintaxe Python no primeiro rascunho do modo estrito. Não contar como CI aprovado.
- O teste final verifica caminho CSV→JSON→avaliador com --require-identities e rejeita identidade incompleta (exit code 2, stdout vazio e diagnóstico em stderr).
- Progresso ponderado oficial permanece 92/100. Não atribuir pontos adicionais por hardening/CI: faltam 6 pontos de avaliação acústica em três gravações cantadas pt-BR autorizadas com referência independente e 2 pontos de aceite físico Windows/Holyrics/projeção.
- Artefatos não executam o modelo WhisperX em gravações reais; a suíte usa fixtures/worker fake. A validação acústica e o aceite físico continuam NÃO TESTADOS.
- main observada: af1707305fc6851628fcf070f5a19b26b2471134; não alterada.


## Lote 59 — hardening do runner de validação (2026-12-06)

- run_validation_batch.py agora rejeita caminhos absolutos e path traversal para áudio/letra, incluindo symlinks que escapem da pasta do manifesto.
- Exige três gravações com SHA-256 distintos; não permite cumprir o mínimo de três casos com cópias byte a byte da mesma gravação.
- Valida contrato do worker: JSON object, protocolo v1, engine whisperx, language pt, modelo português fixado, duração positiva/finita, pelo menos duas palavras, tempos finitos/positivos/ordenados/dentro da duração, score opcional em [0,1] e métricas CPU/RAM/elapsed finitas e não negativas.
- lcs_pairs não associa tokens cuja normalização fica vazia (ex.: pontuação isolada), evitando estabilidade artificial.
- Teste de contrato adicionado à suíte Windows para paths fora da pasta, duplicação de hash, duração inválida, intervalos fora do áudio, modelo inesperado, score inválido e tokens vazios. Worker fake foi atualizado para declarar engine/language/model corretamente.
- Commits: runner f2759ea6f57862036c4b6000e2e1eb06e9484c0d; testes 6548700e582782b32f5163c5ed9b66191dd30125; correção de indentação do script Python embutido 9dce8e62acd41b4e21631c647c452938ac5fd71f.
- O CI #2259 (run 47700139313) é anterior ao lote 59; aguardar novo CI do commit atual.
- Pontuação continua 92/100. Não atribuir pontos: são guardas de validade do conjunto e protocolo, não evidência de acurácia musical.


## Fechamento do lote 59 — CI #2280 aprovado (2026-12-06)

- Commit validado: a809c82407d5593856d1a27cd67c5aac7c9ccccd.
- CI Windows #2280 / Run 47701274348: completed/success. Restore, Build, verificação dos assets WhisperX, Test cue timeline, ZIP portable, uploads, Inno Setup, geração e upload do instalador passaram.
- Artefatos: Windows x64 16008763986 (75,772,105 bytes; SHA-256 59b4bbd3af7c0a8569cfe0eb2431d62e9e403fc159f1f91e709b1f65f25b8e96); portable ZIP 16009447275 (75,806,478 bytes; SHA-256 a49fb64b20fcdb054594c9ddcd047608a8fbc905d84c822f120b5ff4b7f16463); instalador 16009183775 (53,295,580 bytes; SHA-256 da1c2658c3bfb6ee7e6cf5f212bcfba4074a59a624b5e5244689d7c689610c17).
- CI #2272 / Run 47701128694 falhou em Test cue timeline por indentação do script Python embutido; correção do delimitador raw string no commit a809c824...; CI #2280 confirmou a correção e todos os passos finais.
- O CI #2280 comprova build, contrato e testes automatizados; não executou WhisperX com canto real pt-BR. As 6 pontuações de precisão musical e 2 de aceite físico continuam pendentes.
- O teste de hashes impede arquivos byte-a-byte idênticos; hashes diferentes não garantem por si só gravações musicalmente distintas (ex.: mesma faixa reencodificada). A distinção musical/independência dos casos continua sujeita a confirmação humana.
- Progresso ponderado permanece 92/100. Não atribuir pontos por hardening/CI.
- main observada e não alterada: af1707305fc6851628fcf070f5a19b26b2471134.


## Lote 60 — prontidão do aceite real (2026-12-06)

- Auditoria estática confirmou que o pipeline já está implementado: runner de lote, conversor CSV→JSON, avaliador com `--require-identities`, modelo pt fixado e manifesto offline.
- O runner emite section_id/occurrence_id vazios para anotação humana deliberada; converter/avaliar requerem identidade completa no modo de aceite. Não automatizar classificação de refrão/camada.
- Não foi possível executar WhisperX real: este contexto não contém três gravações autorizadas, suas letras exatas e referências humanas independentes. O teste físico Windows/Holyrics também não foi realizado.
- Nenhum ponto novo concedido; total ponderado permanece 92/100. Lote 59 não repetido.

## Evidência adicional — Lote 61 (2026-12-06)

- Telemetria externa de CPU/RAM e teste integrado de processo filho prolongado validados nos CI #2318 / Run `47725991915` e #2319 / Run `47726072160`, ambos completed/success.
- Empacotamentos Windows x64, portable ZIP e instalador gerados e publicados em ambos os runs. IDs/hashes estão em `AI_LYRICS_SYNC_ENGINE_PROGRESS.md`.
- O pico de RAM é máximo observado entre amostras da árvore de processos e não representa garantia de pico absoluto.
- Pontuação e pesos sem alteração: **92/100**. Permanecem 6 pontos da validação acústica real e 2 do aceite físico Windows/Holyrics.

## Lote 62 — robustez de telemetria parcial / fallback (2026-12-06)

- O runner passou a validar cada leitura de processo antes de agregar RSS/CPU. Processos filhos que desaparecem ou ficam inacessíveis são ignorados na amostra parcial, com erro registrado; a execução do worker continua.
- Campos explícitos: `cpu_metrics_status`, `peak_metrics_status`, `sampling_error_count`; quando psutil está ausente, CPU/RAM ficam `not_measured` e `null`, nunca zero artificial.
- Testes integrados adicionados: ausência de psutil (fallback); processo filho que desaparece entre enumeração e leitura; amostra parcial ainda mensurável com processo raiz; worker continua normalmente.
- Código runner: `c0129960d87626353658a27923e2476cc76e957d`. Teste fallback: `d279beb246d5b0c74909cb08198543940bc6c7bd`. Ajuste do mock para compartilhar a classe de erro do psutil: `d71989a4d98f0da8eb004a1a419b69b0eccf45df`.
- CI #2321 / Run `47726542853` (runner), #2322 / Run `47726566191` (fallback/filho inacessível), e #2324 / Run `47726911885` (mock combinado corrigido): todos **completed / success**. O CI #2323 falhou por mock de teste com hierarquia de exceção divergente; corrigido em `d71989a4...` e confirmado por #2324.
- CI #2324 artefatos: Windows x64 `16019722501` (75,772,094 bytes; SHA-256 `dcd3122a7d53d5bb41d2cfd1fa2739830961eb532ddb447a938efebd399f33d9`); portable ZIP `16018779453` (75,806,562 bytes; SHA-256 `128c544bfc83a61c2e1480a50e7a2f16f8cf88d6c58a35d39e3398153ff77308`); instalador `16019712405` (53,294,335 bytes; SHA-256 `5e1b6fc4fb16e092d9c0867eb334833116d4801a48ccc8f5af9dd5159a89e037`).
- Limite metodológico: a RAM máxima é o máximo observado entre amostras; picos entre amostras podem escapar. Filhos inacessíveis são excluídos da soma e contados em `sampling_error_count`, não estimados por suposição.
- Progresso ponderado segue **92/100**. Lote 62 é robustez de telemetria e testes automatizados; não concede os 6 pontos de validação acústica real nem os 2 pontos de aceite físico Windows/Holyrics.
- Próximo lote recomendado: endurecer timeout/cancelamento e garantir encerramento/recolha de worker e descendentes, drenagem stdout/stderr sem deadlock e tratamento de BrokenPipe/worker que fecha stdin; depois executar três gravações reais autorizadas pt-BR e aceite físico.
- Sem alteração em `main`, sem merge, sem escopo Android/APK/DeX/PhoneBox. `NeedsReview` e aprovação humana preservados.

## Lote 63 — encerramento de worker e descendentes (2026-12-06)

- Código: `df9f96f311119ee7d0daed8c64dc507254dee0c2` adicionou `terminate_worker_tree` e drenagem de stdout/stderr com tempo limite; `ccb174a826711e90495e83c6f30af7a7fec67372` registra stdin fechado; `d2d8452a78e4d8bf0794f448048ddab4c87e29dc` tenta terminar descendentes mesmo se o pai já saiu.
- Testes: timeout com filho herdando pipes e worker que fecha stdin com descendente vivo em `08b14e993ab384e5abbb956102f6f8bb224a6018`; scripts filhos simplificados em `6e9673eccc78db29d7f3bd2b84439dcadf270aca`; teste PID sentinel após saída normal do pai em `0a33b0218f3e26391e6d9f3a22ff84543575fef3`.
- CI #2330 / Run `47727419637` em `6e9673e...`: completed/success. Restore, Build, Test cue timeline, portable, Windows x64 e installer passaram. Artefatos: Windows `16020051844` SHA-256 `297681894a2b78a5a0380a9705b12c4565cba8bea2725a3e06b3d4835cef7f14`; portable `16019249586` SHA-256 `9603e3e83bdcf42838080877f6bff5159e238c80962d6f296b71853877bc710d`; installer `16019939029` SHA-256 `710bf60675ebdcf74fa96181eb861833ef66d0a4f2818c9e08d1b0be6e2afd50`.
- CI #2331 / Run `47728527771` testa o PID sentinel após saída normal do pai; status na última consulta: in_progress, Restore/Build concluídos e Test cue timeline em execução. Confirmar estado terminal antes de encerrar o lote.
- Lote 63 (timeout com pipes herdados) passou Test cue timeline em #2330. O teste PID sentinel está no #2331 e é o check adicional do cenário de pai saindo antes do filho.
- Não pontuar esse lote; progresso permanece 92/100. Os 6 pontos acústicos exigem três gravações pt-BR reais autorizadas, letras exatas e anotações humanas independentes. Os 2 pontos restantes exigem PC Windows/Holyrics e projeção real.
- Pendências para próxima sessão: obter 3 gravações autorizadas distintas musicalmente e letras exatas; rodar duas vezes cada no WhisperX CPU/offline português; coletar referências independentes com seção/ocorrência/camada; avaliar cobertura/omissões/extras/mediana/P95/drift/estabilidade/CPU/RAM/duração; depois aceite físico no Windows com áudio local, pause/resume/seek/troca, projeção palavra a palavra e Holyrics QuickPresentation/permissões/fallback.
- Restrições: main intocada, sem merge; não misturar Android/APK/DeX/PhoneBox; NeedsReview e aprovação humana mantidos.


## Atualização de prontidão — pacote final para testes externos (2026-12-06)

- Run #2331 / `47728527771` completed/success: PID sentinel após saída normal do pai aprovado.
- Run #2332 / `47728745464` completed/success no HEAD documental `19a013c81506198d1687f32cd39d50c1de2b7540`; Restore, Build, Test cue timeline, validação PowerShell, assets WhisperX, portable ZIP, Inno Setup e uploads passaram.
- Artefatos: installer `16021320963`; Windows x64 `16020557142`; portable ZIP `16020267588`.
- A compilação está pronta para teste externo. Não há crédito adicional por essa confirmação; total permanece 92/100.
- Pendência real: seis pontos de validação acústica e dois de aceite físico, somente após as evidências previstas nesta checklist.


## Evidência adicional — A1 identidade musical (2026-12-07)

- A1 automatizado passou nas duas variantes: Principal #2629 run 47878433491 SUCCESS; Equipe #2630 run 47878459015 SUCCESS.
- Cobertura atual: SourceVideoId exato é obrigatório para autoaplicar; resultados Synced sem origem exata e fichas Library de outra gravação são NeedsReview; confirmação manual cria ficha independente e preserva a origem.
- AiPreparationCoordinator: preview local exato recebe SourceVideoId; cache e resultado final sem identidade exata são NeedsReview.
- Test cue timeline passou em ambas; cloud-worker-tests, asset verification e build Windows passaram.
- Artefatos Actions: Principal 16086252264 / 16086118512 / 16085818084; Equipe 16085193620 / 16084998993 / 16084854911.
- Não pontuar além de 92/100 por essa correção; ela fecha regressão e valida cobertura, mas não substitui os 6 pontos acústicos e 2 pontos físicos descritos nesta checklist.
- Aceite físico Windows/Holyrics continua pendente. Não liberar instalador como conclusão.

### B1 — requisito técnico pendente
- Avaliar Whisper.NET 1.8.1 com runtimes CPU e NoAvx para manter Windows 10 e CPUs AVX sem AVX2.
- Confirmar DLL nativa publicada e efetivamente carregada por Whisper.NET; registrar RuntimeOptions.LoadedLibrary e CPU flags.
- Separar logs/diagnóstico de Whisper.NET native ASR e WhisperX Python forced alignment.
