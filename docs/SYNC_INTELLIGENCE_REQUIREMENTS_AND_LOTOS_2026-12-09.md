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


## Retomada — paridade Controle Remoto / Ajuda e novos lotes 10A/10B (09/12/2026)
- **Lote 10A — Remote Control Sync Parity**: branch feature/ai-sync-batch-10a; commit inicial 02cbe49a24beae8e0f0af4a534317a20bffc034b, depois atualização do handler remoto 62f91db011a5410e5996a497f66296d0429e055a e interface/status mobile 2333293c87369ddd738accb8ac48aae9eea58e1d + d44615e3889f8cb8b9c04e90b08cd6ad4c2d79ad. Inclui contrato RemoteAiSyncStatusSnapshot, gate de consistência e teste; comando syncstatus; método PublishRemoteAiSyncStatus para o orquestrador publicar snapshot; aba móvel rotulada Sincronização, substituindo o antigo atalho que abria IA geral. **Limite atual:** ainda falta conectar o produtor real do motor ao método de publicação e validar execução em aparelho móvel. O painel deve exibir “aguardando” até receber estado real.
- **Lote 10B — Help & Remote Tutorial Coverage**: branch feature/ai-sync-batch-10b; commits 9e3ea2603f547a0afb81bbe2c9a5e1ddfff03bd5 e 94d8d00ae654485d84f0bd66b414eaefd2ff9d5f. Atualiza MainWindow.Help.cs para separar IA geral e IA musical, adiciona docs/REMOTE_CONTROL_TUTORIAL_2026-12-09.md e tests/remote_sync_help_coverage.py.
- Regra permanente: cada alteração de desktop com equivalente remoto deve incluir a paridade remota no mesmo lote ou dependência explicitamente aberta; Ajuda e tutorial precisam ser atualizados em todo lote funcional.
- O usuário relata três tentativas anteriores sem funcionamento, mas **não testou o controle remoto**; o primeiro teste real no celular continua pendente. Não contar essas tentativas como teste remoto.
- Snapshot de CI ao abrir esta retomada: #3194 e #3195 terminaram FAILURE por CS2001, referência ausente a ArrangementSubsequenceMatcher.cs no csproj. #3193 ainda estava em execução. #3198/#3199/#3200 estavam em execução. Corrigir dependência compartilhada antes de declarar os lotes concluídos.
- Nenhum CI ou build Windows equivale ao teste de aceite real no celular.


## CI ledger adicional — dependências de teste compartilhadas e Lotes 10A/10B (09/12/2026)
- #3193 / 48230401834 — Lote 04.2, commit de correção 362ebc59: COMPLETED / SUCCESS. Confirma o teste sintético de subsequência corrigido; não comprova alinhamento acústico em gravação real.
- #3194 / 48230405389 — Lote 05: FAILURE CS2001 porque o projeto referenciava ArrangementSubsequenceMatcher.cs ausente naquela branch.
- #3195 / 48230412439 — Lote 06A: FAILURE CS2001 pela mesma dependência compartilhada ausente, além dos arquivos do próprio gate de benchmark não presentes no snapshot daquela execução.
- #3198 / 48230628338, #3199 / 48230635146 e #3200 / 48230642036: FAILURE CS2001 por arquivos compartilhados ausentes (ArrangementSubsequenceMatcher e/ou SingingAlignerBenchmarkGate e seus testes). Correções aplicadas adicionando as dependências aos branches antes de novos runs.
- Correções atuais com CI em andamento: #3201 (05, commit fcbb91cf), #3202 (06A, commit be028853), #3206 (07B, commit b5aec9f0), #3207 (09A, commit cd73208e), #3208 (09B, commit 4d4e3ad3). #3203–#3205 foram canceladas pela política cancel-in-progress após novos pushes; não contam como sucesso.
- Lote 10A: branch feature/ai-sync-batch-10a; commits 02cbe49a, 62f91db0, 2333293c, d44615e3 e ajuste de workflow 464e4528. Status remoto implementado como contrato/ponte: snapshot validado, comando syncstatus, painel mobile Sincronização. Ainda falta o orquestrador real chamar PublishRemoteAiSyncStatus; painel fica em “aguardando” até conexão real. Não marcar como integração completa.
- Lote 10B: branch feature/ai-sync-batch-10b; commits 9e3ea260, 94d8d00a, 914af22d, d5382437, c3e00b91 e workflow 80f77946. Atualiza Ajuda/tutorial, copia painel remoto e contrato do 10A para validação conjunta, corrige o verificador antigo que esperava o atalho IA geral e adiciona o gate tests/remote_sync_help_coverage.py à CI.
- Novas execuções: #3209 / 48231976974 para 10A e #3210 / 48231983978 para 10B. Ambas estavam IN PROGRESS/QUEUED no snapshot; aguardar resultado terminal.
- Não há teste remoto do usuário. O primeiro teste real no celular permanece pendente e é obrigatório antes de declarar a função pronta para uso.


## Checkpoint CI e handoff para próxima conversa — 09/12/2026
#3201 lote 05 SUCCESS; #3202 lote 06A SUCCESS. #3209 lote 10A FAILURE e #3210 lote 10B FAILURE devido a expectativa obsoleta em tests/ai_layout_parity.py (exige act('aiopen') no controle remoto). Os testes específicos remote_sync_help_coverage.py e help_coverage.py passaram em #3210. #3208 lote 09B FAILURE NETSDK1022 por Compile duplicado SingingAlignerBenchmarkGateTests.cs. #3206/#3207 ainda não tinham estado terminal confirmado; #3207 reportava falha em Test cue timeline no job build. #3203–#3205 cancelados.

Correções seguintes: verificar estado terminal 3206/3207; atualizar teste legado para nova aba Sincronização sem restaurar atalho de IA geral; remover Compile duplicado; reexecutar 10A/10B/09B; depois ligar o produtor real do orquestrador ao PublishRemoteAiSyncStatus. Não declarar painel remoto funcional enquanto só houver contrato/ponte sem produtor real.

A próxima sessão deve retomar sem reiniciar, consultando os runs e arquivos desta branch. Lotes seguintes: 06B referência vocal→instrumental; 07B scheduler incremental; 08A Ao Vivo; 08B Próxima/Pedidos; 08C IA geral separada; 09A corpus PT-BR gospel; 09B hardware i5/Xeon; 09C teste palco; 11A integração real do status remoto; 11B sessão/revisão/cancelamento; 11C tutorial estados/recuperação; 11D matriz de paridade. Em cada lote, atualizar Windows/controle remoto/Ajuda conforme aplicável, registrar testes e não usar CI como prova acústica.

O usuário nunca testou o controle remoto: três tentativas anteriores do produto falharam antes de haver teste móvel. Sequência de aceite: Windows funcional primeiro, paridade remota em seguida, teste do usuário no celular por último. Não tocar main, não fazer merge, preservar layouts Original/Equipe, não alterar Android fora do escopo, manter score acústico 92/100 até evidência real.

### Complemento de diagnóstico terminal — #3206 e #3207 (09/12/2026)
Consulta posterior confirmou ambos como COMPLETED / FAILURE:
- #3206 / 48231767442 / 07B / SHA b5aec9f01a6dec7bbb6d54f123fb9e047b62d2c8 — erro NETSDK1022: Compile duplicado SingingAlignerBenchmarkGateTests.cs em Lyravoxen.TimelineTests.csproj.
- #3207 / 48231787808 / 09A / SHA cd73208e202e72e1db789dd29d256306930cbdd0 — mesmo erro NETSDK1022, mesmo arquivo duplicado.
- Portanto, o mesmo defeito de projeto afeta 07B, 09A e 09B (#3206, #3207, #3208). Corrigir o csproj na base compartilhada de testes e portar a correção a cada branch isolada; remover apenas o Compile explícito redundante e conferir demais itens repetidos. Não classificar esses lotes como concluídos até CI nova SUCCESS.


## 09/12/2026 — Pré-registro dos lotes 14A–14E (Equipe primeiro)

> Protocolo obrigatório: ler e cumprir [AGENTS.md](../AGENTS.md) antes de qualquer alteração.

### Evidência do checkpoint 13C
- CI #3263 / run 48235308774, SHA `0fbe6d9339e82dba6fc7d84ea3f7681a02a09220`, branch `feature/ai-sync-batch-13c-current-session-guard`: `cloud-worker-tests SUCCESS` e `build SUCCESS`.
- Artefatos Equipe publicados: Windows x64 ID 16251822332 (88,231,650 bytes); portable ID 16250619675 (88,228,929 bytes); installer ID 16252044596 (62,692,217 bytes).
- O diff do SHA corrige a declaração de `isCurrentLocalAudio` antes da guarda de sessão. A CI confirma build/testes do pipeline, não sincronização acústica.

### Baseline técnico inspecionado antes de implementar
- `MainWindow.AiPreparationIntegration.cs` publica o feed de descoberta/preparação; o próprio código declara que esse feed não mede validação acústica final e mapeia Lyrics Ready para `awaiting_validation`.
- `AiPreparationCoordinator` faz descoberta de letra/perfis e procura perfil local exato. Não é, por si, um alinhador acústico de canto.
- `AutonomousAlignmentOrchestrator` está configurado como `ShadowOnly` por padrão e só executa adapters elegíveis e confiáveis; nesta inspeção não foi localizado adapter de produção registrado. Fakes de teste não contam como engine real.
- `AutonomousAlignmentContracts.cs` já define bundle/candidato, hash de áudio/letra, identidade da gravação, idioma, duração, timeline, métricas com proveniência, calibração/holdout e gate de promoção. Isso é contrato/validação de evidência, não prova de que uma engine acústica real tenha produzido os dados.
- `SyncProfileStore` mantém perfis isolados por composição/arranjo/revisão e exige correspondência exata para reutilização. Similaridade de arranjo permanece descoberta, não identidade.
- Não foi localizado neste checkpoint um corpus de gravações autorizadas fornecido pelo usuário nem evidência de execução do alinhador em playback instrumental real.

### Escopo registrado — lotes sequenciais

**14A — Acoustic Evidence → Validation State (Equipe)**
- Objetivo: ligar somente um `AlignmentEvidenceBundle` produzido por engine real, confiável e com proveniência verificável à autoridade de validação.
- Gates: identidade exata do áudio-fonte e letra/revisão; hash SHA-256; idioma; duração; origem vocal; cobertura; timeline válida; métricas acústica/temporal/estrutural calibradas; atestado confiável e holdout pré-registrado.
- Resultado sem gates: `awaiting_validation` ou `needs_review`; nunca `ready`, nunca projeção.
- Não criar adapter fake, resultado sintético ou status de progresso artificial.

**14B — Vocal Reference → Instrumental Playback Transfer (Equipe)**
- Objetivo: mapear ocorrências/segmentos da referência vocal para o playback instrumental por subsequência e eventos musicais; recalibrar início/fim no relógio do playback.
- Preservar refrões repetidos, ordem, seção, camada vocal, intro/interlúdio/outro e diferenças de duração.
- Proibir copiar timestamps crus entre gravações. Sem correspondência inequívoca ou confiança calibrada, abster-se e pedir revisão.

**14C — Layout/Theme Regression (Equipe, depois portagem seletiva)**
- Testar Principal/Equipe e Dark/Light sem alterar geometria, posição de navegação, dimensões, logo, abas ou identidade azul/ciano.
- Primeiro validar Equipe. Só então portar seletivamente os arquivos funcionais comuns para `feature/ai-sync-original-left`, preservando XAML/layout Original e criando CI independente.

**14D — Hardware/Runtime Compatibility**
- Validar perfis reais de CPU/arquitetura/RAM/armazenamento, incluindo Intel i5 e Xeon quando disponíveis, x86/x64/ARM conforme suportado e fallback sem AVX/AVX2.
- Sem exigir instruções indisponíveis; medir CPU/RAM/tempo e garantir que o player não seja bloqueado.
- Não declarar matriz real concluída apenas com detecção de capabilities ou fixtures.

**14E — Authorized Recording Acceptance**
- Executar alinhamento e transferência em gravações PT-BR gospel autorizadas, com playback instrumental e referência vocal correspondente; anotações independentes e adjudicação.
- Medir cobertura, erro temporal, mediana, P95, máximo, drift, cedo/tarde, cues perdidos/duplicados e acerto de ocorrências/refrões.
- Registrar hashes, proveniência/licença, equipamento, versão de engine/modelo, parâmetros e resultados. Sem áudio autorizado acessível, registrar bloqueio e não simular aprovação.

### Proteções e ordem
- Trabalhar exclusivamente na branch Equipe informada até validar o lote 14E; depois portagem seletiva para `feature/ai-sync-original-left`.
- Não alterar `main`, não fazer merge, não alterar Android, não mexer nos layouts/XAML, player, projeção ativa, sync manual ou fallback sem escopo estrito e necessidade demonstrada.
- Cada lote: pré-registro, diff mínimo, testes apropriados, leitura dos logs, CI terminal no SHA exato e atualização de retomada/memória. CI SUCCESS não é aceite acústico.
- Não declarar porcentagem. Manter a referência histórica 92/100 apenas como score legado não revalidado; não apresentar como medição atual.
- Dependência externa explícita: o usuário precisa disponibilizar/autorizar gravações de teste para 14E; nenhuma fonte de áudio/licença será presumida.

### Situação no início do ciclo
- 14A–14E: pré-registrados; nenhum deles declarado implementado/concluído por este registro.
- Próxima ação: localizar e integrar o produtor de alinhamento acústico real já disponível no repositório/runtime. Se não existir, registrar a ausência como bloqueio técnico e não preencher a lacuna com adapter simulado.


## 09/12/2026 — Auditoria do produtor real 14A–14E
- Relatório: `docs/SYNC_BATCH_14A_PRODUCER_AUDIT_2026-12-09.md`.
- CI #3263 logs foram lidos. Cloud e Windows SUCCESS; testes D1 usam WAV/stems sintéticos; N7 usa adapters de teste e permanece shadow-only; N6 usa provider falso e o log explicitamente diz que isso não comprova sincronismo real. N8.4a mantém concordância lexical separada de evidência acústica.
- Avisos não bloqueantes da CI: CS8604 em LyricEngineShadowComparisonService.cs:62; CA2014 em WaveAudioMetadataReader.cs:49,62; depreciações Node/punycode; aviso Inno x64. Nenhum erro fatal no run.
- WhisperX é invocado pelo caminho SaveAiSyncDraftProfileAsync com targetVideo.LocalPath e letra; saída lexical/timeline entra em NeedsReview. Não é a referência vocal separada para playback instrumental.
- mVocalToolkit client e parser existem, mas parser é review-only; não foi encontrada chamada no fluxo auditado de SaveAiSyncDraftProfileAsync nem ligação ao orquestrador/status.
- AutonomousAlignmentOrchestrator default ShadowOnly=true; não foi localizado adapter de produção registrado na integração inspecionada. VocalStemManifestValidator valida arquivos existentes, não executa separação. VocalAlignmentComparisonService compara timelines já geradas, não as cria nem transfere timestamps.
- Decisão: 14A BLOQUEADO para promoção produtiva até existir adapter real + trust provider + evidência calibrada; 14B BLOQUEADO até existir mapa vocal→instrumental; 14C pendente de captura visual; 14D parcial (capability detection sem matriz física); 14E aguarda corpus autorizado e anotações.
- Nenhuma engine, layout, player, projeção, sync manual/fallback, Android ou main foi alterado. Nenhum lote 14 foi declarado concluído.


## Pré-registro 14A.1 — integridade do manifesto WhisperX (09/12/2026)

**Intenção:** tornar verificáveis os hashes do worker local e do diretório de pesos antes de criar qualquer adapter de produção. Este sublote não promove sincronização, não cria trust provider de benchmark e não altera a rota WhisperX existente.

**Baseline que deve permanecer:** preparação WhisperX opcional/offline; worker local recebe áudio + letra; perfil gerado continua NeedsReview; player, sincronismo manual, projeção e fallback permanecem inalterados. Manifestos antigos podem continuar sendo lidos pela rota experimental atual, mas não podem obter a nova atestação sem hashes completos.

**Arquivos planejados:**
- `tools/whisperx-aligner/verify_model.py`: incluir hash SHA-256 do script de worker no manifesto de verificação.
- `tools/whisperx-aligner/prepare_whisperx_pt.ps1`: passar caminho do `align.py` para a verificação offline.
- `src/Lyravoxen.Desktop/Services/WhisperXRuntimeAttestationValidator.cs` (novo): validar hash agregado, quantidade/bytes de pesos, hash do worker, modelo/idioma/device/offline e caminho exato.
- `tests/Lyravoxen.OfflineTests/Lyravoxen.OfflineTests.csproj` e `Program.cs`: teste de integridade com diretório/script temporários e rejeição após alteração de arquivo.

**Fora do escopo:** `MainWindow.xaml*`, `MainWindow.AiSyncProfiles.cs`, `MVocalToolkitClient`, player, Holyrics, remoto, layouts, controles, SyncProfileStore, cues, motor ativo, `main`, Android e branch Principal.

**Compatibilidade:** método novo e opt-in; não endurecer o leitor de manifesto legado nesta subetapa, não invalidar configuração atual e não substituir WhisperX. A nova atestação só será aceita para manifesto produzido com hashes; ausência/hash divergente => não atestado.

**Aceite:** teste de hash válido passa; alteração de peso/script, contagem/bytes divergentes, modelo/idioma/device/offline incorretos ou hash ausente falham fechados; build Windows e testes offline/linha do tempo passam; diff confirma zero mudança em layouts/fluxos atuais. Mesmo com CI verde, não declarar alinhamento acústico validado. 14A segue incompleto até adapter real, trust provider independente e benchmark calibrado.


## 09/12/2026 — Fechamento CI #3265 / sublote 14A.1

- Branch Equipe: `feature/ai-sync-batch-13c-current-session-guard`.
- Commit funcional: `647cbb0e163e8be586416bfdf8908f587d4ef4fd` — `fix(sync): harden WhisperX manifest fingerprint edge cases`.
- CI #3265 / run 48239365412: COMPLETED / SUCCESS; `cloud-worker-tests` SUCCESS; `build` SUCCESS. CI #3264 / run 48238595967 também SUCCESS.
- Artefatos #3265 publicados e verificados: Windows x64 ID 16254092009, 88,235,500 bytes, SHA-256 `c73acadfeb75a9118e74fd2da8ee23fa8550f739c42e2fa71ada2dc4cf40c6a7`; Portable ID 16253907298, 88,233,452 bytes, SHA-256 `9f60950bfe893258261b8667632a314106dd634f1120f4de1692cb1a420d08f1`; Installer ID 16254107127, 62,706,073 bytes, SHA-256 `0774afdb181899b1218fd1082cab888e23c5514d85e2e23b09b126b8e7e72346`.
- 14A.1 implementado: `WhisperXRuntimeAttestationValidator` valida modelo/idioma/device/offline, caminho exato, SHA-256 agregado dos pesos, quantidade/bytes, SHA-256 do `align.py`; rejeita pesos/worker alterados e diretório vazio. `verify_model.py` grava o hash do worker e o script PowerShell passa `--worker-script` no OfflineVerify. Testes C# e Python passam.
- 14A.1 é integridade local do payload, NÃO assinatura independente, NÃO trust provider de produção, NÃO calibração e NÃO prova de sincronização acústica. O parser/alinhador real ainda não está ligado à autoridade de validação/projeção.
- CI logs mantêm N6 bloqueado sem trust provider configurado; o teste com provider falso explicitamente não comprova sincronismo real. D1 usa WAV/stems sintéticos. N7 usa adapters de teste e permanece shadow-only. Nenhum áudio PT-BR autorizado foi alinhado nesta CI.
- Avisos não bloqueantes: CS8604 em `LyricEngineShadowComparisonService.cs:62` e `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1191,1521,1536,1544,1804,1839`; CS8629 em `MainWindow.LyricsEditor.cs:988`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2977,3274,4708`; CS8604 em `MainWindow.Requests.cs:387`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Não foram corrigidos por estarem fora do escopo desta subetapa.
- O diff funcional da subetapa toca somente validator WhisperX, scripts/manifesto e testes; nenhum XAML/layout, player, projeção, sync manual, fallback, Android ou main foi alterado.
- Reclamações e aceite foram relidos em `docs/USER_ACCEPTANCE_FAILURE_REGISTER_2026-12-09.md` e issue #159. Os três ciclos anteriores de "pronto para teste real" não são aceites como validação. Commit de UI `8487aab` é ancestral do checkpoint #3263; não reiniciar nem descartar o trabalho visual anterior.
- Próxima ação: 14A.2 — implementar trust provider independente com licença/hash/revisão de código e pesos e benchmark/holdout calibrado; somente então registrar adapter de produção. 14B precisa extrator musical de alta resolução e mapa temporal de subsequência vocal→instrumental. 14C requer captura visual/manual; 14D matriz física; 14E aguarda gravações autorizadas e anotações independentes.
- Não declarar percentual. Score histórico 92/100 continua legado não revalidado. Não usar CI/build como aceite musical.


## 09/12/2026 — Fechamento da portagem Principal 14A.1 / CI #3266

- Branch `feature/ai-sync-original-left`; commit funcional `26c5f40486eb90251022345221b7ee42c88cd635`; CI #3266 / run 48240268699 COMPLETED / SUCCESS (cloud-worker-tests SUCCESS; Windows build SUCCESS).
- Artefatos Principal publicados e verificados: Windows x64 ID 16254103122, 88,188,542 bytes, SHA-256 `4937688547c57d95f8cfda642c5b8072556671f73b67dff3be9ccd07015094cd`; portable ID 16254113202, 88,186,433 bytes, SHA-256 `d660341837bbfa987d45f6c7541bdf0b00b00ff87c8be557e32d7518b60efb22`; installer ID 16254547587, 62,670,844 bytes, SHA-256 `9bff42df852f584d921c772477c6023ec9af27ff295149c6dd38fc5efff020f0`.
- Portagem seletiva 14A.1 Equipe→Principal validada. Diff do commit de código contém somente: novo `WhisperXRuntimeAttestationValidator.cs`, inclusão no csproj de testes, testes C#/Python e atualização de `verify_model.py`/PowerShell. Nenhum XAML/layout/asset visual foi alterado; Principal permanece à esquerda.
- Logs Windows e Cloud confirmam os quatro testes 14A.1: manifesto válido, pesos alterados, worker alterado e diretório vazio. Os testes não executam alinhamento de áudio cantado.
- Avisos não bloqueantes: CS8604 em `ProjectionWindow.xaml.cs:113,120,146`; CS8602 em `MainWindow.AiSyncProfiles.cs:154` e `MainWindow.xaml.cs:1186,1516,1531,1539,1798,1833`; CS4014 em `MainWindow.HolyricsWordSlides.cs:90,125` e `MainWindow.xaml.cs:2965,3262,4701`; CS8629 em `MainWindow.LyricsEditor.cs:985`; CS8604 em `LyricEngineShadowComparisonService.cs:72`; CA2014 em `WaveAudioMetadataReader.cs:49,62`; Node punycode/url.parse e Node 20 deprecation; Inno Architecture `x64` deprecation. Nenhum erro fatal.
- N7 permanece shadow-only com adapters de teste; D1 usa WAV/stems sintéticos; N6 continua bloqueando promoção sem trust provider confiável. A CI não contém gravação PT-BR autorizada nem comparação vocal→instrumental real.
- A aceitação real anterior continua pendente (issue #159 e failure register). Não considerar o sucesso de build como resolução das três tentativas frustradas. Nenhuma porcentagem declarada.
- Próxima ação técnica: 14A.2 — trust provider independente, licença/proveniência e benchmark/holdout; depois adapter acústico real. 14B — mapa de subsequência de alta resolução vocal→instrumental. 14C — inspeção visual/manual Principal/Equipe. 14D — matriz física. 14E — gravações autorizadas e anotações independentes.


## 09/12/2026 — Portagem seletiva 14G.2 para Principal/Equipe (em validação)
- Pedido do usuário: retomar após CI #3319 verde e enviar o maior número seguro de lotes nesta rodada.
- Base de referência do lote: branch de implementação `feature/ai-sync-batch-13c-current-session-guard`, commit de código `3168013d9f5462a2e7192e46cc6f5878c75a2b4b`, CI #3319 / run `48356894551` SUCCESS. Progresso validado: contrato remoto aceita candidato de revisão humana com `CanProject=false`; o JSON legado permanece compatível; mobile testa apresentação e bloqueio de projeção.
- Portagem seletiva em andamento nesta branch Principal: `feature/ai-sync-original-left`. Não alterar `main`, não mesclar branches e não substituir XAML/layout.
- Arquivos adicionados/alterados: `RemoteAiSyncStatusContract.cs`, `RemoteAiSyncStatusContractTests.cs`, `tests/Lyravoxen.TimelineTests/Program.cs`, `tests/Lyravoxen.TimelineTests.csproj`, `MainWindow.Remote.cs`, `Services/RemoteControlServer.cs`, `tests/js/phone.test.mjs`, `tests/ai_layout_parity.py`.
- Commits de portagem já enviados (sequência da branch): `9bf4f1e8476c71980dacf0f3eab9538c4ae541a6`, `53e11e4a13f8e93b30bb412adb61372f7b8246a6`, `ccac7407e8d2e12bd8f2be58bc22170c5d3606bb`, `bd23ebe26a24535747297aab576181803d5d6511`, `f0b5bd72a0676cf871447e0358cd5b35cbf84a1c`, `ed8d07671c2f26a47d450dcc1b56b80c8c847d34`, `61f55643e7471853e2a5afd1c86522d8bb4e7a05`, `7562331b54cdedb883f088bd4c4c676f897255db`, `c7690fb9de7f0b5311958b4d7f41ea025aabea5d`, `638eb9937a7b7c3dc032878188befc2eee45a4dc`, `d6bcf7d29c617b74e5f8e76038c81f143bdbd4dc`.
- CI #3334 / run `48360591941` falhou no guard `tests/ai_layout_parity.py`, porque ainda exigia o antigo `act('aiopen')` na área IA remota, embora a etapa esteja migrando para `syncstatus`; build Windows foi skipped. CI #3336 / run `48360906353` foi cancelada por commit posterior, não contar como validação.
- Correção da assertion foi enviada e a resposta do comando `syncstatus` foi conectada ao renderer do celular. CI #3338 / run `48360965464` começou antes da última correção de renderer; CI #3340 / run `48361083591` é o gate do SHA `d6bcf7d29c617b74e5f8e76038c81f143bdbd4dc`, status inicial pending. Não declarar aprovação até concluir cloud + build e conferir artefatos Principal.
- Portagem irmã Equipe em `feature/ai-sync-equipe-right`, com arquivos funcionalmente equivalentes adaptados sem copiar XAML: commits `8b3f826eca490c46d5a8309563142fb48d86dce2`, `820e590f119c44362d7b7a9862a40b56388384f6`, `4e65084411a6f5ee9a40d3e6b36bcf7e2cc3d9e9`, `1201bc451bd11891ddd12eface66358f6d9c5332`, `aca8ac3fe0e6516be495f42b80b19b586a63b4d6`, `b78776153e74883db0ac5cc0d080c28660a65dec`, `5d7bd2ca9e4a2626c8a099c536b28b431b9badde`, `0b41b5f30d9160321dcd6fa1ba1d72ad5f100059`, `511f46885f47027fabb70c7e228e7404995a6cd2`, `7e26c16f06f7bfff70fa151b0e7a47fd4c340f0c`, `8929120a6908a5f76a5858b96f4235065d6e54a8`.
- CI #3335 / run `48360606839` falhou na mesma assertion obsoleta; build skipped. CI #3337 / run `48360915481` foi cancelada por novo commit. CI #3339 / run `48360976419` começou antes da última correção de renderer; aguardar o gate final disparado pelo SHA `8929120a6908a5f76a5858b96f4235065d6e54a8` e verificar a CI mais recente antes de declarar estado.
- Falhas intermediárias foram analisadas por logs reais; os testes anteriores ao guard passaram. Não contar runs canceladas ou falhas como sucesso. O excesso de commits sequenciais gerou execuções canceladas pela configuração `cancel-in-progress: true`; evitar repetir isso: agrupar qualquer correção restante em um único commit por branch e aguardar os gates finais.
- A integração 14G.3 segue bloqueada: o workspace contém alinhamentos reais mVocalToolkit/Turbo-Lyrics, porém não há produtor que instancie/atualize `AiSyncIncrementalSessionContract.Session` nem conexão real com `VocalPlaybackWordOnsetMapper`. Não inventar SessionId/PlaybackId, não tratar alinhamento vocal como alinhamento do playback instrumental, não liberar cues/projeção. Próxima etapa possível: projetar a ligação a partir de dados reais disponíveis, mantendo `CanProject=false`, somente quando fonte de áudio instrumental e identidade exata forem comprovadas.
- Proteções: preservar as engines, fallback/offline, sincronismo manual, player, cues, scheduler, projeção/Holyrics, geometria dos layouts Principal à esquerda e Equipe à direita. Nenhum XAML foi intencionalmente alterado nesta portagem.
- Estado no momento do registro: portagem funcional 14G.2 em CI nas duas variantes; aprovação final e quatro artefatos (Principal x64/portable, Equipe x64/portable) pendentes.

 
## Rodada 10/12/2026 — N9.3a / retomada após #3477
- Entrada #3477 / run 48487725881 / eacc6f3 corrige apenas fixture Vagalume e não prova sincronismo acústico.
- HEADs consultados: Equipe 71e19a66b6e1df79f8ed80b055e8d445b6b2073c (#3347 SUCCESS); Principal 7fbce85b3cf1eb247fdcd9a976153d53fb733211 (#3346 SUCCESS).
- N9.3a foi implementado primeiro na Equipe no commit f99e166c2ba735727ad4cd157c85622a91f92870; run #3478 / 48575064593 foi disparado e estava IN_PROGRESS na última consulta.
- Esta portagem seletiva acrescenta os mesmos casos de regression ao teste isolado Principal, sem copiar XAML/layout ou alterar funcionalidades em runtime.
- Cobertura: substituição, inserção, omissão, WER/CER não-zero, P95/máximo temporal não-zero, ausência como null versus medição efetiva zero e contrato do corpus com SHA separado áudio/letra.
- Todas as entradas são sintéticas/temporárias, para testar fórmulas e validação de schema apenas. Não contam como músicas, consentimento ou evidência acústica reais.
- N8.4 continua BLOCKED: requirements-bootstrap.txt fixa somente qwen-asr==0.0.6; lock transitivo com hashes de wheels e cadeia de confiança do manifesto não foram fornecidos/confirmados. Não inventar hashes.
- Qwen3-ASR segue não confiável/shadow-only; smoke Windows CPU com canto PT-BR autorizado permanece pendente.
- Score acústico 92/100, sem alteração. Não alterar main, Android/APK, XAML, layout, player, timeline/cues ativas, projeção, sync manual ou fallback.


## Portagem seletiva N8.5 — rodada 10/12/2026
- Espelhado para Principal o harness de processo controlado da Equipe, com API pública Qwen3AsrWorkerClient e EngineExecutorContract respeitadas.
- Testes de JSON malformado, exit code de falha, timeout, cancelamento, digest inválido e worker ausente. Harness não instala/carrega Qwen, não faz inferência cantada e não conta como teste acústico.
- Portagem aguarda CI própria; usar logs e resultado terminal. A Equipe ainda está validando o commit e9ceefe (#3482).


## Correção portagem N8.5 na Principal após Actions #3483 (10/12/2026)
- O log de #3483 mostrou que EngineExecutorContract retorna Succeeded=false para worker com saída JSON malformada (process exit != 0), conforme contrato fail-closed. O teste tinha a expectativa invertida ao exigir Succeeded=true antes de parse.
- Corrigido: primeiro confirmar abstenção do executor em saída malformada/exit code; em separado invocar Qwen3AsrWorkerClient.ParseOutput com JSON malformado e confirmar InvalidDataException.
- Mantidos os testes de código de saída, timeout, cancelamento, digest inválido e worker ausente. Nenhum relaxamento do gate de integridade.
- Run #3483 FAILURE foi causado exclusivamente por essa asserção do teste em OfflineTests; os demais testes executados antes da asserção passaram. Nova execução é necessária para validar a correção e o restante da build.


## Correção adicional Principal após #3484 (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. A execução ainda falhou na checagem de ExitCode num worker fixture executado via `dotnet` host; a asserção do número exato não é estável nesse bootstrap.
- Ajustada a expectativa para o contrato observável: um worker com status failed precisa retornar `Succeeded=false`, sem exigir que o launcher reflita exatamente o código 2 quando há host intermediário.
- Permanecem testes explícitos para timeout/cancelamento e pré-validação de digest/caminho; não relaxa sucesso nem integridade.
- Run #3484 não validou o harness completo; nova CI necessária.


## Correção adicional Principal após #3484 — diagnóstico consolidado (10/12/2026)
- A primeira checagem de JSON malformado passou após correção. O teste seguinte não preservou exit code esperado do worker fixture via `dotnet` host; ajustada a asserção para `Succeeded=false` sem exigir o inteiro 2.
- Run #3485 falhou antes de executar os testes por texto Markdown anexado indevidamente no fim de `Program.cs`, causando CS8803/CS1024/CS1056. A correção atual remove apenas esse texto intruso do fonte; a explicação permanece somente nestes registros.
- Todos os testes anteriores no log #3485, incluindo N9.3a, passaram; porém o harness N8.5 completo não foi executado nesse run.
- Próxima CI deve confirmar a compilação e então todos os casos de timeout/cancelamento/preflight.


## Checkpoint da rodada — Principal (10/12/2026)
- N9.3a validado em #3479 / 48575250966, commit f84f3daf05f56e5613a1ab357341529f0b83704a, COMPLETED/SUCCESS, três artefatos Windows publicados e verificados.
- Portagem N8.5 harness em andamento: commits 5035a2a (primeira portagem), 80220df (corrige abstenção JSON), 6fcc6fc (não acopla teste ao exit code específico) e 45d89c0 (remove comentário Markdown acidental do Program.cs).
- #3483 falhou pela asserção de saída malformada; #3484 falhou por exigir exit code 2; #3485 falhou por comentário Markdown anexado no fonte C#. Não contar nenhuma como verde.
- #3486 (commit 45d89c0) estava em andamento na última consulta; suíte OfflineTests, N9.3a, checks C#, paridade AI, assets, WhisperX/Qwen guards, Cloudflare Worker e formulário público passaram; teste da página remota móvel estava em execução. Build Windows ainda não iniciou.
- Depois de #3486 terminal: revisar qualquer falha real; se Cloud Worker SUCCESS, aguardar build Windows, Test cue timeline e três artifacts. Não lançar commit de código na branch enquanto Actions estiver ativo por causa de cancel-in-progress.
- N8.5 harness é teste de processo/JSON/timeout/cancelamento, não inferência Qwen nem sincronismo cantado real. N8.4/N10/N8.6/N8.7 continuam bloqueados conforme os gates do projeto. Score acústico 92/100.
- Restrições: sem main/merge/Android/APK, sem alterações de XAML/layout, player, timeline/cues em runtime, projeção ou sync manual/fallback.


## Fechamento final da rodada — 10/12/2026
- Principal N8.5: commit `6fcc6fcac88c36259a775bcc0ad2cb6d0293e340` mais limpeza `45d89c01b3201e7c893e6c35ca74910897166671`; run #3486 / `48578388443` **COMPLETED / SUCCESS** nos jobs Cloud Worker e Windows. OfflineTests completa, C# static checks, paridade, assets, Qwen guards, cue timeline, instalador e verificação dos 3 artifacts passaram.
- Artefatos Principal: Windows x64 ID `16421985267`, 88,192,078 bytes, SHA-256 `3d81b3378a0c24c01348ce0a9c68d323acf8979c6bd8528417f82fac23ac6145`; portable ID `16419219299`, 88,189,843 bytes, SHA-256 `71a338c7f9c94ab2867b95f83c35e27431cf61ad928608ed526b5c3b4344d5e4`; installer ID `16420388951`, 62,675,800 bytes, SHA-256 `91c819004f17f5f44673f9b2d8f4029bae7f35ec45f6b09740efdea1a5c690e7`.
- N9.3a: Principal run #3479 / `48575250966` COMPLETED/SUCCESS; Equipe #3482 / `48576546399` COMPLETED/SUCCESS.
- N8.5 harness de processo/JSON, timeout, cancelamento, digest/caminho: Principal #3486 COMPLETED/SUCCESS; Equipe #3482 COMPLETED/SUCCESS. Não é inferência real Qwen3-ASR nem prova de sincronismo cantado.
- N8.4 segue BLOCKED por lock Python transitivo/hashes/trust manifest; N10 por corpus PT-BR cantado autorizado e avaliador independente; N8.6/N8.7 por licença dos pesos de separação vocal.
- Falhas intermediárias registradas: #3483/#3484/#3485 foram diagnosticadas e corrigidas antes de #3486 verde.
- Score acústico permanece 92/100. Fixtures sintéticas, CI e compilação não comprovam qualidade musical. Pendente teste real com playback instrumental, corpus autorizado, Intel i5/Xeon e aceitação Holyrics.
- Restrições preservadas: sem `main`, merge, Android/APK, XAML/UI/layout, player, timeline/cues de runtime, projeção, sincronismo manual ou fallback.
- Próxima etapa: retomar lotes 04.1b/04.2 na Equipe: negativos difíceis, ranking top-1/top-2, margem/abstenção e mapeamento referência vocal → instrumental; manter diagnóstico/preview sem liberar projeção até os gates reais.


## Portagem seletiva 04.1b/04.2 — Principal (10/12/2026)
- A Equipe validou a suíte 04.1b/04.2 na CI #3487 / run `48581003648`, COMPLETED/SUCCESS nos jobs Cloud Worker e Windows build, incluindo Test cue timeline e os três artifacts.
- Portados para Principal os serviços de ranking de arranjos (chroma/DTW com transposição global, margem e abstenção) e testes de ranking: negativo difícil, transposição, empate top-1/top-2, ordenação determinística, limiar inválido e features malformadas.
- Portados também os testes diagnósticos vocal→instrumental: offset constante, drift acumulado, refrões de ocorrências distintas, camadas vocais, identidade parcial e compatibilidade legada. A comparação continua sem autorizar aplicação de cues.
- A portagem preserva o layout Principal e não altera player, scheduler, timeline ativa, projeção, sync manual/fallback ou Android/APK. A CI própria da Principal ainda precisa validar a portagem.
- Fixtures são sintéticas. Score acústico continua 92/100; não contar isso como evidência de canto PT-BR real.


## 10/12/2026 — Protocolo de execução centralizada e fila consolidada 04.3–14F

### Decisão operacional do usuário
- O desenvolvimento passa a ocorrer primeiro e de forma centralizada na branch `feature/ai-sync-original-left` (Principal).
- Executar e consolidar os lotes compatíveis na Principal: implementação, testes, correções, revisão de diff, validação automatizada e documentação.
- Somente depois do conjunto aprovado será feita portagem seletiva para `feature/ai-sync-equipe-right`, preservando o layout Equipe (controles à direita), diferenças próprias e funcionalidades específicas. A Equipe terá CI de validação final; não repetir nela o desenvolvimento já concluído na Principal.
- Não fazer merge entre branches, não alterar `main`, Android/APK/DeX, XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback sem lote e autorização específicos.
- Para economizar Actions, agrupar mudanças compatíveis em um commit por rodada/branch e evitar commits sucessivos enquanto CI estiver ativa (`cancel-in-progress`). Não sacrificar gates ou esconder falhas para reduzir tempo.

### Estado de entrada verificado
- Principal commit `171c931b43caf8e7284961254e48af379320efca`, portagem 04.1b/04.2.
- CI Principal #3488 / run `48582200280`: **COMPLETED / SUCCESS**, jobs `cloud-worker-tests` e `build` SUCCESS, atualizado em 10/12/2026. A portagem 04.1b/04.2 está validada por CI na Principal.
- Equipe mantém o commit `389bca6d59feae9bb0b17c0c99252e670e70e911` e sua CI #3487 / run `48581003648` SUCCESS; não iniciar nova alteração nela até a portagem final consolidada.
- Testes 04.1b/04.2 cobrem ranking de arranjos, empate/margem/abstenção, ordenação determinística, features malformadas e comparação diagnóstica de timelines vocal/original. Fixtures são sintéticas; não demonstram reconhecimento de arranjo real nem sincronismo acústico.
- Score de evidência acústica permanece **92/100**. CI #3488 não altera esse score.

### Fila solicitada — execução sequencial na Principal
1. **04.3 — Intro/outro variável e correspondência parcial de arranjo:** tratar introduções/finais diferentes, cortes e transições; medir cobertura de trecho comum, posição relativa e margem; rejeitar correspondências curtas/ambíguas. Não assumir que semelhança harmônica identifica composição.
2. **04.4 — Seções e ocorrências repetidas:** mapear verso/pré-refrão/refrão/ponte, distinguir refrões repetidos e repetições omitidas/adicionadas; preservar occurrence_id e layer; impedir cruzamento entre ocorrências homônimas.
3. **04.5 — Transferência temporal vocal→instrumental:** construir mapa monotônico de âncoras/eventos entre referência vocal e playback instrumental, modelar offset e drift local, estimar incerteza/cobertura e abster quando faltarem âncoras acústicas independentes. A comparação lexical de WordCue não é prova de alinhamento do instrumental; não copiar timestamps crus nem liberar cues sem áudio e anchors reais.
4. **04.6 — Consenso/divergência entre motores:** normalizar resultados por fonte/modelo/versão, comparar tokens, limites, confiança e cobertura; calibrar divergência e abstention; nunca fazer média cega de timestamps nem promover motor sem benchmark independente.
5. **14A — Trust, integridade e proveniência do alinhador:** completar atestação independente de runtime/modelos/worker, hashes, versões, licença, origem e validação fail-closed; separar trust de qualidade acústica.
6. **14B — Alinhamento acústico de referência vocal:** adapter real para áudio autorizado, onsets/durações por palavra/sílaba e métricas; manter shadow/review até benchmark.
7. **14C — Transferência de referência para playback instrumental:** mapear eventos musicais e correspondência de arranjo, quantificar erro/uncertainty/drift; não exigir vocal no playback e não inferir alinhamento por letra apenas.
8. **14D — Matriz física e desempenho:** testes em Intel i5/Xeon e perfis CPU/AVX, RAM/latência, concorrência e fallback; resultados precisam ser coletados em hardware real, não presumidos por CI hospedada.
9. **14E — Corpus PT-BR autorizado e holdout independente:** gravações com direitos/consentimento e proveniência, duas anotações independentes, adjudicação, holdout não usado no ajuste e métricas WER/CER/onset/P50/P95/máximo/drift.
10. **14F — Gate integrado de aceitação ponta a ponta (proposta operacional):** combinar 14A–14E e demonstrar pipeline completo em gravações autorizadas: identificar composição/arranjo, obter letra e referência, alinhar vocal, transferir ao instrumental, validar confiança/abstenção, produzir relatório reproduzível e testar playback/projeção/Holyrics. Exige evidência real e aprovação humana; não é considerado concluído por testes sintéticos, CI ou build.

### Regras de avanço e dependências
- Fazer o máximo de trabalho independente em uma rodada consolidada, mas manter os lotes em sequência lógica; se um gate bloquear dependentes, avançar apenas tarefas não dependentes e registrar o bloqueio com evidência.
- Antes de cada push, consultar Actions ativas na Principal; aguardar terminal para evitar cancelamento de CI. Preferir um único commit consolidado por rodada.
- Cada lote: escopo explícito → implementação mínima → testes direcionados → suíte relevante → revisão de diff → CI terminal → registro de evidência e limitações.
- Não usar mocks/fixtures como prova acústica. Resultados reais precisam registrar SHA do áudio/letra/modelo, licença/consentimento, equipamento, versão, métricas e protocolo.
- A transferência para Equipe é uma etapa final separada, seletiva, com diff revisado e CI própria; não executar em paralelo com desenvolvimento Principal.
- Se a execução desta conversa terminar, não presumir que o agente continuará trabalhando em segundo plano. A automação agendada existente é um mecanismo separado, sujeito aos horários e limites configurados; ela não equivale a uma execução contínua ininterrupta.

### Próxima ação imediata
- Iniciar 04.3–04.6 em uma rodada consolidada na Principal, depois avançar 14A–14F conforme dependências e evidências disponíveis. Primeiro revisar serviços e contratos existentes para não duplicar implementação. Portagem Equipe somente após o pacote Principal estar aprovado.


## 04.3 — matcher de subsequência de arranjo (10/12/2026)
- Implementado em Principal um matcher isolado de sequência de features chroma em janelas locais, permitindo que o candidato tenha introdução/final adicionais ou variação de extensão.
- Retorna faixa candidata, similaridade, cobertura, margem e estado Matched/Ambiguous/NoMatch/InvalidInput; valida vetores finitos, não negativos, 12 dimensões e não silenciosos; limita entradas e parâmetros; colapsa janelas sobrepostas ao avaliar hipóteses repetidas não sobrepostas.
- Casos automatizados adicionados: intro/outro diferentes, mesma passagem repetida em duas posições (abstenção), negativo difícil, silêncio e threshold inválido.
- Limite: usa features sintéticas fornecidas ao contrato; não extrai áudio, não identifica composição, não estima timestamps e não autoriza cues/projeção. Thresholds são parâmetros provisórios, não calibrados em corpus PT-BR. 04.3 permanece em validação CI até resultado terminal.


## 10/12/2026 — correção FlaUI e regra operacional Principal-first
- O usuário confirmou que, para economizar tempo e GitHub Actions, a Principal (`feature/ai-sync-original-left`) será a fonte única de implementação e validação durante o desenvolvimento dos lotes.
- Centralizar na Principal os lotes compatíveis, correções, testes e documentação, agrupando alterações em commits consolidados. Consultar Actions ativas antes de cada push e não empilhar commits enquanto CI estiver executando.
- Somente após concluir e validar o pacote integrado na Principal, criar/atualizar a Equipe (`feature/ai-sync-equipe-right`) por portagem seletiva a partir da Principal, preservando layout à direita e diferenças próprias. Executar na Equipe somente a validação final; não repetir desenvolvimento/testes intermediários já aprovados.
- Continuam proibidos: alteração de `main`, merges, Android/APK/DeX e mudanças em XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sync manual ou fallback fora dos lotes autorizados.
- Diagnóstico dos runs recentes: #3560/#3561 e os jobs FlaUI relacionados falharam por erros de compilação no harness (`CS8803`/`CS0106` após tentativa anterior e `CS1628` por captura do parâmetro `out queryError` dentro do callback de `EnumWindows`). Logs anteriores também mostraram timeout de UI Automation em enumeração global; o uso de HWND Win32 por PID foi mantido.
- Correção aplicada na Principal: commit `f93cef006e329cf88cba2daf5bbd9e6aee3724e5`, arquivo `tests/Lyravoxen.DesktopUiSmokeTests/Program.cs`. O callback agora grava exceção em variável local e atribui ao parâmetro `out` após `EnumWindows`; mantém PID, título esperado e anexo `FromHandle(hwnd)`. Esta mudança só corrige o harness de teste, não o produto nem a interface.
- Run #3562 / 48643328343: sync engine Windows/Ubuntu, Playwright, Cloud Worker e build/artifacts passaram; falha exclusiva no Desktop UI smoke test. Não contar run como verde completo.
- CI do commit `f93cef0` deverá comprovar compilação do harness e execução FlaUI. Até o resultado terminal, não declarar smoke test corrigido nem portagem 14.3D integralmente aprovada na Principal.
- A portagem de alinhamento de seções 14.3D continua diagnóstica/NeedsReview, sem criar WordCue ou autorizar projeção. Features/cromagramas sintéticos não provam sincronismo acústico real. A medição real PT-BR autorizada e holdout independente continuam pendentes.


## 12/12/2026 — correção mínima do matcher tempo-warped após CI #3866
- #3866 / run `48996155986` (commit `3f6ad8a`) falhou: Cloud Worker interrompeu em OfflineTests e Sync engine tests falharam em Windows e Ubuntu; Playwright passou. Erro fatal compartilhado: `CS0103` em `TempoWarpedChromaSubsequenceMatcher.cs:263`, variável `normalizedPlayback` não existe no escopo de `AlignForShift`.
- Revisão confirmou que `AlignForShift` recebe o array normalizado como parâmetro `playback`; corrigido o acesso ao timestamp para `playback[path[0].PlaybackIndex].TimeSeconds`. Nenhuma alteração ao algoritmo DTW, caminho, normalização, custo, score, margem, limites ou política candidate-only.
- Commit corretivo na Principal: `82d759aea22477b03cdf63ea4613ac0b7b5459a5`. Diff de uma linha confirmado por leitura pós-commit.
- CI #3867 / run `48996707557` disparada pelo push. No acompanhamento, os quatro gates (Sync Windows/Ubuntu, Cloud Worker e Playwright) estavam iniciados/em execução; não existe ainda resultado terminal nesta anotação.
- Avisos secundários observados no OfflineTests de #3866 (não são causa primária e requerem avaliação posterior): nullable `LyricEngineShadowComparisonService.cs:72`, nulabilidade em fixture, função local não usada e CA2014 em `WaveAudioMetadataReader.cs`.
- Próxima ação de CI: obter resultado terminal de #3867; se falhar, abrir os logs dos jobs e corrigir a causa real antes de adicionar outro lote. Se passar, auditar testes de limites temporal mínimo/máximo, caminhos DTW monotônicos, ocorrências repetidas/ambiguidade, warping ratio, cancelamento e orçamento máximo de custo.
- Lotes de auditoria pré-registrados, não implementados: 14M.2 (limites temporais); 14M.3 (repetição/ambiguidade); 14M.4 (compressão/expansão e monotonicidade); 14M.5 (cancelamento e custo); 14N (transferência vocal→instrumental); 14O (margem/confiança/abstenção); 14P (regressão integrada e relatório). Executar em ordem, sem duplicar código existente e mantendo dependências/gates.
- Estado científico: matcher e testes continuam candidate-only/NeedsReview. Build verde ou fixture sintética não aumenta score acústico nem prova sincronismo real. Para promoção ainda são necessários áudio PT-BR autorizado, dupla anotação independente, adjudicação, holdout independente e métricas de onset/P50/P95/máximo/drift.
- Restrições reafirmadas: apenas `feature/ai-sync-original-left` durante implementação; sem alteração de `main`, sem merge, sem Android/APK/DeX e sem alterar XAML/layout, player, scheduler, cues/timeline ativa, projeção/Holyrics, sincronismo manual ou fallback. Equipe permanece congelada até portagem seletiva final.


## 12/12/2026 — segunda correção de tipo do matcher (CI #3867)
- CI #3867 / run `48996707557` confirmou que a primeira correção de escopo foi insuficiente: `playback` em `AlignForShift` é `double[][]`, não uma coleção de `ChromaFrame`; o compilador apontou `CS1061: double[] does not contain TimeSeconds` em Windows/Ubuntu e OfflineTests.
- Correção de projeto: passar à rotina de DP dois argumentos distintos — vetores cromáticos normalizados (`double[][] playback`) usados pelo custo DTW e a sequência original de frames (`IReadOnlyList<ChromaFrame> playbackFrames`) usada exclusivamente para ler timestamps/limites temporais. A chamada foi atualizada para fornecer ambos; timestamp do início agora usa `playbackFrames[path[0].PlaybackIndex].TimeSeconds`.
- Commit: `8130181630054348de463fce0f6e6f5034a2ef86` — `fix(sync): preserve playback timestamps in DTW matcher`.
- A busca imediata por Actions com esse SHA ainda retornou zero runs. Verificar o HEAD/trigger da branch e aguardar ou recuperar o run correspondente antes de qualquer outro push; não assumir que a CI foi iniciada.
- Falha intermediária #3867 e correção de tipos registradas explicitamente. Nenhuma alegação de aprovação até CI terminal.
