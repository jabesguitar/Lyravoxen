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


## Lote 07B — progresso ponderado e incremental da IA
- Commit de código: `a020ddabe656cad6ef944c08fd05cd9a8b5c7098`.
- `AiSyncProgressTracker` mede etapas separadas: identidade, letras, referência vocal, alinhamento, validação acústica e fila de projeção.
- Progresso monotônico por etapa/revisão; falha, cancelamento e revisão exigem estado próprio; 100% e `CanProject` só são liberados no estado terminal `Ready`, após todas as etapas e handoff.
- Testes automatizados adicionados. Ainda é contrato isolado, não está conectado aos controles visuais; aguarda CI.


## Registro de execuções — atualização 09/12/2026
| Execução | Lote/branch | Resultado observado | Tratamento |
|---|---|---|---|
| #3186 / 48228215567 | 04.1b / `feature/ai-sync-equipe-right` | FAILURE em `Test cue timeline` | Fixture de negativo corrigido; não contar como aprovação. |
| #3188 / 48229035603 | 04.1b / `feature/ai-sync-equipe-right` | SUCCESS | Correção validada pelo CI; artefatos Windows x64, portable e instalador gerados. Não é validação acústica. |
| #3189 / 48229172565 | 04.2 / `feature/ai-sync-batch-04-2` | FAILURE em `Test cue timeline`; testes cloud passaram e build/publish avançaram até esse teste | Lote 04.2 continua pendente. Diagnosticar a saída específica do teste e corrigir antes de marcar como aprovado. |
| #3190 / 48229642384 | 05 / `feature/ai-sync-batch-05` | IN PROGRESS no último snapshot | Aguardar resultado terminal. |
| #3191 / 48229648034 | 06A / `feature/ai-sync-batch-06a` | IN PROGRESS no último snapshot | Aguardar resultado terminal. |
| #3192 / 48229917166 | 07B / `feature/ai-sync-batch-07b` | QUEUED no último snapshot | Aguardar início e resultado. |

Regra operacional: toda execução é contabilizada com run ID, branch, SHA, resultado, etapa que falhou e ação corretiva. FAILURE não vira SUCCESS por ter sido registrada; CANCELLED não é aprovação; IN PROGRESS/QUEUED não são resultados finais. Lotes independentes podem continuar em branches paralelas, mas integração e lotes dependentes ficam bloqueados até os gates anteriores passarem. CI verde valida apenas o que os testes cobrem, não a sincronização acústica em palco.


## Retomada incremental — falhas corrigidas em revisão e novos lotes 09A/09B (09/12/2026)

### Estado de CI observado após envio dos novos commits
- #3188 / 48229035603 — `feature/ai-sync-equipe-right`, SHA `db4b1ee47ae04f5617cde43b581826f2dce54b3d`: SUCCESS; artifacts Windows x64/portable/installer registrados no checkpoint anterior. Sucesso de CI não valida sincronismo acústico.
- #3189 / 48229172565 — `feature/ai-sync-batch-04-2`: FAILURE no teste de timeline. Log apontou erro de compilação CS0019/CS1503 em `ArrangementSubsequenceMatcherTests.cs`: `reference` é array e o teste usava `.Count` como propriedade. Correção enviada no commit `362ebc5947d32975c8c8cabea7039a7c4ca0f3b8`, trocando para `.Length`; nova validação #3193.
- #3190 / 48229642384 — `feature/ai-sync-batch-05`: FAILURE NETSDK1022 por inclusão duplicada de `MusicReferenceProvenanceTests.cs` no csproj (SDK já inclui arquivos locais por padrão). Correção enviada no commit `0510fcee6e0dbfb1879403c90af4e3af1b9ac056`, removendo a inclusão redundante; nova validação #3194.
- #3191 / 48229648034 — `feature/ai-sync-batch-06a`: FAILURE NETSDK1022 pelo mesmo padrão, em `SingingAlignerBenchmarkGateTests.cs`. Correção enviada no commit `eee899fc7cfbbb0a65aa0f10e468f6a9f14eab77`; nova validação #3195.
- #3192 / 48229917166 — `feature/ai-sync-batch-07b`, SHA `d111522c7fda4e19f310a7269df7493792c816fc`: IN PROGRESS no último snapshot; aguardar resultado terminal.
- #3193 / 48230401834 — correção 04.2: IN PROGRESS.
- #3194 / 48230405389 — correção 05: IN PROGRESS.
- #3195 / 48230412439 — correção 06A: IN PROGRESS.
- #3196 / 48230502600 — Lote 09A: IN PROGRESS.
- #3197 / 48230528673 — Lote 09B: IN PROGRESS.

### Dois novos lotes enviados em branches isoladas
- **Lote 09A — gate de corpus autorizado**: branch `feature/ai-sync-batch-09a`, commit `a40203c7f29186acfbce0703ee808c21bd17c136`, run #3196. Inclui validação de fonte HTTPS, hashes SHA-256 de áudio/transcrição, consentimento, licença allowlist ou permissão explícita, duas anotações independentes e adjudicação. Os testes usam metadados sintéticos: não significam que um corpus real já foi adquirido, autorizado ou medido.
- **Lote 09B — gate de compatibilidade de hardware**: branch `feature/ai-sync-batch-09b`, commit `61707906d813ad1aaefeb018a8e93841c218e480`, run #3197. Define validação de perfil x64, AVX2 opcional, fallback escalar obrigatório, memória mínima declarada e concorrência limitada por núcleos. Os testes são perfis sintéticos; não representam detecção nem benchmark real em Intel i5/Xeon.

### Regras para a próxima retomada
- Falhas #3189, #3190 e #3191 continuam abertas até #3193, #3194 e #3195 terminarem em SUCCESS. Não confundir commit de correção com validação aprovada.
- Lotes 09A/09B só passam se #3196/#3197 concluírem SUCCESS; mesmo assim, são contratos/gates isolados, não corpus real nem prova de desempenho.
- Manter #3192 sob observação. Não iniciar integração de UI (08A/08B/08C) até os gates de sincronismo necessários passarem, preservando layout e player.
- Branches independentes e sem merge; não tocar `main`, Android/APK ou variante Principal.


## Correção adicional da configuração de testes — Lote 07B e prevenção em 09A/09B (09/12/2026)
- A execução #3192 / 48229917166 terminou FAILURE no passo `Test cue timeline`. Log exato: NETSDK1022 por inclusão duplicada de `AiSyncProgressTrackerTests.cs` no csproj. O arquivo já é incluído pelo SDK automaticamente.
- Correção enviada na branch `feature/ai-sync-batch-07b`, commit `63a8e586601c5d1fc46d6edb8c2991b95b51d6b8`; nova execução #3198 / 48230628338.
- A mesma inclusão redundante estava herdada nos branches dos lotes 09A/09B. Removida preventivamente em 09A commit `bba75833994818978e3ecaa882e97f2fc521e270` e em 09B commit `ae8ccdfacfcefcbe9b86ed3a363a6304e0447f48`. Novas execuções: #3199 / 48230635146 e #3200 / 48230642036.
- Runs #3196/#3197 foram disparadas pelos commits originais de 09A/09B antes dessa prevenção; acompanhar se serão canceladas pela política de concorrência da branch e considerar as novas execuções #3199/#3200 como validação dos HEADs corrigidos.
- Snapshot atual: #3193, #3194, #3195 e #3198 em andamento; #3199/#3200 pendentes. Nenhuma dessas correções está aprovada até o respectivo CI terminal SUCCESS.


## Decisão explícita do usuário — paridade obrigatória do Controle Remoto e Ajuda (09/12/2026)

### Histórico e reclamação registrada
- O usuário relata que o Controle Remoto foi tentado três vezes anteriormente e não funcionou em nenhuma dessas tentativas. Por esse motivo, ele ainda não realizou teste funcional no celular/controle remoto: a funcionalidade no Windows/PC não estava operante e, na visão do usuário, não faria sentido testar o espelho remoto antes de funcionar no desktop.
- Não registrar esses três ciclos como três testes remotos executados: foram três tentativas sem validação remota pelo usuário. O primeiro teste real do controle remoto continua pendente.
- O usuário exige que toda nova função, alteração ou instalação funcional implementada no Windows/PC que tenha equivalente operacional no Controle Remoto seja levada também ao Controle Remoto, mantendo comportamento, estados, ações e limites coerentes. Não basta apenas atualizar o texto ou criar um botão sem backend.
- O Controle Remoto e a aba Ajuda devem ser atualizados continuamente em cada lote que introduza ou altere uma função. A Ajuda deve explicar o que a função faz, como usar, pré-requisitos, estado/resultado esperado, limitações e procedimento de recuperação/alternativa manual.
- A aba Ajuda é tutorial operacional do produto, não um changelog genérico. Não documentar como concluído algo que ainda está em desenvolvimento ou não foi testado.

### Regras de paridade Windows -> Controle Remoto
1. Para cada feature Windows, classificar: (a) precisa de equivalente remoto; (b) apenas desktop por dependência de tela/arquivo; ou (c) leitura/monitoramento remoto. Registrar justificativa quando não for espelhada.
2. Quando houver equivalente, implementar no mesmo ciclo ou abrir lote dependente explícito; não encerrar a feature Windows como concluída enquanto a paridade remota necessária estiver pendente.
3. O remoto deve refletir estados reais do motor Windows, sem porcentagem inventada, sem estado de sucesso antecipado e sem executar ações que não passaram nos mesmos gates de validação.
4. Ações remotas devem respeitar sessão/faixa/revisão, cancelamento ao trocar faixa, validação de letra/versão e gate único antes de liberar projeção.
5. Não duplicar o motor no celular: o Controle Remoto deve comandar/consultar o motor do PC pela conexão local protegida, com mensagens de erro compreensíveis e sem afirmar que o trabalho ocorreu no celular.
6. Não quebrar os controles existentes de Bíblia, Ao Vivo, Letras, fila, Pedidos, download offline, volume/seek, marcação manual, PIN, QR e rede local.
7. Validar mobile viewport, toque, reconexão, PIN, perda de Wi-Fi, resposta de erro, concorrência e compatibilidade com a mesma versão do desktop.

### Regras permanentes para a aba Ajuda
- Atualizar MainWindow.Help.cs e o tutorial do Controle Remoto sempre que labels, botões, estados, modelos, motores, instalação, atualização ou fluxo forem alterados.
- Corrigir textos obsoletos que indiquem que IA musical é a mesma coisa que IA geral. IA musical/sincronização é uma função distinta; IA geral permanece separada conforme os requisitos já registrados.
- Criar cobertura automatizada que compare controles/ações do desktop e do remoto com tópicos da Ajuda. Falha de cobertura deve impedir considerar o lote completo.
- O tutorial remoto precisa explicar acesso por QR/IP, PIN, cada aba, sincronização musical, atualização de estado, ações de projeção, fila, Pedidos e solução de problemas.

### Critérios de aceite obrigatórios antes de declarar o remoto funcional
- A função correspondente funciona primeiro no Windows/PC em teste real.
- O mesmo fluxo é executável/monitorável no celular, sem exigir abrir a aba IA geral no PC.
- Status remoto é o mesmo snapshot de progresso do motor desktop (job/revisão/etapa/progresso/NeedsReview/Ready/Failed/Cancelled); não é um segundo progresso calculado.
- Só cues aprovados podem ser projetados; NeedsReview/Failed/Cancelled nunca projetam automaticamente.
- Teste real do usuário no celular após artefato Windows atualizado. Até esse teste, status é “não testado pelo usuário”, mesmo que CI passe.
- Atualizar tutorial da Ajuda e documentação de retomada com passos reproduzíveis e resultados observados.

### Lotes novos solicitados e iniciados
- **10A — Remote Control Sync Parity**: conectar o snapshot real do motor de sincronização desktop ao Controle Remoto; apresentar progresso/etapa e ações seguras; remover a semântica errada de abrir IA geral a partir do botão de sincronização remota; preservar os demais comandos remotos. Não considerar concluído sem integração com produtor real e testes de rede/mobile.
- **10B — Help & Remote Tutorial Coverage**: atualizar Ajuda desktop e tutorial remoto a cada feature; separar IA geral e IA musical; automatizar cobertura de controles e comandos remotos; documentar instalação, uso, estados e troubleshooting. Não considerar concluído se houver rótulos/ações sem explicação.

### Limite de validação
- CI de compilação não equivale a teste funcional Windows, e teste Windows não equivale a teste mobile remoto. Manter esses três níveis separados no registro.
- Pesquisa e engenharia devem usar fontes públicas, documentação, código aberto e testes autorizados. Não usar Dark Web, dados vazados, bypass de autenticação/DRM ou material obtido ilegalmente. Continuar buscando solução funcional por meios verificáveis e seguros.
