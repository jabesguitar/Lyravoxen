## 10/12/2026 — rodada automática 01: preflight Vagalume (#3475 em execução)

- Branch confirmada: `feature/ai-sync-batch-13c-current-session-guard`. HEAD observado antes deste registro: `ea8327e8734f6f6608ccfaad694847eb0e9e66f7` (checkpoint documental); não foi feita alteração de código nesta rodada.
- Run #3473 / `48473025686` (SHA `a4b85958ea36c483b96050f0ea6fbda7c3f81a38`): cloud-worker-tests SUCCESS; job Windows build FAILURE no step Test cue timeline. #3474 / `48473048191` (SHA `d631ea0904f9d951e88b083edc4c648f2e0fdd03`): mesmo padrão de falha no Windows build; cloud-worker-tests SUCCESS.
- Run #3475 / `48474815296` foi confirmado pela API: commit `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`, título “fix(lyrics): explicitly validate Vagalume edition suffixes”; cloud-worker-tests SUCCESS; job Windows build ainda IN_PROGRESS, step Build em execução na última consulta. A tentativa de obter logs enquanto o job estava ativo retornou BlobNotFound; isso não é evidência de sucesso nem de falha. Aguardar estado terminal e logs.
- O diff de `05e7f3f` limita a validação do Vagalume a título exato ou um sufixo de edição explicitamente conhecido, evitando fuzzy matching. Testes presentes: título exato, nome diferente, Ao Vivo, Acústico e texto adicional após sufixo. Ainda não validados pelo run #3475.
- Workflow Windows confirma `paths-ignore: '*.md', '**/*.md'` e `concurrency.cancel-in-progress: false`; por isso este checkpoint documental não cancela a CI de código em andamento. Nenhuma mudança funcional foi enviada.
- A branch HEAD documental `ea8327e...` está à frente do SHA do run #3475, mas apenas por commits Markdown ignorados pelo workflow. O SHA testado continua sendo exatamente `05e7f3f...`.
- Lotes 14K.3A-3q/3r/3s/3t não foram iniciados nesta rodada para não ultrapassar o gate Vagalume pendente. 14K.4 continua bloqueado por ausência de corpus autorizado e ground truth humano independente. Sincronismo acústico real permanece NÃO MEDIDO; score oficial registrado permanece 92/100.
- Próxima ação obrigatória: aguardar #3475 terminar, ler logs completos do job Windows build e confirmar TimelineTests e artefatos. Se falhar, corrigir apenas a causa comprovada e acrescentar regressão; se passar, retomar 3q e avaliar agrupamento seguro de 3r. Não alterar `main`, não fazer merge, não tocar Android/APK/DeX nem layouts Principal/Equipe.

## 10/12/2026 — nova falha Vagalume e correção isolada #3475

- CI #3473 / run 48473025686 (SHA a4b85958ea36c483b96050f0ea6fbda7c3f81a38): cloud-worker-tests SUCCESS; Windows build FAILURE em TimelineTests, assertion `vagalume: aceita versão ao vivo do mesmo nome` (Program.cs:998).
- CI #3474 / run 48473048191 (SHA d631ea0904f9d951e88b083edc4c648f2e0fdd03): mesmo resultado e mesma assertion. Os testes novos de Acústico/texto extra ainda não foram alcançados porque o teste Ao Vivo falha primeiro.
- Causa localizada no parser: a regra compartilhada `LyricsPreviewService.NameMatch` não está se comportando conforme o contrato do Vagalume neste caso. Não considerar a tentativa anterior validada.
- Correção seguinte enviada em `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`: parser Vagalume compara título normalizado exato ou sufixo de edição conhecido completo por lista explícita; rejeita qualquer outro complemento. Não altera os demais componentes.
- CI #3475 / run 48474815296 para SHA 05e7f3f está QUEUED na última consulta. Aguardar resultado terminal; não enviar outro código até ler os logs do #3475.
- Fila 14K.3A-3q/3r/3s/3t/14K.4 permanece conforme docs/14K_BATCH_QUEUE_2026-12-10.md. O lote 3q não está concluído até a associação/abstenção e a pipeline inteira passarem. 14K.4 exige gravações autorizadas e ground truth humano.
- IA geral somente online; motor musical preserva caminhos local/offline/online. Sem alteração de main, merge, Android/APK/DeX ou layouts. Score oficial 92/100; sincronismo acústico real NÃO MEDIDO.
- Automação noturna criada: verificações recorrentes de hora em hora, 12 execuções programadas a partir de 19:00 America/Maceio. Ela retoma o prompt da fila e pode avançar apenas enquanto os gates e permissões permitirem; não é execução contínua ininterrupta e não garante compilação aprovada.

> Protocolo: consulte `AGENTS.md`, `RETOMADA_ATUAL.md` e `MEMORIA_CONTINUA.md` antes de executar qualquer lote.

# Fila operacional 14K — checkpoint 10/12/2026

## Estado de entrada
- Branch: `feature/ai-sync-batch-13c-current-session-guard`
- Commit de teste recebido: `8b9d70365d197576346c2efd08521ded34f08461`
- CI #3472 / run `48471806422`: cloud-worker-tests SUCCESS; Windows build FAILURE no step `Test cue timeline`, assertion Vagalume “aceita versão ao vivo do mesmo nome”. Sem artefatos de release.
- Correção parser Vagalume: commit `a4b85958ea36c483b96050f0ea6fbda7c3f81a38`.
- Testes de edições Vagalume: commit `d631ea0904f9d951e88b083edc4c648f2e0fdd03`.
- Documentação de retomada e memória: `dd6b9810c1161d43de6b953a056d1f3e2bb63fdc`, `942d041b894fece3ce91edb7335e39ce6c5639cb`, `daf1a47cb267f711e640a8bdf592180478226670`, `6b562d03685eb00ecc6a0bb800ca6cd2fa3abfb4`.
- CI #3473 / run `48473025686` para correção Vagalume: em andamento na consulta. CI #3474 / run `48473048191` para testes de edição: pendente. Não empilhar novos commits de código antes do resultado terminal; #3474 usa mesma branch e poderá cancelar/sobrepor o resultado anterior conforme concorrência.
- Automação em cadeia ainda NÃO ATIVA. Esta fila é um plano versionado de dependências, não um processo que executa sozinho após o término desta sessão.

## Sequência (dependências e gates)
| Ordem | Lote | Objetivo | Arquivos/limites | Aceite |
|---|---|---|---|---|
| 0 | Recuperação Vagalume | Corrigir a falha real de timeline antes de avançar | `VagalumeLyricsService.cs`, asserts Vagalume em `Program.cs` | cloud + Windows build + TimelineTests SUCCESS no SHA exato |
| 1 | 14K.3A-3q final | Fechar testes de identidade vocal/playback, timestamps, confiança, path e abstenção | testes candidate/shadow do associador/matcher; sem scheduler/cues/player | assertions negativas e positivas, monotonicidade/ocorrências, CI terminal SUCCESS |
| 2 | 14K.3A-3r | Fortalecer gates de mapeamento/evidência: sem segmentos, gaps, âncoras ausentes, sobreposição/ocorrência ambígua, IDs/SectionId/OccurrenceId/Layer cruzados, hash e duração | testes de validator/gate; produção somente se teste comprovar bug e mudança isolada | rejeição/abstenção fail-closed; `CanProject=false`; nenhuma promoção de cue |
| 3 | 14K.3A-3s | Proteger identidade e metadados do fluxo Próxima Música: VideoId, título, artista, versão, source/destination, campos preenchidos manualmente e origem da letra | testes de regressão do fluxo, sem alteração da tela/fluxo operacional | identidade exata preservada; dados manuais não sobrescritos; CI terminal |
| 4 | 14K.3A-3t | Inventário WhisperX: Python 3.11 CPU, lock transitivo, wheel hashes, licença/NOTICE, FFmpeg e proveniência | documentação e harness descartável; não mexer no runtime instalado | somente declarar componentes verificados com fonte/hash/licença; lock --require-hashes apenas após resolução completa em Windows |
| 5 | 14K.4 | Validação acústica com gravações autorizadas e referências humanas independentes | corpus fora do GitHub; manifesto sem mídia sensível; relatório de métricas | par vocal+instrumental autorizado, letra exata, hashes, anotação humana independente/adjudicação, medições e holdout |

## Regras comuns
- Principal: branch exclusiva atual. Preservar possibilidade de portagem seletiva para `feature/ai-sync-original-left` apenas após validar Equipe, sem misturar layouts.
- Nunca alterar `main`, fazer merge, tocar Android/APK/DeX ou geometria Principal/Equipe.
- Não mexer em engine ativa, pesos, provider, runtime, player, scheduler, cues, timeline ativa, sync manual/fallback ou projeção/Holyrics.
- Toda associação é candidate/shadow até evidência acústica e física; abstenção é resultado correto quando evidência insuficiente.
- Nunca copiar timestamps vocais diretamente para instrumental.
- Fixtures sintéticas validam matemática/contratos, não acurácia acústica.
- IA geral somente online, conforme decisão expressa. O motor de sincronismo mantém caminhos local/offline/online tecnicamente úteis. Não remover nada compartilhado sem auditoria.
- Score oficial 92/100 inalterado; métricas acústicas reais NÃO MEDIDAS.

## Regra de execução para cada avanço
1. Conferir branch/HEAD, Actions ativas, SHA, concorrência e arquivos alterados.
2. Revisar contratos e diff antes de codificar.
3. Registrar pré-execução nos arquivos de retomada.
4. Agrupar o máximo de sublotes independentes sem quebrar gates; commits de código não devem cancelar CI necessária.
5. Ler jobs e logs completos; verificar artefatos de release somente quando o build chegar aos passos de packaging.
6. Atualizar a fila e os checkpoints com resultado factual.


## Atualização operacional — pós-envio #3473/#3474
- A documentação de fila foi criada no commit `1fb7562f154d4c5460bff91a2a37ab7c5b9eb127`.
- Último estado verificado: #3473 / run `48473025686` no SHA `a4b85958ea36c483b96050f0ea6fbda7c3f81a38`, `cloud-worker-tests` IN_PROGRESS; #3474 / run `48473048191` no SHA `d631ea0904f9d951e88b083edc4c648f2e0fdd03`, PENDING sem jobs iniciados.
- Próxima ação obrigatória: aguardar os dois estados terminais, ler logs do Windows build e confirmar TimelineTests. Se ambos passarem, retomar 14K.3A-3q e agrupar 3r apenas se os testes usarem arquivos e contratos independentes. Se falhar, corrigir causa real antes da sequência.
- A fila não executa automaticamente fora da sessão. Nenhum gatilho persistente/Actions orchestrator foi habilitado.


## 10/12/2026 — pré-execução rodada automática 02: corrigir fixture JSON do Vagalume

- Pedido: retomar somente nesta branch, resolver o gate Vagalume antes dos lotes 14K.3A-3q/3r/3s/3t; preservar main, Android/APK/DeX e layouts Principal/Equipe.
- Estado real: HEAD `498b062fafdf7bfc94679d661277b423e9511dba`; #3473 (`48473025686`), #3474 (`48473048191`) e #3475 (`48474815296`) todos FAILURE. #3475 testou SHA `05e7f3fc879bf3f2eafc94a14e0aee7d374467a4`.
- Logs completos do job Windows `148908535394` confirmam que Restore/Build/assets/native bundle passaram; `Test cue timeline` falhou na linha 998 em `vagalume: aceita versão ao vivo do mesmo nome`. A bateria anterior passou até a rejeição de música aproximada com outro nome.
- Causa concreta identificada no teste: os casos aproximados constroem JSON concatenando `lyricsBody` diretamente entre aspas, mas a letra contém quebras de linha reais. O JSON fica inválido. O caso exato usa `JsonSerializer.Serialize` e passa. A falha é da fixture, não evidência de defeito na regra de sufixo do parser.
- Plano desta execução: registrar esta pré-execução; alterar somente os fixtures aproximados em `tests/Lyravoxen.TimelineTests/Program.cs` para serializar objetos com `JsonSerializer.Serialize`; preservar os casos positivo/negativos; aguardar CI no SHA resultante. Nenhum teste local está disponível nesta execução; CI será a validação.
- Lotes seguintes continuam bloqueados até CI Windows terminal SUCCESS. 14K.4 continua sem corpus autorizado/ground truth humano; sincronismo acústico real NÃO MEDIDO; score oficial 92/100 não muda.


## 10/12/2026 — rodada automática 02: correção das fixtures Vagalume enviada

- Preflight confirmou HEAD anterior `498b062fafdf7bfc94679d661277b423e9511dba` e a branch autorizada. Os runs #3473 (`48473025686`), #3474 (`48473048191`) e #3475 (`48474815296`) existem e terminaram FAILURE.
- Logs completos de #3475: job Windows `148908535394`; Build, validação de assets e bundle nativo SUCCESS; `Test cue timeline` FAILURE na assertion Ao Vivo (Program.cs:998); packaging/ZIP/installer/artifacts foram skipped. O restante da bateria anterior à assertion falhou? Não: casos exato, inexistente, nome aproximado diferente passaram.
- Diagnóstico preciso: a fixture de respostas `aprox` concatenava `lyricsBody` contendo quebras de linha literais dentro de uma string JSON, produzindo JSON inválido. O caso `exact` já usa `JsonSerializer.Serialize` e passa. A evidência aponta para defeito no teste, não para o parser de produção.
- Pré-registro feito antes do código em quatro arquivos, commits: `cc566446ad1b775065d1fcba2cd00ae4ab4bb866` (retomada), `3c6b7b445fb0530383e7bc32a856c28f8fa03c8a` (memória), `7be0d69da5761cc2564ff2db1168532731ddbda3` (requisitos/lotes), `3b85a3febf81be3c638be75953d7b873255d4594` (fila).
- Correção isolada enviada em `e38384517a2b4bc0721e399d55549ed2f4ab9425`: somente `tests/Lyravoxen.TimelineTests/Program.cs`; fixtures aproximadas agora serializam objetos com `JsonSerializer.Serialize`, incluindo casos negativo, Ao Vivo, Acústico, texto extra e sufixo inválido. `VagalumeLyricsService.cs` não foi alterado.
- CI #3476 / run `48482635254` confirmou push no SHA `e38384517a2b4bc0721e399d55549ed2f4ab9425` e estava QUEUED na consulta. Nenhum novo commit de código será empilhado antes do resultado terminal e leitura dos logs.
- Lotes 14K.3A-3q/3r/3s/3t permanecem aguardando recuperação do gate Vagalume. 14K.4 bloqueado por ausência de gravações autorizadas e ground truth humano independente. Métricas acústicas reais NÃO MEDIDAS; score oficial 92/100 inalterado.
- Restrições preservadas: somente esta branch; sem main/merge/Android/APK/DeX; layouts Principal/Equipe e motor de sincronismo preservados; IA geral online-only sem remover dependências compartilhadas.


## 10/12/2026 — pré-execução rodada 03: remover fixture Vagalume JSON manual remanescente

- Pedido atual: continuar somente na branch `feature/ai-sync-batch-13c-current-session-guard`, resolver gate Vagalume, avançar lotes sequenciais sem empilhar commits sobre CI ativa e registrar cada marco.
- Preflight confirmado: branch autorizada; HEAD documental observado `5ecc8578ed636aabc56fd6e182bd339efadd8059`. CI #3476 / run `48482635254`, SHA `e38384517a2b4bc0721e399d55549ed2f4ab9425`, terminou FAILURE. Jobs: `cloud-worker-tests` SUCCESS; `build` FAILURE. Restore, Build, assets, bundle nativo e testes anteriores passaram; falhou somente a etapa `Test cue timeline`.
- Logs completos do job Windows `148934507782` demonstram que os testes Vagalume novos passaram: resposta exata, música inexistente, rejeição de outro nome, Ao Vivo, Acústico e rejeição de texto extra após sufixo. A falha mudou para a assertion antiga `vagalume: aceita o mesmo nome com sufixo`, em `tests/Lyravoxen.TimelineTests/Program.cs:1006`.
- Causa concreta: ainda existe um teste legado que constrói JSON por concatenação e injeta `lyricsBody` com quebras de linha literais; o helper novo `VagalumeApproxPayload` já serializa corretamente. Plano: substituir somente esse caso legado por chamada ao helper, preservando sua intenção e nome de teste; não alterar o parser de produção.
- Arquivo de código planejado: `tests/Lyravoxen.TimelineTests/Program.cs`. Após o commit de pré-registro, alterar apenas essa linha, conferir diff, enviar um único commit e aguardar CI terminal no SHA exato antes de avançar.
- Sem alterações em `main`, merge, Android/APK/DeX, layouts Principal/Equipe, player, scheduler, cues, timeline ativa ou projeção/Holyrics. IA geral online-only; não remover dependências compartilhadas do motor musical.
- 14K.3A-3q continua aguardando gate Windows SUCCESS; 3r/3s/3t permanecem na fila. 14K.4 segue bloqueado sem gravações autorizadas e ground truth humano independente. Métricas acústicas reais NÃO MEDIDAS; score 92/100 não muda.


## 10/12/2026 — comando operacional noturno atualizado

- Ordem expressa do usuário: manter progresso do Lyravoxen sem depender de novos comandos dele durante a madrugada/manhã.
- Automação existente atualizada com sucesso: **Lyravoxen — avanço noturno**, ID `6b1a2f25434c81919dc9b6ea595d6aca`, ativa em `America/Maceio`, oito execuções horárias programadas de 04:00 a 11:00 inclusive, iniciando em 11/12/2026 às 04:00.
- Prompt persistente atualizado: cada rodada deve executar trabalho concreto, não apenas preflight; se CI bloquear mudanças no gate ativo, deve avançar auditorias e documentação independentes sem tocar nos arquivos/contratos em validação; seguir 14K.3A-3q, 3r, 3s, 3t e 14K.4 condicionado a corpus autorizado/ground truth; registrar cada marco e preparar a retomada sem depender de nova mensagem.
- Limite técnico não removido: automações têm frequência máxima de uma execução por hora e não permanecem em execução entre rodadas. Portanto, há oito oportunidades automáticas na janela, não um processo contínuo nem garantia de que cada rodada concluirá build ou todos os lotes. Não prometer execução ininterrupta.
- Gate de código vigente no momento deste registro: CI #3477 / run `48487725881`, SHA `eacc6f3b4574c9d1bb9d3c2623902d39f118b19f`, ainda em andamento na última consulta. Não empilhar commits de código sobre ele.
- Restrições mantidas: branch `feature/ai-sync-batch-13c-current-session-guard` apenas; sem main/merge/Android/APK/DeX; preservar Principal/Equipe e funções aprovadas; IA geral online-only, motor musical sem remoção de dependências compartilhadas; sincronismo acústico real não medido, score oficial 92/100.
