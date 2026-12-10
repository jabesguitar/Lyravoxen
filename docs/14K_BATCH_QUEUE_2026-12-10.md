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
