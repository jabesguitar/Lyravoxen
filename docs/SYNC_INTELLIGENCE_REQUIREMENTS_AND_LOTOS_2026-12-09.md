# Registro de retomada — Lyravoxen Sync Intelligence (09/12/2026)

## Ponto de partida validado
- Última execução: Windows build #3183, run 48226625394, COMPLETED/SUCCESS.
- Commit: 52c266762bf2979cfc5ce3305f0201610cd0c7c3.
- Branch: feature/ai-sync-equipe-right.
- Jobs: cloud-worker-tests SUCCESS; build SUCCESS.
- Artefatos: Windows x64 Equipe 16248630056; portable 16248455810; installer 16247238623.
- O CI passou por testes de serviços offline, Qwen3 chat, WhisperX evaluator diagnostics, Qwen3 worker manifest guards, Cloudflare Worker, formulário público de pedidos, página remota, cue timeline e publicação dos pacotes. Isso não comprova alinhamento acústico PT-BR nem teste físico.
- Score de evidência acústica: manter 92/100. Não atualizar por CI, fixtures sintéticas ou documentação.

## Requisitos do usuário — decisões explícitas
1. Separar completamente a IA de sincronismo da aba IA geral.
2. Renomear a área independente para “IA geral”; manter chat, geração de imagens e vídeos. Remover a ferramenta de pesquisa musical dessa área.
3. O botão IA na aba Ao Vivo NÃO deve navegar para IA geral. Deve virar indicador/controle de progresso da sincronização musical da sessão.
4. Ao carregar um vídeo/link no Ao Vivo, iniciar análise antecipada. Mostrar progresso real e granular: identificação, letra, referência vocal, alinhamento, validação e fila pronta. Não exibir 100% antes do trabalho terminar.
5. Permitir iniciar/tocar mesmo que o processamento esteja em 10%, 20%, 50% etc. A reprodução não espera o processamento; o motor continua em segundo plano, junta resultados progressivamente e ativa somente blocos já validados. Quando finalizar, troca para estado pronto sem interromper a música.
6. A mesma preparação antecipada vale para Próxima Música e Pedidos: ao pesquisar/adicionar link e ao entrar pedido, localizar letra/referência, identificar composição e preparar blocos em segundo plano.
7. Preservar blocos de 1 a 10 linhas (configuração ativa), ordem/ocorrências, refrões repetidos legítimos e preparar cada bloco aproximadamente 1 segundo antes da entrada vocal, MAS somente quando lead temporal estiver medido. O 1s é alvo, não valor fixo comprovado.
8. A maior prioridade de conteúdo é PT-BR e gospel/evangélico; arquitetura deve ser multilíngue para músicas de qualquer país/idioma.
9. Playback pode ser instrumental e não conter cantor. Portanto, identificar composição/cover/arranjo no instrumental, localizar referência cantada correspondente e alinhar o vocal de referência ao playback. Não exigir voz presente no playback.
10. A janela de Pedidos reportada como trêmula/instável deve ser auditada e corrigida sem destruir layout aprovado.
11. Preservar layouts Principal (botões à esquerda) e Equipe (botões à direita), identidade visual aprovada, sync manual e fallback. Não alterar XAML/layout sem pré-registro específico e autorização no lote.
12. Pesquisa ampla autorizada em fontes públicas e repositórios; engenharia reversa somente interoperabilidade/formats/APIs públicos e uso lícito. Proibidos Dark Web, vazamentos, bypass de DRM/autenticação e incorporação sem licença/proveniência compatível.
13. Nenhum teste físico ou precisão “inerrante/100%” pode ser afirmado sem corpus autorizado, equipamentos e medição. Em dúvida, abster-se de projeção automática e manter fallback manual.

## Proposta técnica para agentes (proposta do assistente; arquitetura a implementar e validar)
- Agente identidade/composição: reusar LocalAudioFingerprintService; chroma/DTW/subsequence, transposição, andamento, variação de intro e ranking top-1/top-2 com margem calibrada.
- Agente pesquisa letra/proveniência: múltiplas fontes públicas permitidas, matching composição/versão, idioma, edição, direitos e origem; não inferir licença.
- Agente referência vocal: localizar versão vocal autorizada e mapear para a mesma composição/arranjo.
- Agente análise musical: andamento, compassos, tonalidade, fraseado, harmonia e eventos; evidência auxiliar, não timestamp de palavra isolado.
- Agente alinhamento cantado: comparar CTC music-specific/CTC, Qwen3-ASR e Turbo-Lyrics nas gravações de referência cantadas; obter onsets e durações por palavra/sílaba, refinamento de fronteira e confiança.
- Agente PT-BR: normalização sem perder acentos/contrações, variações fonéticas, vocabulário gospel, pronúncia e validação lexical.
- Agente de correspondência temporal: alinhar timeline da referência vocal à versão instrumental por subsequência e eventos musicais; não transferir timestamps crus entre gravações.
- Agente QA: falsos positivos, margem entre candidatos, cobertura, drift, ocorrências/refrões, letra/versão divergente, licença e critérios de abstention.
- Orquestrador central: sessão/videoId/revisão de letra/ocorrência, cancelamento em troca de faixa, cache, fila assíncrona, progresso ponderado e resultado incremental.
- Scheduler: consumir somente cues validados; lead-alvo ~1s medido pelo clock do player; telemetria P50/P95/max, cedo/tarde, perdidas/duplicadas e drift.
- Nenhum componente experimental pode projetar diretamente; uma única autoridade de validação libera cues para o scheduler.

## Fluxo de trabalho nos pontos de entrada
- Ao Vivo: carregar URL -> iniciar job assíncrono -> indicador progresso na posição do antigo botão IA -> permitir play enquanto processa -> disponibilizar blocos validados conforme prontos -> não bloquear/reiniciar playback.
- Próxima Música: pesquisa/link/adicionar cria preparação preemptiva; cache por composição/versão e cancelar/inutilizar jobs quando mudar a faixa.
- Pedidos: novo pedido inicia pesquisa/identificação/alinhamento assim que possível; janela instável precisa diagnóstico visual/resize/layout/event loop; exibir status e resultado preparado.
- IA geral: independente, sem pesquisa musical e sem dependência do motor de sincronismo.

## Estado técnico herdado
- Lotes 00–03 foram documentados na issue #159 e no checkpoint docs/LOTES_00_09_SYNC_ACCEPTANCE_CHECKPOINT_2026-12-09.md; não os recomeçar.
- Lote 04.1 inicial: ArrangementFeatureComparer extraído do serviço existente; rejeita sequência vazia/silêncio; fixtures sintéticas para igualdade, transposição, sequência não relacionada, silêncio e payload inválido. Não existe ainda threshold validado para cover nem liberação de perfil/timing.
- Próximo passo já previsto: negativos difíceis, ranking top-1/top-2, margem e abstention; depois Lote 04.2 com subsequência/duração/intro variáveis e mapeamento referência->instrumental.
- Lote 05: letra + referência vocal com fonte/licença e occurrence map.
- Lote 06: alinhamento de referência vocal, validação PT-BR e associação temporal com instrumental.
- Lote 07/07a: scheduler e lead. Scheduler 07a isolado e não integrado; não promover como função completa.
- Lote 08: integração aditiva nas entradas Ao Vivo/Próxima/Pedidos, depois dos gates 04–07.
- Lote 09: corpus autorizado e testes reais em Intel i5/Xeon e perfis AVX2/sem AVX2.
- Pesquisa: w2v-BERT 2.0 Music Lyrics CTC (MIT, candidato para benchmark; ~587 MB INT8, limitações PT-BR e offsets); Turbo-Lyrics (MIT, depende stem vocal, modelo PT treinado para fala); Qwen3-ASR (Apache-2.0, transcrição/checagem, não relógio de canto); Essentia AGPL/NC excluído de produto sem licença; Sylla GPL excluído; pesos de separação vocal sem licença explícita não distribuir.
- Manter score acústico 92/100 até prova real.

## Sequência dos lotes a partir da execução #3183
### Lote 04.1b — Ranking e negativos difíceis
- Casos: progressões comuns, melodias similares mas diferentes, arranjos diferentes, intro variável, ruído, silêncio, áudio curto, durações distintas.
- Avaliar ranking, margem top1-top2 e abstention; sem autoaceite e sem transferir timing.
### Lote 04.2 — Correspondência de covers/subsequência
- Alinhamento local/subsequence, transposição/tempo tolerantes, intro/outro variável, recortes e mudança de duração.
- Produzir mapa referência->playback e confiança; só descoberta/preview até validação.
### Lote 05 — Recuperação da letra e da referência vocal
- Matching de composição, versão e edição; origem/licença; ocorrências e seções; fallback de revisão humana.
### Lote 06A — Benchmark do alinhador cantado
- Comparar w2v-BERT Music Lyrics CTC, Turbo-Lyrics e Qwen3-ASR como auxiliares; benchmark PT-BR cantado, onsets/coverage/drift; não escolher por marketing.
### Lote 06B — Referência vocal -> playback instrumental
- Transferir alinhamento por mapa de subsequência e eventos musicais; recalibrar onset no instrumental; abster quando mapa não for estável.
### Lote 07B — Scheduler incremental e progresso real
- Sessão assíncrona por fonte, estados reais, porcentagem ponderada por etapas/trabalho concluído, resultados parciais validados, play sem bloqueio e scheduler de lead medido. Não usar percentual fictício.
### Lote 08A — Integração Ao Vivo
- Indicador no antigo botão IA, sem navegação à IA geral; tocar enquanto processa; cancelar por videoId/sessionId; preservar sync manual/fallback/layout.
### Lote 08B — Próxima Música + Pedidos
- Pré-processar pesquisa e pedidos; fila, deduplicação/cache, cancelamento e estado; corrigir janela Pedidos trêmula com teste de resize/estabilidade.
### Lote 08C — IA geral separada
- Rótulo IA geral; remover somente pesquisa musical; manter chat/imagem/vídeo e recursos independentes.
### Lote 09A — QA PT-BR/gospel
- Corpus autorizado, variações de interpretação, repetição de refrão, dicção/arranjos gospel, duas anotações e adjudicação.
### Lote 09B — Compatibilidade/eficiência
- Testar Intel i5/Xeon, AVX2 e fallback sem AVX2, CPU/RAM/latência, cache e concorrência, sem degradar player.
### Lote 09C — Teste de palco
- Playback instrumental, troca de faixa, preparação simultânea, lead observado, projeção, sync manual/fallback e relatório.

## Restrições imutáveis
- Branch de trabalho atual: feature/ai-sync-equipe-right; trabalhar Equipe primeiro.
- Não tocar main, não fazer merge, não alterar Android, não reiniciar etapas concluídas.
- Preservar variante Original Left e Equipe Right; depois da validação Equipe, portagem seletiva para feature/ai-sync-original-left e CI própria.
- Não alterar layout/XAML, player, projeção ativa, manual sync/fallback sem lote explícito e antes de testes de regressão.
- Não declarar progresso percentual ou score acústico sem evidências mensuráveis. CI SUCCESS não é validação musical.
- Não presumir imagens/prints ausentes; usar o registro de aceitação e issue #159 onde as 11 capturas e observações estão referenciadas.

## Próxima ação imediata
Executar Lote 04.1b e 04.2 em commits pequenos, sequenciais, na branch Equipe, com pré-registro de escopo, teste estático, CI terminal SUCCESS e anotação do que os testes não demonstram. O próximo lote de integração não deve iniciar antes da base musical ser minimamente comprovada.


## Retomada de CI — falha #3186 e correção do fixture (09/12/2026)
- Run #3186 / 48228215567, SHA `ff1e3cd00854da01b38de2aa578ffd8164e76163`, branch `feature/ai-sync-equipe-right`: `COMPLETED / FAILURE`.
- Job `cloud-worker-tests`: SUCCESS; job `build`: FAILURE no passo `Test cue timeline`. Build principal do app e testes offline Windows passaram; empacotamento e upload foram pulados por causa da falha no teste de timeline.
- Diagnóstico do fixture: o negativo `Features(7)` era uma transposição uniforme do sinal de referência. Como `ArrangementFeatureComparer` testa as 12 transposições, esse dado não era um negativo independente. O fixture foi substituído por chroma determinístico com classes/intervalos variados por segmento, mantendo o caso de transposição separado no comparador já existente.
- Correção limitada a `ArrangementCandidateRankerTests.cs`; sem alteração de produção, XAML, player, projeção, sincronização manual ou fallback.
- O ambiente local desta sessão não possui .NET SDK; a execução final depende da próxima CI Windows. Não declarar 04.1b concluído antes dela.
- Próxima ação: executar CI no SHA de correção; se passar, registrar o resultado e iniciar 04.2. A falha anterior não foi escondida nem contada como sucesso.


## 09/12/2026 — Portagem seletiva 14G.2 para Equipe (em validação)
- Pedido do usuário: retomar após CI #3319 verde e enviar o maior número seguro de lotes nesta rodada.
- Base de referência: `feature/ai-sync-batch-13c-current-session-guard`, commit de código `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`, CI #3319 / run `48356894551` SUCCESS. Candidato para revisão humana permanece com `CanProject=false`; JSON legado compatível; UI móvel coberta.
- Portagem seletiva em `feature/ai-sync-equipe-right`. Não alterar `main`, não mesclar branches e não copiar/alterar XAML/layout.
- Arquivos adicionados/alterados: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs`, `tests/Lyravoxen.TimelineTests.csproj`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `tests/ai_layout_parity.py`.
- Commits enviados (sequência): `8b3f826eca490c46d5a8309563142fb48d86dce2`, `820e590f119c44362d7b7a9862a40b56388384f6`, `4e65084411a6f5ee9a40d3e6b36bcf7e2cc3d9e9`, `1201bc451bd11891ddd12eface66358f6d9c5332`, `aca8ac3fe0e6516be495f42b80b19b586a63b4d6`, `b78776153e74883db0ac5cc0d080c28660a65dec`, `5d7bd2ca9e4a2626c8a099c536b28b431b9badde`, `0b41b5f30d9160321dcd6fa1ba1d72ad5f100059`, `511f46885f47027fabb70c7e228e7404995a6cd2`, `7e26c16f06f7bfff70fa151b0e7a47fd4c340f0c`, `8929120a6908a5f76a5858b96f4235065d6e54a8`.
- CI #3335 / run `48360606839` falhou no guard estrutural que ainda exigia `act('aiopen')`, obsoleto após migração da aba móvel para `syncstatus`; build Windows foi skipped. CI #3337 / run `48360915481` cancelada por commit posterior; não contar como validação. CI #3339 / run `48360976419` iniciou antes da última correção do renderer.
- Correção do guard foi enviada e o handler `act('syncstatus')` passou a desserializar/renderizar a resposta real; o SHA atual `8929120a6908a5f76a5858b96f4235065d6e54a8` dispara novo gate. Consultar run mais recente antes de declarar status. Não considerar runs canceladas/anteriores aprovadas.
- A falha foi reproduzida/diagnosticada pelos logs; os testes anteriores ao guard passaram. Commits sequenciais geraram runs canceladas por `cancel-in-progress: true`; qualquer correção adicional deve ser agrupada em um único commit por branch.
- 14G.3 permanece bloqueado: os alinhamentos mVocalToolkit/Turbo-Lyrics não instanciam a sessão incremental nem invocam o mapper vocal→playback. Exigir identidade do playback instrumental e execução real do mapper; não inventar IDs/sessão, não publicar cues nem liberar projeção. Manter `CanProject=false`.
- Preservar engines, fallback/offline, sincronismo manual, player, cues, scheduler, projeção/Holyrics e layout Equipe com navegação à direita. Não houve mudança planejada no XAML.
- Estado deste registro: portagem funcional 14G.2 está em CI; aprovação e artefatos Equipe x64/portable/installer aguardam gate final.

 
## Rodada 10/12/2026 — retomada após Windows build #3477
- Entrada: build #3477 / run 48487725881 / commit eacc6f3, correção somente de fixture Vagalume. Não é evidência de sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (run #3347 / 48364368282 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (run #3346 / 48364357971 SUCCESS).
- Estado preservado: N8.3 worker Qwen3-ASR scaffold; N9.1 planner/executor; N9.2 shadow coordinator; N9.3 base benchmark. Não reiniciar.
- Ordem do checkpoint mais recente: N8.4 lock transitivo/hashes/trust manifest; N9.3a regressões WER/CER e erro temporal não-zero; N8.5 harness Windows CPU; N10 holdout/calibração; N8.6/N8.7 bloqueados por licença.
- N8.4 permanece BLOQUEADO: requirements-bootstrap.txt fixa apenas qwen-asr==0.0.6; não há requirements.lock nem hashes transitivos por wheel/plataforma. Não inventar hashes e não habilitar Qwen3-ASR para produção.
- N9.3a acrescenta fixtures sintéticas exclusivamente para provar cálculo/semântica de benchmark; não representam gravação musical nem corpus autorizado. RequiresHumanReview continua obrigatório.
- Testes do manifesto usam arquivos temporários sintéticos apenas para verificar contrato de SHA-256, separação áudio/letra, caminho, idioma e referências de consentimento/direitos. Não declarar corpus PT-BR validado.
- Não alterar engine ativa, WordCue/timeline/projeção de runtime, XAML, player, sync manual/fallback, layouts, main ou Android/APK.
- Score acústico oficial permanece 92/100; teste físico e corpus real autorizado seguem pendentes.

## N9.3a — testes instrumentados na rodada 10/12/2026
- Cobertura adicionada ao executable TimelineTests: substituições, inserções, omissões, WER/CER não-zero, deltas temporais P95/máximo não-zero e ausência versus zero.
- O projeto isolado inclui agora as fontes do benchmark, comparador e validador do manifesto de corpus.
- Manifesto exercitado com três entradas, SHA-256 para áudio e letra, IDs únicos, pt-BR e referências de consentimento/direitos. Todos os artefatos são temporários/sintéticos; não contam como dataset autorizado.
- RequiresHumanReview permanece true; nenhuma fixture promove WordCue ou timing.

 
## N8.5 — harness de execução do cliente Qwen3-ASR (10/12/2026)
- Adicionado harness controlado de processo para o cliente Qwen3AsrWorkerClient: sucesso JSON vinculado ao SHA de áudio, erro JSON, exit code falho, timeout, cancelamento e digest do manifesto inválido.
- O harness executa o próprio binário de teste em modo worker controlado, sem shell, sem Python, sem pacote Qwen instalado e sem baixar ou carregar pesos. Essa camada valida apenas o contrato de processo/JSON/timeout/cancelamento.
- NÃO é smoke de inferência Qwen3-ASR; não prova instalação, execução CPU, desempenho ou precisão em canto PT-BR.
- Smoke real permanece bloqueado até lock transitivo/hashes (N8.4), manifesto confiável com arquivos reais, e gravação cantada PT-BR autorizada.
- N8.6/N8.7 seguem bloqueados pela licença dos pesos/separador vocal.
- N10 holdout independente e avaliador externo confiável continua pré-condição de promoção.
- Score acústico 92/100, sem alteração.


## Correção N8.5 harness após Actions #3480 (10/12/2026)
- O primeiro ensaio #3480 alcançou e aprovou testes N9.3a, mas falhou na primeira chamada RunAsync porque não encaminhava o argumento de worker-success para o processo filho. O binário iniciou o fluxo normal e o timeout atuou como proteção.
- Corrigida a chamada para encaminhar explicitamente `--offline-test-qwen-worker-success`; removido bloco morto que não afirmava nada.
- Próxima CI deve verificar JSON válido, JSON inválido, exit code 2, timeout, cancelamento e digest malformado.
- Contrato de processo apenas: não prova inferência Qwen, CPU/RAM, nem qualidade de canto.


## Correção N8.5 — respeitar a API pública do cliente (10/12/2026)
- Run #3481 expôs que Qwen3AsrWorkerClient.RunAsync não aceita argumento customizado; apenas EngineExecutorContract recebe arguments. Corrigido o desenho do harness para não injetar assinatura inexistente.
- O harness agora valida saída JSON malformada usando ParseOutput no retorno controlado do processo, exit code falho, timeout e cancelamento no EngineExecutorContract; valida digest inválido e worker ausente diretamente pela API pública RunAsync, antes do launch.
- Nenhum teste afirma que os bytes/worker sintético fazem ASR; os testes permanecem limitados a processo, validação, timeout e cancelamento.


## Estado consolidado da rodada — 10/12/2026 (atualizado após #3479 e #3482)

### Commits enviados
- Equipe N9.3a: `f99e166c2ba735727ad4cd157c85622a91f92870` — benchmark lexical/temporal ligado ao projeto de testes isolado.
- Principal N9.3a: `f84f3daf05f56e5613a1ab357341529f0b83704a` — portagem seletiva, layout independente preservado.
- Equipe N8.5 tentativa inicial: `22082ac3dc404630085719731f04621a57ea6b08` — #3480 falhou por timeout no subcomando fixture.
- Equipe N8.5 tentativa 2: `945f72c9c3850bf59a6af5279d3ea00d1c944be0` — #3481 falhou por argumento inexistente na API pública RunAsync.
- Equipe N8.5 correção atual: `e9ceefe27088386869838e4cc39857d821ff2338` — respeita API pública; ParseOutput recebe JSON controlado; timeout/cancelamento ficam no EngineExecutorContract. Run #3482 já passou cloud-worker-tests e está em build Windows.

### CI e artifacts
- Principal #3479 / run `48575250966` / SHA `f84f3daf05f56e5613a1ab357341529f0b83704a`: **COMPLETED / SUCCESS**. Cloud Worker e build Windows passaram, incluindo testes transacionais, Qwen Chat offline, Restore, build nativo, assets, Test cue timeline, installer e verificação dos três artifacts.
  - Windows x64 artifact `16420660387`, 88,192,105 bytes, SHA-256 `842052da0392bfc5583ee881f983baa42b96da2302d61d5ddb773ebbb271c7a4`.
  - Portable ZIP artifact `16418848185`, 88,189,970 bytes, SHA-256 `777908eceb7b7cfa023ce96326c9f2c83dbc08945328e6b38d3f8940d7f79b99`.
  - Installer artifact `16420655503`, 62,670,950 bytes, SHA-256 `a4d67ecd641ad528892d77a12ea0e3da7933e0dda6d4ec2b205a34675db151fc`.
- Equipe #3482 / run `48576546399` / SHA `e9ceefe27088386869838e4cc39857d821ff2338`: cloud-worker-tests **SUCCESS**; job Windows build **IN_PROGRESS** na última verificação. Sem artifacts ainda.
- Equipe #3478 foi CANCELLED por `cancel-in-progress` ao enviar outra revisão; #3480 e #3481 foram FAILURE diagnosticadas. Não contar como sucesso.

### Lotes e interpretação dos testes
- N9.3a: código implementado nas duas variantes. Logs #3480 mostraram aprovação de substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero e `null` versus zero; build #3479 validou o lado Principal em run terminal SUCCESS. Equipe aguarda build Windows #3482. Fixtures são sintéticas e não demonstram precisão em música.
- N8.5: harness de processo em validação na Equipe; #3482 precisa concluir build Windows e teste OfflineTests para considerar aprovado. Harness é apenas contrato de processo/JSON/timeout/cancelamento — não carrega Qwen, não faz inferência ASR e não mede canto.
- N8.4: BLOQUEADO até lock Python transitivo, hashes por wheel/plataforma e trust manifest real. Não inventar hashes.
- N10: BLOQUEADO até corpus cantado PT-BR autorizado, anotações independentes/adjudicação e avaliador confiável.
- N8.6/N8.7: BLOQUEADOS por licença dos pesos exatos de separação vocal.

### Restrições preservadas e próxima ação
- Nenhuma alteração em `main`, nenhum merge, nenhuma alteração em Android/APK, XAML/layout, player, projeção, cues/timeline ativa, sync manual ou fallback.
- Após término do #3482, portar seletivamente N8.5 para Principal, atualizar docs das duas variantes e executar CI própria da Principal.
- Depois dos gates N8, retomar os lotes musicais 04.1b/04.2: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento de cover/referência vocal para instrumental. Não integrar ao scheduler/projeção antes da evidência.
- Score acústico permanece **92/100**. Faltam corpus real autorizado, inferência cantada efetiva, holdout e ensaios físicos Intel i5/Xeon/Holyrics.


## Checkpoint final da rodada — Equipe (10/12/2026)
- Commit de código N9.3a: f99e166c2ba735727ad4cd157c85622a91f92870. Portagem N9.3a também validada na Principal pelo run #3479.
- N8.5 harness de processo: commit e9ceefe27088386869838e4cc39857d821ff2338, run #3482 / 48576546399 **COMPLETED / SUCCESS** nos jobs cloud-worker-tests e build Windows. A suíte OfflineTests, build, cue timeline, installer e verificação dos 3 artifacts terminaram com sucesso.
- Artefatos Equipe: Windows x64 ID 16420646579 (88,231,448 bytes; sha256 e5bd0c2097a5a6d749709a2485f898965913cd73cd977acda562e208d9cf1550); portable ID 16419997359 (88,229,623 bytes; sha256 f65cdceccdb64f299e3adbc181344d9c326b5d81a23fcaab62544ce134d6d3f2); installer ID 16418279637 (62,696,922 bytes; sha256 c8f3ce4f9e42754b5cba8ee9365ceb1fc349e01251ae99e3db655603ccaac16c).
- N8.5 aqui é somente harness de processo/JSON, timeout, cancelamento e validação prévia. Não instala/carrega Qwen, não faz inferência musical e não mede qualidade de canto.
- N8.4 permanece BLOCKED por ausência de lock transitivo/hash verificável de wheels e trust manifest completo; N10 por falta de corpus cantado autorizado/avaliador independente; N8.6/N8.7 por licença dos pesos exatos de separação.
- N9.3a usa fixtures sintéticas para testar a matemática WER/CER/temporal. Isso não representa acurácia acústica. Score permanece 92/100; ensaios reais i5/Xeon/Holyrics continuam pendentes.
- Preservados main, sem merge, Android/APK, UI/layout/XAML, player, cues runtime, projeção, sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** em Cloud Worker e Windows build. A suíte OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e validação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ZIP ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- Equipe N8.5 e N9.3a: run #3482 / `48576546399` **COMPLETED / SUCCESS**, com Cloud Worker, Windows build, Test cue timeline, installer e verificação dos 3 artifacts aprovados.
- Principal N9.3a: run #3479 / `48575250966` **COMPLETED / SUCCESS**. Resultado e artifacts também permanecem verificados.
- N9.3a está validado em ambos os branches. N8.5 está validado em ambos os branches, limitado ao harness de processo/JSON, timeout, cancelamento, validação de digest e caminhos. Não existe ainda smoke real Qwen3-ASR cantado.
- Falhas intermediárias não apagadas do histórico: Equipe #3478 CANCELLED por cancel-in-progress; #3480 e #3481 falhas de harness diagnosticadas/corrigidas. Principal #3483/#3484/#3485 falhas de contrato/asserção/fonte, corrigidas antes do #3486 verde.
- N8.4 permanece BLOCKED por lock Python transitivo/hash e trust manifest; N10 por corpus cantado PT-BR autorizado e avaliador independente; N8.6/N8.7 pelo licensing dos pesos de separação vocal.
- Score acústico oficial segue **92/100**. Fixtures sintéticas, CI e sucesso de compilação não são prova de sincronismo musical real. Pendente: benchmark cantado autorizado, ensaio físico Intel i5/Xeon, playback instrumental e aceitação Holyrics.
- Escopo preservado: sem main, merge, Android/APK, mudanças de UI/XAML/layout, player, projeção, cues/timeline ativos, sync manual ou fallback.
- Próxima etapa de engenharia: retomar 04.1b/04.2 em Equipe, com negativos difíceis, ranking top-1/top-2, margem e abstenção, depois mapeamento de referência vocal para playback instrumental. Manter somente descoberta/diagnóstico até dados reais e gates legais/qualidade passarem.


## Rodada de avanço — lotes 04.1b/04.2 (10/12/2026)
- 04.1b ampliado com testes determinísticos para transposição global, negativo difícil não-transposto, empate top-1/top-2 com abstenção, ordenação estável e limiar não finito; features malformadas nunca promovem candidato.
- 04.2 recebeu suíte de diagnóstico vocal→instrumental: offset constante versus drift acumulado, ocorrência de refrão distinta, camada lead/backing, identidade parcial inválida e compatibilidade legada sem identidade.
- Escopo exclusivamente de testes de diagnóstico/ranking; não toca player, scheduler, cues ativos, projeção, sincronismo manual/fallback, UI ou APK. Fixtures são sintéticas e não alteram score acústico 92/100.
- Próxima etapa: CI na Equipe; corrigir somente falhas reproduzíveis. Depois portar seletivamente para Principal, sem pushes concorrentes durante Actions.


## 10/12/2026 — Lote 14.3A: mapa temporal diagnóstico referência vocal → playback
- Implementado na Equipe `PlaybackReferenceMapper` para receber âncoras já estabelecidas por evidência externa, validar ordem temporal crescente e identidade de seção/ocorrência, medir offset e resíduos P95/máximo. Resultado permanece NeedsReview=true e não cria WordCue.
- Testes conectados ao OfflineTests cobrem offset constante, drift, refrão com occurrence_id distinto, ordem não monotônica e âncoras insuficientes.
- A implementação não extrai âncoras de áudio nem faz correspondência acústica. Próximo lote deve produzir âncoras reais através de cross-similarity/subsequence alignment usando features de áudio obtidas de fontes autorizadas; sem isso, 14.3A é somente infraestrutura diagnóstica.


## Correção da CI #3526 — 10/12/2026
- Run 48622699924 / SHA a6d68db2f237d40008426b182e4bd6ab5ea92270: cloud-worker-tests FAILED no `dotnet run` por NETSDK1022: `PlaybackReferenceMapperTests.cs` foi incluído explicitamente no csproj e automaticamente pelo SDK. Não houve erro de lógica do mapper ainda; build Windows foi skipped e sem artifacts.
- Corrigido removendo apenas o `<Compile Include="PlaybackReferenceMapperTests.cs" />` redundante. O SDK continua incluindo o arquivo de teste por default; a referência ao serviço fora do diretório de testes permanece explícita.
- Correção commit: 723128aac73d0e274233bd564655186addd65b9c. Próxima CI ainda precisa confirmar compile, execução das assertions e Windows build. Não declarar lote aprovado até run terminal SUCCESS.


## Correção CI #3527 — classe de teste fora do projeto (10/12/2026)
- Run 48622923519 revelou CS0103: PlaybackReferenceMapperTests não estava visível, pois o SDK inclui arquivos implícitos somente do diretório do projeto e a classe separada ficava numa subpasta/fora do compile glob esperado após organização específica. O step OfflineTests falhou; build foi pulado; sem artifacts.
- Correção consolidada: movida a classe de assertions do mapper para o final do Program.cs, arquivo já compilado no projeto; chamada direta removida e teste invocado no próprio runner. Removido o arquivo auxiliar redundante PlaybackReferenceMapperTests.cs. O serviço PlaybackReferenceMapper.cs permanece ligado explicitamente via csproj.
- Commits corretivos: Program.cs 912d8a24fe9be55181756d0b003fb6423c00c47d; remoção do arquivo auxiliar 8064585706b1303cc7fabc84a6b22ced5b398466. Próxima CI deve validar compile + asserts + Windows build. Ainda não declarar 14.3A aprovado.


## Interrupção operacional #3528 — 10/12/2026
- Run 48623101674 / #3528 / SHA 912d8a24fe9be55181756d0b003fb6423c00c47d foi CANCELLED por `cancel-in-progress` quando os commits documentais subsequentes foram enviados. Os jobs cloud-worker-tests e build ficaram cancelados; não existe resultado sobre a correção compilada neste run.
- Para evitar mais cancelamentos: encerrar pré-registro documental em um commit único antes da próxima alteração de código; enviar um único commit de código consolidado por branch; não atualizar documentos enquanto Actions estiver em andamento. Atualizações documentais serão feitas somente após CI terminal.
- A correção de runner está no HEAD de Equipe, mas não foi efetivamente testada pela #3528. A próxima ação é inspecionar os refs/HEAD e disparar uma única CI consolidada; aguardar terminal SUCCESS/FAILURE antes de qualquer outro push.


## 10/12/2026 — Correção consolidada antes do novo gate Equipe
- Run #3528 foi cancelada por novos pushes, sem resultado de teste; registrar apenas CANCELLED.
- Nova consolidação do lote 14.3A: `Program.cs` contém agora método `TestPlaybackReferenceMapper()` e chamada explícita no runner (commit c33ebe4497010d71be186713d293bb7771c097ef). O teste não depende de arquivo auxiliar externo. `PlaybackReferenceMapper.cs` agora rejeita conflito de SectionId dentro de uma mesma OccurrenceId (commit b80d7a2a1e784fa28b299d64f91c9db689b44787).
- O serviço mapeia somente âncoras fornecidas; não encontra âncoras em áudio, não cria cues nem libera projeção. O teste cobre offset, drift, repetição e abstenção, sem ser evidência acústica.
- Após estes commits, não enviar mais commits até a nova Actions terminar. Documentar somente após estado terminal. Ainda não declarar 14.3A concluído.


## Correção CI #3531 — C# top-level statements (10/12/2026)
- Run 48623352009 / #3531 / SHA c33ebe4497010d71be186713d293bb7771c097ef: `cloud-worker-tests` FAILURE em compile (`CS8803: Top-level statements must precede namespace and type declarations`); build Windows skipped, sem artifacts.
- Causa: o método `TestPlaybackReferenceMapper()` foi anexado depois de declarações de tipos ao fim do Program.cs. Corrigido movendo o método para a região de métodos top-level antes da primeira declaração de tipo, mantendo a chamada do teste no runner.
- Commit da correção: c367095d0a7b5f02b15c2db8551352fe17ceeb3f. Não foi enviado commit posterior ainda; a próxima CI deve confirmar a compilação/testes e Windows build. O lote segue em validação.


## Ajuste da correção CS8803 — 10/12/2026
- Revisão do HEAD posterior à primeira correção constatou que o método `TestPlaybackReferenceMapper()` ainda permanecia após a primeira declaração de tipo; a posição anterior não tinha sido corrigida de fato. Foi movido agora para imediatamente antes de `sealed class StubHandler`, mantendo a chamada no runner.
- Novo commit: a76d9d8ca4d08d077bbc5bf37d987f8b48908634. Esta é a revisão estrutural efetiva. Nenhuma CI nova foi considerada ainda; aguardar execução sem novos pushes.


## Pré-registro de execução — 14.3A mapper em correção (10/12/2026)
- Última alteração de código: commit `181301619608207af8a9b36ee0c4c039824bb4d4`, que move `TestPlaybackReferenceMapper()` antes do primeiro tipo auxiliar, para a região de funções top-level estáticas.
- Runs anteriores #3526, #3527 e #3531/#3533 falharam por integração do teste (Compile duplicado, classe de teste fora do projeto e CS8803); #3528/#3530 canceladas. Nenhuma dessas runs aprova 14.3A.
- Aguardar a CI do commit de código e não enviar outro push durante execução. Só após terminal SUCCESS seguir para 14.3B; se falhar, corrigir a causa pelo log e consolidar novo push único.

## Reposicionamento efetivo do teste 14.3A — 10/12/2026
- Run #3533 / 48623636844 falhou novamente em CS8803 (Program.cs linha 2110) porque o método ainda estava depois de tipos auxiliares. O log do CI apontou a linha do método; inspeção do HEAD localizou o primeiro método top-level estático existente (`TestVocalStemManifestValidator`) antes da declaração de tipos.
- Correção efetiva: movido `TestPlaybackReferenceMapper()` para a região de funções top-level, imediatamente antes de `TestVocalStemManifestValidator`, no commit `181301619608207af8a9b36ee0c4c039824bb4d4`. Verificação estrutural: índice do novo método 33245, primeira classe auxiliar `StubHandler` no índice 35179.
- A CI #3533 ainda é FAILURE; esta nova alteração precisa de uma CI própria. Não houve PASS do lote 14.3A ainda.


## Correção estrutural final do teste 14.3A — 10/12/2026
- #3534 / 48623800051 falhou novamente em CS8803, agora apontando a linha 630: a região de funções top-level já tinha cruzado declarações de tipos. O método separado foi removido e suas assertions foram inseridas diretamente no runner top-level após `TestAlignmentRecoveryShadowCoordinator(root)`, antes de qualquer tipo. Não há mais função `TestPlaybackReferenceMapper()` nem chamada auxiliar; os asserts executam inline no mesmo corpo do programa.
- Commit corretivo: `508f70232c295d04c5f151e6fb92bcc8a1e25a42`. Próxima CI é o primeiro gate que pode validar essa estrutura. O serviço mapper permanece incluído no `.csproj`; score acústico 92/100 e estado musical pendente inalterados.


## Checkpoint validado #3538 — 10/12/2026
- Execução: https://github.com/jabesguitar/Lyravoxen/actions/runs/48624857868 — run id 48624857868; branch `feature/ai-sync-equipe-right`; commit `c04934edde4bb390987af13c319066f13abae6ba`.
- Resultado terminal: cloud-worker-tests success; Windows build success. Etapas relevantes com SUCCESS: OfflineTests, Help coverage, C# static checks, AI technology parity, assets/worker, WhisperX diagnostics, Qwen3-ASR guards, Cloudflare Worker, Playwright Chromium, formulário público e página remota; Windows: testes transacionais, inferência real Qwen3 offline, restore, Rust/native adblock, build, payload, bundle native engine, extensão oficial uBlock Origin Lite, cue timeline, ZIP portable, installer e verificação dos 3 artefatos.
- Artefatos publicados e íntegros:
- Lyravoxen-Equipe-Windows-x64: ID 16444269227; 88234542 bytes; expired=false.
- Lyravoxen-Equipe-Windows-x64-portable: ID 16444212883; 88233385 bytes; expired=false.
- Lyravoxen-Equipe-Installer-Windows-x64: ID 16443263519; 62701154 bytes; expired=false.
- `tests/Lyravoxen.OfflineTests/Program.cs` foi restaurado do checkpoint verde #3487 (`389bca6d59feae9bb0b17c0c99252e670e70e911`); a validação do mapper está isolada em `tests/PlaybackReferenceMapper.Tests/`, sem alterar a estrutura do runner original.
- Lote 14.3A: `PlaybackReferenceMapper` é diagnóstico-only. Recebe âncoras previamente fornecidas, valida monotonicidade/identidade de ocorrência e mede offset/resíduo; mantém `NeedsReview=true`. Não extrai âncoras do áudio, não gera WordCue, não aciona scheduler nem libera projeção. O projeto de teste separado ainda precisa de execução dedicada na CI antes de considerar suas assertions aprovadas.
- Limite: #3538 comprova testes cloud, testes da aplicação e build/empacotamento Windows da Equipe. Não comprova sincronismo acústico real voz→instrumental nem teste prático em PC i5/Xeon/Holyrics com gravações cantadas PT-BR autorizadas. Score acústico oficial permanece 92/100; não aumentar por CI ou fixtures.
- Próxima ação técnica: Lote 14.3B para extrair âncoras acústicas reais via alinhamento por subsequência/cross-similarity em gravações autorizadas pareadas vocal/instrumental; medir offset, P95, máximo e drift; manter shadow-only e abstenção quando ambíguo. Equipe primeiro; após CI verde e amostras reais, portagem seletiva para Original Left.
- Restrições mantidas: não alterar main, não mesclar, não alterar Android/APK, XAML/layout, player, timeline ativa, sync manual, projeção ou fallback.
 
## 10/12/2026 — Sub-lotes 14.3A–14.3C: implementação e evidência de teste

- 14.3A: PlaybackReferenceMapper passou a rejeitar reentrada de uma identidade de ocorrência após avançar para outra, conflito de SectionId e caminhos não monotônicos; mantém NeedsReview=true.
- 14.3C: adicionada interpolação entre âncoras para obter tempo candidato no playback; extrapolação fora do intervalo de âncoras é proibida. A saída continua diagnóstica e não cria WordCue nem autoriza projeção.
- 14.3B: ChromaSubsequenceAligner agrupa janelas de playback altamente sobrepostas antes de calcular runner-up/margem, reduzindo falso empate dentro da mesma ocorrência; ocorrências distintas e repetidas continuam gerando abstenção. A extração temporal WAV foi testada com PCM sintético.
- Evidência: CI #3552 / 48639158067, testes de sincronismo passaram em Ubuntu 24.04 e Windows. Não é validação acústica real; 14.3D/E ainda dependem de corpus autorizado e integração shadow/preview.
- Playwright do Controle Remoto falhou antes da execução dos testes por HTTP 403 em packages.microsoft.com durante `install --with-deps`; corrigir instalação Chromium sem apt externo.

 
## 10/12/2026 — Equipe e Principal validadas; próximo sublote 14.3D

- CI #3553 / 48639551234 / SHA e6b3e2635e8e9c793860eeffb534850445b08171: SUCCESS completo. Cloud, Playwright do Controle Remoto/formulário, sync-engine-tests Ubuntu 24.04 e Windows, build Windows e FlaUI Equipe passaram.
- CI #3554 / 48640417149 / SHA 9682f417cf263f0264af4729921b9ce18ed5785e: SUCCESS completo na branch Principal. Cloud, Playwright, sync-engine-tests Ubuntu/Windows, build e FlaUI Principal passaram. Janela `Lyravoxen | Estúdio de Letras`, versão 1.1.0.0.
- Artefatos Principal #3554: Windows x64 ID 16453837056 (88,260,194 bytes); portable ID 16452433795 (88,256,305 bytes); installer ID 16452209078 (62,720,099 bytes). Não expirados.
- CI #3555 (Equipe) e #3556 (Principal) validam upgrades de GitHub Actions para Node24; em andamento na última consulta. Todos os gates de teste e build passaram até agora; FlaUI Equipe e o build/instalador Principal estão em andamento.
- 14.3A/B/C já está testado nos dois OS e nas duas linhas. Próximo sublote 14.3D: PlaybackReferenceAlignmentService para transformar segmentos temporais da gravação vocal em âncoras do playback instrumental, usando busca cromática por segmento, janelas de busca opcionais e restrição monotônica entre segmentos. Resultado permanece NeedsReview e não cria WordCue/projeção.
- Testes 14.3D previstos: dois segmentos únicos com offsets diferentes; repetição ambígua deve abster; janela de busca explícita deve desambiguar; playback fora de ordem deve rejeitar; interpolação sem extrapolação.
- Ainda falta 14.3E: avaliação com gravações autorizadas reais, holdout e métricas median/P95/max/drift/confiança; depois integração shadow/preview e paridade de controles no Controle Remoto + Ajuda. WAV sintético não prova sincronismo real.
- Preservar layouts, não alterar main, não fazer merge, não alterar Android/APK/DeX.


## Retomada e execução dos lotes — 11/12/2026 (após Windows build #3699)

### Ponto de partida verificado no GitHub
- Branch ativa: `feature/ai-sync-equipe-right`; último commit confirmado: `2ce0ad259f1d69b92f44f2c4af3a265566c79c3a` (`test(corpus): allow shared lyric text across recordings`).
- GitHub Actions run #3699 / ID `48836292511`: COMPLETED / SUCCESS. Jobs verdes: `cloud-worker-tests`, sync engine tests em Windows e Ubuntu, Playwright Controle Remoto/formulário, build Windows e FlaUI Equipe.
- Artefatos não expirados: installer Equipe ID `16551447810` (SHA-256 `f07177cacbd28bad3d43756e901cebba0d2b990d6f7c4c8d435f5cf75402ab7c`); Windows x64 ID `16550623665` (SHA-256 `1d747f07b09e2bd8ab4b1c6fa809e88a0776a7ff8495ba4e7cf4265ecce5fc9f`); portable ID `16550568840` (SHA-256 `e4db6b5d589f91d7ae0d130410ed385edf6fa8b374dd8e0a29d0f376e890c111`).
- O teste adicionado em #3699 comprova apenas aceitação de arquivos de letra distintos com conteúdo textual compartilhado, preservando unicidade de hashes de áudio. Não comprova transcrição/alinhamento cantado ou transferência acústica real.

### Protocolo obrigatório mantido
- Principal/Equipe continuam em branches separadas; não tocar `main`, não fazer merge, não alterar Android/APK/DeX.
- Equipe primeiro; após revisão e CI terminal, portar seletivamente para `feature/ai-sync-original-left`. Não copiar XAML/layout nem alterar UI/player/projeção/cues ativos/sync manual/fallback sem lote específico e autorização registrada.
- Não enviar commits enquanto uma Actions estiver ativa na mesma branch (`cancel-in-progress: true`). Consolidar cada lote em um único commit e só continuar após CI terminal.
- Não creditar percentual funcional ou score acústico por compilação/fixtures. Último score formal herdado: 92/100; permanece 92/100.

### Próxima sequência técnica recuperada (não reiniciar etapas concluídas)
- O registro de 09/12 mandava executar 04.1b e 04.2; o checkpoint posterior detalha 14.3A–14.3D e deixa 14.3E (corpus autorizado) pendente. A infraestrutura de mapper recebe âncoras prévias e NÃO as extrai do áudio.
- Código atual já contém `ChromaSubsequenceAligner`, `PlaybackReferenceAlignmentService`, `VocalToInstrumentalAnchorMapper`, `VocalPlaybackShadowPreviewService`, `VocalAlignmentComparisonService`, `AutonomousAlignmentOrchestrator`, validador de corpus e diagnóstico PCM. Não reconstruir estes componentes.
- #3699 passou `Test chroma alignment, reference mapping and WAV extraction` em Windows e Ubuntu. Isso confirma os testes automatizados presentes, não a extração de âncoras em canto PT-BR real.

### Pré-registro desta rodada: 14.3E-0 / auditoria de prontidão acústica
- Intenção: auditar ligação de ponta a ponta entre WAV vocal/instrumental autorizados, extração de chroma por janela, descoberta de subsequência, criação de âncoras, mapper e métricas median/P95/max/drift. Identificar exatamente o primeiro elo ainda não implementado ou não conectado.
- Área potencial: serviços de diagnóstico/shadow e testes dedicados; arquivos efetivos só serão definidos após auditoria do diff e do código da branch.
- Comportamento preservado: engine ativa, perfil validado, cue timeline, playback, scheduler, projeção, sincronismo manual/fallback, cache, histórico, layouts Principal/Equipe.
- Fora do escopo: alterar seleção/prioridade de engines, promover WordCue, ativar projeção, exigir GPU, instalar pesos sem licença, commitar áudios/letras autorizadas, modificar XAML/Windows UI geral, main ou Android.
- Testes de regressão: identidade e hashes de entrada, PCM inválido/curto/silêncio, gravação/arranjo diferente, repetição de refrão, transposição, variação de tempo/intro, top-1/top-2 e margem, monotonicidade, offset/P95/max/drift, abstenção; preservar 14.3A-D e todos os testes existentes.
- Só depois desta auditoria poderá ser pré-registrado lote de produção estreito. Sem corpus real autorizado disponível no repositório (não armazenar mídia protegida), 14.3E permanece pendente; preparar runbook para o proprietário fornecer corpus local e anotações.

### Estado operacional dos agentes
- GitHub Actions é o agente de validação automatizada e está confirmado no run #3699.
- O projeto Railway `Lyravoxen Night Engineering` possui serviço OpenHands ativo, mas as ferramentas disponíveis nesta sessão não expõem uma ação que inicie tarefa de coding agent nesse serviço; não afirmar execução paralela. Não alterar/deployar o serviço.
- O agente principal desta sessão executou leitura do repositório, inspeção de código, jobs, artifacts e registros. Não houve ainda commit de código nesta retomada.

 
## Pré-registro do próximo incremento — 14.3E-0 / fechamento do caminho acústico (11/12/2026)

- Base de código: Equipe após o checkpoint #3699; nenhuma alteração de produção feita nesta etapa.
- Lacuna constatada: PlaybackReferenceAlignmentService.AlignSegments consome TemporalChromaFrame pré-extraídos e segmentos temporais fornecidos. ChromaSubsequenceAligner faz busca de correspondência em frames já existentes. PlaybackReferenceMapper interpola âncoras já produzidas. VocalToInstrumentalAnchorMapper bloqueia a transferência sem evidência assinada/confiável de mesma sessão. A extração/produção verificável dessas âncoras ainda não está demonstrada pelo build #3699.
- Objetivo do incremento proposto: fechar apenas a ligação shadow/diagnóstica entre arquivos PCM de origem vocal e instrumental autorizados, extração temporal de características e produção de pares de âncoras com proveniência verificável, sem criar/alterar cues ativos, sem selecionar engine ativa e sem liberar projeção.
- Escopo candidato: novos contratos/adaptador de extração acústica e testes dedicados; conectar ao serviço de alinhamento existente só após revisar a API e os testes. Sem alteração em UI, XAML, player, scheduler, timeline ativa, projeção, sync manual/fallback, cache estável, layouts ou main.
- Gates: hashes SHA-256 dos dois áudios; PCM e duração válidos; frames monotônicos; correspondências por ocorrência/seção; negativos difíceis e repetição de refrão; top-1/top-2 e margem; offsets/escala local/drift; abstenção em ambiguidade; evidência de mesma sessão com assinatura e expiração; revisão humana sempre obrigatória.
- Dependência de teste real: mídia autorizada não é armazenada no GitHub. Corpus local exige três gravações cantadas PT-BR autorizadas, versão instrumental pareada, anotações humanas independentes e adjudicação. Sem corpus, somente contratos/fixtures podem ser validados e o status acústico não sobe.
- Proteções de build: consolidar cada lote em um único commit; não fazer push se houver Actions ativa na branch. Registrar falhas reais por log; não tratar cancelamentos como aprovação.
- Agentes: usar CI GitHub para validação automatizada e agente principal para revisão; o serviço OpenHands no Railway foi localizado mas, nesta sessão, não há ação executável para iniciar um agente de código nele. Nenhuma tarefa externa foi declarada como iniciada.

 
## Incremento 14.3E — extrator WAV cromático e gate CI (11/12/2026)

- Commit de código enviado para Equipe: f458e0aff98e598118c452fb8c59bbe821535baf (`feat(sync): extract timestamped chroma from PCM WAV for shadow alignment`).
- Arquivos: novo `PcmWaveChromaFeatureExtractor.cs`; suíte nova `PcmWaveChromaFeatureExtractorTests.cs`; projeto de testes incluiu WaveAudioMetadataReader e extrator; runner chama a suíte.
- O extrator aceita RIFF/WAVE integer PCM já suportado por WaveAudioMetadataReader, gera janelas temporais, calcula espectro com FFT radix-2 e normaliza vetor de 12 classes de pitch. Inclui SHA-256, limites de memória/tamanho, cancelamento, silêncio e validação de opções. É representação exploratória, não chroma calibrado nem evidência de precisão musical.
- Primeira execução de teste: run #3700 / 48839021229 vinculada ao SHA f458e0a. Ubuntu compilou, cinco testes passaram (normalização, timestamps monotônicos, C4->Dó, silêncio e opções inválidas); falhou somente assertion de áudio curto devido à expectativa incorreta de ReasonCode. Cloud-worker-tests passou. Windows e Playwright ainda em andamento na última checagem. Run #3700 não é verde.
- Correção de teste enviada separadamente em commit 46ea2fc4319c33b7622f3064b884c579ed4978ea: assertion agora espera `insufficient_non_silent_chroma_frames`, que é o código que o extrator realmente retorna quando a janela longa gera menos que MinimumFrames. Importante: o run #3700 é para SHA anterior; o commit corretivo ainda precisa de CI própria.
- Nenhuma produção/cue/layout/player/projeção foi ativada. Sem corpus real PT-BR, não medir qualidade de alinhamento; score acústico oficial permanece 92/100.

 
## Auditoria do 14.3E — três execuções de correção e estado atual (11/12/2026)

- Run #3700 / 48839021229 no commit f458e0a: FAILED em ambos os runners Ubuntu/Windows no teste de áudio curto. O extractor compilou e passou normalização, timestamps monotônicos, identificação de C4, rejeição de silêncio e opções inválidas. Cloud worker e Playwright passaram. Build e FlaUI foram skipped por dependência dos sync engine tests.
- Tentativa de correção 1: commit 46ea2fc alterou a assertion para reason code `insufficient_non_silent_chroma_frames`. Run #3701 / 48839166697 repetiu a falha porque o arquivo WAV de 20 s, com janela de 7 s/hop 1 s e MinimumFrames=3, na verdade produz várias janelas válidas; a hipótese de áudio curto estava errada. Não contar #3701 como sucesso.
- Correção efetiva seguinte: o caso agora exige também `Frames.Count == 0`, hash presente e duração lida de 20s, além do reason code de abstenção. Commit atual: `6bd57c2933b387cd6f423cdaa36e73e694cc5a55`. CI desse SHA é necessária; ainda sem sucesso confirmado.
- Lição: janelas de 7 s sobre 20 s com hop 1 s geram 14 frames não sobrepostos no critério de cobertura; o caso é curto apenas em relação a MinimumFrames após a filtragem. Teste assertivo deve verificar o contrato real, não supor ausência de frames pela duração.
- O componente continua novo/experimental, exclusivamente diagnóstico. O cálculo de chroma v1 é FFT + pitch-class bins, não substitui CQT/NNLS/HPSS, DTW variável ou anotações humanas, não mede precisão PT-BR e não é liberado para cue/scheduler/projeção.
- Todos os três documentos de continuidade permanecem atualizados. Score acústico formal segue 92/100.


## 14.3E.1 — integração PCM-file → chroma → segmentos (11/12/2026)

Próximo incremento autorizado no escopo de engenharia: serviço de porta de entrada que reusa PcmWaveChromaFeatureExtractor e PlaybackReferenceAlignmentService.AlignSegments, exigindo segmentos vocais revisados por humanos, ao menos duas seções, hash de áudio distinto, durações consistentes e hop de extração idêntico nos dois arquivos. O alinhador atual usa subsequência fixed-hop, não DTW variável; hops incompatíveis devem ser rejeitados, nunca corrigidos silenciosamente. Saída exclusivamente diagnóstica/NeedsReview: sem assinatura de trust evidence, WordCue, timeline ativa, scheduler ou projeção. Fixtures senoidais validam integração de API e monotonicidade, nunca qualidade de canto PT-BR. Corpus autorizado e holdout adjudicado continuam obrigatórios para elevar o score 92/100. Escopo: novos serviços e testes; sem UI/XAML/layout/player/fallback/main/Android.

 
## Estado consolidado após CI #3704–#3706 (11/12/2026)

- Base de retomada da engenharia: Equipe branch `feature/ai-sync-equipe-right`, HEAD atual no momento deste registro: `13eee3903a2855e5efe26fb9f58a00cceca41365` (commit `fix(sync): import IO exceptions for diagnostic PCM alignment`, SHA curto `13eee39`).
- #3704 / run `48839909484`, commit `541d57e`: SUCCESS 6/6 jobs; Windows/Ubuntu sync, cloud-worker, Playwright, Windows build e FlaUI. Produziu Windows x64 e portable zip (instalador e verificação de três artefatos também concluídos). Contudo, o SHA #3704 antecede a integração 14.3E.1; portanto os artefatos não contêm o wrapper novo.
- #3705 / run `48840512900`, commit `87e4b79`: FAIL apenas no build; Windows+Ubuntu sync, cloud-worker e Playwright SUCCESS. O erro de build foi CS0246 para FileNotFoundException, DirectoryNotFoundException, InvalidDataException e IOException por falta de `using System.IO` em `PcmFilePlaybackReferenceAlignmentService.cs`. Motor Rust compilou.
- Correção aplicada: commit `13eee3903a2855e5efe26fb9f58a00cceca41365` adicionou `using System.IO;` nesse arquivo. #3706 / run `48841216206` foi disparada para esse SHA. Quatro jobs-base concluíram SUCCESS (sync Windows, sync Ubuntu, cloud-worker e Playwright). O job build ainda estava rodando na etapa Cache Cargo registry/native na última consulta; não declarar #3706 terminal até nova verificação.
- O wrapper 14.3E.1 conecta dois WAVs PCM a extração de chroma e AlignSegments com seções humanas revisadas, hashes, durações e hop validado. Mantém `NeedsReview=true`, sem assinatura trust, cues, timeline, scheduler ou projeção. Testes sintéticos são apenas wiring/contrato, não evidência acústica.
- Extrator WAV + wrapper foram validados por suítes nos dois runners Windows/Ubuntu (4 jobs completos da #3706), mas a integração depende também de Windows desktop publish e FlaUI para fechar validação de build.
- Agentes Railway: tentativa de auditoria e execução paralela retornaram `Agent usage limit reached`; nenhum novo agente foi iniciado. Não afirmar execução em background.
- Score acústico formal permanece 92/100. Para testes reais, falta corpus local autorizado com vocal cantado PT-BR e versão instrumental pareada, segmentos/letras anotados por humanos independentes e holdout adjudicado. Não armazenar áudio protegido no repositório.
- Próxima ação: verificar run #3706 terminal, analisar build / FlaUI e artefatos; se verde, auditar wrapper, documentar e só depois selecionar port para `feature/ai-sync-original-left`. Se falhar, corrigir só o erro provado e repetir CI. Main/Android/APK/DeX/UI/layout/player/cues/projeção permanecem fora do escopo.

 
## Gate adicional 14.3E.1 — alinhamento realmente comparável no fixture de integração (11/12/2026)

- O CI #3706 encerrou SUCCESS 6/6 jobs, com build e FlaUI; três artefatos publicados e verificados (Windows x64, portable ZIP, Installer).
- Auditoria do teste do wrapper: a assertion original confirmava extração, hashes e presença de Alignment/NeedsReview, mas não exigia `Alignment.IsComparable`, mapa não nulo, duas seções comparáveis ou score por seção. A asserção foi fortalecida localmente em blob Git (não publicado ainda) para exigir esses campos em uma fixture sintética. Essa fixture ainda NÃO é gravação vocal, e não pode sustentar score acústico.
- O teste fixture usa sequência sintética repetida, por isso a expectativa mais estrita pode revelar margem ambígua/repetição. Não ajustar threshold para “forçar verde”; verificar os motivos do matcher e projetar uma fixture não periódica, com trechos diferentes nas duas seções e uma única ocorrência de cada uma no playback.
- Ainda não houve commit funcional do gate mais estrito; o blob de teste preparado é `976759f4f0506dc0ed9bb3f8463778ef2356b9a7`.
- Próxima sequência: trocar o fixture de ondas senoidais periódicas por padrão aperiódico controlado e com intervalo de exclusividade plausível; testar separadamente abstenção em repetição; exigir comparable=true no caso positivo. Não chamar fixture sintética de teste real de canto.


## Correção do fixture positivo 14.3E.1 — #3707 (11/12/2026)

- O gate estrito introduzido no commit 61d9a8f falhou em Ubuntu no caso positivo: teste só verificava hashes/extração antes, e ao exigir Alignment.IsComparable a sequência anterior de oito notas repetida por períodos de 12s provocou múltiplos candidatos equivalentes e abstenção (comportamento correto do matcher).
- O fixture agora é aperiódico e cada pitch-class é único por seção; duas seções contíguas de 12s em vocal e uma única ocorrência correspondente em instrumental reordenado, para exigir mapa comparável sem duplicação periódica. Novo blob do teste: 81ecb73a2b5de18afbb4e995727c08f261a49033.
- A expectativa permanece: Alignment.IsComparable, Map não nulo, 2 segmentos e Similarity por segmento >= threshold; não afrouxar MinimumMargin/MinimumSimilarity para obter green.
- A run #3707 (commit 61d9a8f) permanece associada ao teste antigo e deve ser considerada falha. O fixture corrigido necessita commit e CI própria.
- Adicionar controle negativo específico com repetição real do mesmo trecho, que deve abster por candidatos próximos. Ambos são fixtures sintéticos de mecanismo, não teste vocal real.

 
## Lote 14.3E.2 — fixture harmônico + abstenção por repetição (11/12/2026)

- CI #3707 / run 48842718897 / SHA 61d9a8f: falhou no positivo de alinhamento comparável. O fixture antigo repetia oito notas a cada 12s, o que criava candidatos equivalentes em outras posições e abstenção correta.
- CI #3708 / run 48843000867 / SHA 6935b8c: falhou também no positivo. A sequência de notas diferentes por segundo não respeitou janelas de extração de 2s; cada frame misturou notas das duas posições e não criou um padrão de seção estável. Cloud-worker e Playwright passaram; sync Windows e Ubuntu falharam; build/FlaUI foram skipped por dependência.
- Novo teste preparado (blobs não publicados na última nota): positivo com dois segmentos harmônicos estáveis de 12s, C major [0,4,7] e D minor [2,5,9], playback com dois decoys antes de uma única ocorrência de cada; exige Alignment.IsComparable, mapa não nulo e duas seções comparáveis por threshold.
- Controle negativo adicionado: playback contém duas cópias do par C major/D minor; espera `subsequence_candidates_too_close` na primeira seção e abstenção, sem relaxar thresholds.
- Novo blob da suíte atualizado: `5eeaeed5a11c22339ce55a365ff4d07f7eff8cc7`; fixture é sintético de harmônicos, só testa a lógica e integração, não canto vocal real.
- Score formal segue 92/100. Não promover para Principal até CI e revisão; corpus PT-BR real autorizado ainda necessário.

 
## Correção do teste #3709 — método harmônico não incluído no commit (11/12/2026)

- #3709 / run 48843630884 / commit 16c207046 terminou falha em Windows e Ubuntu porque a chamada `WriteHarmonicSections` foi registrada sem substituir o método antigo `WriteSectionSequence`; o compilador reportou CS0103. Outros jobs worker e Playwright passaram; build/FlaUI foram skipped após falha de sync.
- O arquivo corrente confirma que a branch ainda tinha o gerador de nota isolada de 1 segundo, não o método harmônico. Preparado novo blob de teste `359dc7449254c593c2d219090c070a7318e9b580`, agora substituindo corretamente o método existente por acordes harmônicos de 12 segundos e alterando o playback positivo para duas seções-alvo únicas após duas seções decoy.
- O controle negativo foi atualizado para playback com duas ocorrências de cada acorde em quatro seções (12s cada), exigindo abstenção por `subsequence_candidates_too_close`.
- Assertion positiva permanece rigorosa: `Alignment.IsComparable`, mapa não nulo, duas seções comparáveis e score >= threshold. Não reduzir similaridade nem margem.
- Fixture sintético de harmônicos é teste de wiring/matcher, nunca evidência de sincronização vocal. Score formal segue 92/100. Novo commit e CI próprios ainda pendentes.

 
## Revisão da fixture #3713 — margens das janelas e segmentos (11/12/2026)

- #3713 (run 48844072148) reproduziu o erro de compilação anterior em Ubuntu (WriteHarmonicSections ausente no commit anterior) e a cópia de teste com gerador harmônico posterior falhou ainda no gate positivo. A sequência #3710 e #3711 foram commits de investigação/ordenação, ambas com falha no teste; #3712 ainda estava em progresso durante a consulta.
- Auditoria de PlaybackReferenceAlignmentService.AlignSegments confirmou seleção estrita de frames inteiramente contidos no segmento: frame.StartSeconds >= segment.StartSeconds e frame.EndSeconds <= segment.EndSeconds. Não usar janelas que cruzam as bordas da seção.
- Novo fixture preparado: blocos harmônicos constantes de 16s, com limites vocal [0,16] e [16,32], janela de extração 2s/hop 0,5s. Isso fornece margens de 2s e quantidade >= 6 de frames internos, sem janelas de transição. Playback mantém duas seções decoy antes de uma ocorrência de cada acorde-alvo.
- Negativo: playback repete os mesmos dois blocos-alvo duas vezes; exige abstention no primeiro bloco por duas ocorrências equivalentes. Segmento fora da fonte alterado para [31,38], excedendo duração 32s.
- Novo blob do teste preparado e não publicado ainda: `30d97d927d4b19d3bfb388858aedfc22ffdaf75b`. Precisa entrar em commit único após confirmar as Actions ativas.
- Warning de análise encontrado em WaveAudioMetadataReader: CA2014 por stackalloc dentro do loop de chunks; e nullable warning CS8629 em Program.cs. Não é a causa desta falha atual, mas recomenda correção limitada futura (reusar Span fora do loop) depois do gate de alinhamento.
- Fixtures permanecem ondas harmônicas sintéticas, não vocal humano. Score formal segue 92/100.

 
## Diagnóstico detalhado de #3715 — gate comparável ainda falha (11/12/2026)

- #3715 / run 48844581561 / commit 0ea68cf: cloud-worker SUCCESS; Ubuntu sync FAILED no gate positivo; Windows sync e Playwright ainda em andamento quando capturado. A suíte base do extrator passou todos os 6 testes; falha ocorre na primeira verificação ampla do wrapper.
- O fixture atual usa blocos de acordes estáveis de 16s, janela 2s/hop 0,5s; o AlignSegments seleciona somente frames integralmente dentro de cada segmento. Ainda não sabemos se a falha específica é de comparable, mapa, número de segmentos ou limiar.
- Próximo diagnóstico, preparado como blob de teste `5c7fb35412de550bae2d99db3e0b214953b9ddcb`: subdivide a assertion em gates separados para NeedsReview, hashes distintos, frames de ambos WAVs, existência de Alignment, IsComparable/map e duas seções. A assertion de comparable imprime `ReasonCode`, razão da primeira seção, Similarity e Margin.
- Não mudar limiares nem algoritmo antes dessa saída. Fixture sintético harmônico é apenas teste mecânico, não sincronização vocal real. Score permanece 92/100.

 
## Diagnóstico #3716 — margem insuficiente e novo decoy (11/12/2026)

- #3716 / run 48845000128 / commit cd840e4: Ubuntu sync FAILED no gate de comparabilidade; cloud-worker SUCCESS, Windows sync ainda executava, Playwright mobile ainda executava durante captura.
- A saída diagnóstica agora provou: ambos WAVs lidos (61 frames vocal, 125 instrumental), hashes distintos; `Alignment.ReasonCode=segment_alignment_abstained`; primeira seção `subsequence_candidates_too_close`; `Margin=0.004211904375363673`, abaixo do mínimo configurado 0.02. Não foi erro de extração nem build.
- O decoy do playback positivo tinha tríades cromaticamente similares/relacionadas; trocado para pitch classes [1,6,10] e [3,8,11] (fora das seções alvo [0,4,7] e [2,5,9]), mantendo duas seções-alvo únicas. Novo blob de teste `7c497c30abeeb43706257ec035e3fdd1ed9a4214`.
- MinimumSimilarity 0.70, MinimumMargin 0.02 e janelas 2s/0.5s inalterados. Repetição duplicada segue como negativo, deve continuar abstendo.
- Fixture continua sintetizado harmonicamente; nunca considerar prova de gravação vocal. Score formal 92/100.


## Pré-registro — lote 14.3E.2: supressão de janelas da mesma ocorrência (11/12/2026)

- **Pedido do usuário:** avançar lotes sem exigir comandos repetidos; corrigir falhas e registrar etapas. Agente Huawei/Railway explicitamente fora de uso; execução direta pelo GitHub.
- **Intenção:** corrigir o gate positivo do alinhamento PCM sem relaxar MinimumSimilarity=0.70 nem MinimumMargin=0.02, preservando a abstenção para duas ocorrências realmente separadas.
- **Evidência:** #3716 (run 48845000128, SHA cd840e4) e #3717 (run 48845426584, SHA 562f704) falharam em Windows e Ubuntu no mesmo gate, com margens 0.004211904375363673 e 0.0040309138163252545. Ambos WAVs são lidos e seus hashes são distintos. A mudança de acordes decoy em #3717 não resolveu a margem, enfraquecendo a hipótese de decoy harmônico semelhante.
- **Hipótese técnica a validar:** janelas deslizantes do mesmo bloco harmônico estável de 16s, deslocadas parcialmente, ainda são tratadas como ocorrências distintas porque a supressão atual exige sobreposição >= 0.74. Uma janela que compartilha a maioria da duração com a melhor janela deve ser agrupada na mesma ocorrência; cópias em blocos separados permanecem candidatas independentes.
- **Alteração planejada:** src/Lyravoxen.Desktop/Services/ChromaSubsequenceAligner.cs — mudar SameOccurrenceOverlapThreshold de 0.74 para 0.50, com comentário explicativo. A suíte atual já contém positivo com uma ocorrência e negativo com duas cópias separadas; manter os limiares de similaridade/margem e não alterar o fixture recém-atualizado.
- **Critério de aceite:** positivo comparável, mapa presente e duas seções; negativo continua abstendo com subsequence_candidates_too_close; sync tests Windows/Ubuntu, Cloud Worker e Playwright verdes. Build/FlaUI devem executar depois dos gates anteriores.
- **Proteções:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, layouts, cues ou projeção. Fixture sintético não prova sincronização vocal real; score formal continua 92/100.
- **Estado:** pré-registro; implementação não publicada. Próxima ação: aplicar o ajuste de agrupamento de janelas e executar CI única.

 
## Diagnóstico do matcher e hipótese 14.3E.3 (11/12/2026)

- CI #3717 / run 48845426584 / commit 562f704: Ubuntu sync FAILED no alinhamento positivo; extrator gerou 61 frames vocal e 125 instrumental. `segment_alignment_abstained`, primeira seção `subsequence_candidates_too_close`, margem `0.0040309138163252545` (<0.02). Mudar os decoys não resolveu.
- Auditoria de ChromaSubsequenceAligner: candidates são ranqueados por todas as 12 rotações de pitch-class. O agrupamento de janelas sobrepostas usa intervalo temporal, mas não distingue transposição. Hipótese: rotações alternativas da mesma localização temporal entram como runner-up e reduzem margin, apesar de serem uma única ocorrência física.
- Blobs preparados: fonte `ChromaSubsequenceAligner.cs` `c0bcdc82b7f394b83f059d88c3eae9dbcbd958ea` adiciona igualdade de TranspositionSemitones ao critério de agrupamento de janelas; teste `ChromaSubsequenceAlignerTests.cs` `87f3c226cb8056950c2546d5071f58cc020bb86a` adiciona 12 rotações concorrentes em uma só ocorrência.
- Esta mudança é hipótese, não correção declarada. Preservar: transposição global identificada e duas ocorrências físicas distintas causam abstention.
- Fixtures WAV continuam sintéticos e não validam canto vocal. Score formal 92/100.

 
## Continuação #3719 — busca delimitada para fixture positivo (11/12/2026)

- #3719 / run 48846130989 / SHA 27eaa3e: Ubuntu e Windows falharam no gate positivo com margem idêntica 0.00403; o agrupamento por transposição não alterou o fluxo file wrapper. Extrator: vocal 61 frames, instrumental 125. Other jobs ainda estavam em andamento na captura; aguardar estado terminal.
- Código confirma que o primeiro segmento procura todo o playback por padrão (MinimumPlaybackStartSeconds default 0), enquanto o segundo usa previousPlaybackEnd; assim o teste sintético podia escolher candidatos parecidos fora da posição correspondente pretendida.
- Novo fixture blob preparado `e783c6fd0a252f99c443ef4b0d9fce2cc601bef6`: o positivo agora define MinimumPlaybackStartSeconds e MaximumPlaybackStartSeconds iguais a 32s para o primeiro acorde e 48s para o segundo, alinhados à montagem known-layout do WAV. O negativo repetido continua sem bounds e ainda precisa abster.
- Essa restrição existe somente no fixture determinístico para verificar correspondência no local exato; não é descoberta automática nem teste acústico real. Não reduzir thresholds.
- O agrupamento por transposição continua como hipótese; exigir suíte dedicada e avaliar impacto da margem na repetição física e transposição global antes de aceitar como solução geral. Score acústico permanece 92/100.


## Pré-registro corretivo 14.3E.2 — fixture sem transposição e âncoras estritamente ordenadas (11/12/2026)

- #3720 / run 48846681054 / SHA 59b4cde restringiu o positivo às posições 32s e 48s. O matcher então produziu similaridade 0.9999999989442084 e margem 0.6146038691475832, mas o mapper rejeitou non_monotonic_or_discontinuous_path: as seções encontradas são contíguas, fazendo o fim da primeira âncora coincidir com o início da segunda. A busca exata também não valida descoberta global sem janela.
- **Novo fixture positivo:** playback ordenado como decoy não transposto [0,1,6], alvo C [0,4,7], decoy não transposto [2,4,11], alvo D [2,5,9]. Assim, C e D ficam separados por uma seção decoy, com âncoras de playback estritamente crescentes. Remover as janelas de busca fixas e voltar a usar segmentos sem limites de playback.
- **Correção do alinhador:** remover o filtro que só agrupa candidatos com mesmo TranspositionSemitones. O teste 14.3B de variantes de rotação já exige que shifts diferentes no mesmo intervalo temporal sejam agrupados como uma ocorrência; a condição do commit #3719 contradiz esse contrato.
- Manter SameOccurrenceOverlapThreshold=0.74, MinimumSimilarity=0.70, MinimumMargin=0.02 e o controle negativo com duas ocorrências do par vocal/playback. Não relaxar thresholds.
- **Aceite:** positivo sem janela fixa produz mapa comparável e duas seções; negativo repetido abstém; teste 14.3B de rotação passa; sync Windows/Ubuntu, Worker, Playwright e depois build/FlaUI verdes. Fixtures continuam sintéticos, não evidência de canto PT-BR real; score 92/100.
- **Escopo:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção.

 
## Diagnóstico #3720 — matcher forte, mapa não monotônico (11/12/2026)

- #3720 / run 48846681054 / commit 59b4cde: Ubuntu sync falhou no teste positivo; cloud-worker SUCCESS, Windows sync/Playwright estavam ativos durante a captura. Seis testes do extrator passaram.
- Resultado da primeira seção no wrapper: Alignment ReasonCode `non_monotonic_or_discontinuous_path`; Section ReasonCode `subsequence_discovery_requires_acoustic_validation`; Similarity `0.9999999989442084`; Margin `0.6146038691475832`. Assim, o matcher agora atende similarity e margin. A falha ocorre ao montar os anchors/mapa, não no extrator nem no score do primeiro match.
- Hipótese a testar: bounds fixos do fixture para a segunda seção podem conflitar com `previousPlaybackEndSeconds` e/ou gerar ancoragem de fim/início que excede `maximumAnchorGapSeconds`. Não relaxar mapper.
- Novo blob de teste preparado `27927b5c8884a4b13d8fabb030bc05410a2eb217` acrescenta diagnóstico detalhado de cada segmento (start/index/similarity/margin/reason) e os quatro anchors (reference/playback/section) na mensagem de falha.
- Publicar em commit próprio e executar CI #3721 para obter posições exatas. Score formal 92/100; fixture sintético não mede qualidade vocal.


## Pré-registro final do gate 14.3E.2 — limites de seção sem âncora duplicada (11/12/2026)

- #3722 / run 48847282540 / SHA 2790512 adicionou diagnóstico por seção e provou que os matches agora são corretos: verse playback start=16s, index=32, similarity=0.9999999991, margin=0.15180627; chorus playback start=48s, index=96, similarity=0.9999999989, margin=0.16013529. O bloqueio é exclusivamente o mapa: segmentos vocais [0,16] e [16,32] repetem a âncora de referência 16s; PlaybackReferenceMapper exige crescimento estrito.
- **Correção planejada:** alterar somente a fixture vocal da primeira seção para [0,15], mantendo a segunda [16,32]. Com os frames inteiramente contidos, as âncoras de referência ficam 0,15,16,32; as âncoras de playback permanecem 16,32,48,64. Não modificar PlaybackReferenceMapper nem os thresholds.
- Manter playback positivo [decoy não transposto 0,1,6] → [C 0,4,7] → [decoy não transposto 2,4,11] → [D 2,5,9], busca global sem janelas fixas, NMS temporal independente do shift e controle negativo com duas ocorrências equivalentes.
- **Aceite:** map comparável com quatro âncoras estritamente crescentes, duas seções comparáveis; repetição negativa continua abstendo; testes 14.3B de rotações cromáticas passam; sync Windows/Ubuntu, Worker, Playwright, build e FlaUI verdes. Fixture sintético não comprova sincronização vocal real; score 92/100.
- **Escopo:** somente teste PCM e documentação na feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção.

 
## Registro #3722 — tempos identificados e origem da revisão concorrente (11/12/2026)

- #3722 / run 48847282540 / SHA 2790512: Ubuntu falhou no gate de comparabilidade com diagnósticos:
  - verse: PlaybackStartSeconds 16, PlaybackStartIndex 32, similarity 0.9999999990848788, margin 0.151806269779991.
  - chorus: PlaybackStartSeconds 48, PlaybackStartIndex 96, similarity 0.9999999988919829, margin 0.16013529034659757.
  - ReasonCode geral `non_monotonic_or_discontinuous_path`; anchors vazios porque Mapper.Build rejeitou a sequência.
- A consulta do HEAD da branch mostrou que ela está em `debde8057e9b9e084e8503bb2188357c3c16b23d`; o fixture atual tem segmentos [0,15] e [16,32], sem Minimum/MaximumPlaybackStartSeconds. O teste anterior preparado de bounds (32/48s) não foi a revisão executada; não confiar no blob antigo.
- O primeiro match foi encontrado em 16s, o segundo em 48s; portanto os anchors podem ter um espaço de 33s entre o fim da seção 1 (aprox 31s) e o início da seção 2 (48s), excedendo maximumAnchorGapSeconds=20. É necessário definir limites de busca positivos corretamente e conferir anchors previstos.
- Próximo passo: editar o arquivo realmente retornado de HEAD `debde805`, delimitar primeiro start no intervalo de 32s e segundo start depois do fim do primeiro dentro da sequência, e acrescentar diagnóstico de anchors para validar a continuidade. Não relaxar limite 20s nem mapper.
- Score acústico formal permanece 92/100; fixtures continuam sintéticos.

 
## Ajuste de posição do fixture — confirmação da ordem real dos blocos (11/12/2026)

- CI #3725 / run 48847723732 / SHA a31df03: primeiro segmento `best_subsequence_below_similarity_threshold` sob bounds incorretos [32,32], sem best position. O teste WAV instrumental nesta versão contém decoy 0–16s, alvo C-major 16–32s, decoy 32–48s, alvo D-minor 48–64s. Portanto o primeiro alvo correto está em 16s, não 32s.
- Novo teste blob `d90dc16e940adbffa14dfaa6bcb19d9f091fb726` corrige apenas Minimum/MaximumPlaybackStartSeconds do primeiro segmento para 16; segundo permanece 48. Thresholds inalterados. Busca positiva conhecida/limitada; negativo repetido permanece livre e deve abster.
- Esta alteração corrige incoerência do fixture (não algoritmo), precisa de CI própria.


## Pré-registro 14.3E.3 — remover busca fixa e separar âncoras vocais contíguas (11/12/2026)

- #3726 / run 48848316403 / SHA 0974304 tentou fixar o primeiro match em 16s e o segundo em 48s. Isso evita o erro de posição da tentativa anterior, mas mantém a mesma fronteira vocal 16s duplicada entre o fim de verse [0,16] e o início de chorus [16,32]. O mapper exige ReferenceSeconds estritamente crescente.
- **Correção planejada:** primeira seção vocal [0,15], segunda [16,32], sem MinimumPlaybackStartSeconds/MaximumPlaybackStartSeconds. A busca deve continuar global. Playback permanece [decoy 0,1,6] → [C 0,4,7] → [decoy 2,4,11] → [D 2,5,9]; os matches esperados observados em #3723 foram 16s e 48s.
- Remover o teste shiftVariants que concatena 12 arrays com timestamps reiniciados; reforçar a assertion de overlap para explicitar agrupamento de shifts e manter o teste transposedPlayback. A cobertura de abstenção por duplicação permanece.
- **Aceite:** quatro âncoras estritamente crescentes; mapa PCM comparável; repetição ambígua continua abstendo; testes do aligner em Windows/Ubuntu; Worker, Playwright, build e FlaUI verdes.
- **Escopo:** somente testes e docs na feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção. Fixtures sintéticos não provam canto PT-BR; score 92/100.


## Fechamento 14.3E.1–14.3E.3 e pré-registro 14.3E.4 — calibração da taxa efetiva do FFT (11/12/2026)

- **CI #3727:** run 48848624811, SHA f509908b95f4285d35ce0f96315bde5618628528, COMPLETED / SUCCESS, 6/6 jobs: Sync Ubuntu, Sync Windows, Cloud Worker, Playwright, Windows build e FlaUI Equipe. Artefatos publicados: Windows x64 16556803291; portable 16556843259; installer 16556493791.
- **Lotes cobertos pela suíte verde:** PCM WAV → chroma → alinhamento por seções; hashes distintos; mapa com quatro âncoras monotônicas; abstenção em duas ocorrências equivalentes; falha fechada para arquivo ausente/segmento inválido; rotação cromática; 14.3A/B/C/D; 14F-C1/C2/C3. Tudo sintético/contrato, não valida canto humano nem altera score 92/100.
- **Auditoria 14.3E.4:** PcmWaveChromaFeatureExtractor reduz cada janela para até 4096 amostras por indexação espaçada, mas calcula frequência e Nyquist usando o sampleRate original. A taxa efetiva dos dados FFT é sampleRate * bins / windowSamples. A discrepância depende de sample rate e WindowSeconds; o teste atual cobre apenas 16 kHz/1s e não protege 44,1/48 kHz nem a janela padrão de 2s.
- **Intenção:** usar a taxa efetiva do sinal decimado para frequency-bin e Nyquist, preservando a classe cromática independente do sample rate e da duração da janela.
- **Arquivos planejados:** src/Lyravoxen.Desktop/Services/PcmWaveChromaFeatureExtractor.cs e tests/PlaybackReferenceMapper.Tests/PcmWaveChromaFeatureExtractorTests.cs; adicionar matriz C4/A4 para 16 kHz, 44,1 kHz e 48 kHz com janelas 1s e 2s. Manter hash, timestamps, cancelamento, limites de memória, silêncio e opções existentes.
- **Critério:** classes de pitch esperadas idênticas entre sample rates e janelas; testes Windows/Ubuntu e CI completa 6/6. Não alterar thresholds de alinhamento nem promover saída para projeção.
- **Limite explicitado:** este lote corrige a escala de frequência após decimação. Filtragem anti-alias antes da decimação será auditada separadamente; não declarar o extrator plenamente calibrado até validar esse risco também.
- **Proteções:** somente feature/ai-sync-equipe-right; sem main, merge, Principal/Original, Android/APK/DeX, UI, player, cues, scheduler ou projeção. Sem corpus autorizado real; score formal 92/100.
