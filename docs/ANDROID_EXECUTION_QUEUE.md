# Fila de execução contínua — Lyravoxen Android

Última conferência: 05/12/2026. Esta fila organiza trabalho paralelo. Ela NÃO manda parar quando uma CI está ativa.

## Regra operacional
- Nunca cancelar, sobrescrever ou invalidar run existente.
- Enquanto uma branch estiver em CI, continuar em outra branch independente.
- Não fazer push concorrente no mesmo head em validação; criar branch separada.
- Cada run valida apenas o SHA registrado no run.
- Concurrency dos workflows atuais usa github.run_id e cancel-in-progress=false.
- Limite do chat não interrompe GitHub Actions. Encerrar conversa exige apenas atualizar a fila e deixar comando de retomada.
- Sugestões/planos continuam propostas até aprovação do usuário; não implementar pacote não aprovado nem atribuir pontos.

## Fila prioritária

| Ordem | Pacote | Branch / PR | SHA | Run | Estado | Próxima ação |
|---|---|---|---|---|---|---|
| 1 | P2-11 diagnóstico exportável | draft/android-p2-11-diagnostics-export-2026-12-05 / PR #15 | aff57d3f8ca776ae1f0d2ff0f65d85bc811bd2ac | #47546190506 | SUCCESS, 280/280 | Manter draft; aguardar aprovação do usuário antes de merge |
| 2 | P0-03C erro/retry do coordinator | draft/android-p0-03-command-error-boundary / PR #19 | 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f | #47547228903 | IN_PROGRESS | Auditar compile, unitários, instrumentação, APK/XML; corrigir falha real sem remover assertions |
| 3 | P0-03D extração gradual dos handlers | plano docs/ANDROID_P0_03D_PROCESS_COMMAND_HANDLER_PLAN.md | na branch feature | — | PROPOSTA NÃO APROVADA | Solicitar aprovação antes de implementar; classificar handlers por domínio/UI |
| 4 | P2-05B backup ZIP com bytes reais de áudio | docs/ANDROID_BACKUP_MEDIA_ARCHIVE_PROPOSAL.md | — | — | AGUARDA APROVAÇÃO EXPLÍCITA | Não implementar até usuário aprovar o escopo e peso proposto +2,50 p.p. |

## Evidências já auditadas

### P2-11 — PR #15
- Run #47546190506 SUCCESS no SHA aff57d3.
- 196/196 unitários +84/84 instrumentados API35 =280/280; zero failures/errors/skipped.
- APK artifact #15944650047; 17.748.429 bytes; SHA-256 2b824c39e70f4aa70ea9c908a64fa6443cdedfa6405a3b511f43dd0b827026d0.
- ABIs arm64-v8a, armeabi-v7a, x86, x86_64.
- Reports artifact #15944026247.
- PR continua draft, sem peso funcional pré-registrado/crédito.

### P0-03B — PR #18
- Run #47544997754 SUCCESS no SHA 02489f7cb6ba559b35f866a046a212eb1b2e743d.
- 190/190 unitários +83/83 instrumentados API35 =273/273.
- APK 17.748.448 bytes; SHA-256 eaf5d3949f0a5c7c1b268b69ff1e1ce4836c39864d51204896378e60dc187d90; quatro ABIs.
- PR continua draft; handler ainda parcialmente dependente de MainActivity.

### P0-03C — PR #19
- Run #47546388367 no SHA c4974a4 falhou: 191 unitários verdes; 82/83 instrumentados verdes; uma falha em teste legado que consumia diretamente o bus, ignorando o coordinator process-scoped.
- Correção no SHA 234dd229: teste agora usa o coordinator real, readiness e timeout real; verifica comando e ACK. Nenhuma assertion removida.
- Nova run #47547228903 em andamento na última conferência.

## Métrica funcional
- Global registrado: 62,25%.
- Crédito desta conversa registrado: +2,50 p.p.
- Piso solicitado: +5,00 p.p.; faltam +2,50 p.p.
- P2-11 e P0-03C são validações técnicas sem peso funcional pré-registrado; não geram crédito automático.
- P2-05B tem peso proposto +2,50 p.p., mas aguarda autorização explícita; não implementar/creditar sem aprovação.

## Atualização obrigatória
Após cada run, atualizar esta fila, docs/ANDROID_CHECKPOINT_ATUAL.md, docs/ANDROID_BUILD_INDEX.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/COMANDO_RETOMADA_ATUAL.md, RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md. No fim de cada conversa, gerar novo comando de retomada com branch, PR, SHA, runs, métricas e próxima ação.


## Atualização autoritativa — PR #19 P0-03C concluído — 05/12/2026

- PR #19 / SHA `234dd229a3f04b7da0b7ca8fd4dc2138d894a68f` / run #47547228903: SUCCESS.
- XMLs auditados diretamente: 191/191 unitários (35 XMLs) +83/83 instrumentados API35 =274/274; zero failures/errors/skipped.
- APK interno 17.748.451 bytes; SHA-256 `adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. APK artifact #15944717623; reports #15944252607.
- PR #15 #47546190506 SUCCESS 280/280; PR #18 #47544997754 SUCCESS 273/273. PR #15/#17/#18/#19 continuam draft; não mesclar.
- Próxima arquitetura P0-03D continua NÃO APROVADA; inventário documental em `docs/ANDROID_P0_03D_HANDLER_INVENTORY_AUDIT.md`. P2-05B continua aguardando aprovação explícita.
- Métrica: global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00. P0-03C não tem peso funcional pré-registrado e não gera pontos.
- Comando de retomada completo: `docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03C.md`.
- Esta atualização prevalece sobre linhas históricas anteriores que ainda marcavam #47547228903 como IN_PROGRESS.


## HEAD documental e situação de execução — 05/12/2026

HEAD documental antes deste registro: `6116390db5e82ede4e3ad486aea32211a9578f42`. Foram atualizados checkpoint, ledger, comando, métrica, roadmap, plano de testes, build index, RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md; criados o registro de sessão e inventário P0-03D. Os commits são apenas documentação, sem crédito funcional. A consulta Actions após as atualizações não mostrou novo run disparado pelos commits docs-only. PR #19 continua SUCCESS no SHA de código 234dd229a3f04b7da0b7ca8fd4dc2138d894a68f; PRs #15/#17/#18/#19 permanecem drafts. O HEAD desta branch deve sempre ser consultado novamente no início da próxima sessão.


## Retomada operacional — backlog revisado e P0-03C fechado — 05/12/2026

**Status autoritativo mais recente:** PR #19 run #47547228903 terminou SUCCESS no SHA `234dd229a3f04b7da0b7ca8fd4dc2138d894a68f`, 191 unitários +83 instrumentados API35=274/274, APK 17.748.451 bytes, SHA-256 `adce3873e46cff5de3a488c36e3dd92b79c88d72e8254270bc44b4445e859bfb`. A linha histórica acima que diz IN_PROGRESS está superada.

P1-03 e P1-04 foram concluídos/creditados historicamente na CI #421 (+2,25 p.p. cada); não são backlog e não podem ser recontados. P1-05, P2-06 e P2-05A também já aceitos. Global oficial 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00.

| Ordem | Frente | Situação | Próxima ação |
|---|---|---|---|
| 1 | PR #19 P0-03C | SUCCESS 274/274; draft | preservar; revisão e autorização antes de merge |
| 2 | PR #15 P2-11 | SUCCESS 280/280; draft; sem peso funcional | homologação manual SAF/privacy em aparelho/provider físico e decisão do usuário sobre PR |
| 3 | P0-03D Lote A — RefreshOfflineLibrary | proposta NÃO APROVADA; auditoria e matriz de testes prontas | aguardar autorização explícita para código; docs: `ANDROID_P0_03D_HANDLER_INVENTORY_AUDIT.md` e `ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md` |
| 4 | P2-05B backup ZIP com bytes reais | aguarda aprovação explícita; +2,50 p.p. propostos | não implementar antes da autorização |

PR #15/#17/#18/#19 permanecem OPEN/DRAFT. P0-03A/B/C e P2-11/Guardian são hardening sem peso funcional pré-registrado; não atribuir pontos. O HEAD da branch deve ser conferido no início de cada sessão.


## HEAD documental após auditoria ampliada — 05/12/2026

HEAD conferido: `b85e66fee36341e29b7d526297e3aa91870bee31`. Atualizados métrica, roadmap, checkpoint, ledger, comando de retomada, plano funcional, build index, RETOMADA_ATUAL e MEMORIA_CONTINUA. Criado desenho de testes P0-03D Lote A. Nenhuma alteração de código Android e nenhum ponto funcional novo nesta etapa.

**Correção operacional:** PR #19 run #47547228903 está COMPLETED/SUCCESS, não IN_PROGRESS. PR #15 #47546190506 SUCCESS, PR #18 #47544997754 SUCCESS, PR #17 #47543145556 SUCCESS. Todos continuam OPEN/DRAFT.

Próximo candidato de código: P0-03D Lote A RefreshOfflineLibrary; requer autorização explícita. P2-05B também requer autorização. P1-03/P1-04/P1-05/P2-06/P2-05A já concluídos e creditados; não repetir. Métrica global 62,25%; crédito desta conversa +2,50 p.p.; faltam +2,50 p.p. para +5,00.



## P0-03D Lote A aplicado — PR #20 em validação — 05/12/2026

- PR #20: https://github.com/jabesguitar/Lyravoxen/pull/20 (draft), branch `draft/android-p0-03d-offline-refresh`, head atual `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`, base `draft/android-p0-03-command-error-boundary`.
- Implementação: `OfflineLibraryRefreshService` process-scoped + StateFlow; `OfflineRequestStore.refreshStrict()` com cleanup/readback e leitura estrita sob lock único; MainActivity observa snapshot e libera readiness somente após sucesso; falha de RefreshOfflineLibrary propaga para não ACKar comando; CancellationException continua propagando.
- Testes novos: serviço publica snapshot e mantém identidade em Activity recreation; refreshes simultâneos; instalação nova sem catálogo; cancelamento do waiter da Activity não cancela refresh no processScope; catálogo corrompido preserva último snapshot e publica warning.
- Commits principais: serviço `2ca1f9821e517d9c2da52cf629dfc6db5a48dc62`; atomic refresh `67e84915c1efd6f8b902bbb54a1574301fd04679`; integração UI `90b6a664b8bd4e37cdc6b9c3bf4627b3bdf304f2`; retry ACK `a846e9cd75d347ef15e4b01534b38c6240f694a6`; testes `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`.
- CI #47549593424 (SHA a846e9c) e #47549603262 (SHA ee9c013) estavam IN_PROGRESS; ambos chegaram a compile step após setup Android SDK/Gradle. Não cancelar nem substituir histórico; #47549603262 valida o head atual.
- XMLs no tree: 9, nenhum XML alterado. Aguardando compilação, instrumentação, APK e hash; não declarar sucesso antes do resultado.
- Próxima preparação paralela: `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md` (somente plano, não implementado).
- Métrica funcional permanece 62,25%; P0-03D é hardening e ainda não recebe pontos. Não atribuir crédito até CI integral e homologação/aceitação.



### Correção do head P0-03D — 05/12/2026

O head atual do PR #20 avançou para `cd2fa7fe8ca96f3041fa54495a3217236473ece2`. Novo run #47549874988 foi iniciado para esse SHA. Preservar runs anteriores #47549547728 (eb11e75), #47549593424 (a846e9c) e #47549603262 (ee9c013); nenhum deve ser cancelado. O commit cd2fa7f corrigiu a sinalização da falha de refresh: o Job entregue ao coordinator termina cancelado com causa, para `acknowledgeAfter()` não ACKar e liberar retry, evitando exceção de launch não tratada. PR #20 continua draft; CI integral pendente.



### Teste adicional e head atualizado — 05/12/2026

O PR #20 avançou para head `18843e2f954e121a4eae9a69db902fafad41fa38`. Foi acrescentada uma assertion instrumentada explícita: o dispatcher de I/O registra se executou na main thread e o teste exige que isso seja falso. Novo run #47549962870 valida esse SHA. Runs anteriores #47549547728, #47549593424, #47549603262 e #47549874988 permanecem ativos/registrados; não cancelar. No último polling, #47549603262 estava na instrumentação; #47549874988 compilando; #47549962870 configurando emulador.



### Preparação adicional Lote C — RemoveOfflineCopy/Media3 — 05/12/2026

Publicado `docs/ANDROID_P0_03D_LOT_C_REMOVE_MEDIA3_TEST_DESIGN.md`. Auditoria confirma que a Activity atual possui o MediaController, enquanto LocalAudioService detém o único ExoPlayer/MediaSession. A migração process-scoped não pode capturar o controller da Activity nem criar outro player/sessão; requer gateway lifecycle-safe para a sessão existente e testes com MediaController real. Documento é preparação apenas, sem código e sem autorização.



### Preparação Lote D — PlayOfflineCopy/Media3 — 05/12/2026

Publicado `docs/ANDROID_P0_03D_LOT_D_PLAY_OFFLINE_TEST_DESIGN.md`. Plano cobre verificação SHA/TTL, idempotência de mediaId, preservação da playlist, falha do controller, Activity recreation e prova de única MediaSession/ExoPlayer. Somente preparação; depende dos lotes A/B/C e autorização explícita.



### Correção encontrada na instrumentação — 05/12/2026

Runs #47549547728 (SHA eb11e75) e #47549603262 (SHA ee9c013) falharam na etapa instrumentada por causa de JUnit: `offlineRefreshServicePublishesVerifiedSnapshotAndSurvivesActivityRecreation()` foi declarado com `= runBlocking { }`, resultando em retorno JVM não-void; JUnit exige void. Correção aplicada: os métodos @Test agora usam corpo explícito e chamam `runBlocking { }` internamente. Arquivos corrigidos: `LyravoxenAppGraphInstrumentedTest.kt` e `OfflineLibraryRefreshServiceInstrumentedTest.kt`. Novo head `cf803e1e08424d4f8ff7e7a3fa2da8a8b76206e5`, run #47550293541 em andamento. Os testes de domínio executados antes da inicialização da classe não registraram falhas; a classe inválida abortou a suíte. Aguardando novo run para confirmar toda instrumentação.



### Baseline de testes esperado após correção JUnit

Baseline PR #19: 191 unitários +83 instrumentados=274. Lote A acrescenta 4 testes instrumentados (1 Graph/lifecycle, 1 Store/fresh install, 2 Service/cancelamento+corrupt catalog) sem novos unitários; expectativa após a correção JUnit: 191 unitários +87 instrumentados=278, zero failures/errors/skipped. A contagem efetiva será confirmada no run #47550293541 (SHA cf803e1); não usar expectativa como resultado.



### Run anterior encerrado — 05/12/2026

Run #47549593424 (SHA a846e9c) também terminou FAILURE na instrumentação, mesma causa JUnit não-void. Os runs #47549547728 (eb11e75), #47549593424 (a846e9c) e #47549603262 (ee9c013) são históricos encerrados com falha pela mesma assinatura de teste; as correções foram aplicadas em cf803e1. Runs #47549874988 (cd2fa7f) e #47549962870 (18843e2) ainda em andamento no último polling; o head corrigido é #47550293541 (cf803e1).



### Build do head corrigido aprovado — 05/12/2026

Run #47550293541 (SHA `cf803e1e08424d4f8ff7e7a3fa2da8a8b76206e5`) passou setup JDK17, Android SDK, Emulator package, Gradle e `processDebugResources + compileDebugKotlin + testDebugUnitTest`. Preparação KVM/TCG também passou. A etapa instrumentada em emulador API35 está em execução. A validação não está concluída até connectedDebugAndroidTest, assembleDebug, upload APK e hash.



### Worker WorkManager integrado ao serviço único — 05/12/2026

Auditoria encontrou que `OfflineRequestCleanupWorker` ainda instanciava `OfflineRequestStore(applicationContext)`, criando lock independente e não atualizando StateFlow. Corrigido no PR #20: Worker agora acessa `LyravoxenApplication.graph.offlineLibraryRefreshService.refresh()`; `OfflineRequestStore.refreshResult()` retorna cópias + contagem de expirados removidos na mesma transação; snapshot inclui `expiredRemovedCount`; Worker retorna essa contagem em outputData. Testes instrumentados confirmam instalação nova (0 removidos), remoção de expirado (1 removido) e snapshot do mesmo Application graph. Commits: Store `32d7957`, service `94add91`, worker `306a4f3`, worker tests `06a597b` + assertion fresh install `6c6151c`. Runs #47550658081 (94add91) e #47550665793 (06a597b) em andamento; head atual PR20 `6c6151cc150a85e76ed8bb46eab387a147f06b81`, aguardar run desse SHA.



### CI do head integrado 6c6151c — 05/12/2026

Run #47550686545 iniciou para o head atual `6c6151cc150a85e76ed8bb46eab387a147f06b81`, ainda em compilação no último polling. Runs #47550658081 (94add91) e #47550665793 (06a597b) validam commits intermediários e permanecem preservados. Run #47550293541 (cf803e1) ainda estava em instrumentação. Aguardar #47550686545 para resultado do Worker integrado.



### Runs antigos encerrados após o JUnit fix parcial

#47549874988 (cd2fa7f) e #47549962870 (18843e2) também terminaram FAILURE na instrumentação com o mesmo `InvalidTestClassError` de LyravoxenAppGraphInstrumentedTest; ambos foram gerados antes do commit de correção JUnit cf803e1. O run #47550293541 (cf803e1) valida a correção de assinatura; o Worker integrado está em commits seguintes e será validado no head 6c6151c pelo #47550686545. Não misturar resultados de SHA diferentes.



### Matriz Lote A ampliada para 16 cenários

O documento `ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md` agora inclui OFF-REFRESH-15/16 para WorkManager: instalação nova com removed_count=0 e remoção de expirado com removed_count=1, ambos publicando no mesmo StateFlow do Application graph. A matriz original de 14 cenários foi ampliada para 16 após encontrar o Worker que criava store independente.



### CI integral verde — SHA cf803e1 — 05/12/2026

Run #47550293541 terminou SUCCESS. Relatórios baixados e parseados: 191 unitários +87 instrumentados API35=278/278; failures=0, errors=0, skipped=0. APK artifact #15944864251, 17.748.456 bytes, SHA-256 `2834957f1b2a58b01159fc939dd282cafcdc5369318ee55b45ea3f38fa7ad792`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15944849433. Este SHA `cf803e1` inclui correção JUnit, mas antecede integração final WorkManager. Resultado intermediário válido; não é ainda o head atual 6c6151c.



### Auditoria SAF Lote B

Picker de importação já usa `OpenDocument()` e tenta `takePersistableUriPermission`, mas ignora falha via `runCatching`. Lote B precisa tornar grant explícito antes de mover leitura para processScope e testar Activity recreation/perda de grant. Detalhe em `ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`.



### Teste de falha WorkManager adicionado — 05/12/2026

Novo teste `workerRetriesCorruptCatalogAndPreservesRecoverableAudioBytes` no PR #20: com JSON de catálogo corrompido, o Worker deve retornar RETRY, preservar o arquivo de áudio byte a byte e manter o catálogo para recuperação. Novo head `352acd2c680b890755044cea10076f8fd8456888`; run correspondente ainda aguardando aparecer/ser validado. A expectativa passa a 191 unitários +88 instrumentados=279/279, zero failures/errors/skipped; confirmar apenas pelo relatório real.



### Correção WorkManager: resolver Application via applicationContext — 05/12/2026

Run #47550686545 (SHA 6c6151c) compilou, mas dois testes Worker falharam porque `OfflineRequestCleanupWorker` fazia cast direto de `applicationContext` para `LyravoxenApplication`. O contexto fornecido pelo TestListenableWorkerBuilder pode ser um Context wrapper; corrigido para `applicationContext.applicationContext as LyravoxenApplication`. Novo head `3ecc4cc1f9cb3ffd6d18254480ee6820dfff45b4`; aguardar Actions. Não relaxar testes: os dois casos devem retornar SUCCESS e contagem correta; o corrupt catalog deve retornar RETRY e preservar bytes.



### Run da correção de contexto — #47551428325

Run #47551428325 está em execução para head `3ecc4cc1f9cb3ffd6d18254480ee6820dfff45b4`. No último polling: setup JDK17/SDK/Gradle concluído; compilação em andamento. O run #47551322481 valida SHA anterior 352acd2, antes da correção de applicationContext; preservar ambos.



### Diagnóstico seguro de retry Worker — head c489650

O catch do WorkManager agora registra apenas classe e mensagem da exceção (sem conteúdo de áudio ou URL), mantendo Result.retry. Isso permite identificar o motivo caso o cast de Application ainda falhe. Head atual `c4896501dc31ddde515871a852c3291b59e9a819`; run #47551428325 valida o commit anterior 3ecc4cc e #47551322481 valida 352acd2; aguardar novo run para c489650.



### Relatório detalhado #47550686545 — 05/12/2026

O run #47550686545 concluiu FAILURE na instrumentação API35: 87 testes executados, exatamente 2 falhas, ambas nos testes do OfflineRequestCleanupWorker (fresh install e remoção de expirado), porque Worker retornou Retry em vez de Success. As outras 85 verificações passaram; zero skipped. Causa provável isolada no acesso ao Application graph; corrigido o cast para `applicationContext.applicationContext` em 3ecc4cc. #47551428325 valida essa correção. O run #47551322481 testa o SHA anterior 352acd2. O head c489650 adiciona log seguro para esclarecer o tipo/mensagem de qualquer exceção remanescente.



## P0-03D Lote A — VALIDADO TECNICAMENTE — 05/12/2026

PR #20 (draft): https://github.com/jabesguitar/Lyravoxen/pull/20
Branch `draft/android-p0-03d-offline-refresh`; head `c4896501dc31ddde515871a852c3291b59e9a819`.

Run final #47551640067 SUCCESS. Relatórios baixados e parseados: 191 unitários +88 instrumentados API35=279/279; failures=0, errors=0, skipped=0. APK artifact #15946530581, tamanho 17.748.456 bytes, SHA-256 `dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports artifact #15945608576. Run #47551428325 também SUCCESS 279/279 no SHA 3ecc4cc, mas o head final c489650 é o que inclui diagnóstico do Worker.

Validações Lote A: serviço process-scoped/StateFlow/Mutex; refreshStrict com cleanup + readback sob lock; cancelamento do waiter sem cancelar trabalho do processo; readiness após refresh confirmado; falha de refresh não ACKada como sucesso; Worker WorkManager usa Application graph e atualiza snapshot; fresh install=0 expirados; remove 1 expirado; catálogo corrompido -> RETRY e preservação byte a byte; I/O fora da main thread; Activity recreation preserva identidade do serviço. Matriz 16 cenários. Nenhum XML alterado (9 XMLs auditados); build resource/Kotlin passou.

**Status:** tecnicamente validado; PR continua draft e NÃO foi mesclado. Não alegar hardware físico testado. P0-03D é hardening, sem pontos funcionais. Métrica global permanece 62,25%; crédito funcional desta conversa +2,50 p.p.; faltam +2,50 p.p. para meta +5,00.

**Próximo lote preparado:** P0-03D Lote B Save/Import Offline process-scoped. Plano em `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`; observação SAF: OpenDocument já tenta takePersistableUriPermission, mas ignora falha. Implementação do Lote B aguarda autorização explícita. Lote C/D também possuem planos; não implementar sem autorização.



### Lote B — auditoria Store aprofundada

Confirmado que openConnection limita 5 redirects e revalida HTTPS em cada destino; saveDirectAudio é idempotente para cópia íntegra não expirada; importAudio valida MIME/extensão e faz sniff, stream limitado, SHA-256, fsync e commit; falhas preservam cópia anterior. O plano B foi ampliado com testes de downgrade HTTPS→HTTP, host proibido, redirect loop, idempotência e recuperação da cópia antiga. SAF grant persistível continua risco explícito. Documento atualizado: `ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`.



## Checkpoint de continuidade — 2026-12-05

### P0-03D Lote A — fechado tecnicamente / próximo gate B
- PR #20 aberto e draft; branch `draft/android-p0-03d-offline-refresh`; HEAD `c4896501dc31ddde515871a852c3291b59e9a819`; base PR #19.
- CI run `47551640067` SUCCESS: 191 unitários +88 instrumentados API35=279/279; 0 failures/errors/skipped. APK 17.748.456 bytes; SHA-256 `dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Artifacts APK `15946530581`, reports `15945608576`.
- Preservar todos os runs anteriores do PR20. Não alterar head validado nem cancelar runs históricos. PR segue draft; sem merge automático.
- Lote B: desenho test-first revisado; **código aguarda autorização explícita**. Próxima ação permitida: auditoria read-only do desenho/base; implementação somente após aprovação do usuário.
- Lotes C/D permanecem desenhos preparatórios, dependentes da conclusão B e de autorização própria para cada mudança.
- Não creditar pontos funcionais ao hardening P0-03D sem peso pré-registrado; manter métrica anterior sem incremento automático.
- Prévia visual DeX gerada para discussão, não implementada no APK. Ver `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md` e `docs/assets/lyravoxen_dex_preview.png` (asset pode ser adicionado em commit documental separado).


## DeX visual direction e auditoria read-only do Lote B — 05/12/2026

- Documento criado: `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md` (commit d4b6d283abad52a36189fc3d248b4b48151b5738). A primeira prévia azul-claro/verde-água foi aprovada pelo usuário como referência-base; não descartar. Três alternativas apresentadas: Azul profundo/Titanium, Cristal/Aqua e Aurora/Rose. Escolha final pendente.
- As imagens PNG geradas nesta conversa permanecem no histórico, mas não foram commitadas como binários no Git. Não declarar que os PNGs já estão em docs/assets. O documento acima preserva as decisões e as paletas.
- Auditoria read-only do Lote B: `LyravoxenAppGraph` possui uma única propriedade lazy `offlineRequestStore` e `offlineLibraryRefreshService` que reutiliza o store e `processScope`. O service do Lote A já tem Mutex, StateFlow e IO dispatcher.
- `MainActivity.saveRequestOffline` e `importRequestOffline` ainda chamam o store diretamente em `Dispatchers.IO` e publicam listas locais; precisam migrar para mutações do serviço process-scoped no Lote B.
- SAF: `OpenDocument()` chama `takePersistableUriPermission` dentro de `runCatching` e ignora a falha, tanto no picker de pedido quanto no picker de áudio. O plano B já identifica isso. Tratar explicitamente o grant ou copiar imediatamente enquanto a permissão temporária ainda estiver válida; não deixar operação process-scoped depender de URI sem grant.
- `saveDirectAudio`/ `importAudio` já implementam streaming limitado, SHA-256, fsync, sniff de conteúdo, rename, readback do catálogo e preservação de cópia anterior em falha. `openConnection` limita redirects e revalida HTTPS a cada salto. Preservar esses contratos e expandir testes; não reescrever o store desnecessariamente.
- Nenhum código do Lote B foi alterado nesta etapa; gate de autorização explícita permanece conforme o plano. Não declarar teste novo nem avanço de CI.


### Auditoria de implementação do Lote B — 05/12/2026

- Plano B aprofundado em `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md` (commit `89b330b1543c09920e054c4b791e59a20252bd17`). Nenhum código B foi alterado.
- Confirmado no SHA verde c489650: AppGraph possui exatamente um OfflineRequestStore e serviço A que reutiliza esse store/processScope; serviço tem Mutex + StateFlow + IO, mas atualmente só expõe refresh. MainActivity ainda executa Save/Import no scope da Activity e atualiza listas locais. B deve migrar ambas para o serviço existente.
- Risco SAF source-backed: picker OpenDocument ignora falha de takePersistableUriPermission via runCatching antes de entregar URI. B deve exigir grant persistível confirmado ou capturar InputStream imediatamente, sem reter Activity.
- Novos cenários a acrescentar: .part órfão após process death; MIME audio/* com payload inválido/extensão desconhecida; Save/Import cancelados pelo waiter UI mas concluídos no processo; corridas por requestId; pós-commit/readback falho; redirects maliciosos e streams truncados/sem Content-Length.
- Cobertura já existente foi inventariada: integridade SHA/tamanho, backup/catálogo corrompido, falhas de commit mantendo áudio, purge/remove idempotentes, path externo e ContentResolver test provider. Preservar todas as assertions.
- Próxima etapa permanece aguardando autorização explícita para código B. DeX: documento visual `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md`; três alternativas e primeira direção aprovada como referência-base, seleção final pendente. PNGs não foram commitados; não afirmar que assets binários estão no repositório.


## Estado atual — P0-03D Lote B — 05/12/2026

- Usuário autorizou explicitamente implementação. PR #21 draft: https://github.com/jabesguitar/Lyravoxen/pull/21; branch `draft/android-p0-03d-lot-b-save-import`, base empilhada em PR #20 / `draft/android-p0-03d-offline-refresh`.
- Base do lote: SHA verde do Lote A `c4896501dc31ddde515871a852c3291b59e9a819`. PR #20 preservado; nenhum merge automático.
- Código inicial B implementado: Save/Import process-scoped via `OfflineLibraryRefreshService`, Mutex compartilhado com refresh, IO dispatcher, readback estrito e resultado Saved/Failed/RecoveryRequired. MainActivity delega mutações e SAF grant persistível é obrigatório.
- Testes novos cobrem import/readback, waiter cancellation, rejeição YouTube, concorrência por requestId e falha de readback pós-commit com preservação dos bytes.
- Runs iniciais CI do PR #21: #47553953090 (SHA inicial) e #47554011828 (SHA após ajuste SAF) em execução no último checkpoint; commits posteriores também aguardam associação de run. Não declarar verde até run do HEAD final concluir.
- Layout real da janela desktop: rail lateral esquerda + Header/MainPanel contextual à direita; compact usa Header + chips. Fundos aprovados e não reabrir. Documento `docs/ANDROID_DEX_WORKSPACE_VISUAL_DIRECTION_2026-12-05.md`.
- Próxima ação: acompanhar run do SHA HEAD, corrigir compile/instrumentation sem remover assertions; validar APK e relatórios. Depois fechar B tecnicamente e preparar Lote C em branch independente, sem aguardar passivamente nem mesclar PRs sem confirmação.


## Próxima sequência preparada após B — sem autorização de código antecipada

1. **P0-03D C — RemoveOfflineCopy + Media3:** gateway seguro para a mesma LocalAudioService/MediaSession; nunca criar ExoPlayer ou MediaSession paralelos. Remoção deve consultar estado real de reprodução, remover da fila antes dos bytes e falhar de modo recuperável se controller estiver indisponível. Plano detalhado já existente em `docs/ANDROID_P0_03D_LOT_C_REMOVE_MEDIA3_TEST_DESIGN.md`.
2. **P0-03D D — PlayOfflineCopy:** validar arquivo/TTL/SHA em IO e enviar MediaItem local idempotente para a mesma sessão. Preservar fila/repeat/auto-advance; plano em `docs/ANDROID_P0_03D_LOT_D_PLAY_OFFLINE_TEST_DESIGN.md`.
3. **P0-04 — DesktopWorkspace / Presentation parity:** a Activity secundária usa o DesktopWorkspace canônico (topbar, rail de ícones, painel central, painel Agora/Reprodução à direita e dock inferior). A Presentation fallback ainda recebe MainPanel legado de MainActivity. Unificar ambas as rotas em uma única composição/state source, preservar wallpapers aprovados, manter fallback API23–25 e validar teclado/mouse/hot-plug. Este lote é uma proposta técnica para preparar; não alterar código até autorização específica.

Não começar C/D/P0-04 enquanto B não estiver tecnicamente validado; preparar auditorias independentes em paralelo, sem interromper CI. Sugestões continuam pendentes de aprovação do usuário.


## Nova frente solicitada — DeX / catálogo geral de aplicativos — 05/12/2026

- Requisito do usuário: abrir YouTube, Chrome/navegador Google, WhatsApp e todos os aplicativos lançáveis disponíveis, diretamente pela experiência Desktop Space.
- Auditoria encontrou implementação parcial já existente: InstalledAppCatalog, DesktopLaunchableApp, ExternalDisplayAppLauncher e integração ExternalDesktopActivity/DesktopWorkspace. O Manifest usa queries limitadas por MAIN/LAUNCHER, sem QUERY_ALL_PACKAGES.
- Limite: Activity externa depende de suporte do Android/OEM e política de segurança; WindowManager controla janelas de terceiros. A UI atual não possui fallback integrado para abrir no display principal enquanto mantém desktop externo.
- Plano: `docs/ANDROID_DEX_UNIVERSAL_APP_LAUNCHER_PLAN.md`.
- Lotes propostos: DEX-APP-1 cobertura/testes; DEX-APP-2 fallback/multitarefa; DEX-APP-3 homologação multi-OEM; DEX-APP-4 refinamento da biblioteca.
- Não iniciar pacote de código DEX-APP sem autorização específica; o pedido atual confirma o requisito e autoriza preparar a proposta, não autoriza presumir todas as decisões de fallback.


## Frente ampliada — Lyravoxen Android Desktop Platform — 05/12/2026

Pesquisa registrada em `docs/ANDROID_DESKTOP_PLATFORM_RESEARCH_2026-12-05.md`. A meta passa a ser um ambiente desktop Android mais completo, não apenas um launcher que dispara apps.

Fatos verificados:
- O projeto compila SDK 37, minSdk 23, targetSdk 35 neste momento.
- Android 16 QPR3 oferece connected-display desktop windowing em dispositivos compatíveis; targetSdk36 e telas >=600dp precisam de avaliação para overrides de orientação/resizability.
- Android 17+ documenta elegibilidade desktop por display no AOSP, mas WMShell/WindowManager são infraestrutura do sistema, não APIs comuns de um APK.
- API pública `setLaunchDisplayId` começa na API 26 e depende de display/feature/política.
- Não existe API pública universal para forçar a orientação de outro app; usar compatibilidade nativa, letterbox/escala e fallback.
- Virtual display não autoriza automaticamente executar apps terceiros nele.
- Preservar sem root/Shizuku obrigatório e sem serviços pagos.

Projetos auditados: Taskbar (Apache-2.0; candidato a estudo/reuso), Dextop (GPL-3.0-or-later), Display Extend (GPL-3.0), MagicDesk (GPL-3.0), XDesk (GPL-3.0), FreeformShell (Apache-2.0, experimental/privilegiado), FranCastLauncher (Apache-2.0, Shizuku). Não incorporar GPL sem decisão de licença; não tornar Shizuku/root requisito.

Sequência:
- DEX-PLATFORM-0 capabilities report e policy matrix.
- DEX-PLATFORM-1 catálogo universal e testes.
- DEX-PLATFORM-2 janela horizontal e fallback.
- DEX-PLATFORM-3 shell desktop, Start/taskbar/recentes/favoritos e atalhos.
- DEX-PLATFORM-4 multi-display, hot-plug, teclado/mouse/touchpad.
- DEX-PLATFORM-5 Web/PWA e integração de intents/arquivos/clipboard.
- DEX-PLATFORM-6 Linux GUI experimental e isolado, não obrigatório no Lite.
- DEX-PLATFORM-7 certificação em emuladores e aparelhos reais.

A pesquisa e o plano estão registrados. A implementação de código desses lotes fica para a etapa de execução solicitada pelo usuário ao final desta conversa, preservando o Lote B em execução e sem misturar mudanças não relacionadas no mesmo PR.


Complemento: avaliar `libtaskbar` (Apache-2.0, leve, mas requer HOME role + Developer Options + permissões especiais) em spike isolado; não adicionar ao APK sem auditoria. Avaliar targetSdk36 em lote próprio devido às mudanças Android 16 para telas >=600dp; manter Lote B sem alteração de targetSdk enquanto CI está ativo.


Prioridade técnica adicional: avaliar Activity `CATEGORY_SECONDARY_HOME` para o DesktopWorkspace como launcher secundário nativo por display (Android 10+, quando OEM habilita system decorations). Prototipar separado e preservar fallback Presentation/ExternalDesktopActivity. Activity precisa permitir múltiplas instâncias; sistema/OEM controla seleção e elegibilidade. Referência AOSP no documento de pesquisa.


## DEX-PLATFORM-0 — primeiro spike implementado

- PR #22 draft: https://github.com/jabesguitar/Lyravoxen/pull/22
- Branch `draft/android-desktop-platform-secondary-home`, stacked sobre PR #21.
- Alias CATEGORY_SECONDARY_HOME → ExternalDesktopActivity; sem CATEGORY_HOME; launchMode target singleTop.
- Teste instrumentado de Manifest cobre descoberta/target/exported/launchMode/isolamento do HOME primário.
- Documento de spike: `docs/DEX_PLATFORM_0_SECONDARY_HOME_SPIKE.md`.
- Aguardar CI, emulador secundário com system decorations e aparelhos físicos antes de expandir.


## DEX peripheral center — 2026-12-05
O usuário aprovou expressamente usar o próprio celular como teclado e touchpad do Desktop Space, mantendo teclado/mouse físicos com detecção automática e escolha manual entre Auto / Físico / Telefone / Misto. Também solicitou saída de áudio pelo fone do celular e uso opcional de microfone, câmera, sensores, bateria, vibração, USB OTG, clipboard e transferência de arquivos para reduzir hubs. Arquitetura completa em `docs/ANDROID_DESKTOP_PERIPHERAL_CENTER_PLAN_2026-12-05.md`.

Ordem: DEX-PLATFORM-0b capability report; catálogo DEX-PLATFORM-1; DEX-INPUT-1 touchpad/teclado virtuais pelo telefone; DEX-INPUT-2 auto-detecção/seleção física; DEX-AUDIO-1 inventário de saída preservando única Media3; DEX-PLATFORM-2 janelas/fallback; shell/taskbar/workspaces; DEX-PLATFORM-4 multi-display/hotplug; DEX-DEVICE-1 sensores/mic/câmera/USB; Web/PWA; Linux experimental isolado; matriz física; experimento targetSdk36 isolado. Não exigir root/Shizuku, não usar APIs pagas, minSdk23, não alegar HID ou injeção universal de toque em apps terceiros. Não copiar GPL sem decisão formal. Reutilizar `ExternalInputDeviceMonitor` e a única sessão Media3.

### CI verificada dos HEADs atuais
- PR #21 SHA `7cec0d5f3367e141010ec69e9fb5bafdd7a11a47`, run `47556493667` SUCCESS: 191 unitários + 93 instrumentados, zero falhas/erros/ignorados; APK artifact `15948387667`, ZIP 17.056.215 bytes, SHA256 `b733239e481a68f85ef4d1cd0394f854d4580f221824595921a18e9fe678ee61`.
- PR #22 SHA `d4d69c11dd0aa6318519f240f850396840e7d094`, run `47556708848` SUCCESS: 191 unitários + 95 instrumentados, zero falhas/erros/ignorados; APK artifact `15947948272`, ZIP 17.056.345 bytes, SHA256 `284b84d7e34fe8e622c0e109a36723ee44205ece534115a150c69cd2dcfe375b`.
- #22 inclui 2 testes instrumentados Secondary HOME: alias resolvido e sem CATEGORY_HOME primário. Não é homologação física/OEM.
- PRs #21/#22 permanecem draft e stacked; não mesclar automaticamente. Lote B não deve receber targetSdk36.

### Ajuste técnico de áudio — Android público
AudioManager.getDevices(GET_DEVICES_OUTPUTS) e getAudioDevicesForAttributes(AudioAttributes de media) podem inventariar/prever rotas. Não usar setCommunicationDevice para música: essa API é para comunicação/voz/vídeo. Não usar APIs @SystemApi/ocultas MODIFY_AUDIO_ROUTING. Avaliar MediaRouter/Media3 e comportamento real do player já único; se a escolha manual não puder ser garantida por APIs públicas, expor status/atalho de configuração do sistema em vez de prometer roteamento forçado.


## Métrica DeX separada — critério de medição (05/12/2026)
Não reutilizar global Android 62,25% como progresso da plataforma DeX. Uma matriz inicial com 10 frentes e pesos somando 100% foi proposta no final de `docs/ANDROID_DESKTOP_PERIPHERAL_CENTER_PLAN_2026-12-05.md`; é proposta de medição, não percentual oficial até aprovação do denominador. CI #22 prova manifest/secondary-display emulator spike, não desktop completo ou OEM physical certification. #23 não recebe crédito até CI verde e revisão do APK.


## Lote DEX-INPUT-1 e DEX-AUDIO-1 — matrizes prontas
Especificações e testes foram adicionados em docs/ANDROID_DESKTOP_PERIPHERAL_CENTER_PLAN_2026-12-05.md. Preparação somente, sem implementação/crédito: modos AUTO/PHYSICAL/PHONE/MIXED, touchpad + IME/atalhos, token/pairing, lifecycle, testes; áudio lê rota MediaAttributes/AudioManager e respeita MediaRouter/Media3, mantendo única sessão. Nunca usar setCommunicationDevice para música. Enquanto CI #47558868487 valida o SHA anterior, não enviar código Android na branch ativa.
## Fila multiapp — preparação concluída (05/12/2026)
- DEX-APP-1 catálogo universal: PackageManager visibility, launcher intent, estados de erro, preflight para display, favoritos/recents Lyravoxen, sem prometer todos os componentes/perfis.
- DEX-PLATFORM-3 shell/taskbar/workspaces: somente HOME quando system decorations/system HOME realmente delegarem; DesktopWorkspace continua interno/canônico; não alterar wallpaper aprovado.
- DEX-PLATFORM-4 multi-display: DisplayManager/InputManager listeners lifecycle-bound, sessões separadas, validação/hotplug/reconnect, nunca assumir ID estável.
- DEX-PLATFORM-5 Web/PWA: HTTPS/allowlist, user intent, sem instalação silenciosa/JS bridge ampla.
- DEX-PLATFORM-6 Linux: opcional e desabilitado no Lite, módulo separado, ABI/GPU/thermal/licenças auditadas, no mandatory root/Shizuku.
- DEX-PLATFORM-7 homologação física: Moto G32, G9 Play, G7 Play, Xiaomi Note13 e Samsung 2018 ainda a identificar. Resultado por capability WORKS/PARTIAL/UNSUPPORTED/NOT TESTED.
- Matriz, arquitetura e testes nos documentos `docs/ANDROID_DESKTOP_PERIPHERAL_CENTER_PLAN_2026-12-05.md`; proposta, não implementação, sem crédito.
 
## PhoneBox lots added — 05/12/2026
PBOX-0 architecture plan created at docs/ANDROID_PHONEBOX_MODULE_PLAN_2026-12-05.md. User-requested optional module for phone-as-resource/storage hub. PBOX-1 internal-only dashboard + quota; PBOX-2 SAF/document provider support and persistent URI grants; PBOX-3 streaming library catalog/expiry/dedup; PBOX-4 DesktopWorkspace handoff; PBOX-5 optional SD/USB status/hotplug; PBOX-6 secure local network transfer only after threat model. PhoneBox Lite stays small and no background scan. Storage is not magically expanded: actual capacity is internal + supported external sources. Preserve minSdk23 and single Media3 session. This commit is docs-only; Android code run 47559962646 is on code SHA 1f492b14867e61258fc9fe5c2745a37b1c81526e and does not include this documentation commit.


## Rodada DeX + PhoneBox — checkpoint 05/12/2026 16:55 BRT

### Preservação das frentes existentes
- PR21 permanece draft: draft/android-p0-03d-lot-b-save-import.
- PR22 permanece draft: draft/android-desktop-platform-secondary-home.
- PR23 permanece draft: feature/android-dex-platform-0b-capabilities. Nenhum merge automático foi executado.

### Evidência PR23 / DEX-PLATFORM-0b
- SHA d23db57577a3ae39cfc844ddd03fe109b23eb169; run 47560396236 SUCCESS.
- Relatórios conferidos: 199 unitários + 98 instrumentados = 297; 0 falhas, 0 erros, 0 ignorados.
- APK artifact 15950008500; ZIP SHA256 0fb671bd888620c933b6c559fd53793b1ecacf2afd4525bceebcc1ba4da486ec; APK SHA256 f1862feceb8ada5a3b23dbe318d4dd0d097a285de2d8d8ee5ed56296b1f11ffe.
- DEX-PLATFORM-0b tem código, relatório integrado em AndroidDisplayDiagnostics e HelpScreen com ação explícita, política e testes CI. Isso valida capability reporting/fallback em emulador, não seleção Secondary HOME por OEM nem compatibilidade universal.

### Novos lotes publicados
- PR24 PBOX-1 quota policy: branch feature/android-phonebox-pbox1, SHA 19c6a81445549f1ed8e0537d86c6b61adc365440, run 47561639538 SUCCESS. Relatórios: 208 unitários + 98 instrumentados = 306, zero falhas/erros/ignorados. APK artifact 15949559908, ZIP SHA256 4d64bb3b331a6590b0a36b9cc62576311231d5ab9f2eddc08734b5199b77099f; APK SHA256 2eb773f95ba33342eae97641ddbd8f2948ccd5b3c77067a4eb77237636c8b1be.
- PR25 DEX-APP-1A catálogo: branch feature/android-dex-app1-catalog-refresh, HEAD 4e4f159a4ca4145dd5da76f5dc247ed458c88a57. Run 47561750489 falhou por imports ausentes (Intent/InstalledAppCatalogPolicy); correção publicada. Run 47561992204 #546 compilou com sucesso e instrumentação está em andamento. Não creditar ainda.
- PR26 PBOX-1B dashboard: branch feature/android-phonebox-pbox1-dashboard, HEAD bff794d715cf2a86560700cec3d09f1fc1594a3b. Run 47561848258 falhou por função Compose local/escopo incorreto; estrutura corrigida. Run 47562102996 #547 compilou com sucesso e instrumentação está em andamento.
- PR27 PBOX-2 SAF: branch feature/android-phonebox-pbox2-saf, HEAD c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; run 47562161893 #548 em andamento.
- PR28 PBOX-3A streaming + SHA-256: branch feature/android-phonebox-pbox3-stream-integrity, HEAD 3ba8dbab745ddda023313c6dcf664b1ad639647a; run 47562232694 #549 em andamento.
- PR29 PBOX-3B deduplicação/TTL policy: branch feature/android-phonebox-pbox3-catalog-expiry, HEAD da2a5bebdcabb5f8788c7360380ba754aa014ee5; run 47562311447 #550 em andamento.

### Métrica separada
O 62,25% continua sendo a métrica antiga do aplicativo Android geral e não foi reaproveitada como progresso DeX. A matriz DeX de 100 pontos permanece proposta. DEX-PLATFORM-0b passou CI e representa 8 pontos no denominador proposto; o projeto DeX não deve ser anunciado como 70% nem como 70% completo. Até aprovação explícita do denominador, progresso oficial DeX permanece “não classificado”; valor indicativo pela matriz proposta: 8/100 pontos validados, sem crédito OEM físico para DEX-PLATFORM-0.

### Próximas ações
1. Concluir instrumentação/APK/relatórios dos runs 546–550, corrigir qualquer falha sem remover assertions.
2. Completar DEX-APP-1 com favoritos/recentes, fallback explícito para telefone e atualização de lifecycle.
3. PBOX-3C: persistência do catálogo e integração com TTL já existente da OfflineLibrary; nunca expirar originais ou itens protegidos.
4. PBOX-4: ações de arquivos no DesktopWorkspace canônico.
5. DEX-INPUT-1/2, DEX-AUDIO-1, DEX-WINDOWS-2, DEX-SHELL-3, DEX-MULTI-4.
6. Homologação física em Moto G32/G9/G7, Xiaomi Note 13 e Samsung 2018 (modelo a identificar).

### Restrições mantidas
minSdk 23; targetSdk 35 durante esta validação; targetSdk 36 somente em experimento isolado; uma sessão Media3; DesktopWorkspace canônico; sem root/Shizuku obrigatório, sem API paga, sem cópia GPL sem decisão de licença. PhoneBox Lite continua interno e leve; Expanded é opcional. Nenhuma PR mesclada automaticamente.


## Correção de auditoria — integração do preflight DEX-PLATFORM-0b (05/12/2026)
Na revisão de código após o run 47560396236, foi detectado que AndroidDisplayDiagnostics chamava DesktopCapabilityReportReader sem fornecer launchPreflightByDisplay. Portanto o relatório aparecia na UI e tinha 297 testes aprovados, mas a capacidade de iniciar Activity por display elegível permanecia UNKNOWN e o backend poderia cair em Presentation mesmo quando o preflight público pudesse ser consultado. Não considerar o DEX-PLATFORM-0b integralmente fechado nem creditar os 8 pontos propostos ainda.

Correção publicada em PR30, branch feature/android-dex-0b-launch-preflight, SHA c392c0818d736ee572903312156697393c7a2675, run CI ainda aguardando. Agora enumera displays elegíveis e chama ActivityManager.isActivityStartAllowedOnDisplay via DesktopCapabilityReportReader; API 26–28 continua UNKNOWN; Secondary HOME continua UNKNOWN até observação confiável do sistema/OEM. Só após CI deste SHA e revisão dos relatórios reavaliar o gate 0b.

Métrica: global Android 62,25% continua separada. Métrica oficial DeX continua NÃO CLASSIFICADA; matriz 100 pontos é proposta. O valor 8/100 não deve ser exibido como progresso validado até o PR30 passar. Não declarar 70%.


## Continuidade da rodada — novos lotes DEX (05/12/2026, atualização posterior)

- PR30 DEX-PLATFORM-0b preflight por display: branch feature/android-dex-0b-launch-preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd. Run 47562683907 #555 QUEUED no último check. Commit anterior c392c0818d736ee572903312156697393c7a2675 run 47562569398 #552 em andamento; df1509cf0f6c6f9d290e1fdfbe10072c3e447b44 run 47562663071 #554 em andamento. Não usar SHA anterior como validação do HEAD atual.
- PR31 DEX-APP-1B recents: branch feature/android-dex-app1-recents, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento. Histórico local de 12 pacotes, newest-first, aplicado apenas após lançamento externo confirmado; grid ordenado recentes primeiro. Favoritos e fallback de display ainda faltam.
- PR25 DEX-APP-1A continua run 47561992204 #546 em instrumentação após compilação verde. PR26 PBOX-1B run 47562102996 #547 em instrumentação após compilação verde. PR27 PBOX-2 run 47562161893 #548 em instrumentação após compilação verde. PR28 PBOX-3A run 47562232694 #549 em instrumentação após compilação verde. PR29 PBOX-3B run 47562311447 #550 em instrumentação após compilação verde; o commit docs-only posterior tem run 47562623303 #553.
- PR24 PBOX-1 é o único lote PhoneBox novo integralmente CI-validado até aqui: run 47561639538 #542 SUCCESS; 208 unitários + 98 instrumentados; APK gerado e hash documentado.

### Critério de métrica atualizado
DEX-PLATFORM-0b não deve receber ainda os 8 pontos propostos: a revisão encontrou ausência de launchPreflightByDisplay no caminho do diagnóstico. PR30 fecha essa lacuna com preflight público por display e JSON por display. Até o run #555 passar, DeX oficial permanece NÃO CLASSIFICADO e 70% não pode ser declarado. O 62,25% geral Android permanece separado.


## Auditoria de lotes CI concluídos — 05/12/2026

### APKs e relatórios conferidos manualmente
- PR25 DEX-APP-1A, SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57, run 47561992204 #546 SUCCESS: 203 unit + 99 instrumentados = 302, 0 falhas/erros/ignorados. APK artifact 15951156502, ZIP SHA256 3297e02464eaccd2be49bb7c7911b2f10077a78cdb3837e0956366da65c655b3, APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B, SHA bff794d715cf2a86560700cec3d09f1fc1594a3b, run 47562102996 #547 SUCCESS: 208 unit + 99 instrumentados = 307, 0 falhas/erros/ignorados. APK artifact 15951301289, ZIP SHA256 afa5099445b3f6d1ee725b59b26f751278e7fa64615899aae5250064ac2110a7, APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 SAF, SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0, run 47562161893 #548 SUCCESS: 212 unit + 100 instrumentados = 312, 0 falhas/erros/ignorados. APK artifact 15950642351, ZIP SHA256 64d097f01e1d928f64ce1a7fb3e17ce4833b16e9bc59d4f80166d9021d1cfb81, APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A stream + SHA256, SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a, run 47562232694 #549 SUCCESS: 217 unit + 100 instrumentados = 317, 0 falhas/erros/ignorados. APK artifact 15950661765, ZIP SHA256 d5768ec8ee2cb06527184c55857996a02820a230cb6c9ab94e78538066bce208, APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B dedup/expiry policy, SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5, run 47562311447 #550 SUCCESS: 223 unit + 100 instrumentados = 323, 0 falhas/erros/ignorados. APK artifact 15950198565, ZIP SHA256 2f07f2000be82eaafd9a78a2b2c01aeba084fff47045249dc68653cb03ee1f31, APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.

### Lotes ainda em validação
- PR30 DEX-PLATFORM-0b per-display launch preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd, run 47562683907 #555 em andamento; versões anteriores c392 (#552) e df1509 (#554) também foram iniciadas. Somente o SHA mais novo poderá validar o HEAD atual.
- PR31 DEX-APP-1B recent apps, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento.
- PR32 PBOX-3C catálogo atômico, HEAD aaa08838923bb983fe7d93605bb6c5c84c760d9b, run 47563087616 #558 em andamento.
- PR29 docs-only HEAD atual contém correções de continuidade; o run #550 valida o SHA de código da PR29 antes da atualização documental, sem alterações Kotlin depois dele.

### Métrica
O Android geral permanece com seu número histórico de 62,25%; ele não é uma métrica DeX. DeX continua oficialmente NÃO CLASSIFICADO porque a matriz de pesos é proposta e DEX-PLATFORM-0b ainda aguarda o preflight público por display no PR30. Não declarar 70% nem atribuir os 8 pontos propostos antes da CI do SHA 4cca419c.


## Validação confirmada após conclusão dos runs — 05/12/2026

### Lotes concluídos com APK + relatórios inspecionados
- PR25 DEX-APP-1A — run #546 / 47561992204 SUCCESS; SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57; 203 unit + 99 instrumentados = 302; APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B — run #547 / 47562102996 SUCCESS; SHA bff794d715cf2a86560700cec3d09f1fc1594a3b; 208 + 99 = 307; APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 — run #548 / 47562161893 SUCCESS; SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; 212 + 100 = 312; APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A — run #549 / 47562232694 SUCCESS; SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a; 217 + 100 = 317; APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B — run #550 / 47562311447 SUCCESS; SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5; 223 + 100 = 323; APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.
- PR30 DEX-PLATFORM-0b preflight — run #555 / 47562683907 SUCCESS; SHA 4cca419c480bfbdf35338cc03e12a168ac9b34bd; 199 + 98 = 297; APK SHA256 57f1da8343f7e887b4f1d5a9ac150abb897db126b71a59b670d1de2b9557b72b. Report JSON inclui resultado por display; API <26 UNSUPPORTED, API 26–28 UNKNOWN, API 29+ usa ActivityManager público. Secondary HOME continua UNKNOWN.

Todos os resultados acima têm 0 falhas, 0 erros e 0 testes ignorados. Os APKs e relatórios foram baixados dos artefatos correspondentes e os hashes dos APKs extraídos foram calculados localmente.

### Ainda em andamento
- PR31 DEX-APP-1B recents: run #556 / 47562895138, SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 valida SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; atualização documental HEAD 8f22dca856e2c4de5052fd8e152fd28427b91d37 em run #559 / 47563303030.
- PR33 DEX-APP-1C favoritos: run #560 / 47563461667, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84.

### Métrica honesta
DEX-PLATFORM-0b agora cumpre o lote de 8 pontos na matriz DeX proposta, após PR30 SUCCESS. Isso é 8/100 pontos propostos, não 70%. O progresso oficial DeX permanece não classificado até aprovação do denominador. O 62,25% Android geral continua isolado e não é reutilizado. Não houve homologação física de OEM, USB-C/HDMI, DeX-like behavior, multi-window ou third-party app windows.

### PhoneBox
PBOX-1, PBOX-1B, PBOX-2, PBOX-3A e PBOX-3B passaram CI integral e geraram APK. PBOX-3C aguarda CI. Catálogo e política não autorizam ainda exclusão automática; falta integração end-to-end do copy transaction com TTL da OfflineLibrary. PBOX-4, PBOX-5 e PBOX-6 permanecem pendentes.


## DEX-APP-1C — novo lote em CI (05/12/2026)
PR33 aberto em draft: branch feature/android-dex-app1-favorites, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84, run 47563461667 #560 em andamento. Inclui painel de favoritos no celular, busca MAIN/LAUNCHER, favoritos locais por pacote, prioridade favorites > recents > alphabetical e listener de SharedPreferences limitado ao lifecycle STARTED da ExternalDesktopActivity. Testes unitários e instrumentado adicionados. Não declarar validado até APK/relatórios do SHA atual. PR31 DEX-APP-1B continua em run #556; PR25 DEX-APP-1A passou #546.


## Correção CI DEX-APP-1C — 05/12/2026
O run #560 / 47563461667 do SHA f2332aa4f2825d146eb19016c542ae6ef5996a84 falhou em um teste unitário: a política adicionava novo favorito ao fim, enquanto a expectativa de prioridade recente era inserir no início. A implementação foi corrigida no SHA 793aefcb34d02543391db0895ecde3d1b72a087e para colocar o favorito recém-adicionado no início. Novo run #563 / 47563745611 está em andamento. Não creditar PR33 antes da validação integral deste novo SHA. O restante das assertions foi preservado.

PR31 #556 e PR32 #558/#559/#562 permanecem em validação instrumentada. PR32 código atual ainda é o mesmo SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; commits posteriores são documentação e têm execuções próprias.


## Evidência final adicional — PR31/PR32 (05/12/2026)
- PR31 DEX-APP-1B recent apps: run #556 / 47562895138 SUCCESS no SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3; 207 unitários + 100 instrumentados = 307, zero falhas/erros/ignorados. APK artifact 15950688606; ZIP SHA256 e0b6088c36556e6b2033d03653a1e9c58db42d063d3f47cbc6a37c450aedd4e3; APK SHA256 e95f07d3eb33112e36f6786327b2e562410d79b03a27914d3dc4db9e5fbe042d.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 SUCCESS no SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; 223 unitários + 104 instrumentados = 327, zero falhas/erros/ignorados. APK artifact 15950783434; ZIP SHA256 19aedc6fea6b10a026ee597d598388ed1b952472f6bb5ec564dca2e2e6ece06d; APK SHA256 1f604b201c3e8131ce58422dd0b6dcf3dd485526a12de8da77aaa8ce7e395f84.
- PR32 HEAD documental atual é feac74cb0482327c3f8fdfba0fff96ebbc1af0a1; commits posteriores ao SHA aaa088 são apenas docs. Run #562 valida atualização de documentação; não altera o APK/código já validado.
- PR33 DEX-APP-1C: run #560 falhou em um teste de ordenação de favorito recém-adicionado. Correção publicada em SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 em andamento. Não creditar PR33 ainda.

Resumo dos lotes agora CI-validados: PR23, PR24, PR25, PR26, PR27, PR28, PR29, PR30, PR31 e PR32. PR33 segue pendente. Todos os 10 lotes concluídos tiveram APK e relatórios inspecionados; nenhuma PR foi mesclada.


## Atualização de continuidade — rodada de expansão DeX + PhoneBox (05/12/2026, checkpoint posterior)

### Novos lotes com CI + APK + relatórios inspecionados
- PR33 DEX-APP-1C favoritos — SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 / 47563745611 SUCCESS; 208 unitários + 100 instrumentados = 308; zero falhas/erros/ignorados; APK SHA-256 6af628e69049e3f77f957cd9edf2f2c519d22c424c0903e35208de57d9c869a5.
- PR34 PBOX-3D OfflineLibrary → PhoneBox catalog — SHA 1228c6b86b08581a44bc8dc8e0948d656f6d9425; run #567 / 47565266238 SUCCESS; 224 + 106 = 330; APK SHA-256 847b27bfcc674316ab68e5b9d473daa023f88d3b85cdb57d8f9a4acfc665007e.
- PR35 DEX-INPUT-1A — SHA 317f9edf66791dce12990767b863469d1e9d2512; run #573 / 47566327816 SUCCESS; 214 + 101 = 315; APK SHA-256 2ac16e7dc3fd280e62ebfda43a4b6c81077ab1a1fc2b39daa92a8ce36d7212b2. Implementa modos AUTO/PHYSICAL/PHONE/MIXED, inventário físico lifecycle-bound, touchpad de navegação e texto IME restrito ao Lyravoxen.
- PR37 PBOX-4A DesktopWorkspace — SHA f6ade308147e9f13d02c4e98753ed09a44bc2827; run #570 / 47566057305 SUCCESS; 224 + 107 = 331; APK SHA-256 7aebcca1e8acecb66edeffb0ff91a4956ffec00c4c99a64fbc60f001863c6d6e.
- PR38 PBOX-5A reconexão SAF/hotplug — SHA a4c7c953347cdb4c4d34a5c95041a9989eed550d; run #574 / 47566485026 SUCCESS; 225 + 108 = 333; APK SHA-256 e8dd449f0f9977b6413399ff6b5dd83e2737c122a7b96cf0e9133962572c873c.

Os cinco runs acima tiveram zero falhas, erros ou testes ignorados. Artefatos e APKs foram baixados; hashes foram calculados sobre os APKs extraídos.

### PRs abertas e validação pendente
- PR36 DEX-AUDIO-1A — branch feature/android-dex-audio1-route-inventory, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6; ainda sem run CI associado na última consulta. Não creditar.
- PR39 PBOX-6A pairing seguro — branch feature/android-phonebox-pbox6-secure-pairing, HEAD ed14976a94dbc325168d484ad685e3e072ec6d35; run #577 / 47566870726 em instrumentação. Não creditar antes do APK/relatório do SHA atual.
- PR40 DEX-INPUT-1B ponteiro do celular — branch feature/android-dex-input1b-phone-pointer, HEAD 54c58832579d6ea0a0a7cf693022ae899dfd431e; run #576 / 47566816999 em instrumentação. Não creditar antes do APK/relatório.
- PR41 PBOX-5B exportação SAF — branch feature/android-phonebox-pbox5b-saf-export, HEAD 38584325fb196de24f2010d8ceb6c5e15e5a6543; run #582 / 47567243064 em instrumentação. Run #578 falhou antes em dependência indevida de PhoneBoxSharePolicy; corrigido removendo a dependência e definindo limite local de exportação. A nova execução precisa validar o HEAD atual.
- PR42 DEX-APP-1D fallback explícito para abrir app no celular — branch feature/android-dex-app1-phone-fallback, HEAD 68f11250731d6e2e952e980af41b678ffe46f47e; sem CI associado na última consulta. Não creditar.

### Escopo funcional entregue nesta rodada
- PBOX-3D: catálogo PhoneBox espelha snapshots verificados da OfflineLibrary; OfflineRequestStore continua autoridade de TTL e exclusão.
- PBOX-4A: PhoneBox aparece no DesktopWorkspace canônico como painel de cota, espaço, integridade e status SAF.
- PBOX-5A: observação de reconexão sem polling, com estados distintos PERMISSION_REVOKED e TEMPORARILY_UNAVAILABLE.
- PBOX-5B: exportação streaming para árvore SAF, SHA-256, limite de bytes, rollback do destino se falhar e origem interna preservada; botão adicionado à Biblioteca Offline.
- PBOX-6A: token de pareamento efêmero, expiração, nonce anti-replay e política de conteúdo; ainda não existe servidor de rede nem transferência de bytes.
- DEX-INPUT-1A/1B: controle por gestos/teclado IME e ponteiro limitado ao DesktopWorkspace; não injeta eventos em apps terceiros.
- DEX-AUDIO-1A: inventário público de saídas e handoff para configurações do Android; não presume rota selecionada nem força roteamento.
- DEX-APP-1D: fallback explícito para display principal após bloqueio no display externo; aguarda CI.

### Métrica e meta de 70%
A métrica oficial DeX continua NÃO CLASSIFICADA até o denominador/pesos serem formalmente aprovados. O 62,25% do Android geral não é reutilizado. Os 8 pontos de DEX-PLATFORM-0b continuam sendo 8/100 da matriz proposta, não 70%. Os novos lotes com CI aprovada demonstram avanço de implementação, mas não homologam comportamento OEM, apps de terceiros, USB-C/HDMI, áudio Bluetooth/USB/HDMI ou janelas multi-app em aparelhos físicos. Não declarar 70% sem scorecard aprovado e evidência por critério.

### Próximas ações prioritárias
1. Concluir runs #577, #576 e #582 e obter run para PR36/PR42.
2. Corrigir qualquer falha sem retirar assertions; baixar APK/relatórios e calcular SHA do APK.
3. PBOX-5B: testar exportação com SAF provider real em SD/USB e validar rollback/duplicata.
4. PBOX-6B: somente depois, implementar transporte local criptografado autenticado, limites e consentimento explícito; não abrir HTTP simples.
5. DEX-INPUT-1C: hit-testing de conteúdo interno e integração de teclado com mais campos Lyravoxen.
6. DEX-WINDOWS-2, DEX-SHELL-3, DEX-MULTI-4 e homologação física continuam pendentes.

Nenhuma PR foi mesclada automaticamente. PR21, PR22, PR23 e PR24–PR42 permanecem preservadas.

---

## Atualização de continuidade — 05/12/2026 — retomada DeX + PhoneBox (PR36–PR47)

### Regras preservadas
- PR21 até PR44 permanecem abertas e não mescladas; PR45, PR46 e PR47 também são drafts independentes.
- Nenhuma alteração em main; nenhum merge automático; nenhum escopo Windows/PC, ArteMica ou quizzes.
- APK Android apenas, minSdk23, JDK17, targetSdk35 neste conjunto; sem root/Shizuku obrigatório, sem serviço/API paga.
- Originais e referências SAF nunca podem ser excluídos automaticamente pelo PhoneBox.

### Estado auditado na sessão
- PR36 DEX-AUDIO-1A: HEAD af31f2f29b470b1bac1474296ff828c84a44f26c. Não foi localizado workflow/check run associado ao HEAD pelos endpoints de runs/checks consultados. Continua PENDENTE; não atribuir a ele testes de outros PRs. Código inventaria saídas públicas e faz handoff às configurações do Android; não força rota musical e preserva a única sessão Media3.
- PR42 DEX-APP-1D: HEAD 48982e936dd56081c5770a8f14ec331dd5204611; run #589 / 47568234048 SUCCESS. XML: 100 unitários + 100 instrumentados = 200/200, 0 failures/errors/skipped. APK artifact 15953268081 baixado; ZIP 17.085.685 bytes, SHA-256 9d471ef8c5cdb0577f14af1979fbafd178f8fa256f5449026b5cb37d924b2313; APK extraído 17.781.330 bytes, SHA-256 946feaae50dc6eb872ab21d0b418f325b2c22e3f2856598326f754761b8d8aff. Fallback explícito abre app no display principal somente após escolha do usuário quando o display externo bloqueia/não suporta.
- PR43 DEX-WINDOWS-2A: HEAD 1ae18e52afa9a4f7907a9f218ba076100e950a41; run #590 / 47568264240 FAILURE. Compilação principal e unitários passaram; falha única em 102 instrumentados: teste readerReportsPublicActivityStateAndStableDisplayId consultava ActivityScenario já destruído. Nenhuma APK gerada.
- PR44 PBOX-6B: HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605; run #587 / 47568025908 SUCCESS. XML: 100 unitários + 113 instrumentados = 213/213, 0 failures/errors/skipped. APK artifact 15953168075 baixado; ZIP 17.121.262 bytes SHA-256 547cb553b1c48556f320bb23210314a965daceed5840ffae67cd521e62b074f5; APK extraído 17.830.479 bytes SHA-256 360b327e96022f8487de9a8f78e3917b27581a526abb6aa4c7c688151a2b4414. Codec AES-256-GCM + HKDF-SHA256; não abre socket nem transfere arquivos.
- PR45 follow-up de PR43: branch feature/android-dex-windows2-capabilities-ci590-fix; SHA 3ef79000209de848ff0b3b4eadb36ddb5e96cdbe. Ajustou o teste para capturar displayId/apiLevel/summary enquanto Activity viva e executar as mesmas três assertions após fechamento do cenário; nenhuma assertion removida. Run #591 / 47569274104 tentativa 1 falhou antes da compilação ao resolver AGP 9.1.1 (plugin marker indisponível nos repositórios). AGP 9.1.1 já estava nas bases PR42/PR43 e PR45; a comparação mostra PR45 alterou apenas o teste. Solicitado rerun somente dos jobs falhos; última consulta: attempt 2 IN_PROGRESS. Não fazer push enquanto attempt 2 roda.
- PR46 PhoneBox PBOX-6C design: branch feature/android-phonebox-pbox6c-local-transport, base PR44 exata b31996f9c196298f4bbb154b9c3d5cd8cd00c605, HEAD 8e2565309136f6c98e241380a98f090318590a14. Dois documentos: PHONEBOX_PBOX6C_LOCAL_TRANSPORT_DESIGN.md e PHONEBOX_PBOX6C_THREAT_MODEL.md. Somente documentação, sem código/soquete/CI funcional e sem crédito.
- PR47 DEX-INPUT-1C plan: branch feature/android-dex-app1d-input-followup, base PR42 exata 48982e936dd56081c5770a8f14ec331dd5204611, HEAD e0ef56b2f139605296c943d2f773150bac6734cb. Documento DEX_INPUT_1C_DESKTOP_FIELD_BRIDGE_PLAN.md; documentação apenas.

### Segurança PhoneBox — bloqueio explícito
- O Manifest ainda usa android:usesCleartextTraffic=true. PBOX-6C não pode abrir transporte enquanto isso não for auditado.
- Projeto: listener zero por padrão; opt-in por sessão; interface LAN selecionada/validada; TLS mútuo e confirmação de fingerprint nos dois aparelhos; AES-GCM de PR44 como envelope adicional; um peer/transferência; timeouts; frames 64 KiB padrão/1 MiB hard cap; 100 MiB total inicial; apenas APP_MANAGED_COPY verificada; nunca enviar USER_ORIGINAL/PROVIDER_REFERENCE; streaming para .part privado, SHA-256, fsync e promoção atômica; nunca apagar origem; cancelamento/revogação/process death seguros.
- Próximo passo antes de PBOX-6C código: auditar endpoints remotos existentes e política cleartext/HTTPS com testes de migração, em PR separada. Nada de HTTP simples ou listener sempre ativo.

### Métrica e progresso
- Global Android aceito permanece 62,25%; não atribuir progresso DeX como se fosse a métrica geral.
- Métrica DeX continua NÃO CLASSIFICADA: a matriz de 100 pontos precisa de aprovação formal; 8/100 propostos para DEX-PLATFORM-0b não significam 70%. Não inventar pesos ou crédito por docs/CI parcial.
- PR42 e PR44 são gates verificados, mas não aumentam o número global sem pacote/peso aprovado e critérios correspondentes.
- Nenhuma homologação física foi feita nesta sessão. Emulador/API35 não prova compatibilidade OEM, áudio físico, HDMI/USB-C, reconexão em hardware ou apps terceiros em janelas.

### Próximas ações
1. Acompanhar run #591 attempt 2 no SHA PR45; se falhar por indisponibilidade de AGP, registrar infraestrutura e repetir sem mudar código. Se alcançar testes, validar XML/APK/hash.
2. Obter runner/CI para PR36 HEAD e validar logs, XML, APK, manifest, tamanho e SHA; sem crédito antes de gate completo.
3. Prosseguir DEX-WINDOWS-2A somente após PR45 gate; depois DEX-SHELL-3, DEX-MULTI-4 e testes físicos.
4. PR46 permanece planejamento; auditar cleartext endpoints antes de qualquer socket PBOX-6C.
5. Executar DEX-INPUT-1C com comandos tipados/foco/IME apenas em campos Lyravoxen, mantendo proibido input injection em apps terceiros.
6. Atualizar os quatro arquivos novamente após cada CI e manter PR21–PR47 intactas, sem merge.
---

## Continuidade adicional — 05/12/2026 — execução ampliada (PR45–PR49)

### Correção PR45 — segunda causa identificada e novo gate
- A tentativa anterior #591 attempt 2 completou FAILURE. A instrumentação compilou e 101/102 testes passaram; o teste de janela falhou porque `ExternalDesktopActivity` encerra imediatamente quando iniciada no display principal (ela exige display externo válido).
- Corrigido o alvo do teste para `MainActivity`, uma Activity estável no display padrão, mantendo leitura pública `DesktopWindowingCapabilityReader` e as três assertions de API level, summary e displayId. Commit a62035ad86269d64b41c1633510b245bd862865e.
- Novo run #592 / 47570994340, SHA a62035ad86269d64b41c1633510b245bd862865e, estava IN_PROGRESS na última consulta. Acompanhar XML, APK e SHA; não declarar sucesso antecipado.

### DEX-AUDIO-1A — cobertura unitária ampliada no PR36
- PR36 branch `feature/android-dex-audio1-route-inventory`, HEAD atualizado para 32081dadb9914a76f71889d6483d64cd7b8eba81.
- Acrescentados testes para todas as variantes públicas de saída com fio, Bluetooth SCO/A2DP, USB device/accessory/headset, HDMI/ARC e built-in speaker/earpiece. Assertions existentes preservadas.
- Nenhum run foi localizado para o HEAD original nem para o novo commit, em eventos pull_request ou push. Não considerar validado. Verificar configuração/ativação de Actions e obter gate dedicado sem mexer em main.

### PBOX-6C-A — política de transporte local implementada
- PR48, branch `feature/android-phonebox-pbox6c-policy`, base PR46, HEAD 7d09026336730e555cbcc74586ce7c01e8e66ff0.
- Implementada `PhoneBoxLocalTransportPolicy`: consentimento explícito, contexto Wi-Fi, rejeição de VPN, interface nomeada, IPv4 RFC1918/IPv6 ULA unicast privado, bloqueio de wildcard/loopback/link-local/multicast/IP público; frames até 1 MiB (64 KiB default), transferências até 100 MiB, timeouts limitados.
- Quatro testes unitários de contexto, endereços permitidos/rejeitados, limites e timeouts. Não cria sockets/listener/discovery; não autentica peer e não valida Network/NetworkInterface sozinho. CI #593 / 47571028034 estava IN_PROGRESS na última consulta.
- Cleartext global do Manifest permanece bloqueio para PBOX-6C-B. PR48 é somente etapa de política, não transporte concluído.

### DEX-INPUT-1C-A — política de campo implementada
- PR49, branch `feature/android-dex-input1c-field-policy`, base PR47, HEAD a04be95a53628ea88da14d610282f3ba196ded3e.
- Enum de destinos app-owned: título, artista, autor, URL, letra, busca de próxima música, nome/mensagem de pedido, referência/pesquisa bíblica e busca de biblioteca. Entrada exige workspace ativo + foco explícito; limites por campo; preservação literal do texto; composição IME sujeita aos mesmos gates.
- Cinco testes unitários para foco/atividade, limites, Unicode/metadados exatos, composição e fail-closed. CI #594 / 47571115865 estava IN_PROGRESS na última consulta. Ainda não existe integração de UI/IME completa; nenhum input em apps terceiros.

### Gates correntes na última consulta
- #592 PR45: IN_PROGRESS.
- #593 PR48: IN_PROGRESS.
- #594 PR49: IN_PROGRESS.
- PR36: sem workflow encontrado para HEAD atual.

### Métrica e guardrails
- Global Android permanece 62,25%. Nenhum dos novos PRs recebe crédito percentual sem matriz/pesos aprovados e evidência de gate completo.
- DeX continua NÃO CLASSIFICADO; documentação, unit tests isolados e CI parcial não equivalem a homologação física.
- PR21–PR49 permanecem abertas e não mescladas. Não tocar em main. Nenhum lote Windows/PC, ArteMica ou quizzes.
- PhoneBox nunca apaga automaticamente originais. Lite continua leve; Expanded permanece opcional.

### Próximas ações
1. Fechar #592: revisar a falha do run anterior foi causada por Activity de display errado; confirmar novo gate completo, XML, APK, Manifest, tamanho e SHA-256.
2. Fechar #593 e #594: revisar unitários + instrumentados, zero ignorados, artifacts e hashes de APK quando aplicável.
3. Desbloquear CI do PR36 sem mudar `main`; se workflow estiver desabilitado ou com filtro, registrar causa e habilitar apenas pela configuração correta da branch/repo autorizada.
4. PBOX-6C-B só depois de auditoria dos endpoints cleartext e TLS mútuo com confirmação de fingerprint nos dois dispositivos.
5. DEX-INPUT-1C-B integrar política aos campos reais Compose e IME com testTags/foco e instrumentação; manter sem input injection de terceiros.
6. Próximos lotes: DEX-SHELL-3 barra de tarefas e gestão de foco; DEX-MULTI-4 múltiplos displays/reconexão; homologação física USB-C/HDMI, áudio Bluetooth/USB/HDMI e dois aparelhos PhoneBox.
---

## Atualização incremental — lote DEX-SHELL-3A — 05/12/2026

- PR50 criada: `feature/android-dex-shell3-navigation-registry`, base PR43 HEAD `1ae18e52afa9a4f7907a9f218ba076100e950a41`, HEAD `d320a8f46eeb18738258c87b9db35a5702ad301d`.
- Implementação: `DesktopShellPolicy` centraliza allow-list dos sete workspaces existentes (Ao vivo, Letras, Próxima, Bíblia, Pedidos, Biblioteca Offline, Ajuda), resolve destinos internos e filtra por nome/label. `ExternalDesktopController.kt` usa o registry compartilhado. Testes verificam nomes, unicidade, resolução e filtro.
- Limite declarado: este lote não cria taskbar real nem window manager; gerenciamento de janelas continua sob Android/OEM. CI ainda não apareceu na consulta inicial; não atribuir aprovação.
- PR50 permanece draft e sem merge. PR21–PR50 seguem abertas e não mescladas.

### Runs a acompanhar
- PR45 #592 / 47570994340 — test fix now targets MainActivity because ExternalDesktopActivity finishes on default display; IN_PROGRESS na última consulta.
- PR48 #593 / 47571028034 — PBOX-6C-A policy tests; IN_PROGRESS na última consulta.
- PR49 #594 / 47571115865 — DEX-INPUT-1C-A field policy tests; IN_PROGRESS na última consulta.
- PR50 DEX-SHELL-3A — verificar se o pull_request workflow foi disparado; sem run ID confirmado ainda.
- PR36 DEX-AUDIO-1A — test coverage updated at 32081dadb9914a76f71889d6483d64cd7b8eba81, but no workflow run was returned for pull_request or push. Check Actions/workflow filters and do not call it validated.

### Progresso sem crédito artificial
- Global Android aceito: 62,25%. DeX remains unclassified until the 100-point matrix is formally approved. PR48/49/50 implementation code and unit tests are not credited until complete CI and applicable approved weights.
- Physical validation still pending: HDMI/USB-C external display, Bluetooth/USB/HDMI audio route behavior, reconnect, OEM windowing and two-device PhoneBox transfer.
---

## Checkpoint adicional — PR50 e CI #595 — 05/12/2026

- PR50 DEX-SHELL-3A gerou workflow #595 / run 47571288328 no HEAD d320a8f46eeb18738258c87b9db35a5702ad301d; estado IN_PROGRESS na última consulta.
- PR50 continua draft, base `feature/android-dex-windows2-capabilities`; não confundir o registry allow-listed com taskbar/gerenciador de janelas completo.
- PR45 #592, PR48 #593 e PR49 #594 também permaneciam IN_PROGRESS na última consulta. Não baixar/validar APK até cada gate terminar e não presumir aprovação.
- PR36 recebeu cobertura extra em `DesktopAudioRoutePolicyTest.kt` no commit 32081dadb9914a76f71889d6483d64cd7b8eba81, mas o Actions não retornou run associado ao SHA em push ou pull_request. Causa ainda não determinada; investigar workflow/Actions antes de mexer em configuração.
- Último lote de código nesta rodada: PR48 PBOX-6C-A policy, PR49 DEX-INPUT-1C-A field policy, PR50 DEX-SHELL-3A navigation registry. Todos têm unit tests, ainda aguardam gate completo. PR45 é correção do teste de janelas; PR36 é ampliação de cobertura de áudio.
- PR21–PR50 estão abertas e não mescladas, confirmado por consulta ao GitHub. Não alterar main nem fazer merge.
- Progresso Android global 62,25%; métrica DeX sem classificação formal. Nenhum percentual novo atribuído.

## Atualização de continuidade — auditoria dos gates #592–#596 — 05/12/2026

### Gates concluídos e evidências
- PR45 DEX-WINDOWS-2A: run #592 / 47570994340 SUCCESS no SHA a62035ad86269d64b41c1633510b245bd862865e. Relatórios XML: 216 unitários + 102 instrumentados = 318 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.814.096 bytes; SHA-256 f696b53cadd07c9e84a69be125bfc0351df7dfcde9a29da9e56ba6498966e441. minSdk=23 e targetSdk=35 confirmados em android/app/build.gradle.kts. PR permanece draft, sem merge.
- PR48 PBOX-6C-A: run #593 / 47571028034 SUCCESS no SHA 7d09026336730e555cbcc74586ce7c01e8e66ff0. Relatórios XML: 230 unitários + 113 instrumentados = 343 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.830.480 bytes; SHA-256 a107c88284893d9eb3377bba8cca4b7fc9eae949c5370364d8847139f3edb73c. Política local valida consentimento, Wi-Fi/interface, endereços privados e limites; não abre sockets nem transfere dados. PR permanece draft, sem merge.
- PR49 DEX-INPUT-1C-A: run #594 / 47571115865 SUCCESS no SHA a04be95a53628ea88da14d610282f3ba196ded3e. Relatórios XML: 214 unitários + 100 instrumentados = 314 testes; 0 failures, 0 errors, 0 skipped. APK debug: 17.781.325 bytes; SHA-256 be93e6b098f21936aa48dd1d008ee177245d03977e0e9ae39b40a1771c52ff61. Política ainda precisa integração à UI Compose/IME real; não é input injection de terceiros. PR permanece draft, sem merge.

### Falha encontrada e correção em andamento
- PR50 DEX-SHELL-3A: run #595 / 47571288328 FAILURE; 219 unitários + 102 instrumentados = 321 testes, 1 falha, 0 errors, 0 skipped. Falha: DesktopWindowingCapabilityReaderInstrumentedTest.readerReportsPublicActivityStateAndStableDisplayId, porque ExternalDesktopActivity termina ao ser aberta no display principal e ActivityScenario.onActivity recebe Activity destruída. Não é falha da política de navegação; é teste instável herdado da base PR43.
- Corrigido sem remover assertions: PR50 agora usa MainActivity, captura displayId/apiLevel/summary enquanto Activity está viva e faz assertions sobre valores imutáveis após fechar o scenario. Commit 78eedd3f12c55630d16c5e6de372c037fbfadccf. Nova execução #596 / 47574560366 estava IN_PROGRESS na última consulta. Aguardar relatório completo antes de validar PR50.

### PR36 — DEX-AUDIO-1A
- Branch feature/android-dex-audio1-route-inventory, HEAD atualizado 32081dadb9914a76f71889d6483d64cd7b8eba81. PR36 continua aberto/draft.
- Nenhuma execução encontrada para o SHA em eventos pull_request ou push. O workflow atual restringe push a main e feature/android-foundation, mas o filtro de pull_request cobre android/**; portanto não atribuir causa definitiva sem consultar o evento/checks do PR. Não alterar workflow/main nem criar build manual sem confirmar o vínculo do PR e o mecanismo autorizado.

### Estado e próxima sequência
- PR45, PR48 e PR49 têm CI integral verde e APKs verificáveis, mas permanecem drafts; isso valida os respectivos gates, não a integração completa em hardware.
- PR50 aguarda run #596. PR36 aguarda disparo/associação de CI.
- PR21–PR50 continuam abertas e não mescladas; nenhuma alteração em main ou na versão Windows/PC.
- Progresso Android global permanece 62,25%; não recalcular sem aplicar pesos/critério aprovado do roadmap. Métrica DeX continua sem classificação formal até aprovação da matriz de 100 pontos.
- Pendências críticas: integrar DEX-INPUT-1C na UI/IME; taskbar/foco reais (se suportados pelas APIs públicas/OEM); auditoria de usesCleartextTraffic=true e endpoints antes de PBOX-6C-B; TLS mútuo e confirmação de fingerprint; reconexão/SAF export; homologação USB-C/HDMI, áudio e PhoneBox em dois dispositivos reais. Nunca apagar originais do usuário.


## Continuidade incremental — lotes PR51–PR55 e auditoria PhoneBox — 05/12/2026

### Novos lotes abertos, sem merge
- PR51 DEX-INPUT-1C-B: branch feature/android-dex-input1c-compose-fields, HEAD 96dd0108d7246b0ac7518f7ae274b8d6eb3d448b, base PR49. Liga a política de foco aos campos Título, Intérprete, Autor, URL e Letra completa do editor. Usa onFocusChanged e testTags; preserva texto. Run #597 / 47574832449 em andamento.
- PR54 DEX-INPUT-1C-C: branch feature/android-dex-input1c-bible-next-fields, HEAD 5d04c07c30f1200f207bd193c1e1728d987825b3, base PR51. Liga política à referência bíblica, pesquisa da próxima música, título e intérprete preparados. Run #599 / 47575031726 em andamento.
- PR55 DEX-INPUT-1C-D: branch feature/android-dex-input1c-library-folder, HEAD e15ea356bcd4ef43f78d7b2a3a004b654bd88317, base PR54. Adiciona LIBRARY_FOLDER (120 caracteres) e protege Pasta/playlist por foco. Run #600 / 47575091577 em andamento.
- Limite comum: integração em campos pertencentes ao Lyravoxen; não é injeção de texto em apps terceiros, não usa AccessibilityService, root, ADB ou Shizuku. Campos de PIN/token continuam excluídos. PR51/54/55 não devem ser considerados validados até CI completo, XML e APK.

### Shell e navegação
- PR53 DEX-SHELL-3B: branch feature/android-dex-shell3b-shared-filter, HEAD 3db3d32160158051256b50ae61c812edebb568ea, base PR50. Centraliza o filtro de áreas do menu no DesktopShellPolicy.filter, preservando a pesquisa de apps instalados como fluxo separado. Run #598 / 47574950297 em andamento.
- PR50 DEX-SHELL-3A: correção do teste em commit 78eedd3f12c55630d16c5e6de372c037fbfadccf. Run #596 / 47574560366 em andamento; compilação concluída com sucesso, instrumentação ainda executando na última consulta. A correção substitui ExternalDesktopActivity por MainActivity e mantém as três assertions.

### PhoneBox — auditoria de segurança
- PR52 PBOX-6C-B: branch feature/android-phonebox-pbox6c-security-gate, HEAD ccc66e13c898b542ce08735b57bd32581a22f8db, base PR46. Documento docs/PHONEBOX_PBOX6C_B_CLEARtext_SECURITY_AUDIT.md.
- Achado confirmado: AndroidManifest.xml mantém usesCleartextTraffic=true; RemoteControlClient aceita HTTP e envia PIN na query string de /api. CloudRequestsClient, por sua vez, exige HTTPS; YouTube usa HTTPS.
- PBOX-6C-B/C não deve abrir listener nem transferir arquivos até inspecionar o endpoint Windows, revisar o protocolo de PIN/pareamento, tirar credenciais de query string e definir autenticação mútua/fingerprint. Não desligar cleartext globalmente sem testar compatibilidade Windows.
- Nenhum socket, listener ou transferência foi implementado por PR52. PR52 é auditoria e bloqueio preventivo, não funcionalidade PhoneBox concluída.

### Estado dos gates e evidências
- PR45 #592: 318/318 testes (216 unitários + 102 instrumentados), zero failures/errors/skipped; APK 17.814.096 bytes; SHA-256 f696b53cadd07c9e84a69be125bfc0351df7dfcde9a29da9e56ba6498966e441.
- PR48 #593: 343/343 testes (230 unitários + 113 instrumentados), zero failures/errors/skipped; APK 17.830.480 bytes; SHA-256 a107c88284893d9eb3377bba8cca4b7fc9eae949c5370364d8847139f3edb73c.
- PR49 #594: 314/314 testes (214 unitários + 100 instrumentados), zero failures/errors/skipped; APK 17.781.325 bytes; SHA-256 be93e6b098f21936aa48dd1d008ee177245d03977e0e9ae39b40a1771c52ff61.
- PR50 #595: 321 testes, 1 falha em readerReportsPublicActivityStateAndStableDisplayId por ActivityScenario com ExternalDesktopActivity já destruída; corrigido no HEAD 78eedd3f12c55630d16c5e6de372c037fbfadccf; run #596 ainda em andamento.
- PR36 DEX-AUDIO-1A: SHA 32081dadb9914a76f71889d6483d64cd7b8eba81 segue sem run/status para pull_request ou push. Workflow da base e head têm filtro pull_request android/**; causa não determinada. Não declarar validado.
- PR51 #597, PR53 #598, PR54 #599, PR55 #600 em andamento na última consulta. PR52 é docs-only e não gera gate Android por paths.

### Regras de continuidade
- PR21–PR55 permanecem abertas e não mescladas; não alterar main, Windows/PC ou outros projetos.
- Progresso Android global permanece 62,25%. Não atribuir avanço percentual a código recém-criado antes da validação e aplicação de pesos aprovados. Métrica DeX segue sem classificação formal até aprovação da matriz.
- Próximas ações: concluir #596–#600, inspecionar XML/artefatos/APKs; resolver disparo de CI do PR36; integrar outros campos app-owned sem expor PIN/token; auditar o endpoint Windows; depois retomar PBOX-6C com TLS/autenticação mútua, reconexão e export SAF.
- Homologação física ainda pendente: USB-C/HDMI, Bluetooth/USB/HDMI áudio, reconexão, comportamento OEM e PhoneBox entre dois aparelhos. Nunca apagar originais do usuário.


## Atualização adicional — desbloqueio do CI da PR36 — 05/12/2026

- PR36 DEX-AUDIO-1A tinha head SHA 32081dadb9914a76f71889d6483d64cd7b8eba81 e base branch feature/android-dex-input1-phone-controller. O PR estava aberto/draft, mas não havia workflow run nem combined status associado ao SHA, apesar de o workflow da base e da head incluir pull_request com paths android/**.
- Correção aplicada somente na branch feature/android-dex-audio1-route-inventory: .github/workflows/android-build.yml agora inclui o padrão "feature/android-*" na lista de branches do evento push. Nenhuma alteração em main.
- Novo HEAD da PR36: d9df897a75fdb345b54d2b86ea062a0f3d1f7e03. O PR36 foi atualizado para registrar a razão e o novo gatilho.
- Workflow push #601 / run 47575236054 foi criado e estava QUEUED/IN_PROGRESS na última consulta. Não declarar PR36 validado até o run terminar, revisar XML, artifact/APK, manifest e SHA-256.
- PR36 agora tem um run rastreável no novo SHA. A execução pull_request continua sem associação visível; o evento push é o gate de validação usado nesta correção.

### Situação mais recente dos gates paralelos
- PR50 correção teste: #596 / 47574560366 — compile concluído; instrumentação ainda em execução.
- PR51: #597 / 47574832449 — compile concluído; instrumentação ainda em execução.
- PR53: #598 / 47574950297 — compile concluído; instrumentação ainda em execução.
- PR54: #599 / 47575031726 — ainda em build/compilação na última consulta.
- PR55: #600 / 47575091577 — ainda em preparação/compilação na última consulta.
- PR36: #601 / 47575236054 — fila/início de execução.
- PR52 é documentação de auditoria; não tem mudança Android e não deve ser esperado artifact APK de seu PR.


## Auditoria complementar e correção do lote de áudio — 05/12/2026

### PR36 — resultado e correção
- Run #601 / 47575236054 falhou na compilação: MainActivity.kt:2060, unresolved reference availableAudioRoutes. O inventário era coletado em LyravoxenWorkspace, mas não tinha sido propagado pelo parâmetro MainPanel até HelpScreen.
- Corrigido na própria branch PR36 sem retirar o monitor nem a tela Ajuda: MainPanel agora recebe availableAudioRoutes e as três chamadas propagam a lista atual do monitor. Commit fix 4061523de393b37f947e61fb5e42261ede99f4e4.
- Novo gate #602 / 47575588683 para o SHA 4061523de393b37f947e61fb5e42261ede99f4e4 está IN_PROGRESS. Não validar PR36 até conclusão e XML/APK/hash.

### PR50 — gate fechado
- PR50 DEX-SHELL-3A, run #596 / 47574560366, SUCCESS. XML: 219 unitários + 102 instrumentados = 321/321, 0 failures, 0 errors, 0 skipped.
- APK debug 17.814.098 bytes; SHA-256 59a0a1fc6ee1ed8d831dccc692bc47ef686b04fc1f03c39c6ce9959c9d669e73. minSdk 23 e targetSdk 35.
- A correção do ActivityScenario preservou todas as três assertions. PR50 segue draft e sem merge.

### PR52 — auditoria Windows ampliada
- PR52 PBOX-6C-B recebeu atualização 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5.
- Inspeção somente leitura de src/Lyravoxen.Desktop/Services/RemoteControlServer.cs confirmou TcpListener em IPAddress.Any, HTTP sem TLS, PIN em query string para /api, /audio e /qr.png, PIN persistido em localStorage na página móvel, /pedido e /pedido/enviar sem PIN (rate limit seis envios/minuto/IP), comandos GET e timeout de 45 segundos nas rotas comuns.
- Isso demonstra que a migração segura deve ser coordenada entre servidor Windows e Android. Não foi alterado o código Windows; não abrir listener PhoneBox e não retirar HTTP legado de forma unilateral.

### Gates ainda ativos
- PR51 #597 / 47574832449: compilação concluída; instrumentação em execução.
- PR53 #598 / 47574950297: compilação concluída; instrumentação em execução.
- PR54 #599 / 47575031726: compilação concluída; instrumentação em execução.
- PR55 #600 / 47575091577: compilação concluída; instrumentação em execução.
- PR36 #602 / 47575588683: novo gate após correção do compile failure; em execução.
- PR52 é documentação/auditoria; não tem mudança de runtime Android.

### Estado métrico
- Global Android continua 62,25% até validar os novos gates e aplicar os pesos oficiais do roadmap. Não contabilizar documentação nem código ainda sem CI como progresso funcional.
- PR21–PR55 seguem abertas e não mescladas. Não alterar main nem versão Windows/PC.


## Novo lote PhoneBox e retomada do CI — 05/12/2026

### PR56 — PBOX-6C-D copy-only authorization
- Branch feature/android-phonebox-pbox6d-copy-only-policy; HEAD b65cc9b09ef0eb2f380df2d574361b6480d65c1c; base PR48.
- Implementa PhoneBoxTransferAuthorizationPolicy: só autoriza COPY de APP_MANAGED_COPY, com consentimento explícito, sessão autenticada, permissão de escrita concedida e limite de 100 MiB. USER_ORIGINAL, PROVIDER_REFERENCE, MOVE e DELETE são sempre negados.
- Cinco testes unitários cobrem consentimento, autenticação, destino, ownership, operação e limites.
- Run #603 / 47575687996 em andamento. Não é transporte real: sem socket, SAF I/O ou listener; bloqueio de segurança PR52 continua valendo.

### PR36 — correção de compile
- Run #601 falhou em MainActivity.kt:2060 por availableAudioRoutes não propagado.
- Corrigido no SHA 4061523de393b37f947e61fb5e42261ede99f4e4, propagando a lista do monitor a MainPanel e HelpScreen. Novo run #602 / 47575588683 em andamento. Gate #602 é push; pull_request não retornou execução associada.

### Estado atualizado dos outros gates
- PR50 #596 SUCCESS, 321/321, APK e SHA registrados acima.
- PR51 #597: compile SUCCESS, instrumentação em andamento.
- PR53 #598: compile SUCCESS, instrumentação em andamento.
- PR54 #599: compile SUCCESS, instrumentação em andamento.
- PR55 #600: compile SUCCESS, instrumentação em andamento.
- PR36 #602: em andamento após correção.
- PR56 #603: em preparação/início de build.
- PR52 PBOX-6C-B auditoria ampliada commit 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5; sem runtime code e sem gate Android esperado.

### Próxima ação
Concluir #597–#600, #602 e #603; baixar XML e APKs, validar manifest/minSdk, tamanhos e SHA-256; corrigir qualquer falha sem remover assertions. Manter PR21–PR56 abertas, sem merge e sem alterações em main/Windows.


## Gates adicionais validados — PR51 e PR54 — 05/12/2026

### PR51 DEX-INPUT-1C-B
- Run #597 / 47574832449 SUCCESS no SHA 96dd0108d7246b0ac7518f7ae274b8d6eb3d448b.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors ou skipped.
- APK debug 17.797.714 bytes; SHA-256 d11c00b9863c7d4a7a7caefac9df1213e85e5b581c963a530819ac7a8fe58adf.
- Os cinco campos do editor de letras passaram compile/instrumentação. PR permanece draft e sem merge.

### PR54 DEX-INPUT-1C-C
- Run #599 / 47575031726 SUCCESS no SHA 5d04c07c30f1200f207bd193c1e1728d987825b3.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors ou skipped.
- APK debug 17.797.717 bytes; SHA-256 540e00baa02a25030cb07fd9d6f99c8ae0cd2c7169b03e9031fa283f12452f21.
- Bíblia/Referência e Próxima Música (pesquisa, título, intérprete) passaram compile/instrumentação. PR permanece draft e sem merge.

### Gates restantes
- PR53 #598 / 47574950297: compilação concluída, instrumentação em andamento.
- PR55 #600 / 47575091577: compilação concluída, instrumentação em andamento.
- PR36 #602 / 47575588683: compilação/instrumentação em andamento após correção availableAudioRoutes.
- PR56 #603 / 47575687996: build em andamento para policy copy-only.
- PR50 #596 e PR51 #597, PR54 #599 são gates verdes completos; APK/hash foram conferidos.
- Progresso global permanece 62,25%: os novos lotes DeX/PhoneBox não têm peso individual pré-registrado e aprovado na métrica oficial. Não creditar retroativamente nem criar peso após implementação.


## Gate #598 aprovado — PR53 DEX-SHELL-3B — 05/12/2026

- PR53 run #598 / 47574950297 SUCCESS no SHA 3db3d32160158051256b50ae61c812edebb568ea.
- XML: 219 unitários + 102 instrumentados = 321/321; zero failures, errors e skipped.
- APK debug 17.814.107 bytes; SHA-256 0b073a326172ff2819e38494c9757a578ee29d845f3d21e07c4e29e3d47b5df9.
- DesktopShellPolicy.filter agora é a fonte compartilhada para filtrar as sete áreas internas do menu. Busca de apps instalados continua fluxo separado. Isso não cria taskbar real nem window manager; janelas continuam sob controle do Android/OEM.
- PR53 segue draft e sem merge.

### Estado ativo após #598
- PR55 #600: compile SUCCESS, instrumentação ainda em andamento.
- PR36 #602: compile SUCCESS, instrumentação ainda em andamento após propagação de availableAudioRoutes.
- PR56 #603: compile SUCCESS, instrumentação ainda em andamento.
- PR51 #597 e PR54 #599 concluídos com XML/APK/hash já registrados; PR50 #596 e PR53 #598 concluídos.
- Progresso global segue 62,25%; sem pesos pré-registrados para os novos lotes DeX/PhoneBox, não atribuir pontos por analogia.


## Gate #600 aprovado — PR55 DEX-INPUT-1C-D — 05/12/2026

- PR55 run #600 / 47575091577 SUCCESS no SHA e15ea356bcd4ef43f78d7b2a3a004b654bd88317.
- XML: 214 unitários + 100 instrumentados = 314/314; zero failures, errors e skipped.
- APK debug 17.797.711 bytes; SHA-256 9fbcc45188c8dcbb10fabb26c9e1be1836ef7f50ad0d206f80d7e98383298a87.
- LIBRARY_FOLDER (120 caracteres) e campo Pasta/playlist estão integrados ao gate de foco real; não há normalização/trim do valor.
- PR55 permanece draft e sem merge.

### Gatilhos ainda em execução
- PR36 #602 / 47575588683: compilação passou, instrumentação em andamento.
- PR56 #603 / 47575687996: compilação passou, instrumentação em andamento.
- PR53 #598, PR54 #599 e PR55 #600 já têm XML/APK/hash validados.
- PR51 #597 já tem XML/APK/hash validados.


## Auditoria de integridade dos PRs — 05/12/2026

Consulta individual ao GitHub confirmou que todos os PRs de #21 a #56 permanecem OPEN, DRAFT e MERGED=false. Nenhum merge foi realizado nesta continuidade. PR36 HEAD atual 4061523de393b37f947e61fb5e42261ede99f4e4; PR52 HEAD 8eeb936bc70a5be3200a5c4188aa974b1d6c6dd5; PRs novos #51, #53, #54, #55 e #56 permanecem em branches independentes/empilhadas conforme seus PRs. Manter a regra de não mesclar e não alterar main/Windows.


## Gates #602 e #603 aprovados — 05/12/2026

### PR36 DEX-AUDIO-1A
- Run #602 / 47575588683 SUCCESS no SHA 4061523de393b37f947e61fb5e42261ede99f4e4.
- XML: 220 unitários + 102 instrumentados = 322/322; zero failures, errors e skipped.
- APK debug 17.814.099 bytes; SHA-256 d2442df61aa028e02e6edac0692adcbbf82c3bfbdd20124f6f0e52d9232f31d6.
- Corrigida a passagem de availableAudioRoutes de LyravoxenWorkspace por MainPanel até HelpScreen; nenhuma funcionalidade ou assertion foi removida.
- Inventário/classificação de saídas e lifecycle passam em emulador. Seleção real de rota e reconexão ainda exigem hardware físico.

### PR56 PBOX-6C-D
- Run #603 / 47575687996 SUCCESS no SHA b65cc9b09ef0eb2f380df2d574361b6480d65c1c.
- XML: 235 unitários + 113 instrumentados = 348/348; zero failures, errors e skipped.
- APK debug 17.830.479 bytes; SHA-256 ce0da0d5b565e42843483134bc45c36eeee09b00074c518c19805600b2c72849.
- Autorização copy-only passa: exige consentimento, sessão autenticada, destino com permissão de escrita e origem APP_MANAGED_COPY; bloqueia MOVE, DELETE, USER_ORIGINAL e PROVIDER_REFERENCE.
- Não é transferência real nem listener; PBOX-6C segue bloqueado pelo protocolo HTTP legado auditado na PR52.

### Novos lotes em validação
- PR57 PBOX-6C-E: branch feature/android-phonebox-pbox6e-peer-trust-policy, HEAD 1ee1553a46d2c956e0650d3dc252f60ed306e7d5, run #604 / 47576327828 em andamento. Policy exige fingerprint SHA-256 confirmado, consentimento, TLS mútuo 1.3, desafio one-time válido e no máximo um peer. Não executa criptografia nem handshake.
- PR58 DEX-INPUT-1C-E: branch feature/android-dex-input1c-guarded-field-component, último HEAD 715a0205ef46eb0065c3f1465e4ec7d1f23bb106. Extrai componente Compose comum e adiciona três testes instrumentados de foco, workspace inativo, Unicode/whitespace e limite. CI ainda não associado na última consulta.
- PR55 #600, PR51 #597, PR53 #598, PR54 #599, PR50 #596 e PR36 #602 já têm gates completos e artefatos conferidos.
- PR52 PBOX-6C-B segue como auditoria de segurança, sem alteração Windows/PC.
- PR21–PR58 devem permanecer abertos e sem merge; main e Windows/PC não foram alterados.

### Métrica
Global Android continua 62,25%. Os novos lotes DeX/PhoneBox ainda não têm pesos individuais pré-registrados e aprovados; não somar pontos retroativamente. A meta de 70% não deve ser declarada atingida sem reconciliação formal da matriz ponderada.


## Lotes PR57–PR58 e compatibilidade TLS — 05/12/2026

### PR57 PBOX-6C-E
- Branch feature/android-phonebox-pbox6e-peer-trust-policy, HEAD 1ee1553a46d2c956e0650d3dc252f60ed306e7d5, run #604 / 47576327828.
- Policy exige consentimento, confirmação do fingerprint SHA-256, igualdade do fingerprint, TLS mútuo 1.3, desafio one-time válido/não consumido e no máximo um peer ativo.
- A policy não executa TLS, não valida certificado e não cria desafio; depende de resultados produzidos por implementação criptográfica separada. CI #604: compilação concluída, instrumentação em andamento.
- Risco de compatibilidade: TLS 1.3 estrito pode não estar disponível em parte dos dispositivos Android antigos (API23–28). Não fazer downgrade automático para HTTP nem relaxar a policy sem revisão. Antes do transporte, medir suporte por API/dispositivo e decidir explicitamente se TLS 1.2 com allowlist moderna de ECDHE+AES-GCM e pinning mútuo é fallback aceitável. Nenhuma decisão de fallback foi aprovada.

### PR58 DEX-INPUT-1C-E
- Branch feature/android-dex-input1c-guarded-field-component, HEAD atual 715a0205ef46eb0065c3f1465e4ec7d1f23bb106, run #606 / 47576508362.
- Extrai DesktopWorkspaceGuardedTextField para componente reutilizável, migra dez campos de Letras/Próxima/Bíblia e adiciona três testes Compose: Unicode/whitespace exato, bloqueio quando workspace inativo e limite de Pasta/playlist.
- Correção pré-CI: teste usa maxCharacters, nome real da propriedade do enum. CI #606 ainda em build/início; não classificar como verde.

### Estado final desta sequência
- Gates verdes com XML/APK/hash: PR36 #602, PR45 #592, PR48 #593, PR49 #594, PR50 #596, PR51 #597, PR53 #598, PR54 #599, PR55 #600, PR56 #603.
- PR57 #604 e PR58 #606 ainda em execução.
- PR52 auditoria de segurança sem runtime code; não abre PhoneBox.
- Global oficial permanece 62,25%; novos pacotes DeX/PhoneBox sem pesos individuais pré-registrados, portanto nenhum crédito percentual. Meta de 70% não será declarada sem reconciliação formal da métrica.


## PR59 e ocorrência operacional registrada — 05/12/2026

### PR59 PBOX-6C-F
- Branch feature/android-phonebox-pbox6f-staging-integrity, HEAD a1833fb5a6863a90a55be37ff6467c9825f031bb, base PR57.
- Implementa preflight para promover staging privado: sessão autenticada, arquivo staging presente, tamanho completo até 100 MiB, SHA-256 válido/igual, fsync, destino com permissão e disponibilidade, confirmação explícita de sobrescrita e suporte à promoção atômica.
- Oito testes unitários cobrem os gates. Não faz I/O, hash, SAF, promoção real ou exclusão de origem.
- Run #608 / 47576862574 em andamento na última consulta.

### Incidente de branch — correção executada
- Na criação do teste PhoneBoxStagingIntegrityPolicyTest.kt, uma chamada create_file omitiu o parâmetro branch e criou o arquivo no default branch main.
- O erro foi detectado imediatamente. O mesmo arquivo foi criado explicitamente na branch feature/android-phonebox-pbox6f-staging-integrity e o arquivo foi removido de main.
- Commit de inclusão acidental: 9138b548a06ec6ef736d374dbccb57a2a3335b33. Commit de remoção/restauração: 9767ebac671c1a7ca6384d73091614b14cf63860.
- Os diffs dos dois commits confirmam que somente esse arquivo foi adicionado/removido. Uma leitura posterior de main retornou NOT_FOUND para o caminho, confirmando que o arquivo não permanece na árvore atual.
- A remoção disparou o workflow push da main #1651 / 47576862208, em andamento na última consulta. Acompanhar o resultado e não executar mais operações na main. A história contém os dois commits; a árvore atual foi restaurada para esse caminho.
- Nenhum outro arquivo ou código da main foi alterado nesta ocorrência. Não reescrever histórico, não force-push e não tentar ocultar a ocorrência.

### Gatilhos atuais
- PR57 #604 / 47576327828: compilação passou; instrumentação em andamento.
- PR58 #606 / 47576508362: build/compilação em andamento.
- PR59 #608 / 47576862574: em andamento.
- Main CI #1651 / 47576862208: execução automática disparada pelo commit de remoção; aguardar término e registrar, sem tocar na branch.


## Resultado do CI automático da main após restauração — 05/12/2026

- Main workflow #1651 / run 47576862208 terminou FAILURE na etapa dotnet publish do Windows.
- Erros observados: AudioMonitorService.cs(200,35) e RemoteControlServer.cs(22,17), ambos CS0246: tipo Stream não encontrado (using/assembly reference ausente).
- Esses arquivos são do cliente Windows e não foram alterados na ocorrência de branch. A execução foi disparada pelo commit que removeu o único arquivo de teste acidentalmente adicionado e não está relacionada ao Android/PhoneBox.
- Não corrigir esses erros nesta continuidade: o usuário determinou não alterar a versão Windows/PC. Registrar como falha preexistente/independente até confirmação por uma execução baseline anterior.
- Estado da árvore main: o caminho android/app/src/test/java/com/lyravoxen/android/data/PhoneBoxStagingIntegrityPolicyTest.kt retorna NOT_FOUND. Os únicos commits desta ocorrência foram inclusão e remoção desse arquivo. Não fazer novos commits em main.


## Segunda ocorrência de branch e PR60 — 05/12/2026

### PR60 PBOX-6C-G — capacidade TLS
- Branch feature/android-phonebox-pbox6g-tls-capability-reader, head atual 1123948a64012631b4ab51bf29d38c7aa8dcb746, base PR59.
- Implementa diagnóstico read-only de protocolos/cipher suites do SSLSocket padrão; distingue TLS1.3, TLS1.2 e TLS1.2 moderno (ECDHE+AES-GCM/ChaCha20), sem conexão remota e sem autorizar downgrade.
- Quatro testes unitários e um instrumentado. O teste instrumentado foi copiado para a branch correta.
- CI do PR60 aguarda associação/conclusão após atualização do head.

### Segunda ocorrência operacional — restauração
- Ao criar PhoneBoxTlsCapabilityReaderInstrumentedTest.kt, novamente faltou o argumento branch na chamada create_file e o arquivo foi criado no default branch main.
- O arquivo foi copiado explicitamente para feature/android-phonebox-pbox6g-tls-capability-reader e removido de main.
- Commit de inclusão acidental: b95dfe9b4b2a2f1bea5b8bf57c6cd319004c7e31. Commit de remoção/restauração: 1cf342a4b79b8b15e67c85c0b48bd1e6115f2a55.
- Consulta posterior em main retornou NOT_FOUND para esse caminho. Nenhum outro arquivo foi alterado nesta ocorrência.
- A remoção disparou main workflow #1653 / 47577180596, em andamento na última consulta. Acompanhar sem alterar/cancelar a branch.
- Esta é a segunda ocorrência de omissão de branch. Não executar novas chamadas create_file nesta sessão; se necessário, somente update_file com branch explícita e SHA conferido. Não force-push, não reescrever histórico.

### Main — estado conhecido
- Arquivo de teste da PR59 foi removido; CI #1651 falhou por erros C# Stream não encontrado em AudioMonitorService.cs e RemoteControlServer.cs, independentes do arquivo Android.
- Arquivo instrumentado da PR60 foi removido; CI #1653 pendente.
- A árvore atual de main não contém os dois arquivos de teste acidentais; os commits de inclusão/remoção permanecem no histórico. Não há outras alterações em main realizadas nesta continuidade.


## Main CI #1653 encerrado — falha independente repetida — 05/12/2026

- Main workflow #1653 / 47577180596 terminou FAILURE no dotnet publish.
- Repetiu exatamente os erros CS0246 de Stream não encontrado em src/Lyravoxen.Desktop/Services/AudioMonitorService.cs(200,35) e RemoteControlServer.cs(22,17), os mesmos registrados no #1651.
- Confirmação: as duas execuções Windows disparadas pelos commits de restauração falharam nos mesmos arquivos C# inalterados; não é falha dos testes Android/PhoneBox nem da remoção dos arquivos de teste.
- Não corrigir agora: escopo Windows/PC continua congelado por instrução do usuário. Registrar para retomada somente se o usuário autorizar trabalho Windows.
- Ambos os arquivos de teste acidentais foram removidos de main; caminhos verificados com NOT_FOUND. Nenhum novo commit em main após #1653.


## PR57 validada e PR58 corrigida — 05/12/2026

### PR57 PBOX-6C-E
- Run #604 / 47576327828 SUCCESS no SHA 1ee1553a46d2c956e0650d3dc252f60ed306e7d5.
- XML: 241 unitários + 113 instrumentados = 354/354; zero failures, errors e skipped.
- APK debug 17.830.471 bytes; SHA-256 d70080359f3e1946af1a43e6560f776660fa233f9187690027c3ad0e60fbe06c.
- A policy de peer trust passa nos testes, mas não realiza TLS/handshake; a compatibilidade TLS1.3 em API23–28 segue risco a medir.

### PR58 DEX-INPUT-1C-E
- Run #606 / 47576508362: compilação SUCCESS, mas 3 testes Compose falharam por assertTextEquals agregar o rótulo Material Text ao valor editável.
- XML/logs mostraram que o campo preservou o texto Unicode e os espaços e que os valores recusados continuaram vazios; a asserção usava a propriedade semântica errada.
- Corrigido sem remover verificações: teste agora compara o estado real recebido pelo callback com JUnit e mantém assertIsFocused. Novo HEAD 04d83cfb89dd502ec336fe92b1d1f0510af67e75, run #611 / 47577520877 QUEUED.
- Não considerar PR58 validada até #611 concluir e seus XML/APK/hash serem verificados.

### Outros gates em andamento
- PR59 PBOX-6C-F #608 / 47576862574: compile passou; instrumentação em andamento.
- PR60 PBOX-6C-G #610 / 47577181472: compile em andamento.
- PR57 #604 está verde; PR58 #611 aguarda; PR59 #608 e PR60 #610 aguardam conclusão.
- Main CI #1653 repetiu falha C# CS0246 Stream nos dois arquivos Windows já vistos em #1651; sem alteração adicional na main e sem autorização para corrigir Windows.


## Checkpoint de encerramento desta rodada — 05/12/2026

### Gates verdes com evidência completa nesta rodada
PR36 #602 (322/322), PR45 #592 (318/318), PR48 #593 (343/343), PR49 #594 (314/314), PR50 #596 (321/321), PR51 #597 (314/314), PR53 #598 (321/321), PR54 #599 (314/314), PR55 #600 (314/314), PR56 #603 (348/348), PR57 #604 (354/354). Para cada gate foram baixados XMLs e APKs e calculado SHA-256; detalhes e hashes estão nos registros cronológicos acima. PR52 é auditoria documental, não gate de runtime.

### Últimos gates ainda pendentes
- PR58 DEX-INPUT-1C-E: run #606 falhou apenas por assertions Compose incluindo rótulo; corrigido no HEAD 04d83cfb89dd502ec336fe92b1d1f0510af67e75. Novo run #611 / 47577520877 QUEUED.
- PR59 PBOX-6C-F: run #608 / 47576862574 — compilação SUCCESS, instrumentação ainda em execução.
- PR60 PBOX-6C-G: run #610 / 47577181472 — compilação SUCCESS, instrumentação ainda em execução.
- Main workflows #1651 e #1653 falharam no publish Windows por CS0246 Stream ausente nos arquivos AudioMonitorService.cs e RemoteControlServer.cs; não corrigir sem autorização Windows.
- Os dois arquivos de teste criados acidentalmente em main foram removidos; os caminhos foram confirmados ausentes. Os commits add/remove permanecem no histórico e estão documentados. Não fazer novas operações na main.

### Próxima ação exata
1. Poll #608, #610 e #611 até conclusão.
2. Para cada gate verde: baixar XML/APK, somar unitários + instrumentados, confirmar zero failures/errors/skipped, verificar minSdk 23/targetSdk 35 e SHA-256.
3. Se #611 falhar, corrigir o teste sem retirar assertIsFocused nem os asserts de estado do callback.
4. Reconciliar PR21–PR60; todos permanecem abertos/draft e sem merge na última verificação.
5. Resolver homologação física de áudio/USB-C/HDMI e multi-display.
6. Para PhoneBox, inspecionar o protocolo legado e planejar migração Android+Windows coordenada; não abrir listener enquanto HTTP/PIN em query string permanecer. TLS1.3 estrito precisa teste de compatibilidade em API23–28; não fazer downgrade silencioso.
7. Não alterar main/Windows/PC, não usar create_file sem branch explícita, não force-push e não reescrever histórico.

### Métrica oficial
62,25% global Android continua sendo o último percentual validado. Os lotes DeX/PhoneBox desta rodada não têm pesos individuais pré-registrados e aprovados, então não atribuir pontos retroativamente. A meta de 70% permanece pendente de critérios ponderados aprovados; não declarar 70% por contagem de PRs ou testes.


## Gate #608 aprovado — PR59 PBOX-6C-F — 05/12/2026

- Run #608 / 47576862574 SUCCESS no SHA a1833fb5a6863a90a55be37ff6467c9825f031bb.
- XML: 250 unitários + 113 instrumentados = 363/363; zero failures, errors e skipped.
- APK debug 17.830.470 bytes; SHA-256 772f554436fcb93b1571023b0aca9e7e2920e1f8ddfa4687f66f911dc2cfb804.
- Staging promotion policy validada em CI; exige tamanho completo, hash correspondente, fsync, sessão autenticada, destino com permissão e promoção atômica. Não faz I/O nem transfere arquivos.
- PR59 segue draft, sem merge.

### Ainda pendente
- PR60 #610 / 47577181472: compilação passou, instrumentação em andamento.
- PR58 #611 / 47577520877: fila/compilação em andamento após correção dos asserts Compose.


## Resumo quantitativo dos gates verdes desta rodada — 05/12/2026

- 12 gates Android verdes com XML e APK validados: PR36, PR45, PR48, PR49, PR50, PR51, PR53, PR54, PR55, PR56, PR57 e PR59.
- Soma das execuções reportadas nos XMLs desses gates: 3.946 testes executados, 0 failures, 0 errors, 0 skipped.
- Esse total é a soma de execuções por gate e inclui repetição dos mesmos testes em branches empilhadas; não representa 3.946 casos únicos.
- PR52 é auditoria documental; PR58 (#611) e PR60 (#610) ainda aguardam fechamento de CI.
- Métrica de conclusão permanece 62,25% por falta de pesos oficiais aprovados para os novos lotes; não converter volume de testes em pontos percentuais.


## PBOX-6C-C validation gate #650 — 05/12/2026 BRT

- Run #650 / run_id 47592243001 / HEAD SHA 6e5ed2a34ac7c502ad0153a08a3ea12eb63e6d90.
- Result SUCCESS: Android compile, unit tests, connected secondary-display emulator instrumentation and APK generation all passed.
- Unit XML: 230 tests, failures=0, errors=0, skipped=0 (45 suite XML files).
- Instrumentation XML: 113 tests, failures=0, errors=0, skipped=0 (API 35 emulator).
- Combined: 343/343 tests, failures=0, errors=0, skipped=0.
- APK artifact id 15963655747, size 17,126,035 bytes (ZIP artifact). Extracted app-debug.apk size 17,830,481 bytes; SHA-256 a7537ef2edb1aeceeafc7fffd00ab752cb74375ee38da7c931768d7cbf6ae6b1.
- APK artifact ZIP SHA-256 ce625f186bf65398e96f9a49574942b69245969be08b5bb361d483703d4be2fa.
- Reports artifact id 15963960700; ZIP SHA-256 961f61ba4093a99f9b573bfba0ef6a56bc2093a56207b14b6781facc71e63526.
- Manifest/build config inspected: minSdk=23, targetSdk=35; usesCleartextTraffic=true remains globally present and unchanged. This gate does not approve mTLS or PhoneBox transport.
- PR69 still draft/open/unmerged. No physical Wi-Fi/TV test claimed. HTTP remains plaintext; only private IPv4 binding + bearer header/fragment token + bounded request handling were validated by CI.


## PBOX-6C-C end-to-end gate #674 — current receiver HEAD

- Run #674 / run_id 47593286021 / HEAD SHA 0705fc47a33bd2e336b81ed23f44fdd43436247a — SUCCESS.
- Unit XML: 230 tests, 0 failures, 0 errors, 0 skipped.
- Connected Android instrumentation XML: 114 tests, 0 failures, 0 errors, 0 skipped. Includes WebDesktopReceiverInstrumentedTest.stateEndpointRequiresBearerTokenAndServesAuthorizedSnapshot: unauthenticated /state returns 401 and exact Bearer token returns 200 with snapshot content.
- Combined: 344/344, failures=0, errors=0, skipped=0.
- APK artifact id 15963454167; extracted app-debug.apk size 17,830,488 bytes; SHA-256 e71768ab7071fab399be804fbe419f937e034baf0ac15023f6bfd3c72e4cf7ed.
- APK ZIP artifact SHA-256 0ea9bfb2c38e248d71a75e1e3f702deb713fdd00233d7b08e27a0831ea16baca.
- Reports artifact id 15963359693; ZIP SHA-256 a341d7d42b9bfd15a8d22a54ecbda3aab7db03bd68bae550a662ff9761ab40f5.
- Manifest/build config remains minSdk 23 / targetSdk 35. usesCleartextTraffic=true remains unchanged globally. HTTP is still plaintext and the receiver is not PhoneBox mTLS.
- PR69 remains draft/open/unmerged. No physical TV/Wi-Fi validation claimed.
