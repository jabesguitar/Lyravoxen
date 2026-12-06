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

## Atualização operacional — 06/12/2026 — DeX Shell / PhoneBox

| Ordem | Frente | Branch/PR | Evidência mais recente | Estado / próxima ação |
|---|---|---|---|---|
| 1 | DeX Shell 3D taskbar | `feature/android-dex-shell3d-next-taskbar-validation` / PR92 | teste secundário de mouse adicionado; runs 47601170856, 47601189390, 47601202753 | IN_PROGRESS na última consulta; aguardar todos os resultados e auditar XMLs |
| 2 | DeX Multi-display + PhoneBox integração | PR85 / PR88 | runs 47597478607 e 47597671487 SUCCESS em SHAs exatas | evidência positiva para as SHAs; não equivale a homologação física |
| 3 | PhoneBox mTLS server E2E | PR89 / PR90 / PR91 | runs 47599167384, 47598725015, 47599296994 FAILURE | corrigir `SSLHandshakeException: connection closed` no teste E2E; não remover pinning/teste |
| 4 | DeX Multi 4B–4G | PR66/67/71/72/74/75 | branches/PRs existentes | validar cada SHA e XML; não assumir aprovação pela existência |
| 5 | DeX Input/Audio + PhoneBox4/5/6 | PR35–41, PR81–89 | branches/PRs existentes | validar gates individuais; separar implementação de homologação |

### Bloqueio mTLS confirmado
As execuções PR89/90/91 falham na instrumentação `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive`; stack aponta para `PhoneBoxMutualTlsConnector.connect` e `PhoneBoxMutualTlsServer.acceptOne` durante `startHandshake()`. Compilação principal e AndroidTest passam; APK não é gerado porque a instrumentação falha. A causa TLS exata ainda não foi isolada. Próximo passo é instrumentar erros de handshake em ambos os lados e corrigir preservando pinning, mutual auth e fail-closed.

### Regra de métrica
Global oficial continua 62,25% conforme ledger. PRs DeX/PhoneBox desta sequência não têm peso funcional oficial identificado neste ledger; sem pesos, não calcular contribuição ou anunciar 90%. CI, hardening, branches e documentação não contam como progresso funcional por si só.

### PR88 — evidência adicional auditada em 06/12/2026

Run 47597671487 SUCCESS no SHA `22b9a6ad4e67c0ef8ee3a6789019cb63113cd88e`; XMLs conferidos: 302 unitários +109 instrumentados=411/411, zero failures/errors/skipped. APK artifact 15966141857; APK interno 17.863.246 bytes; SHA-256 `b20e63d652f39f4641f38ec043945a9ba8fe4041bc237271678708aaecf44cdc`. Esta evidência fortalece integração DeX/PhoneBox na SHA específica, mas não gera crédito funcional sem peso registrado e não substitui QA físico.


## CHECKPOINT DE CONTINUIDADE — 06/12/2026 — PR92 DeX validada; PhoneBox mTLS em correção

### PR #92 — DEX-SHELL-3D — validação concluída
- Branch `feature/android-dex-shell3d-next-taskbar-validation`; SHA validado `66efcfb3de576458af9902849f04e602bd0d76c3`.
- Run Android APK build `47601202753`: SUCCESS. Relatórios artifact `15966498729`; APK artifact `15966743168`.
- XMLs auditados: 237/237 unitários + 106/106 instrumentados = **343/343**, zero failures/errors/skipped.
- Teste novo `DesktopTaskbarInstrumentedTest.secondaryMouseClickOpensContextMenuAndInvokesCallback`: PASS.
- APK interno `app-debug.apk`: 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- Isso valida o SHA da PR92 em emulador secundário; não equivale à homologação física HDMI/USB-C, mouse/teclado ou aparelhos reais. PR continua draft; não mesclar automaticamente.

### PhoneBox mTLS — falha reproduzida e correção candidata enviada
- PR #89 branch `feature/android-phonebox-pbox6l-server-e2e`; commit `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`.
- Auditoria do run #47599167384/artifact `15965699120`: 302 unitários +111 instrumentados =413; 1 falha instrumentada em `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive`; client e server reportam EOF durante handshake TLS.
- Inspeção identificou assimetria: `createPinnedServerSocketFactory` força o alias AndroidKeyStore com `pinnedKeyManagers`, mas `createPinnedSocketFactory` deixava o key manager escolher automaticamente. Como o trust manager de pin não anuncia CA issuers, a seleção automática pode omitir o certificado cliente.
- Commit `3c6f838...` aplica o alias explicitamente também no cliente, mantendo TLS 1.2/1.3, pin SHA-256, mTLS, consentimento e fail-closed; sem trust-all, sem cleartext e sem downgrade.
- Run para o novo commit: `47602089442`, IN_PROGRESS na última consulta. Não declarar resolvido até XML verde e APK. PR #89 permanece draft.
- PR #90 run `47598725015`: 302 unitários +111 instrumentados, uma falha mTLS idêntica, APK skipped.
- PR #91 run `47599296994`: 315 unitários +113 instrumentados, uma falha mTLS idêntica, APK skipped.

### Métrica oficial
- Global permanece **62,25%**. PR92 e a correção mTLS ainda não recebem pontos: não há peso funcional novo pré-registrado no ledger para esses itens, e a correção mTLS aguarda gate integral verde.
- Não transformar contagem de testes, CI verde ou APK em percentual sem vínculo explícito com os pesos oficiais. Meta do usuário: chegar a 90%; diferença aritmética atual: 27,75 p.p., ainda sem crédito adicional neste checkpoint.

### Próxima sequência
1. Acompanhar run `47602089442`; se falhar, usar o relatório e a exceção do lado server/client para diagnóstico adicional, sem remover pinning nem relaxar autenticação.
2. Com mTLS verde, auditar XMLs e APK/hash; validar o fluxo de transferência com consentimento e staging SAF.
3. Continuar lotes DeX/PhoneBox em branches independentes; preservar PRs e nunca tocar `main` ou Windows/PC.
4. Atualizar ledger apenas quando o peso oficial e todos os gates correspondentes forem satisfeitos.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PBOX-6I auditado; PBOX-6J e PBOX-6L em CI

### PBOX-6I / PR #83 — gate integral verde auditado
- Código validado no head `732239349475276cf01235cd48aff6e4707ea5e3`; run `47596949940` SUCCESS.
- XMLs auditados: 286 unitários (51 suítes) +106 instrumentados = **392/392**, zero failures/errors/skipped.
- APK artifact `15965621394`; APK interno 17.846.862 bytes; SHA-256 `189a29f1947f1ccd3ab47b73bb83112e3b43cf410b17063ab7461112bb90bf7e`.
- Evidência de emulador e CI apenas; rede física Wi-Fi/Ethernet/USB tether, interoperabilidade de sender independente e variação de SAF providers permanecem pendentes.
- Documento `docs/PBOX_6I_STREAM_TO_SAF_RECEIVER.md` e descrição PR83 atualizados com os resultados. PR segue draft, não mesclada.

### PBOX-6J / PR #86 — endurecimento do frame do manifesto
- Branch `feature/android-phonebox-pbox6j-transfer-manifest`; head `fac86eaa1a49799f0b430a81597ad612f9cc1571`.
- Acrescentados 2 testes unitários: rejeitar tipo de mensagem não suportado no byte 5 do header; rejeitar maxBytes negativo antes de ler o frame.
- Run `47602600876` em andamento na última consulta; compile/instrumentation/APK ainda sem resultado. Não creditar até gate integral verde e APK/hash.

### PBOX-6L / PR #89 — mTLS
- Commit de correção candidato `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`; run `47602089442` em andamento.
- Compilação principal e unitários concluíram SUCCESS; instrumentação secundária ainda em execução na última consulta; nenhum artifact publicado.
- Hipótese de causa: key manager cliente não selecionava explicitamente o alias AndroidKeyStore; correção agora força alias, sem relaxar pinning/mTLS/TLS mínimo. Ainda não confirmado como resolvido.

### DeX / PR #92
- Código SHA `66efcfb3de576458af9902849f04e602bd0d76c3`, run `47601202753` SUCCESS: 237 unit +106 instrumentados =343/343, clique secundário/context menu PASS; APK/hash já registrados em `docs/ANDROID_DEX_SHELL3D_VALIDATION_PLAN.md`.
- Atualização documental posterior não alterou o código validado. PR draft, sem merge.

### Métrica
- Global permanece **62,25%**. Não há peso funcional novo pré-registrado no ledger para PR83/86/89/92; portanto estes gates não recebem pontos automaticamente. O alvo 90% permanece meta do usuário, não status comprovado.
- Próxima sequência: concluir CI #47602089442 e #47602600876; auditar XMLs/APKs; depois avançar a integração de UI de transferência/consentimento e homologação física sem quebrar fail-closed.


## ADITIVO DE AUDITORIA — 06/12/2026 — PR69 web receiver e PBOX-6I

- PR69 `PBOX-6C-C` head `83c3ecc63782cb2531df74f3efc9ffdecfdb676b`, run `47594171812` (workflow run number 683) SUCCESS; XMLs: 230 unitários em 45 suítes +114 instrumentados = **344/344**, zero failures/errors/skipped. APK artifact `15964456587`; app-debug.apk 17.830.486 bytes; SHA-256 `d50367bd1b6b42be5652403e8cea7fa14250d5ae1cd459b62abb5c0f34dbf698`. PR description atualizada com auditoria.
- Limite de escopo: PR69 é o espelhamento web opt-in Smart TV/TV Box, NÃO o protocolo PhoneBox mTLS de transferência de arquivos. HTTP permanece plaintext conforme documentado; não declarar segurança equivalente ao mTLS.
- PR83 PBOX-6I run `47596949940` SUCCESS: 286 unitários +106 instrumentados =392/392, APK hash já registrado; implementação de stream bounded + staging SAF validada em CI/emulador.
- PR86 PBOX-6J commit `fac86eaa1a49799f0b430a81597ad612f9cc1571`, run `47602600876` ainda IN_PROGRESS na última consulta; inclui dois novos casos negativos de manifesto (message type e limite negativo).
- PR89 PBOX-6L commit `3c6f838cd3f1fcb00a4d47b00f2c61096941cc24`, run `47602089442` ainda IN_PROGRESS na última consulta; compilação principal passou, instrumentação pendente; não declarar handshake corrigido.
- Percentual global permanece 62,25%; não atribuir crédito automático a PRs/CI sem peso funcional pré-registrado no ledger.

## CONTINUIDADE — 06/12/2026 — PR93 isolada, DeX context menu reforçado, mTLS diagnóstico

### PR #93 — ANDROID-INTEGRATION-8 PhoneBox Storage + SAF (novo lote isolado)
- Branch feature/android-phonebox-storage-saf-isolated, base exata PR88 head 22b9a6ad4e67c0ef8ee3a6789019cb63113cd88e, head inicial d29efccbcc5af310407d01984b093fa7e7660311.
- Copiados apenas os 8 arquivos de política/store/snapshot e testes de PR91; MainActivity recebeu os dois painéis PhoneBox Lite e localização SAF. Sem PR89/PR90 mTLS stack. PR91 permanece aberta e intacta.
- PR93 criada draft: https://github.com/jabesguitar/Lyravoxen/pull/93. Run 47603017148 (742) em andamento; na última consulta ainda em setup/compile. Aguardar XML/APK/hash.
- Não declarar storage funcionalmente homologado até gate integral; testes de provider SAF físico continuam pendentes.

### PR #92 — teste de menu contextual mais forte
- Código anterior SHA 66efcfb3de576458af9902849f04e602bd0d76c3 run 47601202753 verde, 343/343.
- Novo commit 1361e7745569e1fa5fa65ed69347487c7b7ccb22: após right-click, exige que item visível 'Abrir seção: Letras' exista; clica; verifica callback de abertura exatamente uma vez e menu dispensado.
- Run 47603068589 (743) em andamento; não reutilizar a aprovação anterior para este novo SHA.

### PR #89 — mTLS: primeira correção não resolveu, diagnóstico aprofundado enviado
- Run 47602089442 terminou FAILURE: compilação/unitários SUCCESS; instrumentação 111 testes, 1 falha em optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive; stack client SSLHandshakeException: connection closed, server SSLHandshakeException com EOF em acceptOne:startHandshake; artifact reports 15967886661; APK skipped.
- Diagnóstico atual: alias explícito por si só não resolveu. Commits a618644841feeb2c082dcb406be8deeb489698ca, 724962ee3e6cea818b09f38fbe5e5f24d89af4d2, c6445b7cbcb524cbdc0b9eb07cefc25f4d48777d acrescentam trace não secreto de alias selecionado e trust-manager pin checks, e assertions que exigem seleção/pinning dos dois lados.
- Novo run 47603178006 (746) QUEUED na última consulta. Próximo passo: extrair a trace do XML e identificar qual seleção/check não ocorre ou falha; não supor causa nem reduzir TLS.

### PR #83 e #69 — gates anteriores auditados
- PR83 PBOX-6I: 392/392, APK hash 189a29f1947f1ccd3ab47b73bb83112e3b43cf410b17063ab7461112bb90bf7e.
- PR69 web receiver: 344/344, APK hash d50367bd1b6b42be5652403e8cea7fa14250d5ae1cd459b62abb5c0f34dbf698. Não confundir: PR69 é espelhamento web HTTP plaintext opt-in, não protocolo de arquivo PhoneBox mTLS.

### Métrica
- Global oficial permanece 62,25%. Não há peso funcional novo pré-registrado no ledger para PR69/83/86/89/92/93; não creditar automaticamente contagem de testes, APK ou branches. Meta do usuário segue 90%; diferença contábil atual 27,75 p.p., sem inventar avanço.
- Preservar minSdk 23, Android-only, sem root/Shizuku obrigatório, sem APIs pagas, sem tocar main ou Windows. Todas as PRs permanecem draft e sem merge automático.



## LOTE ADICIONAL — 06/12/2026 — PHONEBOX-SAF-1 / PR94

- PR94 criada draft: https://github.com/jabesguitar/Lyravoxen/pull/94.
- Branch feature/android-phonebox-location-invalid-uri-test, base PR93 branch feature/android-phonebox-storage-saf-isolated at SHA d29efccbcc5af310407d01984b093fa7e7660311, head f8b16f3852fdd870668404e453a3386888c97cdb.
- Adiciona teste instrumentado negativo: SAF document URI (content://.../document/...) deve ser rejeitada quando o método exige tree URI; resultado PERMISSION_REVOKED; nenhuma referência inválida fica persistida; estado interno continua INTERNAL_ONLY.
- Código de produção não foi alterado; teste ainda aguarda run/CI, XML e APK. Não atribuir crédito antes do gate integral.



## RESULTADO AUDITADO — 06/12/2026 — PBOX-6J PR86 GREEN

- PR86 PBOX-6J código validado no SHA fac86eaa1a49799f0b430a81597ad612f9cc1571; run 47602600876 (741) SUCCESS.
- XMLs: 296 unitários em 52 suítes +106 instrumentados = **402/402**, zero failures/errors/skipped. Inclui os dois novos testes negativos de tipo de mensagem e maxBytes negativo.
- APK artifact 15967194762; app-debug.apk 17.846.863 bytes; SHA-256 9fc8eaa198f36d49781a0fd62e82cbd4b05ba66cf1ad3888303d0c87f3c0c754.
- Documento PBOX_6J e PR86 atualizados; atualização posterior é documental, código validado não mudou. PR86 permanece draft; sender independente e transferência física ainda pendentes.
- Este gate não altera automaticamente o global 62,25%, pois PBOX-6J não possui peso funcional pré-registrado no ledger oficial.



## RESULTADO E RETESTES — 06/12/2026 — PR93 GREEN / PR92 compile fix / PR94

### PR93 PhoneBox Storage + SAF
- Run 47603017148 (742) terminou SUCCESS no code SHA d29efccbcc5af310407d01984b093fa7e7660311.
- XMLs auditados: 315 unitários em 54 suítes +111 instrumentados = **426/426**, zero failures/errors/skipped.
- APK artifact 15967798099; app-debug.apk 17.879.640 bytes; SHA-256 63e062ee5b46477a4f5a76d2cca1290c31daaa7776fe41a9009a9ffa7c0e6d83.
- PR93 e docs atualizados; commit posterior apenas documental. SAF provider físico e transferência de arquivos pelo UI ainda pendentes.

### PR92 DeX context menu
- Run 47603068589 (743) falhou em compileDebugAndroidTestKotlin, não chegou à instrumentação: Compose UI test dependency não expõe imports assertExists/assertDoesNotExist.
- Commit 14122f812fdc869376e6d35e7f1befbfe5d6732b troca assertExists por assertIsDisplayed (já usado no projeto) e remove somente a assertion pós-dismissal não suportada; preserva right-click, ação visível, click e callback exatamente uma vez.
- Novo run 47603609035 (749) está IN_PROGRESS na última consulta; aguardar compile, instrumentação, APK e XML. Não usar 343/343 anterior como validação desse SHA.

### PR94 PHONEBOX-SAF-1
- Branch feature/android-phonebox-location-invalid-uri-test, head f8b16f3852fdd870668404e453a3386888c97cdb; PR draft https://github.com/jabesguitar/Lyravoxen/pull/94, base PR93.
- Teste instrumentado verifica rejeição de document URI quando tree URI é exigida; status PERMISSION_REVOKED; nenhuma URI inválida persistida; modo interno permanece INTERNAL_ONLY.
- Run 47603417441 (747) IN_PROGRESS; compile passou, instrumentação em execução na última consulta.

### PR89 mTLS
- Run 47603178006 (746) compile SUCCESS; instrumentação em execução na última consulta. Diagnostic trace de alias/trust ainda aguarda XML para root cause.

### Métrica
- Global permanece 62,25%; PR93/86/92/94 e demais branches DeX/PhoneBox sem peso funcional pré-registrado não alteram ledger automaticamente.



## AJUSTE FINAL DA PR92 — 06/12/2026

- PR92 code head atual b0524a11bc2b9cff55be0af549d78fda1c4f04ed; acrescentado import explícito androidx.compose.ui.test.assertIsDisplayed após revisão de imports do arquivo. Run #47603894118 (751) é o gate do head atual.
- Run #47603609035 (749) valida o commit anterior 14122f812fdc869376e6d35e7f1befbfe5d6732b, que chamou assertIsDisplayed sem import explícito; seu resultado não deve ser aplicado ao head mais novo. Aguardar ambos e usar o SHA exato.
- O erro #47603068589 (743) está documentado: assertExists/assertDoesNotExist não existem nesta versão da dependência; correção removeu esses imports não suportados e mantém a ação de menu/callback.
- Não há novo crédito funcional. Global 62,25% até ledger oficial.



## DIAGNÓSTICO mTLS E ESTADO PR92 — 06/12/2026

- PR89 run 47603178006 (746) terminou FAILURE em 111 instrumentados, 1 falha E2E; reports artifact 15968710457. Trace revelou: server-alias-ready, client-alias-ready, server-choose-server-socket RSA selected=false e EC selected=true; nenhum evento client-trust-server-check ou client-choose-client antes do EOF. Isso localiza o corte antes da seleção de certificado cliente, mas não distingue ainda se o certificado do servidor foi transmitido/aceito nem se o cliente recebeu CertificateRequest.
- PR89 recebeu diagnóstico de progressão de socket: client socket-created/protocols/TCP-connected/handshake-start/complete/error; server listener config/peer accepted/handshake-start/complete/error; protocolo, needClientAuth, cipher count e classes/mensagens curtas de erro. Commits ddf470272c2e12226f262991c4b4a837a739af16, 8c0233c7cfebc3aadb22892f858b12996f98eef8, 281b9ca3b79f9b9b68036a391aae3b9ebfc93a1c. Novo run #47604095818 (752) em andamento para extrair trace mais completo.
- PR92 run 47603609035 (749) falhou em compileAndroidTestKotlin: unresolved assertIsDisplayed porque import ausente no SHA 14122f8. Corrigido no head b0524a11bc2b9cff55be0af549d78fda1c4f04ed com import explícito. Run #47603894118 (751) já compilou main e AndroidTest; instrumentação está em andamento.
- PR94 run #47603417441 (747) compile SUCCESS; instrumentação ainda em andamento. PR93/PR86 continuam gates verdes auditados.
- Não atribuir pontos sem pesos funcionais pré-registrados; global 62,25% permanece.



## RESULTADO AUDITADO — 06/12/2026 — PHONEBOX-SAF-1 PR94 GREEN

- PR94 code SHA f8b16f3852fdd870668404e453a3386888c97cdb, run 47603417441 (747): SUCCESS.
- XMLs auditados: 315 unitários em 54 suítes +112 instrumentados = **427/427**, zero failures/errors/skipped. O novo teste de rejeição de document URI como tree URI passou.
- APK artifact 15968577239; app-debug.apk 17.879.641 bytes; SHA-256 8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e.
- PR94 body atualizado com o resultado. É teste instrumentado em emulador; SAF provider físico SD/USB ainda pendente. PR draft, sem merge.
- Não há peso funcional pré-registrado no ledger para esta cobertura de segurança; global permanece 62,25%.


## EXECUÇÃO CONTINUADA — 06/12/2026 — PhoneBox storage/SAF gates verdes; PBOX-6M sender aberto

### Gates novos auditados por XML e APK
- PR86 PBOX-6J, head `2ae94fb0accd206a714efc8a01862ed8ca4f8ed3`, run `47603507398`: SUCCESS; 296 unit +106 instrumented =402/402, zero failures/errors/skipped. APK artifact `15967494909`; app-debug.apk 17.846.863 bytes; SHA-256 `2db7dbf1daaa38d570efca7ffe6bbe0047bee967fc419198f60d2559ad3dacf0`.
- PR93 ANDROID-INTEGRATION-8: code SHA `d29efccbcc5af310407d01984b093fa7e7660311` run `47603017148` SUCCESS; documentation-only head `790f45498e650657b1b887023349dbf4e77de467` run `47603701671` SUCCESS. Latest XMLs 315 unit +111 instrumented =426/426, zero failures/errors/skipped. APK artifact `15968453241`; app-debug.apk 17.879.640 bytes; SHA-256 `77287dd5ce4557d79caf528d0616e143024b4ca182e71785ae2f68e597a818e2`.
- PR94 PHONEBOX-SAF-1, head `f8b16f3852fdd870668404e453a3386888c97cdb`, run `47603417441`: SUCCESS; 315 unit +112 instrumented =427/427, zero failures/errors/skipped. Invalid document URI is rejected without persisting it as a tree; internal-only state remains intact. APK artifact `15968577239`; app-debug.apk 17.879.641 bytes; SHA-256 `8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e`.

### Frentes ainda em execução
- PR89 PBOX-6L diagnostic head `281b9ca3b79f9b9b68036a391aae3b9ebfc93a1c`, run `47604095818`: compile SUCCESS; secondary-display instrumentation still IN_PROGRESS. Previous trace run `47603178006` failed the mTLS E2E; server alias selected, but no client key-selection or trust callback was observed before EOF. New trace records TCP connect/accept, enabled protocols, mutual-auth flags and handshake progression. Do not claim mTLS fixed until the E2E is green.
- PR92 DeX context-menu stronger assertion head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed`, run `47603894118`: compile SUCCESS; instrumentation still IN_PROGRESS. The earlier 343/343 run validates only code SHA `66efcfb`, not this stronger visible-action/callback test.
- PR95 PBOX-6M sender/receipt, branch `feature/android-phonebox-pbox6m-sender-receipt`, head `b0ee32ceb0ca879d1623901fcf2888eb0afb7142`, run `47604536659`: IN_PROGRESS. Adds bounded PBRX receipt, sender preflight size/hash before network, TLS/pin checks, exact declared-byte stream and Delivered only after a positive receipt bound to the transfer ID. Receiver sends a receipt only after SAF promotion or a bounded negative result. Sender currently accepts an app-private staged File; SAF InputStream staging and user UI are still separate.

### Segurança e integração
- PR95 is stacked on PR89; its end-to-end mTLS acceptance is blocked until PR89 handshake passes. Unit/compile results must be reported separately from the E2E gate.
- No trust-all, cleartext fallback, TLS downgrade, wildcard listener, automatic listener, root/Shizuku, source deletion, main or Windows changes.
- Physical SD/USB provider, Wi-Fi/Ethernet, USB tether, HDMI/USB-C, DisplayLink and physical mouse/keyboard QA remain outstanding.

### Métrica
- Global official remains **62,25%**. These PR86/93/94/95 deliverables have no new pre-registered functional weight identified in the official ledger; CI/test counts/APKs alone do not change the percentage. The user's 90% target remains active, but must be supported by the approved weighted checklist and acceptance gates.

### Próxima sequência
1. Finish PR89 run `47604095818`; inspect the full non-secret trace and isolate the first missing handshake progression event.
2. Finish PR92 run `47603894118`; audit XML/APK for the stronger context-menu action.
3. Finish PR95 run `47604536659`; fix compile/unit failures if any, then audit XML/APK; only after PR89 mTLS green add integrated sender→receiver instrumented acceptance.
4. Keep all PRs draft and unmerged; update this ledger only when a pre-registered weighted functional item and its complete gate are satisfied.


## FECHAMENTO DE TESTE DeX + NOVO LOTE SAF — 06/12/2026

### PR92 — menu contextual DeX completo validado
- Head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed`, run `47603894118`: SUCCESS.
- XMLs auditados: 237 unit +106 instrumented =343/343, zero failures/errors/skipped.
- Teste de clique secundário agora confirma callback do menu, ação visível “Abrir seção: Letras”, click na ação e callback de abertura exatamente uma vez.
- APK artifact `15968815994`; app-debug.apk 17.814.104 bytes; SHA-256 `c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26`.
- Hardware real ainda não homologado; PR permanece draft, sem merge.

### PR96 — PBOX-6N SAF source staging
- Branch `feature/android-phonebox-pbox6n-saf-source-staging`, PR draft https://github.com/jabesguitar/Lyravoxen/pull/96, base PR95.
- Implementa cópia bounded de InputStream SAF para cache privado, SHA-256 e tamanho calculados durante o stream, nome/MIME validados, .part finalizado apenas dentro do cache, cleanup garantido em erro/cancelamento, handle closeable remove apenas cópia privada.
- Testes cobrem hash/bytes exatos, limite, metadados inseguros, cancelamento, falha de leitura e arquivo vazio.
- Head `c5f2c2c768dd13dd49dd191cba06d7eece03f912`, run `47604718430` IN_PROGRESS na última consulta; aguardar XML/APK e auditar. Não declarar validado antes do gate.

### Runs simultâneos restantes
- PR89 PBOX-6L mTLS diagnóstico: run `47604095818` IN_PROGRESS, compile SUCCESS, instrumentação em execução.
- PR95 PBOX-6M sender/receipt: run `47604536659` IN_PROGRESS; sender exige receipt positiva vinculada ao transferId para retornar Delivered.
- PR96 PBOX-6N: run `47604718430` IN_PROGRESS.

### Métrica
- Global oficial permanece **62,25%**; não há peso funcional pré-registrado novo para PR92/93/94/95/96. Não converter testes ou APK em pontos sem vínculo ao ledger. Meta de 90% continua pendente de entregas pesadas e gates.


## PBOX-6M/6N — correção de compilação e nova validação — 06/12/2026
- PR95 run `47604536659` falhou em compileDebugUnitTestKotlin por um único erro no fake de teste: propriedade output ocultava membro da interface sem `override`. Corrigido no commit `b6bfccd167f0023dbc50698b06d8951aa161ee3b`; nenhuma lógica produtiva/assertion foi removida. Novo run `47604837565` IN_PROGRESS.
- PR96 carrega a mesma correção de compatibilidade no commit `409ea0bd84507465ae2591a3d9e53bda7a848dab`; run `47604718430` IN_PROGRESS.
- PR89 mTLS run `47604095818` continua com compile SUCCESS e instrumentação em execução; sem relatório final ainda.
- PR92 stronger context-menu head `b0524a11bc2b9cff55be0af549d78fda1c4f04ed` run `47603894118` SUCCESS: 343/343, APK 17.814.104 bytes, SHA-256 `c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26`.


## PBOX-6L — segundo estágio de diagnóstico mTLS — 06/12/2026
- Run `47604095818` concluiu FAILURE após compile SUCCESS; 111 instrumentados, 1 falha no E2E mTLS; reports artifact `15968915972`; APK skipped.
- Trace não secreto: primeiro TCP recebeu ECONNREFUSED enquanto listener ainda fazia bind; retry conectou. Server aceitou TCP, iniciou TLS com `needClientAuth=true`, selecionou certificado EC; depois falhou em leitura do socket. Cliente recebeu `connection closed`. Não houve evento de trust-manager do cliente nem de chooseClientAlias.
- Isso delimita a falha ao avanço do handshake antes da validação do certificado servidor/seleção do certificado cliente; não comprova causa final.
- Commit `062632b8bc688f775d65b62a0629364717d2fb1f` adiciona diagnóstico não secreto de getClientAliases/getServerAliases, cadeia/private key e contagem de accepted issuers.
- Novo run `47604986549` QUEUED. Próxima ação: ler o trace ampliado para distinguir se Conscrypt enumera alias cliente, rejeita keyType ou encerra antes da seleção. Não alterar TLS 1.2/1.3, pinning, mTLS ou fail-closed.


## PR96 PBOX-6N — compile gate verde — 06/12/2026
- Current head `409ea0bd84507465ae2591a3d9e53bda7a848dab`, run `47604846329`: main/Kotlin and unit compilation SUCCESS; secondary-display instrumentation is IN_PROGRESS. Await full XML/APK audit.
- Older run `47604718430` belongs to the pre-correction head and failed only because the stacked FakeSession.output test property lacked override; fix is present in current head.


## PBOX-6M/6N — compilação aprovada, instrumentação em andamento — 06/12/2026
- PR95 head `b6bfccd167f0023dbc50698b06d8951aa161ee3b`, run `47604837565`: Kotlin/main + unit compilation SUCCESS; instrumentação secundária IN_PROGRESS.
- PR96 head `409ea0bd84507465ae2591a3d9e53bda7a848dab`, run `47604846329`: Kotlin/main + unit compilation SUCCESS; instrumentação secundária IN_PROGRESS.
- PR89 expanded mTLS diagnostics head `062632b8bc688f775d65b62a0629364717d2fb1f`, run `47604986549`: Gradle setup complete; main/Kotlin compilation IN_PROGRESS. No new handshake result yet.


## PBOX-6O — destino interno PhoneBox Lite implementado em PR draft — 06/12/2026
- PR97 https://github.com/jabesguitar/Lyravoxen/pull/97, branch `feature/android-phonebox-pbox6o-internal-receive`, head `da4b0c2a31f55243156ad4b867b196fcbb5cf977`, run `47605438893` IN_PROGRESS.
- Implementa destino interno exato `phonebox-internal://default`, autorização fail-closed, contrato comum de staging SAF/interno, provider app-private com canonical path, controle de URI criado/aberto uma vez, bloqueio de traversal/overwrite, staging oculto e promoção após SHA-256.
- Cota Lite: preserva 512 MiB livres, volume cap 20% e import individual máximo 512 MiB.
- Testes cobrem marker, path traversal, URI externo, single-open, quota, promoção e receipt positivo do receiver.
- Conteúdo interno ainda não tem file browser UI, ações de rename/delete e política de limpeza/retention; não anunciar como experiência completa até esses lotes e CI/hardware.


## PR96 PBOX-6N — testes unitários aprovados; bloqueio herdado mTLS — 06/12/2026
- Run `47604846329`: **319/319 unitários PASS**; instrumentados **110/111 PASS**, 1 falha herdada em `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` (connection closed/EOF do PBOX-6L). APK skipped.
- Os testes de source stager PBOX-6N estão dentro dos 319 unitários aprovados; nenhuma falha do stager.
- Não marcar PR96 como gate completo até o PBOX-6L mTLS passar e instrumentação + APK ficarem verdes.


## PBOX-6M — unit suite verde; E2E mTLS herdado ainda falha — 06/12/2026
- PR95 run `47604837565`: **314/314 unitários PASS**, **110/111 instrumentados PASS**; única falha é E2E mTLS herdado de PR89 (connection closed/EOF). APK skipped.
- Sender/receipt codec, source preflight e entrega condicionada a receipt positiva passaram nos unitários. Isso valida o protocolo local, não uma entrega real entre dispositivos.
- PR96 run `47604846329`: 319/319 unitários; 110/111 instrumentados; mesma falha mTLS herdada; APK skipped.
- PR97 primeira execução `47605438893` falhou na compilação por missing return em renameDocument; corrigido em `cbb8add5f67647aeaed206b020e7ef079e063ccc`; aguardar run do head corrigido.


## PBOX-6L — certificado cliente anunciado no CertificateRequest — 06/12/2026
- Trace run `47604986549`: servidor anunciava 0 accepted issuers; escolheu certificado EC e carregou private key/cadeia, mas Conscrypt não enumerou nem escolheu alias cliente e o handshake encerrou por EOF.
- Hipótese técnica: CertificateRequest sem issuer DN não fez Conscrypt selecionar o certificado AndroidKeyStore self-signed, embora o trust manager tivesse o pin correto.
- Fix candidato em `053b58201a5e38cd6a386c923806ed77870ec353`: createPinnedServerSocketFactory exige DER do certificado cliente correspondente ao pin; valida validade e fingerprint; PhoneBoxPinnedClientTrustManager retorna esse certificado em getAcceptedIssuers(). O pin SHA-256 continua sendo verificado em checkClientTrusted.
- E2E test atualizado para fornecer clientIdentity.certificate.encoded; teste instrumentado novo confirma issuer e pin mismatch.
- Run `47605753364` no código atualizado: compile SUCCESS, instrumentação IN_PROGRESS. Aceitar somente se trace mostrar client choose alias, client trust, server client trust e transferência SAF completa.
- Nova dependência de produto: pairing futuro precisa trocar e persistir DER do certificado + fingerprint, não apenas fingerprint. PR permanece draft; sem merge.

### PR97 PBOX-6O — correção de compilação e preflight
- Run inicial `47605438893` falhou em Kotlin compile por retorno ausente em renameDocument. Corrigido em `cbb8add5f67647aeaed206b020e7ef079e063ccc`.
- Follow-up `5d9a0a2430b60acfbbc68a923aaee4338bc177d4` valida tamanho/hash antes de criar staging interno, evitando partial vazio em metadata inválida. Novo CI do head mais recente ainda não apareceu na última consulta.


## PBOX-6L — AndroidTest compile follow-up — 06/12/2026
- Run `47605753364` compiled main + unit successfully but failed at `:app:compileDebugAndroidTestKotlin`: the consent-only test still used the old two-argument createPinnedServerSocketFactory.
- Updated that test to provide the paired client identity certificate + matching fingerprint in commit `8ae373aee77e60d211159bfcb05d45c3aec5b1ca`; the consent assertion remains unchanged.
- New CI on the corrected head required; do not infer mTLS handshake result from this compile-only failure.


## PBOX-6O — correções compiladas; instrumentação em execução — 06/12/2026
- PR97 corrected code head `5d9a0a2430b60acfbbc68a923aaee4338bc177d4`, run `47605946501`: Kotlin/main + unit compilation SUCCESS; instrumentation IN_PROGRESS.
- PR98 metadata regression head `89ad8db94e30e8096722a4a7093281c6d4bd49b3`, run `47606108588`: Kotlin/main + unit compilation SUCCESS; instrumentation IN_PROGRESS.
- PR98 adds negative hash and negative declared-size tests ensuring invalid metadata creates no internal partial file. Both runs inherit the mTLS instrumented gate from PR89; do not treat compile success as full acceptance.


## PBOX-6P — bundle público de identidade e store de peers — 06/12/2026
- PR99 https://github.com/jabesguitar/Lyravoxen/pull/99, branch `feature/android-phonebox-pbox6p-peer-identity-bundle`, head `5c4d31d8dc0dc3f25ecdab425fe59fa31c736928`, run `47606433270` IN_PROGRESS.
- PBOX1 codifica DER X.509 + SHA-256 em frame versionado limitado; parser valida magic/version/tamanho/DER canônico/fingerprint.
- PhoneBoxPeerIdentityStore persiste somente certificado público e fingerprint em SharedPreferences app-private; add/remove exigem confirmação explícita; limite 32 peers.
- Sem private key, PIN, token ou payload exportado. Esse bundle fornece o DER que createPinnedServerSocketFactory agora exige para anunciar issuer DN; pairing QR/UI ainda não existe.


## CONTINUIDADE — 06/12/2026 — novas validações isoladas PhoneBox + diagnóstico mTLS + UI de pareamento

### DeX / SAF já validados
- PR92 DeX Shell taskbar: código SHA 66efcfb3de576458af9902849f04e602bd0d76c3, run 47601202753 SUCCESS; XMLs 237 unit +106 instrumented =343/343, zero failures/errors/skipped; clique secundário/context menu passou; APK artifact 15966743168, app-debug.apk 17.814.103 bytes, SHA-256 91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56.
- PR93 PhoneBox storage + SAF location isolado: head 790f45498e650657b1b887023349dbf4e77de467, run 47603701671 SUCCESS, 315 unit +111 instrumented=426/426, zero failures/errors/skipped; APK artifact 15968453241, 17.879.640 bytes, SHA-256 77287dd5ce4557d79caf528d0616e143024b4ca182e71785ae2f68e597a818e2.
- PR94 SAF URI negative-path: SHA f8b16f3852fdd870668404e453a3386888c97cdb, run 47603417441 SUCCESS, 315 unit +112 instrumented=427/427; APK artifact 15968577239, 17.879.641 bytes, SHA-256 8b5de276bd010aba08ca9e0b38bef853bb7633f56e27745bfc20e27d9ec53d1e. QA real provider SD/USB continua pendente.
- PR35 DEX-INPUT-1A run 47566327816 SUCCESS; PR36 DEX-AUDIO-1A run 47575588683 SUCCESS; PR37 PhoneBox PBOX-4A run 47566057305 SUCCESS; PR40 DEX-INPUT-1B run 47566816999 SUCCESS; PR50 DEX-SHELL-3A run 47590535919 SUCCESS; PR64 base taskbar run 47594527722 SUCCESS; PR65 focus regression run 47593168963 SUCCESS; PR68 secondary-click regression run 47593622429 SUCCESS. Evidência vale para os SHAs individuais; sem peso oficial identificado, não creditar pontos por contagem de PRs/CI.
- PR63 DEX-MULTI-4A foi atualizado documentalmente para revalidação no head 7f24916c49cd2052e9eb97e40fa299c849037d41; nenhum run novo apareceu na consulta. Não considerar validado até CI exata verde. O código head anterior era b6a25f6997eb7e1adc171050244104babd74e9c6; PR64 é a base validada cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681.

### PhoneBox mTLS — diagnóstico mais preciso, ainda falhando
- PR89 head corrigido AndroidTest 8ae373aee77e60d211159bfcb05d45c3aec5b1ca, run 47606222999 FAILURE; XML artifact 15969123857: 302/302 unit +111/112 instrumented; única falha PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive; APK skipped.
- Trace do run 47606222999: server-trust-accepted-issuers:1; servidor seleciona alias EC e recupera private key/cadeia de 1 certificado. Porém não aparece callback do key manager cliente (client-choose-client) nem callback de confiança do certificado servidor (client-trust-server-ok) antes de EOF. Logo, anunciar o certificado como accepted issuer não resolveu o handshake. Não alegar correção.
- PR97 PBOX-6O run 47606064248: 302/302 unit +111/112 instrumented, uma falha herdada do mesmo mTLS; artifact reports 15969123857; APK skipped.
- PR98 PBOX-6O metadata validation run 47606108588: 325/325 unit +110/111 instrumented, uma falha herdada mTLS; artifact reports 15969138941; APK skipped. Regressões de hash/tamanho inválidos antes de criar staging estão na suite unitária verde.
- PR99 PBOX-6P peer identity bundle/store run 47606433270: 305/305 unit +113/114 instrumented, uma falha herdada mTLS; artifact reports 15969865574; APK skipped. Codec e store têm testes próprios verdes, mas PR99 não é gate integral.
- PR95 PBOX-6M run 47604837565: 314/314 unit +110/111 instrumented; única falha mTLS herdada; APK skipped.
- PR96 PBOX-6N run 47604846329: 319/319 unit +110/111 instrumented; única falha mTLS herdada; APK skipped.

### Lotes isolados abertos para não bloquear progresso
- PR100 PBOX-6P isolated validation: branch feature/android-phonebox-pbox6p-isolated-validation, head 9cd154ac1c49377c0ba9e0873e04903873171a1b, base PR93 green. Copiou codec PBOX1 DER+SHA-256, store público de peers e testes do PR99 para validar sem herdar PBOX-6L. Run 47607501334: compilação Kotlin/main SUCCESS; instrumentação em andamento na última consulta. PR draft, sem merge.
- PR101 raw mTLS diagnostic: branch feature/android-phonebox-mtls-raw-handshake-diagnostic, head 3617f481de32a2ecbc2c5eb08aed57f1689f9abe, base PR93 green. Adiciona dois testes diretos SSLServerSocket/SSLSocket, um TLS 1.2 e outro TLS 1.3, com AndroidKeyStore e os mesmos trust managers/pins; independente dos wrappers PhoneBox. Run 47607594021: compilação SUCCESS; instrumentação em andamento. O teste deve indicar se o handshake raw falha por protocolo/provider ou se a falha está na integração wrapper; não substitui o E2E real.
- PR102 PBOX-6P pairing UI: branch feature/android-phonebox-pbox6p-pairing-ui, head eccc633d2feea3a335387abd828ac50af9ed10c5, base PR100. UI copia o código público PBOX1 local, valida código do peer, verifica validade do certificado, mostra fingerprint e exige confirmação antes de persistir/remover. Somente certificado público + fingerprint; private key permanece AndroidKeyStore. Não inicia transferência nem contorna mTLS. Run 47607814998 IN_PROGRESS, compilação pendente na última consulta.
- PR100/101/102 continuam draft; nenhum merge automático. Não alterar main nem Windows.

### Métrica oficial
- Global continua 62,25%. Meta do usuário: 90%; diferença 27,75 p.p.
- PR92, PR93, PR94 e outras CIs verdes são evidência técnica nas SHAs específicas, mas ainda não foi localizado peso funcional pré-registrado novo para esses lotes no ledger. Não creditar percentuais sem peso e gate funcional; PRs95–99 continuam bloqueadas pelo mTLS.
- QA física ainda pendente: HDMI/USB-C, docks, mouse/teclado, áudio, hot-plug, dispositivos reais, SAF provider SD/USB e interoperabilidade mTLS real.

### Próximas ações
1. Acompanhar #47607501334 (PR100), #47607594021 (PR101) e #47607814998 (PR102); auditar XML e APK/hash nos que terminarem.
2. Usar o resultado de PR101 para escolher o próximo diagnóstico mTLS: se raw TLS 1.2/1.3 funcionar, isolar listener/connector wrappers; se falhar, focar seleção de certificado/Conscrypt e assinatura/capabilities, sem trust-all/cleartext/downgrade.
3. Prosseguir com integração do store de peers ao listener/connector e UI de transferência somente após o gate mTLS.
4. Avançar o PhoneBox Lite receive destination e file lifecycle: a pasta interna ainda não tem browser UI/rename/delete/retention; não afirmar experiência completa.
5. Revalidar PR63 DEX-MULTI-4A; acompanhar branches 4B–4G e DEX Input/Audio em seus SHAs.
6. Atualizar esta memória e o ledger após cada gate; manter global em 62,25% até pesos/gates funcionais serem satisfeitos.


### Auditoria de integridade de branches — 06/12/2026
- Durante a criação da PR103, duas chamadas de criação de arquivo foram feitas sem o argumento branch e gravaram temporariamente dois arquivos novos na árvore main: o teste Compose do painel de pareamento e o documento de instrumentação.
- A ocorrência foi corrigida imediatamente com commits de remoção em main: 536224003c9f70b66bf1909c2b7ccd0a4eed0545 e 388e671af1b572e1f4af122f5da0f7c4a4a6efd7.
- Verificação posterior no ref main confirmou que ambos os caminhos estão ausentes. Nenhum arquivo de código existente foi editado; contudo, a história de main contém os commits de criação e remoção. Não fazer reset/force-push nem novas alterações em main; manter apenas a árvore restaurada.
- Os arquivos corretos foram então incluídos na branch feature/android-phonebox-pbox6p-pairing-ui-tests por update_file em arquivos existentes. PR103 head final no checkpoint: d579b3ceb7c3bda38aa66d00f2f3933888a3d318.


## ATUALIZAÇÃO DE EXECUÇÃO — 06/12/2026 — PR100 verde; diagnóstico TLS raw; UI PBOX1 instrumentada

### PR100 PBOX-6P isolada — gate integral aprovado
- Head validado 9cd154ac1c49377c0ba9e0873e04903873171a1b; run 47607501334 SUCCESS.
- XML artifact 15970670820: 318 unit +113 instrumented =431/431, zero failures/errors/skipped.
- APK artifact 15970351435; app-debug.apk 17.879.643 bytes; SHA-256 d3d1db551c0b0ddf08cba0b001729ff6689906710f34b6c620816169fc05e8fd.
- Valida independentemente PBOX1 public cert bundle + peer store, sem herdar falha mTLS. Não valida handshake, QR pairing ou transferência. PR100 draft, sem merge.

### PR101 mTLS raw socket — falha reproduzida nos dois protocolos
- Head inicial 3617f481de32a2ecbc2c5eb08aed57f1689f9abe; run 47607594021 FAILURE na instrumentação; compile e unitários passaram.
- XML artifact 15970725733: 315/315 unit +111/113 instrumented; duas falhas, ambas nos novos testes raw TLS 1.2 e TLS 1.3; ambas SSLHandshakeException connection closed/EOF. APK skipped.
- Trace de ambos: server-trust-accepted-issuers:1; server alias EC selecionado; cadeia recuperada; nenhum callback client-choose-client ou client-trust-server-ok antes de EOF. O defeito aparece mesmo sem PhoneBox listener/connector wrappers, então não atribuir apenas à camada de transporte.
- Follow-up commit 44bf2b085a221e0d1ffb4629d3717ae82f93d3aa: adiciona captura da exceção do lado servidor, metadados não secretos do certificado (issuer/subject/key usage/EKU/assinatura) e probes de assinatura ECDSA AndroidKeyStore para ambas as identidades. Não altera produção nem relaxa TLS.
- Novo run 47608452159 no follow-up: IN_PROGRESS na última consulta. Acompanhar e usar o stack trace server-side e probes para isolar causa.

### PR102/103 — interface de pareamento e teste UI
- PR102 head eccc633d2feea3a335387abd828ac50af9ed10c5, run 47607814998: compilação Kotlin/main SUCCESS; instrumentação ainda IN_PROGRESS na última consulta.
- PR103 head d579b3ceb7c3bda38aa66d00f2f3933888a3d318, run 47608166333: compilação Kotlin/main SUCCESS; instrumentação ainda IN_PROGRESS.
- PR103 adiciona Compose test ao arquivo de testes existente; verifica que peer não é salvo antes da confirmação do fingerprint, é persistido depois, e continua salvo até confirmação explícita de remoção. Tags estáveis permitem teste determinístico. PRs draft; sem merge.

### DeX-MULTI-4A
- PR63 adicionou teste de reuso do mesmo display ID, garantindo que close request antigo e frame lease não contaminem a nova sessão. Commit a408d201fbd68cb9d4e676ad427871e0d1cd4d60.
- Nenhum run CI apareceu para o commit na consulta; não creditar até pipeline exato. PR63 continua draft.

### Integridade de main — transparência
- Duas chamadas create_file sem branch causaram criação temporária de dois arquivos novos em main durante a montagem da PR103. Foram removidos imediatamente pelos commits 536224003c9f70b66bf1909c2b7ccd0a4eed0545 e 388e671af1b572e1f4af122f5da0f7c4a4a6efd7; a verificação confirmou os dois caminhos ausentes em main. Nenhum arquivo preexistente foi editado. A árvore atual foi restaurada, mas o histórico registra os commits de criação/remoção. Não resetar nem reescrever main; evitar novas operações na branch principal. Os arquivos corretos estão em PR103 por update_file na branch.

### Métrica
- Global oficial permanece 62,25%. PR100 agora tem gate completo técnico, mas não foi identificado peso funcional pré-registrado para PBOX-6P no ledger; não creditar automaticamente. A meta 90% continua pendente, diferença 27,75 p.p.
- Próximos passos: terminar PR101 diagnóstico; concluir PR102/103 UI pairing; integrar peer store ao listener somente depois de mTLS aprovado; completar fluxo de recepção e file browser/retention do PhoneBox Lite; homologar hardware e SAF real.


## Atualização de avanço — 06/12/2026 — PBOX1 UI, correção de teste e PhoneBox Lite file browser

### PR102 — interface de pareamento PBOX1 validada
- Head eccc633d2feea3a335387abd828ac50af9ed10c5; run 47607814998 SUCCESS.
- XML artifact 15970351933: 318 unit +113 instrumented =431/431, zero failures/errors/skipped.
- APK artifact 15970301977; app-debug.apk 17.896.020 bytes; SHA-256 6e18f5b467f0ad253df4967bb139a9f87f89b536b22253731405e8e3cfd9fe2d.
- UI compila e a suíte existente permanece verde. O fluxo de confirmação explícita add/remove tem teste Compose separado na PR103; não antecipar esse gate.

### PR103 — teste Compose de confirmação de pareamento
- Primeira execução run 47608166333 falhou antes da instrumentação em compileDebugAndroidTestKotlin por import ausente org.junit.Rule; 318 unitários passaram; nenhum instrumentado foi executado e não houve APK.
- Fix commit 045c9289374ba3ed6dd1daabb6af17069b6cd327 adiciona somente o import JUnit Rule, sem alterar assertions.
- Nova run 47608710272 IN_PROGRESS na última consulta; acompanhar compile AndroidTest, teste de persistência só após confirmação e remoção confirmada. PR103 não validada até XML verde + APK.

### PR104 — PBOX-6Q PhoneBox Lite internal file browser
- Branch feature/android-phonebox-pbox6q-internal-file-browser; head aa841d0c1dab135a1a3ffd57605aa7d2b6c06ffc; PR104 draft.
- Implementa catalog app-private em filesDir/phonebox, lista somente arquivos regulares diretos, esconde dotfiles e .partial, rejeita traversal, symlink escape e overwrite; renomear/excluir somente cópias privadas geridas pelo PhoneBox com confirmação explícita.
- Unit tests cobrem filtragem de partial/hidden, rename/delete seguro, overwrite, symlink e root canônico.
- UI em MainActivity mostra lista, tamanho, refresh, renomear e excluir; deixa claro que não percorre SD/USB/SAF nem altera originais.
- Importante: o receiver PBOX-6O ainda precisa ser integrado para gravar no mesmo root canônico; até essa integração o browser pode ficar vazio. Não alegar receive flow completo.
- Run 47608637486 IN_PROGRESS na última consulta, setup concluído e compilação Kotlin/main pendente.

### PR101 — diagnóstico mTLS aprofundado
- Run inicial 47607594021 FAILURE: 315/315 unit +111/113 instrumented; os dois testes raw SSLServerSocket/SSLSocket falharam em TLS 1.2 e 1.3 com EOF antes de callbacks do key manager cliente ou trust manager cliente.
- Follow-up commit 44bf2b085a221e0d1ffb4629d3717ae82f93d3aa adiciona captura da falha no servidor, metadados do certificado e probes de assinatura ECDSA AndroidKeyStore para as duas identidades; não altera produção nem política TLS.
- Novo run 47608452159: Kotlin/main compilação SUCCESS; instrumentação em andamento. Não inferir causa até o stack trace do lado servidor e os probes.

### Métrica oficial
- Global continua 62,25%; sem peso funcional pré-registrado novo para PBOX1/PBOX6Q, nenhum crédito percentual adicional. Meta 90% permanece 27,75 p.p. acima.


## Estado de CI atualizado — 06/12/2026 — 04:36 UTC

- PR101 follow-up mTLS raw diagnostic run 47608452159: Kotlin/main compile SUCCESS; instrumentação ainda IN_PROGRESS. O run inicial 47607594021 falhou em ambos TLS 1.2/1.3 e está auditado acima.
- PR103 pairing UI confirmation test run 47608710272: Kotlin/main compile SUCCESS; instrumentação IN_PROGRESS. O primeiro run falhou somente pelo import JUnit Rule ausente; commit 045c9289374ba3ed6dd1daabb6af17069b6cd327 adicionou o import.
- PR104 file browser run 47608637486 falhou em 1/322 unitários: assert esperava false para rename com mesmo nome. O catálogo intencionalmente trata como no-op idempotente e retorna true; teste foi corrigido no commit d38c8f810d725f40362bd50d0b0015c253f00aaf. Nova run 47608946020 IN_PROGRESS; sem APK ainda.
- PR105 file browser Compose test run 47608886271 IN_PROGRESS; branch baseada no head PR104 anterior aa841d0c1dab135a1a3ffd57605aa7d2b6c06ffc. O run contém o teste UI inicial; aguardar falha/sucesso antes de atualizar branch. O follow-up precisa incluir os imports Compose/JUnit corretos e incorporar a correção de idempotência do PR104.
- PR102 pairing UI base permanece 431/431 + APK/hash auditados. PR100 PBOX1 store permanece 431/431 + APK/hash auditados.
- PR100/102 têm CI integral verde; PR101/103/104/105 ainda sem aceite integral na última consulta.


## Atualização de lote — 06/12/2026 — diagnóstico mTLS por controles e file browser

### PR106 — controle server-auth-only aberto
- Branch feature/android-phonebox-mtls-server-auth-control; head d6fd6987e9fd7c20dd5db929d394d97d87a5f7d9; PR106 draft.
- Adiciona dois testes raw de server-auth-only TLS 1.2/1.3, com needClientAuth=false e wantClientAuth=false, usando o mesmo AndroidKeyStore identity e pinned client trust manager.
- Esperado: se server-auth-only passar e mTLS continuar falhando, o defeito está especificamente no CertificateRequest/seleção/apresentação do certificado cliente; se server-auth-only falhar, o problema é anterior, na apresentação/validação do certificado servidor.
- Run 47609126731 IN_PROGRESS na última consulta. Não alterar produção antes do resultado.

### PR104/105 — PhoneBox Lite internal file browser
- PR104 first run 47608637486: 322 unit tests, uma falha no teste de rename idempotente (esperava false para mesmo nome). O catálogo retorna true como no-op seguro; corrigido no commit d38c8f810d725f40362bd50d0b0015c253f00aaf. Run de correção 47608946020 IN_PROGRESS.
- PR105 first run 47608886271: herdou a asserção incorreta do PR104 e falhou em unit test; correções de import Compose/JUnit e idempotência commitadas na branch feature/android-phonebox-pbox6q-file-browser-ui-tests; head d16a96ad3985fc161d611f94f6e6022ce356e8fa.
- PR105 test agora cobre renomear e excluir arquivo interno apenas após confirmação explícita; nova run 47609171410 IN_PROGRESS.
- PR104/105 permanecem draft; ainda não há gate integral ou APK para o file browser. Receiver PBOX-6O deve usar exatamente filesDir/phonebox para alimentar a lista; integração ainda pendente.

### Status das quatro trilhas que aguardam CI
- PR101 run 47608452159: compile SUCCESS; raw mTLS instrumented em andamento.
- PR103 run 47608710272: compile SUCCESS; pairing confirmation instrumented em andamento.
- PR104 run 47608946020: SDK/Gradle setup; compile/test pendentes.
- PR105 run 47609171410: SDK setup; compile/test pendentes.
- PR106 run 47609126731: novo diagnóstico server-auth-only; pendente.

### Regra de qualidade
- PR100 e PR102 são gates verdes de 431/431 cada; PR92 343/343, PR93 426/426, PR94 427/427.
- Nenhum desses lotes recebeu crédito percentual automático porque o ledger não identificou pesos funcionais pré-registrados para eles. Global oficial permanece 62,25%; não somar testes/PRs.


## PR103 — pareamento PBOX1 com confirmação explícita validado — 06/12/2026
- Head 045c9289374ba3ed6dd1daabb6af17069b6cd327, run 47608710272 SUCCESS.
- XML artifact 15970672736: 318 unit +114 instrumented =432/432, zero failures/errors/skipped.
- O novo teste Compose peerIsNotPersistedUntilFingerprintConfirmationAndRemovalAlsoRequiresConfirmation passou: nenhum peer é persistido antes da confirmação do fingerprint; após confirmar, é salvo; a remoção também exige segunda confirmação explícita.
- APK artifact 15970602778; app-debug.apk 17.896.021 bytes; SHA-256 e49e3b454edf03c5d6ca59f3869eed92612aa4a35a203c42459110375a8bc52b.
- Isso valida a UI de pareamento no emulador, não transferência nem interoperabilidade mTLS. PR103 draft, sem merge.
- PR102 base 431/431 e PR103 com a regressão nova 432/432, ambos com APK auditado.


## Evidência mTLS adicional — 06/12/2026 — ECDSA probe passou; testes de isolamento ampliados

- PR101 run 47608452159 terminou FAILURE na instrumentação. Artifact reports 15970487627: 315 unit +111/113 instrumented; duas falhas são os testes raw mTLS TLS1.2/TLS1.3; APK skipped.
- Trace: certificado servidor e cliente EC, SHA256withECDSA; KeyUsage digitalSignature=true, sem EKU restritivo; ambos os probes de assinatura AndroidKeyStore passaram. Servidor escolheu alias EC, obteve private key e cadeia de 1 cert. Ainda assim, sem client-choose-client nem client-trust-server-ok; server side Read error e client EOF.
- Isso descarta ausência de alias e incapacidade básica de assinar com as chaves AndroidKeyStore. A causa permanece não identificada.
- PR106 (head d6fd6987e9fd7c20dd5db929d394d97d87a5f7d9, run 47609126731) acrescenta controles server-auth-only TLS1.2/1.3, sem pedir certificado cliente. Kotlin/main compile SUCCESS; instrumentação IN_PROGRESS.
- PR107 (head 540ac2d722685209216c298c0de6fa7aff47724f, run 47609399155) testa mTLS raw com accepted-issuer hint vazio, mantendo needClientAuth, pin SHA-256, comparação DER e alias pinado. Flag tem default true; nenhuma mudança de comportamento de produção no default. Run IN_PROGRESS.
- A hipótese sob teste é que o certificado self-signed end-entity esteja sendo anunciado como issuer/CA e Conscrypt não chame o key manager. Não é causa confirmada até PR107. Não remover mutual auth nem relaxar pinning.


## Lotes adicionais em validação — 06/12/2026 — PR107/108

- PR107 PBOX-6L empty issuer hint experiment: branch feature/android-phonebox-mtls-empty-issuer-hint, head 540ac2d722685209216c298c0de6fa7aff47724f, run 47609399155 IN_PROGRESS. O flag advertiseAcceptedIssuers tem default true; os novos testes usam false para verificar se remover o leaf self-signed da lista de hints permite que Conscrypt chame o client key manager. checkClientTrusted continua exigindo fingerprint SHA-256 exato e validade do certificado.
- PR108 PBOX-6Q symlink hardening: branch feature/android-phonebox-pbox6q-symlink-hardening, head 9f21052b33b82afe6183a1635e73f08151be02c3, run 47609617524 IN_PROGRESS. Catalog agora exige igualdade entre caminho lexical e canonical para rejeitar symlinks internos e externos. Testes verificam que link e alvo permanecem intactos.
- PR104 run 47608946020: app compile passou, instrumentação em andamento.
- PR105 run 47609171410: app compile passou, instrumentação em andamento.
- PR106 run 47609126731: app compile passou, controles server-auth-only em instrumentação.
- PR101 raw mTLS run 47608452159: FAILURE, 315 unit +111/113 instrumented; dois protocolos falharam; ECDSA signing probes passaram. O relatório e a causa ainda estão sendo isolados.


## PR104 PBOX-6Q internal file browser — gate integral verde — 06/12/2026
- Corrected head d38c8f810d725f40362bd50d0b0015c253f00aaf; run 47608946020 SUCCESS.
- XML artifact 15970836965: 322 unit +113 instrumented =435/435, zero failures/errors/skipped.
- APK artifact 15969854530; app-debug.apk 17.928.786 bytes; SHA-256 0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079.
- Teste cobre catalog app-private, filtragem de .partial/hidden, rename idempotente, overwrite rejection, traversal, symlink escape e delete seguro. O browser Compose compila e a suíte instrumentada existente passou.
- Receiver PBOX-6O ainda deve ser integrado ao root canônico filesDir/phonebox; a lista pode permanecer vazia até receber arquivos. Gate não prova transferência real nem QA de hardware. PR104 draft, sem merge.


## Interpretação atualizada do bloqueio TLS — 06/12/2026 — server-auth-only também falha

- PR106 run 47609126731 FAILURE; XML artifact 15971025072: 315/315 unit +111/115 instrumented; quatro falhas: raw mTLS TLS1.2/TLS1.3 e server-auth-only TLS1.2/TLS1.3. APK skipped.
- O controle server-auth-only usa needClientAuth=false e wantClientAuth=false, mas falha com o mesmo server-side Conscrypt Read error/client EOF. Logo, a falha não depende do pedido de certificado cliente.
- Trace mostra server EC alias selecionado, private key disponível, cadeia com 1 cert; os probes ECDSA AndroidKeyStore passam. Mesmo assim o client trust callback não é invocado. O defeito ocorre durante ou antes da apresentação/validação do certificado do servidor, ou no processamento da assinatura TLS.
- PR107 empty issuer hint segue como experimento secundário, não hipótese principal.
- PR109 software PKCS12 control: head 07a137a8e7413294756c271f90c53fda0f51a3b4, run 47610095801 IN_PROGRESS. Usa chave EC P-256/certificado de teste com SAN, EKU serverAuth/clientAuth e CA capability, e testa server-auth-only + mTLS em TLS1.2/1.3 com KeyManagerFactory padrão.
- PR110 software PKCS12 + PhoneBoxPinnedAliasKeyManager: head ffa44af8dec47f4a4ab0c466d898605f6c2af9e6, run 47610172108 IN_PROGRESS. Isola wrapper de alias em relação ao material AndroidKeyStore.
- Nenhuma alteração de produção TLS até os controles indicarem qual camada falha.

### Integridade de main — segunda reversão preventiva
- Durante a criação da PR109, o documento docs/PHONEBOX_MTLS_SOFTWARE_KEY_CONTROL.md foi criado temporariamente em main por uma chamada create_file sem branch explícito; foi removido imediatamente pelo commit af1707305fc6851628fcf070f5a19b26b2471134.
- Verificação posterior confirmou o caminho ausente em main; o documento está na branch PR109. Nenhum arquivo preexistente foi editado. Somado ao incidente PR103 já registrado, main teve apenas adições temporárias e remoções de reversão; a árvore de arquivos está restaurada. Não resetar nem reescrever main.


## PR105 PBOX-6Q — UI de arquivos validada — 06/12/2026
- Head d16a96ad3985fc161d611f94f6e6022ce356e8fa, run 47609171410 SUCCESS.
- XML artifact 15970912570: 322 unit +114 instrumented =436/436, zero failures/errors/skipped.
- O novo teste Compose internalFileCanBeRenamedAndDeletedOnlyAfterExplicitConfirmation passou: renomeação só após confirmação; exclusão só após confirmação explícita.
- APK artifact 15970229349; app-debug.apk 17.928.788 bytes; SHA-256 63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21.
- PR104 base 435/435 e PR105 acrescenta a regressão UI 436/436. Ainda não prova receive real; o receiver PBOX-6O precisa gravar no root filesDir/phonebox.


## PR108 PBOX-6Q symlink hardening — gate integral verde — 06/12/2026
- Head 9f21052b33b82afe6183a1635e73f08151be02c3; run 47609617524 SUCCESS.
- XML artifact 15970907416: 322 unit +113 instrumented=435/435, zero failures/errors/skipped.
- APK artifact 15971040963; app-debug.apk 17.928.784 bytes; SHA-256 659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2.
- Rejeição de symlink interno e externo validada; targets preservados. PR108 draft, sem merge.

## PR107 empty issuer hint — hipótese enfraquecida — 06/12/2026
- Run 47609399155 FAILURE; XML artifact 15970966500: 315 unit +111/117 instrumented; seis falhas incluem raw mTLS, server-auth-only e variantes sem accepted-issuer hint. APK skipped.
- Omitir o issuer hint não resolveu. Não mudar default de produção com base neste experimento.
- PR106 e PR107 mostram falha mesmo sem client-auth e com issuer hint vazio. Foco permanece no certificado/chave servidor AndroidKeyStore e no caminho de assinatura/Conscrypt.
- PR109 e PR110 (software PKCS12 control e wrapper de alias) seguem como evidência decisiva pendente.

## CONTINUIDADE OPERACIONAL — 06/12/2026 — auditoria PR104/105/108 e diagnóstico mTLS aprofundado

### Entregas PhoneBox com CI integral verde (sem crédito percentual automático)
- PR103 pairing confirmation UI test: head 045c9289374ba3ed6dd1daabb6af17069b6cd327, run 47608710272 SUCCESS; 318 unit +114 instrumented = 432/432, zero failures/errors/skipped; APK artifact 15970602778, 17.896.021 bytes, SHA-256 e49e3b454edf03c5d6ca59f3869eed92612aa4a35a203c42459110375a8bc52b.
- PR104 PBOX-6Q internal file browser: head d38c8f810d725f40362bd50d0b0015c253f00aaf, run 47608946020 SUCCESS; 322 unit +113 instrumented = 435/435; APK artifact 15969854530, 17.928.786 bytes, SHA-256 0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079.
- PR105 internal file rename/delete confirmation UI: head d16a96ad3985fc161d611f94f6e6022ce356e8fa, run 47609171410 SUCCESS; 322 unit +114 instrumented = 436/436; APK artifact 15970229349, 17.928.788 bytes, SHA-256 63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21.
- PR108 symlink hardening: head 9f21052b33b82afe6183a1635e73f08151be02c3, run 47609617524 SUCCESS; 322 unit +113 instrumented = 435/435; APK artifact 15971040963, 17.928.784 bytes, SHA-256 659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2.
- Esses gates são por SHA/branch e continuam draft; não equivalem a QA físico nem autorizam merge automático. Browser usa filesDir/phonebox, lista somente arquivos finais diretos, exclui .partial, traversal e symlink, com rename/delete mediante confirmação.

### Diagnóstico mTLS — causa ainda não identificada; hipóteses estreitadas
- PR89 exact-head run 47602089442 terminou FAILURE na instrumentação; compilação principal/unitários passaram; APK skipped. A tentativa de forçar alias cliente (3c6f838...) não resolveu.
- PR101 raw AndroidKeyStore TLS 1.2/1.3: run 47608452159 FAILURE, 315 unit +111/113 instrumented; ambos os handshakes falharam. AndroidKeyStore ECDSA signing probes, alias EC, private key e cadeia de certificado passaram; cliente não chegou ao trust callback.
- PR106 server-auth-only (needClientAuth=false) run 47609126731 FAILURE, 315 unit +111/115 instrumented; falharam TLS 1.2/1.3 mesmo sem client-auth. Portanto o bloqueio não é apenas seleção de certificado cliente.
- PR107 empty accepted-issuer hint run 47609399155 FAILURE; omitir o issuer hint também não resolveu. Não alterar default de produção por esse experimento.
- PR109 PKCS12 software-key control initial run 47610095801 e PR110 PKCS12 + pinned alias initial run 47610172108 falharam antes da instrumentação por erros do próprio teste: KeyManagerFactory importado de java.security e placeholder $fixture indefinido. Nenhum resultado TLS desses runs pode ser interpretado.
- Correções enviadas: PR109 commit f223cb7b6f7da1be5a022ad81d7f1fa945685bf2; PR110 commit 37b1e5d997a009e21cf954b08699ccd31cd99056. Import corrigido para javax.net.ssl.KeyManagerFactory; incluído fixture PKCS#12 EC P-256 exclusivo de teste com SAN localhost/127.0.0.1, digitalSignature, serverAuth/clientAuth e CA:TRUE. Nenhuma mudança de produção TLS.
- Novas CIs exatas: PR109 run 47610788179, PR110 run 47610792522; ambas IN_PROGRESS na última consulta. Aguardar compile, XML instrumentado e controles TLS antes de concluir se Conscrypt/PKCS12 funciona.
- O commit inicial 3c6f838... do alias cliente não é correção comprovada; mTLS continua bloqueado. Manter TLS 1.2/1.3, mutual auth, pin SHA-256 e fail-closed. Não usar trust-all, cleartext fallback ou downgrade.

### Estado de implementação e integração
- PR97/98 PBOX-6O implementam destino interno filesDir/phonebox, staging .partial, quota Lite (reserva mínima 512 MiB; limite de import 512 MiB; cap de volume) e promoção após verificação de bytes/SHA-256; testes unitários de metadata inválida antes de criar staging passaram. Full CI desses PRs ainda herda o bloqueio mTLS e não gerou APK.
- PR104/105/108 fornecem o navegador/ações seguras no mesmo root canônico, mas a integração do receiver mTLS real ao root e o fluxo de rede permanecem pendentes do gate PBOX-6L.
- PR95/96 sender e SAF source staging têm unitários verdes, mas 110/111 instrumentados e o único bloqueio herdado é o E2E mTLS; não alegar transferência entregue.

### Métrica e governança
- Global oficial permanece 62,25%. Os novos PRs DeX/PhoneBox ainda não têm pesos funcionais formalmente pré-registrados no ledger atual; não atribuir pontos por contagem de testes, APK, hardening ou documentação.
- Meta do usuário: 90%. Diferença aritmética: 27,75 p.p.; isso é meta, não progresso creditado.
- Todas as PRs permanecem draft, sem merge automático. Não alterar main, nem a versão Windows/PC. Branches Android separadas; minSdk 23; compatibilidade com aparelhos modestos; APIs gratuitas/local-first.

### Próximas ações obrigatórias
1. Acompanhar runs 47610788179 e 47610792522; corrigir qualquer erro de compile/test no branch correto e auditar XMLs completos.
2. Se PKCS12 raw TLS passar, comparar com AndroidKeyStore e wrapper; isolar o componente que falha antes de alterar produção. Se PKCS12 também falhar, inspecionar socket/provider/cert profile/SSLContext com trace completo.
3. Depois do mTLS validado, reexecutar PR89/95/96/97/98 em SHAs atuais, validar receiver→staging→SHA→promotion→receipt e APK; só então integrar com browser PhoneBox.
4. Continuar QA independente DeX: display migration/reconnect, taskbar focus/context menu, keyboard/mouse e audio; validar cada SHA e não confundir emulador com hardware.
5. Atualizar métrica apenas com itens e pesos aprovados; atualizar todos os registros de continuidade e deixar comando de retomada com IDs/SHAs/run IDs.

## CHECKPOINT ADICIONAL — 06/12/2026 — PhoneBox abrir/compartilhar e isolamento TLS por PKCS#12

### PR111 — ações de abrir e compartilhar arquivos PhoneBox Lite
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/111
- Branch: feature/android-phonebox-pbox6q-open-share; base: feature/android-phonebox-pbox6q-symlink-hardening (PR108).
- Código mais recente: SHA 638d58f3814152bbd204669734ad1a4abcfcad20; head documental atual igual ao código após última atualização.
- Adiciona resolveManagedFile, limitado a arquivo final direto dentro de filesDir/phonebox e às verificações canônico/lexical contra symlink.
- FileProvider privado (exported=false), read grants only, XML permite somente filesDir/phonebox/.
- UI: Abrir (ACTION_VIEW) e Compartilhar (ACTION_SEND + EXTRA_STREAM + ClipData), MIME inferido, somente FLAG_GRANT_READ_URI_PERMISSION; ações em duas linhas para não esmagar nomes em telefones estreitos. Renomear/Excluir continuam com confirmação.
- Instrumentado verifica autoridade content, MIME text/plain, provider não exportado, grants de leitura, ausência de write grant, ClipData/EXTRA_STREAM e rejeição de traversal/.partial.
- Run #47611244534 (código inicial) falhou antes do build por resolução transitória de AGP 9.1.1. Run #47611272618 cobre código anterior; #47611346689 cobre uma revisão intermediária; run exato do código atual #47611372131 está IN_PROGRESS na última consulta. Não declarar aceito antes de XML e APK/hash.
- PR draft, sem merge; QA física de Android Sharesheet/Open-with ainda pendente.

### Diagnóstico mTLS — nova evidência decisiva e correção de race de teste
- PR110 run #47610792522: compilação passou; XML auditado: 436 testes, 6 falhas, zero errors/skipped; APK skipped.
- Quatro falhas são AndroidKeyStore raw mTLS TLS1.2/TLS1.3 e server-auth-only TLS1.2/TLS1.3. Server-auth-only desabilita needClientAuth, portanto não é problema exclusivo de seleção de certificado cliente. Trace mostra alias EC, private key e cadeia disponíveis, mas Conscrypt fecha antes do trust callback do cliente.
- Dois outros failures foram PKCS#12 software mTLS TLS1.3: teste verificava callback server-client antes de aguardar conclusão do serverFuture. Trace mostrava seleção do alias/key/chain no cliente e pin server-side validado; é race na assertion do teste, não evidência de TLS quebrado.
- Software PKCS#12 server-auth TLS1.2/TLS1.3 passou; software PKCS#12 mTLS TLS1.2 passou. Isto isola falha principal para AndroidKeyStore/TLS certificate presentation, ainda sem causa interna definitiva.
- Correção do teste enviada: PR109 commit d08ee8401898f5799fc168b73846fe98e1c332cb, run #47611509126; PR110 commit 0c33b861793b2bf85247b502a4730b80a2093f2d, run #47611513022. O teste agora aguarda serverFuture antes de verificar trust callback. Ambas as CIs IN_PROGRESS na última consulta.
- Não alterar produção TLS até novo controle verde e diagnóstico adicional. Manter TLS1.2/1.3, pinning, mTLS e fail-closed; sem trust-all, cleartext para PhoneBox ou downgrade.

### Governança e métrica
- Global oficial continua 62,25%. PR111 e demais PRs DeX/PhoneBox não recebem crédito sem peso funcional pré-registrado e gate completo.
- Meta do usuário: 90%; diferença aritmética 27,75 p.p., não é progresso creditado.
- Android-only, minSdk 23, manter compatibilidade com aparelhos modestos, não alterar main/Windows, não mesclar PRs draft automaticamente.

### Próximas ações
1. Acompanhar #47611509126 e #47611513022; interpretar resultados de PKCS#12 depois da correção de race.
2. Acompanhar #47611372131 para PR111; se compile falhar, corrigir fonte sem abrir novas frentes; se passar, auditar XML e APK/hash.
3. Se software-key controls verdes e AndroidKeyStore continua falhando, comparar cert profile, provider callbacks, KeyStore entry, SSLContext e assinatura TLS; testar AndroidKeyStore em uma identidade RSA de controle ou com certificado CA/leaf separado antes de mudar produção.
4. Revalidar PR89/95/96/97/98 após correção mTLS; completar receiver→staging→SHA-256→promotion→receipt e ligar ao browser interno.
5. Atualizar docs de retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate importante.

## CONTINUIDADE — 06/12/2026 — PhoneBox file access validado; mTLS diagnostic split; DeX lifecycle guard

### PhoneBox Open/Share (PR111) — CI integral verde
- PR111 branch feature/android-phonebox-pbox6q-open-share; code SHA 638d58f3814152bbd204669734ad1a4abcfcad20; run 47611372131 SUCCESS.
- Reports artifact 15971438898: 436/436 tests, zero failures/errors/skipped.
- APK artifact 15971797606; app-debug.apk 17,929,610 bytes; SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b.
- Open/share via private FileProvider only for canonical final files in filesDir/phonebox; exported=false; read-only grants; MIME; ACTION_VIEW/ACTION_SEND/ClipData; traversal and .partial rejected. Rename/delete remain confirmed. UI actions split into two rows for small screens.
- Physical Android Sharesheet/Open-with QA remains pending; PR draft, no merge.

### mTLS — software PKCS#12 succeeds; AndroidKeyStore fails below wrapper
- PR109 exact run 47611509126: 434 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 TLS controls PASS (server-auth TLS1.2/TLS1.3, mTLS TLS1.2/TLS1.3). Four inherited AndroidKeyStore tests failed; APK skipped.
- PR110 exact run 47611513022: 436 tests, 4 failures, 0 errors/skipped; all 4 software PKCS#12 controls PASS including pinned alias manager and TLS1.3 mTLS after fixing test assertion race. Four inherited AndroidKeyStore tests failed; APK skipped.
- PR112 default AndroidKeyStore KeyManagerFactory control run 47611735843: 438 tests, 6 failures, 0 errors/skipped. Both new server-auth-only tests using the platform default KeyManagerFactory (without PhoneBoxPinnedAliasKeyManager and without client auth) failed TLS1.2/TLS1.3. This proves the wrapper is not the root cause; fault lies below it in AndroidKeyStore/Conscrypt key or certificate presentation/profile.
- PR112 adds RSA AndroidKeyStore server-auth control with platform KeyManagerFactory, TLS1.2/TLS1.3 and certificate-profile trace (basicConstraints, keyUsage, EKU, SAN, signature and extension OIDs). Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662; run 47612422706 IN_PROGRESS. This separates EC-specific failure from broader AndroidKeyStore behavior.
- Never ship software PKCS#12 private keys as a production workaround; that would make identity exportable. Keep non-exportable key objective, TLS1.2/1.3, pinning, mTLS and fail-closed.

### DeX same-display-ID stale Activity race — code added, CI pending
- PR63 branch feature/android-dex-multi4a-session-reconnect: added unique process-local Activity session token. Activity open/close and frame-monitor callbacks now carry displayId + token; old onDestroy/onStop cannot clear a new Activity that reuses the same display ID.
- Legacy tokenless callbacks are ignored for token-owned sessions.
- Added policy and store tests for stale close/frame-stop callbacks after same-ID reuse.
- Latest code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; docs/head commit b67ef59762ebe6c494b7518b9064101f7f1e8934. No exact-head CI run surfaced yet; do not claim validated.
- PR73 primary/secondary mouse test now sends actual MouseButton.Primary and MouseButton.Secondary press/release, asserting primary callback never fires on secondary and vice versa. Code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI run not surfaced yet.
- PR92 latest head b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS; 237 unit +106 instrumented =343/343. Right-click opens context menu and selecting “Abrir seção: Letras” invokes workspace callback exactly once. APK artifact 15968815994, 17,814,104 bytes, SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.

### Métrica e governança
- Global oficial permanece 62,25%; não atribuir percentual aos novos PRs sem peso funcional pré-registrado e gate aceito no ledger.
- Meta do usuário: 90%; faltam aritmeticamente 27,75 p.p. Não converter testes/CI/APK/documentação em progresso funcional.
- Todas as PRs continuam draft; sem merge automático; não alterar main nem Windows/PC. Android-only, minSdk 23, manter dispositivos modestos, APIs gratuitas/local-first.

### Próximas ações
1. Acompanhar PR112 run 47612422706 e comparar RSA vs EC AndroidKeyStore certificate profile.
2. Se RSA passar, isolar EC AndroidKeyStore e considerar alternativa de algoritmo apenas após revisão de segurança/compatibilidade; se RSA falhar, estudar provider/cert profile/Conscrypt sem trocar para chave exportável.
3. Reexecutar PR89/95/96/97/98 após root cause e fechar receiver→staging→SHA→promotion→receipt.
4. Obter CI exata para PR63 e PR73; corrigir qualquer compile/test e auditar XML/APK.
5. Manter PR111 como funcional validado no emulador; testar sharesheet/open-with em aparelho físico.
6. Atualizar retomada, memória, fila, métrica, build index, roadmap e comando de retomada após cada gate.

## CHECKPOINT — 06/12/2026 — AndroidKeyStore certificate-profile experiment opened

### Evidence from software-key and default-manager controls
- PR109 run 47611509126: 434 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed (server-auth and mTLS, TLS1.2/TLS1.3).
- PR110 run 47611513022: 436 tests, 4 inherited AndroidKeyStore failures; all four software PKCS#12 tests passed, including pinned alias manager and mTLS TLS1.2/TLS1.3.
- PR112 run 47611735843: 438 tests, 6 failures; two new tests using platform default AndroidKeyStore KeyManagerFactory without PhoneBoxPinnedAliasKeyManager and without client-auth failed TLS1.2/TLS1.3. Therefore the custom alias wrapper is not the root cause.
- PR112 added AndroidKeyStore RSA server-auth tests with certificate profile trace. Code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662, run 47612422706; compile SUCCESS, instrumentation IN_PROGRESS at last check. RSA result not yet known.
- Official Android documentation states AndroidKeyStore keys remain non-exportable and their attached certificate can be replaced with a CA-signed certificate using KeyStore.setKeyEntry. This motivates PR113; see https://developer.android.com/privacy-and-security/keystore#generate-new-private-or-secret-key.

### PR113 — issued certificate on AndroidKeyStore key
- Branch feature/android-phonebox-mtls-keystore-issued-certificate-control; draft PR https://github.com/jabesguitar/Lyravoxen/pull/113.
- Test-only BouncyCastle 1.87 dependency is androidTestImplementation only; not packaged in production APK.
- Test generates a temporary CA in memory, issues a leaf certificate for the AndroidKeyStore public key with digitalSignature, serverAuth/clientAuth EKUs, SAN localhost/127.0.0.1, then calls setKeyEntry with the same AndroidKeyStore private-key object and alias plus leaf+CA chain.
- Reload asserts the private key remains non-exportable (getEncoded()==null), public key is unchanged, and certificate chain is replaced; then raw TLS1.2/TLS1.3 server-auth handshakes run with exact SHA-256 leaf pinning.
- Code SHA 16d1b792968e2b59c55288779b0c5e80fbe9b4e7; CI runs 47612806102 and 47612806123, with #47612806123 being the Android build/test workflow; both IN_PROGRESS at last check. Do not claim a result until exact-head XML.
- No production TLS behavior changed; this is a diagnostic branch.

### Other current work
- PR111 PhoneBox Open/Share had 436/436 success on code SHA 638d58f3814152bbd204669734ad1a4abcfcad20, run 47611372131, APK SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b. Follow-up test commit 83fb987746e84c08322165ef9783404abe2a5fb9 adds rejection of files outside filesDir/phonebox; run 47612634541 is pending.
- PR92 latest DeX taskbar code SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118 SUCCESS, 343/343; context-menu action opens Letras callback exactly once; APK SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.
- PR63 same-display-ID Activity generation guard code SHA 21cd8046b23ef12da72044f54718461cb7c163f7; tests added but exact CI not yet surfaced.
- PR73 primary/secondary mouse input test code SHA e77e984be0674895a0711fba7d19e906fa00ac50; exact CI not yet surfaced.

### Metric / safety
- Official global remains 62,25%; no new functional weight credit. Target 90%, arithmetic gap 27,75 p.p.; do not invent points.
- No merge; do not touch main or Windows. Android-only, minSdk 23, lightweight production dependencies, test-only BouncyCastle.

## ATUALIZAÇÃO DE CONTINUIDADE — 06/12/2026 — PhoneBox SAF export e TLS cert profile

### PR111 — FileProvider scope gate concluído
- Code SHA 83fb987746e84c08322165ef9783404abe2a5fb9; run 47612634541 SUCCESS.
- Reports artifact 15972640495: 436/436, zero failures/errors/skipped.
- APK artifact 15972386380; 17,929,610 bytes; SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- Além de abrir/compartilhar, o teste comprova que o FileProvider rejeita arquivo irmão em filesDir fora de phonebox/. Exported=false, read grant only, no write grant. QA física Sharesheet/Open-with pendente.

### PR112 — RSA AndroidKeyStore não resolve
- Run 47612422706: 440 testes, 8 falhas, zero errors/skipped; compile SUCCESS, instrumentação FAILURE, APK skipped.
- Default KMF EC e RSA AndroidKeyStore falham TLS1.2/TLS1.3; os quatro controles PKCS#12 continuam verdes.
- Certificado autogerado AndroidKeyStore, tanto EC quanto RSA: basicConstraints=-1, keyUsage digitalSignature apenas, EKU=null, SAN=null; chave e cadeia disponíveis, mas handshake fecha antes do trust callback. Falha não é específica de EC, nem do wrapper PhoneBoxPinnedAliasKeyManager.
- Próxima hipótese a testar: perfil do certificado. Não usar PKCS#12 exportável como workaround de produção.

### PR113 — CA-issued leaf no mesmo private key AndroidKeyStore
- Primeiro run 47612806123: compilação Kotlin/unit SUCCESS, instrumentação não iniciou devido conflito de merge META-INF/LICENSE.md entre jars BouncyCastle (test-only). Nenhum resultado TLS foi produzido.
- Correção de empacotamento em commit bfb5d2af295c6ac96e190994b0c395083b29f72a: excluir LICENSE.md/NOTICE.md duplicados no packaging resources. BouncyCastle permanece androidTestImplementation, não vai para o APK de produção.
- Rerun após correção: #47613488783 IN_PROGRESS; aguardar os dois testes de certificate replacement TLS1.2/TLS1.3 e relatório integral.
- O experimento mantém o mesmo AndroidKeyStore PrivateKey não exportável e substitui somente a cadeia X.509 via KeyStore.setKeyEntry; verifica getEncoded()==null e public key unchanged.

### PR114 — exportação segura PhoneBox para SD/USB/SAF
- PR draft https://github.com/jabesguitar/Lyravoxen/pull/114, branch feature/android-phonebox-pbox6q-export-saf, stacked em PR111.
- Serviço copia somente arquivos gerenciados do filesDir/phonebox; destino exige árvore SAF selecionada e permissão persistida de escrita.
- Streaming 32 KiB, limite 512 MiB, SHA-256 e tamanho verificados, staging temporário e promoção via SAF rename; original interno nunca é apagado. Cancelamento cooperativo; sem broad storage permission.
- Testes unitários: cópia/sha/promoção, preservação da origem, cancelamento, traversal/oversize, destino indisponível.
- Código final no momento do checkpoint: deb559aea9d8ca748f8fa07b32e0c2d80b0d12de; docs/head 622ff7c496b32f46c0db8ac1a37be073cbbbf89b. Run #47613358096 IN_PROGRESS; run anterior #47613278866 cobre código anterior. Não declarar aprovado até o run exato e XML/APK.

### Métrica
- Global oficial continua 62,25%; nenhuma nova pontuação sem peso funcional pré-registrado. Meta 90%; gap aritmético 27,75 p.p. Não converter testes, APK, CI ou docs em progresso funcional.
- Preservar Android-only, minSdk 23, sem main/Windows, sem merge automático. Manter produção leve; BouncyCastle apenas no source set androidTest.


## CHECKPOINT DE ENTREGA — 06/12/2026 — PhoneBox SAF export validado; diagnóstico mTLS aprofundado

### PR114 — exportação PhoneBox Lite para SD/USB/SAF — gate integral concluído
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/114.
- Código SHA deb559aea9d8ca748f8fa07b32e0c2d80b0d12de; head documental/PR SHA 622ff7c496b32f46c0db8ac1a37be073cbbbf89b.
- Android CI #47613358096 SUCCESS no head exato.
- Relatório artifact 15972846612: 440 unitários +114 instrumentados = 554/554, zero failures/errors/skipped.
- APK artifact 15973105481; app-debug.apk 17.929.611 bytes; SHA-256 66d5393bf4c99e095b0e622f85d131e511ba7eeff51a71fa13a3f2a8a2a49fe9.
- Serviço copia apenas arquivos gerenciados em filesDir/phonebox, 32 KiB por bloco, máximo 512 MiB, calcula/verifica SHA-256 e tamanho, usa staging SAF e promoção por rename; fonte interna não é removida. UI bloqueia mutações concorrentes durante export e cancela cooperativamente.
- QA física ainda pendente: cartão SD e USB reais, SAF provider específico do fabricante, remoção/reconexão e espaço disponível. PR draft, sem merge automático.

### PR111 — abrir/compartilhar + escopo FileProvider
- Follow-up SHA 83fb987746e84c08322165ef9783404abe2a5fb9, run #47612634541 SUCCESS.
- Reports artifact 15972640495: 436/436, zero falhas/erros/skipped. APK artifact 15972386380, 17.929.610 bytes, SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- Teste comprova que FileProvider rejeita arquivos irmãos fora de filesDir/phonebox; mantém provider privado e grants somente leitura. Sharesheet/Open-with físico pendente.

### PR92 — DeX taskbar
- Último código validado SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run #47603894118 SUCCESS: 237 unit +106 instrumented =343/343.
- Teste cobre clique direito, menu contextual e seleção “Abrir seção: Letras”, que chama workspace callback exatamente uma vez.
- APK artifact 15968815994, 17.814.104 bytes, SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.

### mTLS — evidência negativa atualizada; não resolvido
- PR89 follow-up alias cliente commit 3c6f838cd3f1fcb00a4d47b00f2c61096941cc24, run #47602089442 FAILURE: compilação e unitários passaram; instrumentação falhou; APK skipped. Forçar alias no cliente não resolveu.
- PR112 default KMF/RSA AndroidKeyStore, run #47612422706: 440 unit +125 instrumented; 8 falhas TLS, 0 errors/skipped; APK skipped. Alias/private key/fingerprint presentes; certificado AndroidKeyStore gerado tinha basicConstraints=-1, digitalSignature-only, EKU/SAN ausentes. RSA e EC falharam em TLS1.2/1.3.
- PR113 cadeia CA-issued anexada ao mesmo private key AndroidKeyStore não exportável, run #47613488783: 440 unit +127 instrumented; 10 falhas TLS, 0 errors/skipped; APK skipped. Certificado CA-issued com EKU serverAuth/clientAuth, SAN localhost/127.0.0.1, CA=false e chave não exportável também falhou.
- Trace raw demonstra alias EC selecionado, private key disponível, chainCount=1, assinatura AndroidKeyStore manual validada; mesmo assim handshake fecha antes do trust callback do cliente. Server-auth-only com needClientAuth=false também falha. Portanto não atribuir causa a client-cert issuer hint, mTLS client selection, algoritmo EC/RSA ou apenas perfil de certificado. A causa permanece não isolada; não alterar produção TLS até nova hipótese comprovada.
- Controles software PKCS#12 nos PR109/110 passaram seus casos TLS, mas isso não autoriza usar chave exportável em produção. BouncyCastle em PR113 é androidTestImplementation apenas.
- Próxima investigação: comparar SSLContext/socket factory e provider/alias/certificado de software PKCS#12 versus AndroidKeyStore em um mesmo harness controlado, capturando SSLSession, cipher suite, negotiated signature scheme, exceções completas server/client e KeyManager callbacks; validar em API/emulador compatível. Preservar AndroidKeyStore não exportável, TLS1.2+, pin SHA-256, mTLS e fail-closed. Não usar trust-all, cleartext, downgrade ou remover testes.

### Estado geral e métrica
- PRs DeX/PhoneBox permanecem draft, sem merge automático; não tocar main nem Windows/PC; Android-only, minSdk 23, APIs gratuitas/local-first, dispositivos modestos.
- Global oficial continua 62,25%. PR111/114/92 e outros gates são entregas técnicas reais, mas o ledger não tem peso funcional pré-registrado para creditar esses lotes. Não aumentar percentual por teste/CI/APK/documentação.
- Meta do usuário 90%; gap aritmético 27,75 p.p. permanece até que pesos oficiais e homologação funcional sejam atendidos.

### Próxima execução
1. Abrir novo lote diagnóstico mTLS focado em diferença AndroidKeyStore versus software key sob o mesmo harness, sem tocar produção até a causa ser provada.
2. Auditar/avançar integração receiver PBOX-6O com browser filesDir/phonebox, sender PBOX-6M e source staging PBOX-6N; reexecutar gates completos depois que mTLS estiver verde.
3. Continuar DeX display migration/reconnect e primary/secondary pointer; confirmar runs exatas para PR63/PR73 antes de aceitar.
4. Homologar PR111/114 com Sharesheet, SD/USB e SAF em aparelhos reais (Moto G32, Note 13 e aparelhos antigos, quando disponíveis).
5. Atualizar ledger somente por peso oficial; manter este checkpoint e os comandos de retomada.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — TOCTOU SAF + correções DeX em validação

### PR114 — teste de integridade em concorrência
- PR #114 head documental atual cca19708343c0b2d532d68bda81aceb35b8239c3; código TOCTOU commit 1ab4a1d1fbfcb05face272619a4ca36a7751063a.
- Novo teste sourceMutationDuringStreamingIsRejectedBeforeSafPromotion altera o arquivo após o primeiro bloco de 32 KiB; exige IntegrityRejected, ausência de promoção do .partial e preservação da existência/tamanho da origem.
- Runs exatas abertas: #47616585759 (head code 1ab4a1d; compilação SUCCESS, instrumentação em execução) e #47616662973 (head PR cca1970; setup/compilação em andamento). Não aceitar o novo teste até o run do head final concluir com XML/APK.
- A evidência anterior permanece: #47613358096 no SHA 622ff7c: 440 unit +114 instrumented =554/554, APK 17.929.611 bytes, SHA-256 66d5393bf4c99e095b0e622f85d131e511ba7eeff51a71fa13a3f2a8a2a49fe9. Essa evidência NÃO cobre o novo teste.

### PR63 — DeX Multi-display callback generation guard
- Código de correção compile-safety commit acf6929c6f6788f4ba000c6c869e5341f21a61b2; docs commit cdf9e469eaefce9e0a45647225c204b27046ddf2; PR head cdf9e469...
- 14 callable references overloaded markActivityClosed em cleanup de teste foram substituídas por lambdas explícitas de um argumento. Nenhuma assertion alterada.
- Nenhum run exato apareceu na consulta de Actions; validação permanece pendente.

### PR73 — DeX mouse primary/secondary separation
- Código commit e70291dd37b828692eb0019648f763b6faadd35e; docs commit 0d6d3aa83dea19ecf7b1704baaf9fe3870f9758c; PR head 0d6d3aa...
- Corrigida a sequência literal de caracteres \n que tornava o bloco Kotlin de mouse primário inválido; agora usa quebras de linha reais. Assertions continuam: primary => workspace callback 1/context 0; secondary => context 1/workspace 0.
- Nenhum run exato apareceu na consulta de Actions; validação permanece pendente.

### mTLS — conclusões negativas para orientar o próximo experimento
- PR89 alias-client follow-up run #47602089442 FAILURE; não resolveu.
- PR112 #47612422706: 440 unit +125 instrumented, 8 falhas TLS. AndroidKeyStore EC e RSA falham TLS1.2/1.3 antes do trust callback.
- PR113 #47613488783: 440 unit +127 instrumented, 10 falhas TLS. CA-issued leaf com EKU/SAN no mesmo private key não exportável também falha; server-auth-only needClientAuth=false também falha.
- Trace confirma alias EC selecionado, private key disponível, chainCount=1 e assinatura manual válida. A causa permanece não isolada. Não atribuir a issuer hint, client alias, EC/RSA, client-auth ou perfil X.509 isoladamente. Próximo lote deve comparar software PKCS#12 e AndroidKeyStore no mesmo harness e registrar provider, cipher suite, signature scheme, SSLSession e exceções completas de ambos os lados. Não usar chave exportável em produção nem relaxar pinning/mTLS/fail-closed.

### Governança e métrica
- PR114, PR63, PR73 e PR89 continuam draft; nenhum merge automático. Não tocar main nem Windows/PC.
- Global oficial permanece 62,25%; nenhum ponto novo creditado por estes commits/tests sem peso funcional oficial e gates completos. Meta 90%, diferença aritmética 27,75 p.p.
- Próxima ação: concluir #47616662973 e #47616585759; obter runs exatas PR63/73; depois prosseguir lote funcional sem duplicar trabalho, mantendo Android-only/minSdk23.


## RESULTADO DE EXECUÇÃO — 06/12/2026 — PR114 TOCTOU aprovado no código; mTLS authorization matrix em execução

### PR114 PhoneBox SAF export — novo teste aprovado
- Código SHA 1ab4a1d1fbfcb05face272619a4ca36a7751063a, run #47616585759 SUCCESS integral.
- XMLs: 441 unitários +114 instrumentados = **555/555**, zero failures/errors/skipped.
- sourceMutationDuringStreamingIsRejectedBeforeSafPromotion PASS: mutação da origem após o primeiro bloco é detectada, staging não é promovido e o original continua existindo.
- APK artifact 15973663601; app-debug.apk 17.929.611 bytes; SHA-256 a5ddccfc7e15ef159b4d7999726b10b82a36ec40d1c7cec90e5bb2fbab520e6c.
- Head documental anterior cca19708343c0b2d532d68bda81aceb35b8239c3 run #47616662973: compile SUCCESS, instrumentação ainda IN_PROGRESS na última consulta. Um commit posterior só atualizou documentação do PR. Não enviar código novo para essa branch enquanto o run estiver ativo.

### PR113 AndroidKeyStore authorization-profile diagnostic — novo lote
- Test-only commit 5199e540ae9acae9197247c5961288d5fea6a1d8; docs/head 51c287d80f81fb98e60d1167bd68aabecf442977.
- Seis testes server-auth-only com AndroidKeyStore EC, variando PURPOSE_SIGN vs PURPOSE_SIGN|PURPOSE_VERIFY e SHA-256-only vs SHA-256+SHA-512, em TLS 1.2 e 1.3. Mesmo SSLServerSocket/SSLSocket, default KeyManagerFactory e pin SHA-256; chave não exportável; nenhuma solicitação de client certificate.
- Run #47617064417 Android APK build e run #47617064478 API36 compatibility estavam IN_PROGRESS; compilação ainda pendente na última consulta. Sem interpretação até XML.

### PR63 DeX Multi-display — compile fix em head atual, sem run novo
- Old run #47591687128 / SHA edebf2ff falhou Kotlin: DesktopRailItem onClick ausente no callsite de seção.
- Current code SHA 21cd8046b23ef12da72044f54718461cb7c163f7 usa onClick nomeado em todos os callsites; teste cleanup commit acf6929c6f6788f4ba000c6c869e5341f21a61b2 remove overloaded method references; doc/head cdf9e469eaefce9e0a45647225c204b27046ddf2.
- Ainda sem CI exata visível para o head atual. Não marcar como validado.

### PR73 DeX primary/secondary pointer — AndroidTest compile fix em head atual, sem run novo
- Old run #47592798098 / SHA f19c7fc falhou AndroidTest compilation por SemanticsActions.ClearFocus não resolvido.
- Current code usa transferência de foco para segundo item para validar focus-loss, sem ClearFocus; commit e70291dd37b828692eb0019648f763b6faadd35e corrige escaped newlines do primary pointer test; doc/head 0d6d3aa83dea19ecf7b1704baaf9fe3870f9758c.
- Ainda sem CI exata visível para o head atual. Não marcar como validado.

### Métrica e regras
- Global oficial permanece 62,25%. P1-05, P2-06 e P2-05A já estão aceitos/creditados no ledger; não reimplementar nem recontar. PR114, PR63, PR73 e diagnósticos mTLS não têm peso funcional pré-registrado adicional; não alterar global por testes/CI/APK/hardening.
- Meta 90%; diferença aritmética 27,75 p.p. sem crédito novo nesta etapa.
- Manter Android-only/minSdk23, no paid API/root/Shizuku, não tocar main nem Windows/PC, sem merge automático, preservar todos os testes e segurança TLS.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PR114 fechada por CI; novo cancelamento pré-hash em PR115

### PR114 — export PhoneBox Lite para SD/USB
- Código TOCTOU commit 1ab4a1d1fbfcb05face272619a4ca36a7751063a; run #47616585759 SUCCESS 555/555 (441 unit +114 instrumented), TOCTOU test PASS; APK 17.929.611 bytes, SHA-256 a5ddccfc7e15ef159b4d7999726b10b82a36ec40d1c7cec90e5bb2fbab520e6c.
- PR head docs descendant cca19708343c0b2d532d68bda81aceb35b8239c3 run #47616662973 SUCCESS; 441 unit +114 instrumented =555/555, zero failures/errors/skipped. APK artifact 15973743690; app-debug.apk 17.929.609 bytes; SHA-256 25c0f2fb03e07a5c268bdd07823536b3d63d1fa0fbc039c3a3be42c07cecb0a1.
- Latest branch head b3bb949bcb0674e1379a2b6e793bc61ebc29398f is docs-only after the successful code run; no source changed.

### PR115 — cooperative cancellation during preflight hash
- Branch feature/android-phonebox-pbox6q-export-preflight-cancel, stacked on PR114. PR draft #115: https://github.com/jabesguitar/Lyravoxen/pull/115.
- Head 4886f097feb22da3e3b9c8ed07e9343e29c6e226. New outcome PreflightCancelled; export checks cancellation before SHA-256, between each 32 KiB hash read and before SAF staging creation. UI shows distinct cancellation state.
- New test cancelledDuringPreflightHashDoesNotCreateSafStagingDocument requires no staging document, no bytes written and source unchanged. Existing streaming cancellation test threshold updated to still cancel after exactly one 32 KiB copy block; TOCTOU test preserved.
- CI run #47617509453 started; initial setup in progress. Await exact-head compile, 442+? unit XML, instrumentation, APK and reports. Do not send more code to this branch while run active.

### PR113 — AndroidKeyStore authorization matrix
- Test-only matrix commit 5199e540ae9acae9197247c5961288d5fea6a1d8, docs/head 51c287d80f81fb98e60d1167bd68aabecf442977.
- Run #47617064417 Android APK build and #47617064478 API36 compatibility: compile passed; instrumentation/API36 lifecycle tests in progress. Six tests compare PURPOSE_SIGN vs SIGN|VERIFY and SHA256 vs SHA256+SHA512 across TLS1.2/1.3 using non-exportable AndroidKeyStore EC identity and pinned trust. Await outcome.

### Governança
- PR114/115/113/63/73 remain draft, no merge. No main/Windows changes.
- Global official 62,25%; P1-05/P2-06/P2-05A already accepted/credited. No new functional weight for PR114/115 or diagnostics; do not change global by test counts or APK.
- Next: finish #47617509453 and PR113 matrix; then continue receiver/sender integration and DeX current-head validation, maintaining minSdk23 and all security constraints.


## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — DeX pointer lote #116; PhoneBox preflight #115; API36 verde

### PR116 — DeX primary/secondary pointer tests empilhados sobre Shell 3D validada
- PR draft: https://github.com/jabesguitar/Lyravoxen/pull/116; branch feature/android-dex-shell3g-pointer-shell3d-validation; base PR92 branch.
- Head 588fb0727b40363dc7dbb89ebd79945265f7649f.
- Teste instrumentado reúne acessibilidade/seleção, Enter/Tab, compatibilidade de trailing lambda, foco gain/loss sem ClearFocus, clique primário (workspace=1/context=0), secundário (context=1/workspace=0) e menu contextual com seleção “Abrir seção: Letras” (workspace callback exatamente 1).
- CI #47617761690 está IN_PROGRESS/queued setup na última consulta; aguardar compile, 8 instrumentados, XML e APK.
- PR73 original permanece preservada como trilha histórica; PR116 é a versão de regressão empilhada diretamente sobre o código taskbar DeX Shell 3D validado no PR92.

### PR113 — API36 compatibilidade térmica aprovada separadamente
- Workflow #47617064478 SUCCESS; API36/Android16 4/4 instrumentados, zero failures/errors/skipped; artifact reports 15974411056.
- Isso valida somente o listener térmico opcional e lifecycle API36; não valida a matriz AndroidKeyStore nem mTLS.
- Android APK/instrumentation run #47617064417 ainda IN_PROGRESS, compilação verde, testes mTLS matrix em execução.

### PR115 — PhoneBox export preflight cancellation
- Run #47617509453: compilação principal/unit em andamento após setup; sem resultado ainda. Não alterar branch até conclusão.
- Novo cancelamento cooperativo durante hash inicial; nenhuma staging SAF é criada se cancelado antes da cópia. Teste de cancelamento durante streaming mantém parcial oculto e origem preservada.

### Governança
- Global 62,25%, sem novo crédito funcional; P1-05/P2-06/P2-05A já aceitos e não devem ser recontados. PR114 export tem 555/555 validado; PR115 e PR116 são novos lotes em CI. Sem merge, sem main, sem Windows/PC.


## RESULTADOS ADICIONAIS — 06/12/2026 — PR115 e PR116 verdes; PR117 em validação

### PR115 — PhoneBox preflight cancellation — PASS
- Run #47617509453 SUCCESS integral no head 4886f097feb22da3e3b9c8ed07e9343e29c6e226.
- XMLs auditados: 442 unit +114 instrumented = **556/556**, zero failures/errors/skipped.
- Testes cancelamento durante preflight, cancelamento durante streaming e source mutation TOCTOU todos PASS.
- APK artifact 15974506685; app-debug.apk 17.929.599 bytes; SHA-256 1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8.

### PR116 — DeX primary/secondary pointer + focus — PASS
- Run #47617761690 SUCCESS integral no head 588fb0727b40363dc7dbb89ebd79945265f7649f.
- XMLs auditados: 347 unit +110 instrumented = **457/457**, zero failures/errors/skipped.
- Primary click invokes workspace exactly once and context zero; secondary invokes context exactly once and workspace zero; focus gain/loss and context-menu selection PASS; accessibility/keyboard compatibility PASS.
- APK artifact 15974456962; app-debug.apk 17.814.100 bytes; SHA-256 556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1.
- PR116 is stacked on PR92 DeX Shell 3D; physical mouse/touchpad/external monitor still pending.

### PR117 — PhoneBox receive-to-private-storage + browser visibility
- PR draft #117: https://github.com/jabesguitar/Lyravoxen/pull/117; branch feature/android-phonebox-pbox6o-browser-integration, base PR114.
- Adds exact internal destination marker, shared staging interface, private filesDir/phonebox provider with canonical path/no-overwrite/single-open and 512 MiB quota policy; receiver output becomes visible through existing PhoneBoxInternalStorageCatalog.
- Tests include authenticated fake-session receive to internal directory, browser listing, traversal, unsafe URI, hash mismatch, quota and promotion rules. Real mTLS handshake remains separately blocked; this PR does not weaken or claim to solve TLS.
- Run #47618311457 IN_PROGRESS; compile/unit/instrumentation/APK pending.

### PR113 — AndroidKeyStore authorization profile matrix
- Initial unpinned matrix #47617064417 failed 16 instrumented tests; six new profile tests failed TLS. This run is diagnostic only; default alias selection was a confounder.
- Follow-up code commit 0e5387d1caa683cd358adce5cf1ffe15cdc578b2 pins explicit test alias via PhoneBoxPinnedAliasKeyManager. Runs #47617931672 (Android APK), #47617931642 (API36) and #47617940598 (docs-head/API36 retry) are still in progress; compile passed on main run. Await new XMLs before concluding.
- Earlier API36 run #47617064478 passed 4/4 thermal listener tests; this is separate from mTLS matrix.

### Governança e métrica
- Global oficial permanece 62,25%; P1-05/P2-06/P2-05A já aceitos/creditados; não recontar. PR115/116 são entregas técnicas adicionais sem peso funcional novo pré-registrado, portanto não alteram o percentual.
- 90% segue meta; 27,75 p.p. gap aritmético, sem crédito novo no ledger nesta etapa. Nenhum merge; main/Windows intactos.


## DIAGNÓSTICO mTLS — 06/12/2026 — software key pass / AndroidKeyStore fail no mesmo harness

- PR113 run #47617931672: 440 unit +133 instrumented; 16 instrumented failures, zero errors/skipped; APK skipped. Os seis testes software PKCS#12 (server-auth TLS1.2/1.3, mTLS TLS1.2/1.3, pinned alias mTLS TLS1.2/1.3) PASSARAM no mesmo harness.
- Os seis testes AndroidKeyStore alias-pinned falharam em todos os perfis testados (sign-only vs sign+verify, SHA256-only vs SHA256+SHA512) e TLS1.2/1.3. Trace comprova alias EC selecionado, private key disponível/não exportável, chainCount=1, mas server handshake fecha antes do callback de trust do cliente.
- Isso isola a falha ao caminho de identidade privada AndroidKeyStore / integração Conscrypt TLS, não a loopback, sockets, pinning, protocolo ou wrapper genérico. A operação interna exata ainda não foi identificada. Software PKCS#12 permanece test-only; não usar chave exportável em produção.
- PR113 novo commit 010bfb36979166d348787784ae8bfbbea3f644ae adiciona quatro perfis com DIGEST_NONE+SHA256+SHA384+SHA512 e assinatura direta SHA256withECDSA/NONEwithECDSA; registra classe/format da private key e SSLContext provider. Runs #47618848967 (API36) e #47618848977 (Android APK) IN_PROGRESS.
- API36 thermal lifecycle rerun #47617940598 SUCCESS, 4/4; artifact 15974363172.

## PR117 PhoneBox internal receive/browser — execução em curso
- PR draft #117, branch feature/android-phonebox-pbox6o-browser-integration, head 2e9f76bdfd669b6f8f7b4317d2e3f2e2c850d437.
- Run #47618311457: Android main/Kotlin/resources/unit stage SUCCESS; secondary-display instrumentation IN_PROGRESS. Testes de receiver interno e visibilidade no PhoneBoxInternalStorageCatalog incluídos; aguardar XML/APK.


## NOVO LOTE DeX — 06/12/2026 — PR118 owner-token guard sobre Shell 3D
- PR draft #118: https://github.com/jabesguitar/Lyravoxen/pull/118; branch feature/android-dex-multi4a-session-token-shell3d; base PR92 Shell 3D.
- Portou do PR63 o ExternalDesktopSessionStore com métodos token-aware, ExternalDesktopActivity com token monotônico exclusivo por instância e testes ampliados de session store/display policy. Stale onDestroy/frame callbacks só afetam sessão quando display ID e owner token coincidem.
- Preserva ExternalDesktopController/taskbar mais novos da PR92; não sobrescreve o shell. PR63 permanece preservada, PR118 é stack atual para validar integração.
- Head 0a429371d239b084cbb3d07d275ce96b42098916; run #47619153821 IN_PROGRESS na última consulta. Aguardar compile/unit/instrumentação/APK.


## RESULTADO PR117 + EXECUÇÃO PR118 — 06/12/2026

### PR117 — PhoneBox internal receive/browser integration — PASS
- Run #47618311457 SUCCESS integral no head 2e9f76bdfd669b6f8f7b4317d2e3f2e2c850d437.
- XMLs: 448 unit +114 instrumented = **562/562**, zero failures/errors/skipped.
- Sete testes novos PhoneBoxInternalStagingExporter PASS, incluindo receive via fake authenticated peer para filesDir/phonebox e visibilidade imediata no PhoneBoxInternalStorageCatalog; rejeição traversal/URI, hash mismatch, quota sem espaço e promoção dentro do diretório privado.
- APK artifact 15973864512; app-debug.apk 17.945.985 bytes; SHA-256 f58c7d3d23ef699fe1582c2bc502cf640584ab475966d34acf6af51bde1b8886.
- O gate valida o staging/storage/receiver com sessão já autenticada; não valida o handshake mTLS AndroidKeyStore real. PR117 permanece draft.

### PR118 — DeX Multi-display owner-token — em execução
- PR draft #118, branch feature/android-dex-multi4a-session-token-shell3d; head 0a429371d239b084cbb3d07d275ce96b42098916; run #47619153821 IN_PROGRESS.
- Integra ExternalDesktopActivity com token único por instância e store token-aware, protegendo contra stale onDestroy/frame callbacks após reutilização de display ID. Testes unitários expandidos.
- Baseia-se na taskbar Shell 3D já validada; não sobrescreve controller/taskbar atual. Aguardar compile/unit/instrumentação/APK.

### PR113 — mTLS provider diagnostic
- Software PKCS#12 controls PASS no mesmo harness; AndroidKeyStore alias-pinned matrix FAIL, trace mostra alias/key/chain disponíveis e conexão fecha antes do client trust callback. Suspeita agora restrita ao uso da chave AndroidKeyStore pelo provider TLS/Conscrypt, sem root cause final.
- Novo commit 010bfb36979166d348787784ae8bfbbea3f644ae adiciona DIGEST_NONE/SHA384 e probes SHA256withECDSA/NONEwithECDSA; runs #47618848977 (Android) e #47618848967 (API36) IN_PROGRESS.
- API36 thermal compatibility já passou 4/4 em runs #47617931642 e #47617940598.

### Métrica
- Global oficial permanece 62,25%; PR115/116/117 são gates técnicos e features adicionais sem peso funcional pré-registrado; não alterar métrica por testes/APK. P1-05/P2-06/P2-05A já aceitos, não recontar. Gap até 90% =27,75 p.p. sem crédito novo nesta etapa.


## CORREÇÃO mTLS DE PRODUÇÃO — 06/12/2026 — DIGEST_NONE identificado

### Causa confirmada por matriz de CI
- PR113 run #47618848977: 137 instrumented, 16 failures (0 errors/skipped). Mesma harness: todos os seis controles software PKCS#12 PASS; AndroidKeyStore sem DIGEST_NONE FAIL; quatro perfis AndroidKeyStore com DIGEST_NONE + SHA256 + SHA384 + SHA512 PASS (sign-only e sign+verify, TLS1.2 e TLS1.3).
- AndroidKeyStore trace: alias explícito selecionado, private key EC não exportável disponível, certificate chain count 1. Provider SSLContext = AndroidOpenSSL. Assinatura direta SHA256withECDSA PASS; NONEwithECDSA falhava para perfis sem DIGEST_NONE. Com DIGEST_NONE, handshake TLS1.2/1.3 passa.
- Causa confirmada: AndroidOpenSSL TLS ECDSA usa NONEwithECDSA para assinar o digest pré-calculado. A chave AndroidKeyStore antiga permitia apenas SHA256, bloqueando a operação de assinatura raw.

### Correção de produção enviada em PR89
- Branch feature/android-phonebox-pbox6l-server-e2e. Commit código d6f4b6726b82466c56c7a68b4d5a768bd4e9d9bb: geração EC P-256 PURPOSE_SIGN agora permite DIGEST_NONE + DIGEST_SHA256. Continua não exportável; não altera trust manager, pinning, mTLS, TLS1.2/1.3, consentimento ou fail-closed.
- Default alias passou de `lyravoxen.phonebox.client.v1` para `lyravoxen.phonebox.client.v2` para não reutilizar silenciosamente uma chave antiga com autorização incompatível. V1 é preservada; pares que fixaram o fingerprint antigo precisarão fazer novo pareamento para o fingerprint V2.
- Commit de teste ad650dd3931d4f75fc08d5544b9273f67b5f99db verifica KeyInfo DIGEST_NONE/SHA256 e operação NONEwithECDSA sign/verify.
- Doc PR89 atualizado no commit 318123c062ad3031edbb294264b2fd84dfd5b48c.
- Runs exatos: #47619712001 (código), #47619721086 (teste) IN_PROGRESS; #47619741804 (docs) QUEUED. Aguardar o teste E2E `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` e XML/APK antes de declarar mTLS resolvido.

### Não alterar a métrica por diagnóstico/correção até gate verde
- Global oficial segue 62,25%; o fix mTLS é habilitador/hardening sem peso funcional novo pré-registrado. Não creditar antes do E2E completo e sem peso ledger.


## FECHAMENTO DE DIAGNÓSTICO mTLS / CORREÇÕES DeX — 06/12/2026

### Matriz AndroidKeyStore — evidência detalhada
- Run PR113 #47618848977: instrumented 137, failures=16, errors=0, skipped=0. Os quatro testes `signOnlyAllDigests...`/`signVerifyAllDigests...` (DIGEST_NONE + SHA256 + SHA384 + SHA512) passaram em TLS1.2 e TLS1.3. Os perfis sem DIGEST_NONE falharam. Seis controles software PKCS#12 no mesmo harness passaram.
- Trace dos casos sem DIGEST_NONE: `AndroidOpenSSL` provider, alias EC correto, AndroidKeyStoreECPrivateKey não exportável, private key/chain disponíveis, `SHA256withECDSA` sign/verify passa e `NONEwithECDSA` falha com Keystore operation failed. Isso fecha o diagnóstico da autorização raw-digest.
- Produção PR89 atualiza KeyGenParameterSpec para DIGEST_NONE + SHA256 e alias v2, preservando key non-exportable e pinning. Runs #47619712001, #47619721086 e #47619741804 em andamento; aguardar mTLS E2E e APK.

### PR118 DeX owner-token — sintaxe do policy fixada
- Run #47619421034 falhou compile porque `ExternalDisplayPolicies.setFrameMonitoring` tinha expression body inválido com declaração local. Fix aplicado em PR118 commit 1111e65fd14aead52d61174c2178aa6fc74d87e4 e no PR63 original commit b0e26d08360a3434afbccb66e1716a290bf9d2d0.
- Novo run PR118 #47619852356 IN_PROGRESS; aguardar compile/unit/instrumentação/APK.


## CHECKPOINT DE EXECUÇÃO CONTÍNUA — 06/12/2026 BRT — PhoneBox mTLS E2E verde; DeX integração; export UI

### PhoneBox mTLS — causa e E2E de produção confirmados
- Diagnóstico PR113 confirmou a causa: AndroidOpenSSL/AndroidKeyStore ECDSA precisa de `NONEwithECDSA` para assinar digest TLS pré-calculado; chave EC AndroidKeyStore antiga não autorizava `DIGEST_NONE`. Perfis com `DIGEST_NONE + DIGEST_SHA256` passaram TLS1.2/1.3 no harness de diagnóstico; PKCS#12 foi apenas controle de teste.
- Produção PR89 commit `d6f4b6726b82466c56c7a68b4d5a768bd4e9d9bb`, run `47619712001`: SUCCESS. XMLs re-auditados: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped. O teste `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` PASSOU no mesmo run. APK artifact `15975465674`; app-debug.apk 17,863,251 bytes; SHA-256 `f007526af74ccfd67aab06f055ba4966d387bb82fc311c44b56ab8beab579577`.
- Identidade de produção segue EC P-256 não exportável, PURPOSE_SIGN, `DIGEST_NONE + DIGEST_SHA256`, TLS1.2/1.3, SHA-256 pinning, mutual auth, consentimento e fail-closed. Alias default migrou de v1 para v2; pares com fingerprint antigo precisam fazer novo pareamento; a chave v1 não é sobrescrita silenciosamente.
- A extensão de teste KeyInfo/raw-digest teve erro de tipo em AndroidTest (Key! vs PrivateKey). Corrigida com cast explícito e validação não nula nos commits `d8f0020619b55307141e10d420140886a7935b7c` e `7c10032fc13d8892805da987ac16f74142084542`. Runs `47652204181` e docs descendant `47652340756` estão IN_PROGRESS; aguardar XMLs. O E2E de produção já passou no SHA de código acima; não confundir com o novo teste de identidade.

### PhoneBox Lite — browser, transfer, export e cancelamento
- PR104 internal file browser corrected gate `47608946020`: 322 unit +113 instrumented =435/435; APK artifact `15969854530`, SHA-256 `0eb81283c3ddf6e3e57c9adb55c8a35d9dc27d18e264d85540d1b85872166079`.
- PR105 explicit rename/delete confirmation gate `47609171410`: 322 unit +114 instrumented =436/436; APK artifact `15970229349`, SHA-256 `63b4106c9e028006b195b63848d78ba5d93b866e3bcec67545205aee5bfffa21`.
- PR108 symlink alias hardening gate `47609617524`: 322 unit +113 instrumented =435/435; APK artifact `15971040963`, SHA-256 `659b296a71a039dd1d23ee84195334bff20b0d30ca7ce1c74a35666bf7281bc2`.
- PR111 open/share read-only FileProvider scope gate `47612634541`: 436/436, including rejection of sibling files outside filesDir/phonebox; APK artifact `15972386380`.
- PR114 export to selected SD/USB SAF exact current head: run `47616662973` SUCCESS; 441 unit +114 instrumented =555/555; TOCTOU source mutation test PASS; APK artifact `15973743690`, 17,929,609 bytes, SHA-256 `25c0f2fb03e07a5c268bdd07823536b3d63d1fa0fbc039c3a3be42c07cecb0a1`. PR114's physical SD/USB provider tests remain pending.
- PR115 preflight cancellation gate `47617509453`: 442 unit +114 instrumented =556/556; preflight cancel creates no SAF staging; streaming cancellation and TOCTOU PASS; APK artifact `15974506685`, SHA-256 `1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8`.
- PR117 internal receive/browser gate `47618311457`: audit correction is **334 unit +114 instrumented =448/448** (not 448 unit +114); zero failures/errors/skipped. Seven internal staging tests PASS using authenticated fake session; this does not replace real mTLS E2E. APK artifact `15973864512`, 17,945,985 bytes, SHA-256 `f58c7d3d23ef699fe1582c2bc502cf640584ab475966d34acf6af51bde1b8886`. A documentation-only descendant run `47652352381` is IN_PROGRESS.
- PR120 created: live PhoneBox export progress (percent + bytes) and cooperative user cancellation; disable conflicting Open/Share/Rename/Delete/Refresh while export runs. Cancellation signals existing bounded preflight/stream checks through AtomicBoolean; source and integrity gates preserved. New Compose instrumented tests cover progress/cancel and clamping. Run `47652663934` IN_PROGRESS; no acceptance until exact-head XML/APK.

### DeX Shell / Multi-display
- PR116 primary/secondary pointer + focus: run `47617761690` SUCCESS; 347 unit +110 instrumented =457/457; APK artifact `15974456962`, SHA-256 `556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1`.
- PR118 owner-token lifecycle: run `47619852356` SUCCESS; 246 unit +106 instrumented =352/352; APK artifact `15975142420`, app-debug.apk 17,830,482 bytes; SHA-256 `7ba65164ecf9d15ed11f7d8524d94402589f10fd72aede0725d3d56fde0a409b`. The subsequent docs-head run `47652345241` failed before source compilation because Gradle could not resolve AGP 9.1.1; failed job was re-run (dependency-resolution transient, not Kotlin failure).
- PR119 created as a new integration stack on PR118, porting the validated PR116 pointer/focus instrumented suite onto owner-token multi-display lifecycle. No production code change; exact-head CI run `47652449363` IN_PROGRESS. Draft, no merge.
- Physical HDMI/USB-C, display hotplug/reconnect, OEM display-ID reuse, physical mouse/keyboard/touchpad remain separate hardware acceptance gates.

### Governança e métrica
- Global oficial continua **62,25%**; gap aritmético até 90% =27,75 p.p. Não houve peso funcional novo pré-registrado para estas trilhas DeX/PhoneBox; CI verde, APK, hardening e contagem de PRs não geram pontos por si só. P1-05/P2-06/P2-05A já foram aceitos/creditados historicamente; não recontar.
- Nenhuma PR foi mesclada. main e Windows/PC não foram alterados. Todas as novas frentes permanecem draft até revisão/aceitação explícita.
- Prioridade imediata: concluir runs `47652204181`, `47652340756`, `47652352381`, `47652449363`, `47652663934` e retry PR118; auditar XMLs/APKs por SHA; seguir para QA físico SAF SD/USB e DeX HDMI/USB-C.


## NOVO GATE DE COMPATIBILIDADE — 06/12/2026 — PhoneBox Android 6 / API 23

- PR draft #121: https://github.com/jabesguitar/Lyravoxen/pull/121; branch `feature/android-phonebox-pbox6l-api23-compat`, stacked on PR89.
- Adiciona workflow isolado `.github/workflows/android-phonebox-api23.yml` para testar o piso minSdk 23 em Android 6/API23 x86_64.
- Executa unitários e as classes instrumentadas `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest` e `PhoneBoxMutualTlsServerInstrumentedTest`, incluindo a E2E opt-in mTLS pinado + SAF receive.
- Run API23 `47652868460` IN_PROGRESS na última consulta; SDK/emulator setup concluído, compilação/unitários em execução. Aguardar instrumentação e relatório antes de qualquer afirmação de compatibilidade API23.
- Este é um gate de emulador; ainda requer teste físico Moto G7 Play/G9 Play e OEMs antigos. Não altera produção TLS, main ou Windows.
- Global permanece 62,25%; nenhum peso funcional novo pré-registrado. CI de compatibilidade não gera pontos automáticos.

## PR120 — progresso visível e cancelamento manual da exportação SD/USB — correção de compile
- PR draft #120, branch `feature/android-phonebox-pbox6q-export-progress-cancel`, base PR115.
- Adiciona indicador de percentagem/bytes e botão Cancelar exportação; cancelamento cooperativo usa AtomicBoolean para alcançar os checks existentes durante hash prévio e streaming. Fonte original e SHA-256 permanecem protegidos; Open/Share/Rename/Delete/Refresh ficam desabilitados durante a exportação.
- Instrumentação Compose verifica nome, bytes, percentagem, progress bar, callback de cancelamento e clamp de contagem inválida.
- Primeiro run `47652663934` falhou na compilação Kotlin porque a inserção do helper deslocou a anotação `@Composable` de PhoneBoxInternalFilesPanel. Corrigido em commit `b41a6a468bee0bd7a39303083bfdf5fc242fa358`; docs descendant commit `81ce70fe07c69df76f9bb9cea8d9d034cdd37bab` gerou runs `47652922454` e `47652939074`, ambos IN_PROGRESS na última consulta. Não aceitar até compile/unit/instrumentation/APK verdes.

## PR119 — integração taskbar pointer/focus + owner-token
- PR draft #119, branch `feature/android-dex-shell3g-owner-token-integration`, base PR118. Portou o conjunto instrumentado PR116 para a base owner-token PR118, sem alteração de produção.
- Run `47652449363` IN_PROGRESS; compile passou e instrumentação secundária em execução. Aguardar XML/APK.


## ATUALIZAÇÃO DE GATES — 06/12/2026 — mTLS confirmado; integração DeX aprovada; compatibilidade/API23 e UI em validação

### PR89 PhoneBox mTLS — gate corrigido integralmente verde
- Run `47652340756` SUCCESS no corrected head `7eace5bd23850165f9bfbf2f6d2840dc2d38bac4`: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped.
- XML confirma PASS para `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest.identityIsGeneratedReusedAndPrivateKeyIsNotExportable` e `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` no mesmo run. KeyInfo DIGEST_NONE/SHA256, assinatura NONEwithECDSA e mTLS pinado + SAF receive E2E passaram.
- APK artifact `15989156306`; app-debug.apk 17,863,255 bytes; SHA-256 `613e22fda0d6d3ab6376ef3f470666077665f07905d88d85a1ae5d89e93d316e`.
- Run adicional `47652204181` também SUCCESS; artifacts `15989206794` (APK) e `15989037768` (reports). Docs-head run `47653193202` IN_PROGRESS após documentação. Alias v2 requer novo pareamento para peers com fingerprint v1.

### PR119 DeX taskbar + owner-token integration — PASS
- Run `47652449363` SUCCESS: 246 unit +110 instrumented = **356/356**, zero failures/errors/skipped.
- `DesktopTaskbarInstrumentedTest` 8/8 PASS: primary pointer click, secondary pointer click sem ativar workspace, menu contextual callback exatamente uma vez, keyboard activation, focus gain/loss e compatibilidade de lambda.
- APK artifact `15989705219`; app-debug.apk 17,830,480 bytes; SHA-256 `56b2a6a6c8d71b3532a4722df5da7f8b4ad3e7ca59f4a47f67f6d930131ba181`.
- PR119 draft/unmerged; QA física HDMI/USB-C e display hotplug ainda pendente.

### PR121 API23 — correção do ambiente de emulador
- Primeiro run `47652868460`: compile e unitários SUCCESS; falhou antes da instrumentação porque AVD manager não reconheceu perfil `nexus_5` (não há esse device id no runner SDK). Não é falha mTLS.
- Workflow atualizado para profile `pixel_2`, mantendo imagem Android 6/API23 Google APIs x86_64. Novo run `47653330187` IN_PROGRESS; aguardar teste KeyStore + mTLS E2E.

### PR120 PhoneBox export progress/cancel — correções de compile em andamento
- Feature: percentagem/bytes, botão Cancelar cooperativo via AtomicBoolean, throttle para no máximo ~101 atualizações UI por transferência; preserva SHA-256, arquivo interno e cancelamento de preflight/stream. Ações concorrentes ficam desabilitadas durante export.
- Run `47652663934` falhou porque inserção do helper deslocou @Composable; run `47652922454` falhou porque o helper ficou com anotação duplicada; run `47652939074` falhou por indisponibilidade transitória do plugin AGP 9.1.1 (não chegou a compilar). Correções feitas em commits `b41a6a468bee0bd7a39303083bfdf5fc242fa358` e `29b19464e7adbda5d92029b9130c90e2ddca52a5`; run `47653356798` IN_PROGRESS para validar o código com as duas anotações corrigidas.
- Não aceitar PR120 até unitários, novos instrumentados de progress/cancel, APK e XMLs passarem.

### Runs paralelos ativos
- PR117 docs descendant `47652352381`: compilação passou; instrumentação em andamento.
- PR118 retry após falha transitória de resolução AGP `47652345241`: compilação passou; instrumentação em andamento.
- PR119 docs descendant criado após gate verde; aguardar apenas se necessário, sem invalidar run de código `47652449363`.
- PR89 docs descendant `47653193202`: aguardando finalização; o gate de código/teste corrigido já passou em #47652340756.

### Métrica e segurança
- Global oficial continua **62,25%**; diferença até 90% =27,75 p.p. Não há peso funcional novo pré-registrado para estes lotes. CI, APK e hardening não alteram métrica automaticamente.
- Nenhuma PR mesclada; main e Windows/PC intactos. PRs permanecem draft até revisão e aceite explícitos.
- Segurança mTLS preservada: sem trust-all, sem cleartext, sem downgrade, sem chave exportável e sem remover testes.


## REVALIDAÇÃO DE STACKS — 06/12/2026

- PR117 docs-head run `47652352381` SUCCESS: 334 unit +114 instrumented =448/448, zero failures/errors/skipped. APK artifact `15989536141`; app-debug.apk 17,945,984 bytes; SHA-256 `be0f4503f0947827a5f4557875decdccb600a6ae191ddcbb4b56eeb40ee8c560`.
- PR118 retry run `47652345241` SUCCESS após erro transitório de resolução AGP: 246 unit +106 instrumented =352/352, zero failures/errors/skipped. APK artifact `15988884497`; app-debug.apk 17,830,481 bytes; SHA-256 `b25692867aa8eb4430ba8dce05e391ccbfdd3768497c64b2a29c74808ddbb31b`.
- PR119 code run `47652449363` SUCCESS: 246 unit +110 instrumented =356/356, zero failures/errors/skipped; DesktopTaskbarInstrumentedTest 8/8. APK artifact `15989705219`; 17,830,480 bytes; SHA-256 `56b2a6a6c8d71b3532a4722df5da7f8b4ad3e7ca59f4a47f67f6d930131ba181`.
- PR121 API23 first run failed only AVD profile selection (nexus_5 missing); updated to pixel_2; run `47653330187` in progress.
- PR120 export progress/cancel code corrected for exactly one @Composable annotation per helper/panel; run `47653356798` in progress. Previous run `47653261925` failed before build due transient AGP 9.1.1 plugin resolution, not Kotlin source.
- PR89 exact corrected source/test run `47652340756` SUCCESS 414/414 with AndroidKeyStore identity + real mTLS/SAF E2E. Docs descendant `47653193202` still in progress.


## NOVA INTEGRAÇÃO PHONEBOX — 06/12/2026 — PR122 mTLS + armazenamento interno

- PR draft #122: https://github.com/jabesguitar/Lyravoxen/pull/122; branch `feature/android-phonebox-pbox6o-mtls-internal-receive`, base PR117.
- Integra o mTLS AndroidKeyStore corrigido (DIGEST_NONE + SHA256, alias v2, chave não exportável, pinning) ao PBOX-6O InternalStagingExporter e PhoneBoxInternalStorageCatalog.
- Copiou a identidade e teste de identidade corrigidos de PR89, preservou o PhoneBoxPeerConnector e o receiver genérico da stack PBOX-6O e adicionou um segundo E2E instrumentado com servidor/cliente mTLS reais que recebe no diretório privado e confirma que o browser lista o arquivo final verificado.
- Mantém E2E SAF existente, consentimento explícito, limite/quota, hash/byte count, staging oculto, no-overwrite, canonical path, sem trust-all/cleartext/downgrade.
- Run Android #47654840698 IN_PROGRESS; setup concluiu e compilação em execução. Nenhum resultado antecipado.

### API23 — resultado e próxima tentativa
- Run #47653330187: compile + unitários SUCCESS; falhou antes da instrumentação por timeout de boot: ADB nunca encontrou emulator-5554. XMLs mostram unitários verdes; nenhuma asserção API23 foi executada. É falha de infraestrutura do emulador, não falha mTLS.
- Workflow alterado em commit `2e50efe13696a62aa0813d91b56cf27d656d2edf`: Android 6 AOSP default x86 32-bit, perfil pixel_2, software renderer, 2 GiB, timeout de boot 900s. Docs commit `9f36bd6705e7b5f16dcfbe88c3a2b66e1b43bd28`; aguardar novo run.

### PR120 — progresso/cancelamento de exportação PhoneBox
- Run intermediário #47653356798 SUCCESS: 328 unit +116 instrumented=444/444, zero failures/errors/skipped; UI progress/cancel 2/2. APK artifact 15989179027, 17,945,987 bytes, SHA-256 db752bedf3bb077e938a4dc1cfe99d212a80aa246ffa6dc5e119cbaa09cad662. Este SHA precede os commits posteriores de lifecycle cancel, cancelamento na promoção final e rótulo de pré-flight.
- Runs para slices mais recentes #47654168373 e #47654367506 IN_PROGRESS; #47654367506 é posterior ao rótulo de fase e teste de pré-flight. Aguardar XML/APK do head atual.

### PR89 — mTLS production revalidation
- Run #47654023146 SUCCESS: 302 unit +112 instrumented=414/414; APK artifact 15989502641, 17,863,255 bytes, SHA-256 4e0e247a8f3803b965a770d28c64ca074b41a27f9b2b5253ff08be525d17cd28. E2E mTLS + SAF e KeyInfo identity seguem verdes.

### Métrica
- Global oficial permanece 62,25%; nenhuma destas trilhas novas tem peso funcional adicional pré-registrado no ledger. Não converter builds/APKs/testes em percentuais.
- Nenhuma PR mesclada; main e Windows/PC intactos; branches Android draft preservadas.


## CHECKPOINT DE AVANÇO MÁXIMO — 06/12/2026 — mTLS AndroidKeyStore corrigido; DeX/PhoneBox integrados em lotes validados

### Regras preservadas
- Repositório fonte da verdade: `jabesguitar/Lyravoxen`. Trilhas Android em branches próprias; não alterar `main`, não mesclar PRs draft automaticamente e não tocar na versão Windows/PC.
- Manter `minSdk 23`, Kotlin/Compose, JDK 17, leveza para aparelhos modestos, APIs gratuitas/local-first, sem root/Shizuku obrigatório.
- Preservar todas as assertions, pinning, mTLS, consentimento explícito, fail-closed e staging não destrutivo. Não usar trust-all, cleartext ou downgrade.

### PR #89 — causa mTLS identificada e correção de produção validada
- Matriz comparativa PR113 isolou a falha: controles software PKCS#12 passaram; chaves EC não exportáveis AndroidKeyStore falhavam quando não autorizavam `DIGEST_NONE`; perfis AndroidKeyStore com `DIGEST_NONE` passaram em TLS 1.2/1.3. O provider AndroidOpenSSL/Conscrypt utiliza `NONEwithECDSA` para assinar o digest pré-calculado do handshake.
- Produção gera agora EC P-256 não exportável com `PURPOSE_SIGN`, `DIGEST_NONE + DIGEST_SHA256`; alias default v2 `lyravoxen.phonebox.client.v2`, preservando alias v1 para não sobrescrever chave antiga. Pares que fixaram fingerprint v1 precisam parear novamente com fingerprint v2.
- PR #89 atual head `8f61926d6c9f089625a46fafa5c3a83e17a4a7cd`; run `47654921940` SUCCESS. Reports artifact `15990446098`: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped. AndroidKeyStore identity test e `optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` passaram.
- APK artifact `15989929243`; app-debug.apk 17.863.253 bytes; SHA-256 `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`.
- A tentativa anterior de alias explícito no cliente (`3c6f838...`) falhou no run `47602089442`; não tratar como solução. A correção final é DIGEST_NONE, provada pela matriz de provider e E2E verde.

### PR #121 — compatibilidade API 23
- Branch `feature/android-phonebox-pbox6l-api23-compat`, head `9f36bd6705e7b5f16dcfbe88c3a2b66e1b43bd28`, run `47655018577` IN_PROGRESS.
- Compilação e unitários passaram; etapa de emulador Android 6/API23 executando os testes AndroidKeyStore + mTLS E2E. Primeiras tentativas falharam por perfil AVD inexistente/boot timeout, não por asserções; workflow atualizado para AOSP 32-bit x86, Pixel 2, TCG, software rendering e timeout 900s. Aguardar resultado exato.

### PR #122 — mTLS real para armazenamento interno PhoneBox Lite
- Branch `feature/android-phonebox-pbox6o-mtls-internal-receive`; head atual `63d721aeef1ac7296f9ece746e14f7eb686c23b4`.
- Primeiro run `47654840698` falhou na compilação AndroidTest porque o base branch não continha `PhoneBoxInternalStorageCatalog`; erros nas linhas 310–312, sem executar testes. Não era falha de runtime/mTLS.
- Base da PR corrigida para `feature/android-phonebox-pbox6o-browser-integration` (head da PR #117), que contém o catálogo correto. Novo teste reforça que após promoção mTLS somente o arquivo final permanece no diretório, sem .partial. Atualização documental e workflow comment no commit `63d721a...` buscam exact-head CI; run novo ainda não apareceu na última consulta. Não declarar validado.

### PRs DeX/PhoneBox adicionais com CI e artefatos auditados
- PR #92 DeX taskbar secondary click: run `47601202753`, 237 unit +106 instrumented =343/343; APK 17.814.103 bytes, SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- PR #116 primary/secondary pointer/focus: run `47617761690`, 347 unit +110 instrumented =457/457; APK artifact `15974456962`, SHA-256 `556241178dce05747c80745d48256c16655d5984cf0e464e5d35cdd06edc75d1`.
- PR #118 DeX owner-token lifecycle: run `47653766402`, 246 unit +106 instrumented =352/352; APK artifact `15989857412`, 17.830.482 bytes, SHA-256 `d59c56c6eef1efe1595eac06bfb1a367999f20ed6afabb95e23cf7cabe58b2be`.
- PR #119 owner-token + pointer/focus integration: run `47653422499`, 246 unit +110 instrumented =356/356; APK artifact `15989572443`, 17.830.481 bytes, SHA-256 `53ca41f52e70cba0fa0ce874dcd4ae5d89ceadba912ebff4dec2fae4b9d273b1`.
- PR #117 PhoneBox Lite private receive/storage/browser (authenticated fake peer for storage isolation): run `47653759417`, 334 unit +114 instrumented =448/448; APK artifact `15989633204`, 17.945.988 bytes, SHA-256 `1f557d2bd0b0efe2a877519560853fc5ba2d01029ae290fb23125e24427d8dbe`.
- PR #120 PhoneBox SD/USB export progress/cancel: run `47654367506`, 329 unit +117 instrumented =446/446; APK artifact `15989678825`, 17.945.994 bytes, SHA-256 `45ee0afb32075641bd178252397cd77e524abadf52c23a34673447e028f596ab`.
- PR #114 SAF export with source-mutation TOCTOU guard: run `47616662973`, 441 unit +114 instrumented =555/555, APK artifact/hash recorded in preceding checkpoint. PR #115 cooperative preflight cancel: run `47617509453`, 442+114=556/556, APK SHA-256 `1621100782c94599519f7bc602ca8a3e43cc08528ea870495a704efbc60a01f8`.

### Métrica oficial e limite de crédito
- Global oficial permanece **62,25%**. O ledger registra P1-05/P2-06/P2-05A como já aceitos/creditados historicamente; não reimplementar nem somar novamente.
- As novas trilhas PR89, 92, 114–122 ainda não têm peso funcional adicional pré-registrado no ledger atual. CI verde, APK, hardening, contagem de testes e commits não geram percentual sem vínculo ao checklist ponderado. Gap aritmético até 90%: 27,75 p.p.; não afirmar que atingiu 90%.
- Emulador não substitui homologação física: HDMI/USB-C, dock, mouse/teclado/touchpad, áudio, hot-plug, SAF real em SD/USB e rede/OEM; PR121 API23 em andamento.

### Próxima execução imediata
1. Fechar PR121 run `47655018577`; se falhar, diagnosticar API23/provider sem reduzir segurança.
2. Acompanhar PR122 após base corrigida; obter nova CI exata. Corrigir qualquer compile/runtime failure mantendo o E2E real e assertion de ausência de .partial.
3. Avançar PBOX-6M sender receipt + PBOX-6N source staging para integração real com receiver; só declarar Delivered com receipt positiva vinculada ao transferId.
4. Prosseguir DeX session token, input/pointer e multi-display; manter PRs draft e stacks corretos.
5. Atualizar os seis registros de continuidade e este ledger após cada gate, sempre com SHA, run, XML, APK e hash.


## CHECKPOINT DE EXECUÇÃO CONTÍNUA — 06/12/2026 — integração real sender/receiver + API23 TCG + SAF source lifecycle

### PR #123 — PBOX-6M real sender → receiver mTLS E2E
- PR: https://github.com/jabesguitar/Lyravoxen/pull/123; branch `feature/android-phonebox-pbox6m-mtls-e2e-validation`; head `0ee565ef6790ece302cb6ce9bf8ce1d4ffb68d29`; base PR95 sender/receipt.
- Teste instrumentado `senderReportsDeliveredOnlyAfterPinnedReceiverPromotesSafFile` usa produção `PhoneBoxTransferSender`, `PhoneBoxMutualTlsConnector`, AndroidKeyStore identity, one-shot mTLS listener, receiver SAF e receipt real vinculada ao transferId.
- Sender só pode retornar Delivered depois de receipt positiva; teste exige TLS1.2/1.3, bytes exatos e arquivo final promovido. Retry limitado a TCP connection-refused durante startup; erros TLS/auth propagam.
- Run `47656954149` IN_PROGRESS na última consulta. Aguardar XML/APK; não contar como validado ainda.

### PR #124 — PBOX-6L API23 runner TCG fallback
- PR: https://github.com/jabesguitar/Lyravoxen/pull/124; branch `feature/android-phonebox-pbox6l-api23-tcg-fallback`; head `7d41ee4af9c837c72a2df17d29cc8a7766e47b3f`; base PR121.
- Run API23 anterior `47655018577` passou compile/unit, mas emulador nunca iniciou. Log exato: `Software CPU emulation (-accel off) is not supported ... set ANDROID_I_WANT_MY_TCG=yes`. Nenhuma asserção AndroidTest foi executada; não é falha TLS/app.
- Workflow agora exporta `ANDROID_I_WANT_MY_TCG=yes` antes do android-emulator-runner; mantém API23 AOSP x86, Pixel2, software rendering, 900s timeout e testes mTLS/KeyStore intactos.
- Run `47657031168` IN_PROGRESS; aguardar boot + AndroidTest E2E.

### PR #125 — PBOX-6O internal PhoneBox receive mTLS validation
- PR: https://github.com/jabesguitar/Lyravoxen/pull/125; branch `feature/android-phonebox-pbox6o-mtls-internal-receive-validation`; head `c5ba739497ccd22f1c47b2ac5a813fe1add472dd`; base PR122.
- Teste exige TLS1.2/1.3 no recebimento interno, identidade mútua/pins, consentimento, SHA-256, arquivo final visível no catálogo e ausência de .partial após promoção.
- PR122 foi retargeted para PR117 browser integration porque seu base anterior não continha `PhoneBoxInternalStorageCatalog`; a falha anterior #47654840698 foi compile-only, não runtime.
- Run `47657064997` IN_PROGRESS.

### PR #126 — PBOX-6N SAF source stream lifecycle validation
- PR: https://github.com/jabesguitar/Lyravoxen/pull/126; branch `feature/android-phonebox-pbox6n-source-close-validation`; head `417ce9f8da31fb96e5401a6a200c958e85e973c6`; base PR96.
- Novo unit test comprova fechamento do InputStream SAF em sucesso e cancelamento cooperativo e ausência de arquivos .part/.ready remanescentes. Não altera documento original.
- Run `47657150252` IN_PROGRESS.

### Sender/receiver e storage — dependências
- PR95 PBOX-6M implementa envio limitado, pré-verificação SHA-256/tamanho, consentimento, pin mTLS e Delivered apenas após receipt positiva do mesmo transferId; anterior CI falhou apenas pelo mTLS herdado, agora corrigido em PR89.
- PR96 PBOX-6N copia InputStream SAF para cache privado com limite, SHA-256, sync, limpeza e sem alterar fonte; anterior CI falhou apenas no mTLS herdado. Os novos child PRs #123/#126 forçam revalidação com base atualizada.
- PR117 PBOX-6O internal staging/browser fake peer está verde 448/448; PR122/125 trazem mTLS real para o mesmo destino interno. Não confundir validação de storage com validação do handshake.

### Métrica e governança
- Global oficial continua **62,25%**. P1-05/P2-06/P2-05A já foram creditados historicamente; não recontar. PR89, PR92, PR114–126 não têm pesos funcionais adicionais pré-registrados identificados no ledger; sem alterar global por testes/APK/branches. Meta 90%; gap aritmético 27,75 p.p.
- Todas as PRs permanecem draft, sem merge automático; `main` e Windows/PC intactos. Android-only, minSdk23, leve, sem root/Shizuku e sem APIs pagas.
- QA física permanece separada: Moto G7/G9 Play, Moto G32, Xiaomi Note 13, Samsung antigo; HDMI/USB-C/dock, mouse/teclado, áudio, hot-plug, SAF SD/USB e rede Wi-Fi/Ethernet.

### Próximas ações
1. Acompanhar #47656954149 (PR123), #47657031168 (PR124), #47657064997 (PR125), #47657150252 (PR126); auditar XMLs por categoria, APK e SHA-256.
2. Se API23 TCG ainda não iniciar, inspecionar log do QEMU e ajustar apenas runner; não atribuir erro ao TLS sem AndroidTest executado.
3. Quando #123 estiver verde, atualizar PR95/96 status e preparar integração de SAF source staging com sender (sem criar cópias externas desnecessárias; close limpa cache).
4. Quando #125 estiver verde, validar fluxo de arquivo interno no browser via mTLS real; então ligar peer pairing PBOX-6P e UI sem pular confirmação de fingerprint/consentimento.
5. Atualizar este checkpoint, RETOMADA_ATUAL, MEMORIA_CONTINUA, build index, queue, roadmap e métrica após cada gate.


## CHECKPOINT DE INTEGRAÇÃO — 06/12/2026 — paired peer → mTLS + sender E2E + correções de stack

### PR #123 / #128 — sender → receiver real com receipt
- PR #123: https://github.com/jabesguitar/Lyravoxen/pull/123; branch `feature/android-phonebox-pbox6m-mtls-e2e-validation`; head de código atualizado `f7478c4c828ad89f9f3c6292d22720a99d6a27b1`; base direta PR89 atual.
- Run inicial #47656954149 falhou em AndroidTest compile por API desatualizada na pilha: a identidade mTLS herdada tinha servidor de dois argumentos, mas o teste de E2E exigia certificado DER para seleção de emissor. Sem runtime test.
- Correção: PR123 copia o arquivo `PhoneBoxAndroidKeyStoreIdentity.kt` da branch verde PR89 (`58c7ad35284349cbadaae28dd40191b515657c5f`) e atualiza a chamada do servidor com fingerprint + certificado DER (`f7478c4...`).
- PR #128: https://github.com/jabesguitar/Lyravoxen/pull/128; head `986d37ca599b8f6d5cb0257a1fe3f2b4d7285174`; run `47657684982` IN_PROGRESS. Acrescenta prova de que o sender não altera o arquivo de origem após Delivered.
- O E2E usa sender, connector, server AndroidKeyStore, receiver SAF, SHA-256 e receipt positiva do transferId; só retorna Delivered depois da receipt.

### PR #125 / #127 — paired peer store alimenta os pins mTLS
- PR #125 base foi corrigida para `feature/android-phonebox-pbox6o-mtls-internal-receive` (head PR122), que inclui API mTLS de três argumentos e catalog browser. Run anterior #47657064997 usou base incorreta e falhou no compile; não é gate válido para a base atual.
- PR #127: https://github.com/jabesguitar/Lyravoxen/pull/127; head `06a219469c638994a563c13a3087eb8864991439`; run `47657585860` IN_PROGRESS.
- Teste salva ambos os bundles públicos PBOX1 com confirmação explícita, lê-os do `PhoneBoxPeerIdentityStore` e usa fingerprint + DER persistidos como pins reais do handshake. Verifica persistência antes da conexão, TLS1.2/1.3, pins recíprocos e fluxo de recepção interno. Cleanup remove apenas registros públicos de teste e aliases AndroidKeyStore de teste.

### API23 / SAF source lifecycle
- PR #124 API23 TCG: run `47657031168` IN_PROGRESS; compile/unit concluído, emulador Android 6 E2E executando. Run anterior #47655018577 falhou somente porque o runner usou `-accel off` sem `ANDROID_I_WANT_MY_TCG=yes`; novo workflow exporta TCG.
- PR #126 source InputStream lifecycle: run `47657150252` IN_PROGRESS na instrumentação; adiciona teste que verifica fechamento do InputStream SAF em sucesso/cancelamento e limpeza do cache.

### Estado consolidado de CI verde nesta sequência
- PR89 mTLS produção: run `47654921940`, 302 unit +112 instrumented =414/414, APK hash `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`.
- PR92 taskbar: 343/343, APK hash `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- PR117 internal receiver/browser fake peer: 448/448, APK hash `1f557d2bd0b0efe2a877519560853fc5ba2d01029ae290fb23125e24427d8dbe`.
- PR118 DeX owner token: 352/352, APK hash `d59c56c6eef1efe1595eac06bfb1a367999f20ed6afabb95e23cf7cabe58b2be`.
- PR119 DeX pointer/focus: 356/356, APK hash `53ca41f52e70cba0fa0ce874dcd4ae5d89ceadba912ebff4dec2fae4b9d273b1`.
- PR120 export progress/cancel: 446/446, APK hash `45ee0afb32075641bd178252397cd77e524abadf52c23a34673447e028f596ab`.
- PR114 SAF TOCTOU: 555/555; PR115 preflight cancellation: 556/556; PR116 DeX pointer/focus: 457/457. Hashes e artefatos constam nos checkpoints anteriores.

### Governança e métrica
- Global oficial permanece **62,25%**. P1-05/P2-06/P2-05A já estão aceitos/creditados historicamente; não recontar. Novos PRs DeX/PhoneBox não têm peso funcional adicional pré-registrado no ledger atual; não alterar percentual por CI, APK, hardening ou número de PRs.
- Gap aritmético até 90% permanece 27,75 p.p. A meta é ativa, mas não é progresso creditado.
- Nenhuma PR mesclada. `main` e Windows/PC intactos. Todas as novas PRs draft; minSdk23, Android-only, leve, sem root/Shizuku/API paga.

### Próximas ações
1. Auditar run #47657684982 (PR128), #47657585860 (PR127), #47657031168 (PR124), #47657150252 (PR126) e corrigir falhas reais.
2. Se PR128 passar, sender/receiver E2E com mTLS real fica validado na stack #89; depois ligar SAF source stager PR96 ao sender sem mutar o original.
3. Se PR127 passar, pareamento público PBOX1 fica ligado ao pinning real do listener/connector; próxima etapa é UI de destino/consentimento/transferência e listener one-shot com controle explícito.
4. Revalidar PR95/96 stacks atuais e PR122 internal receive; atualizar docs, métrica e retomada após cada gate.


## CHECKPOINT — 06/12/2026 — API23 aprovado; stacks mTLS/paired-peer corrigidos e novos gates abertos

### API 23 — aprovado em Android 6 AOSP x86
- PR #124 run `47657031168` SUCCESS; artifact de XML `15990608792`: 302 unit +6 instrumented = **308/308**, zero failures/errors/skipped.
- Seis instrumentados: AndroidKeyStore identity generation/reuse/non-exportable key; exact pin accept/reject; pinned issuer advertisement; malformed alias/missing pin rejection; full pinned mTLS + SAF receive; explicit consent before listener socket.
- Workflow dedicado de compatibilidade não monta APK; normal workflow é o gate de APK. TCG fallback `ANDROID_I_WANT_MY_TCG=yes` resolveu o boot. Isto comprova API23 emulator compatibility, não hardware OEM.

### Diagnóstico das validações intermediárias e correções de stack
- PR #123 run `47656954149` e PR #128 run `47657684982` falharam apenas na compilação AndroidTest: um teste de consentimento ainda chamava server factory antigo sem o DER do certificado cliente. Corrigido criando identidade cliente de teste e passando fingerprint + DER.
- PR #132: https://github.com/jabesguitar/Lyravoxen/pull/132; branch `feature/android-phonebox-pbox6m-sender-full-stack-validation`; head `4298a2aaca7bcb8f15c9865d15bfe9fdbcff1039`; run `47658482239` IN_PROGRESS. Inclui sender→receiver mTLS E2E, receipt positiva/negativa, source preservation e identidade atual PR89.
- PR #127 run `47657585860` e PR #129 run `47657961208` falharam compilação porque foram iniciados antes do retarget para PR117 e não encontravam `PhoneBoxPeerIdentityStore`, `PhoneBoxPeerIdentityBundle` e `PhoneBoxInternalStorageCatalog`. PR #125/#127/#129 agora apontam para PR117 base.
- PR #131: https://github.com/jabesguitar/Lyravoxen/pull/131; head `223dee2248863b2dd595cc9094e696c8ce5ff67e`; adiciona round-trip DER e valida paired TLS factory; aguardar CI exata.
- PR #129 adiciona `PhoneBoxPairedPeerTlsFactory`: cria connector cliente e servidor one-shot apenas a partir de peers confirmados no `PhoneBoxPeerIdentityStore`; fingerprint não pareado é rejeitado antes de rede; server passa DER armazenado para issuer selection. A PR #131 é o gate de validação correto sobre PR117.

### PBOX-6N source staging — stack mTLS atualizado
- PR #126 run `47657150252` falhou no E2E mTLS herdado porque a stack ainda usava implementação antiga; não era falha de stream-close. PR #96 foi retargeted diretamente ao PR89 e recebeu o identity provider atual + chamada de server factory com certificado DER.
- PR #133: https://github.com/jabesguitar/Lyravoxen/pull/133; head `4cbec26a7cb2736f959508439b933608e0fff98c`; inclui teste de stream close em sucesso/cancelamento/read-failure, limpeza de .part/.ready e remoção da cópia privada no close; CI exata pendente.

### Estado de runs novos
- #47658482239 (PR132) IN_PROGRESS.
- PR131 e PR133: PRs abertas para exact-head validation; aguardar seus runs.
- PR124 #47657031168 SUCCESS e XML auditado.

### Métrica e integridade
- Global oficial continua **62,25%**. Novas trilhas #89, #92, #114–#133 ainda não têm peso funcional adicional pré-registrado no ledger. Não creditar percentuais por CI/APK/contagem de testes; gap até 90% permanece 27,75 p.p.
- PRs permanecem draft, sem merge automático. `main` e Windows/PC intactos. MinSdk 23 e Android-only preservados. Sem root/Shizuku/API paga; sem trust-all, cleartext ou downgrade.

### Próximas ações
1. Auditar #47658482239 e novos runs PR131/133; extrair XMLs, somar unit/instrumented sem dupla contagem, verificar APK/hash.
2. Corrigir quaisquer chamadas de TLS API herdadas antes de executar runtime tests; base de mTLS deve ser sempre PR89 atual.
3. Integrar paired TLS factory com UI de transferência/listener one-shot, exigindo peer confirmado, fingerprint verificado e consentimento explícito.
4. Fechar sender→receiver E2E e SAF source staging; depois ligar o fluxo no browser PhoneBox interno e validar no emulador API23 e API35.



## CHECKPOINT DE EXECUÇÃO — 06/12/2026 — PhoneBox mTLS/SAF/transfer UI e DeX

### Gates verdes auditados nesta etapa
- PR92 DeX taskbar: run `47601202753`, SHA de código validado `66efcfb3de576458af9902849f04e602bd0d76c3`; 237 unit +106 instrumented =343/343; APK 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`. Teste de clique secundário/context menu passou.
- PR89 PhoneBox AndroidKeyStore mTLS: run `47654921940`, head `8f61926d6c9f089625a46fafa5c3a83e17a4a7cd`; 302 unit +112 instrumented=414/414; APK 17.863.253 bytes; SHA-256 `513c1376e2471cd769005fff63ab494f62d877507eaf0ade6a9e95f97d4d6899`. Root cause validado: AndroidKeyStore EC precisa autorizar `DIGEST_NONE` e `SHA256` para o caminho TLS; alias padrão v2, sem reescrever a chave v1 nem aceitar automaticamente fingerprint novo. Novo pareamento explícito é requerido para identidade rotacionada.
- PR117 PhoneBox Lite browser/receive: run `47653759417`; 334 unit +114 instrumented=448/448; APK 17.945.988 bytes; SHA-256 `1f557e9e7b1f6e1a` (hash completo registrado no corpo da PR).
- PR119 DeX owner-token/pointer/focus: run `47653422499`; 246 unit +110 instrumented=356/356; APK 17.830.481 bytes; SHA-256 `53ca3f7f` (hash completo registrado no corpo da PR).
- PR120 PhoneBox export progress/cancel: run `47654367506`; 329 unit +117 instrumented=446/446; APK 17.945.994 bytes; SHA-256 `45ee7d4f` (hash completo registrado no corpo da PR).
- PR124 API23 Android 6 compatibility: run `47657031168`; 302 unit +6 instrumented=308/308; zero failures/errors/skipped. Workflow de compatibilidade não produz APK; homologação física Moto G7/G9 Play continua pendente.
- PR132 sender→mTLS receiver→SAF promotion→receipt: run `47658482239`; 427/427, zero failures/errors/skipped; APK 17.879.635 bytes; SHA-256 `08480dc7a83d94f779a1558b91728930786b2b99e77524d344d9a4d9c12097a5`.
- PR135 SAF send coordinator: run `47660788581`, head `76403550b70f11c24993322193bc4ae0c0f42fe0`; 434/434, zero failures/errors/skipped; APK 17.879.625 bytes; SHA-256 `fc5d230942d4bf023e72c5a6d8b0c634406f6392ebbe2a46b18314a979ec14b4`.
- PR137 trace-only: run `47660506006`; 414/414; APK 17.863.258 bytes; SHA-256 `db080cd3510051ae6015e977d576aae05841e14267b7b060c46c0a965412ead3`. Diagnóstico redundante após PR89 verde; manter draft e não promover para produção sem regressão futura.

### Correções e integrações em validação
- PR134 PBOX-6P base foi completada com `PhoneBoxPeerIdentityBundleCodec.kt`, `PhoneBoxPeerIdentityStore.kt`, seus testes, `PhoneBoxInternalStorageCatalog.kt` e quatro testes do catálogo. Head PR134 `732b728adfa040eaaef6e35736a2446217b7a988`.
- PR136 full internal transfer: run anterior `47661009498` falhou na compilação AndroidTest por falta do catálogo interno no merge base. O catálogo e os testes foram restaurados no PR134; PR136 head `a10fe42e9d0d46878675e9b2d1887796290a79c6` acrescenta assertion de que arquivos `.partial` nunca aparecem no browser. Run atualizado `47662747466` IN_PROGRESS; aguardar compile, AndroidTest, XML e APK.
- PR138 PBOX-6R transfer UI integrada: branch `feature/android-phonebox-pboxr-transfer-ui-integrated`, head `3ecc891253b9833882b152282b2622f55d861bf7`, draft PR138. Integra pairing PBOX1, envio SAF→cache→mTLS, listener one-shot em IPv4 privado, recebimento no diretório app-private PhoneBox Lite, hash/promoção e receipt positivo. Testes novos: sem peer confirmado os botões ficam desabilitados; abrir diálogo de recebimento não inicia listener até confirmação explícita. Run inicial `47662561453` falhou por import explícito interno de `Modifier.weight`; removido no commit acima. Run atualizado `47662855014` IN_PROGRESS; aguardar gates integrais.
- PR135 antigo call site de servidor atualizado para a assinatura com fingerprint + DER; o novo gate está verde.

### Segurança/limites preservados
- Android-only; minSdk 23; não alterar `main`, não mesclar automaticamente, não alterar Windows/PC.
- mTLS TLS 1.2/1.3, pin SHA-256, AndroidKeyStore, identidade cliente/servidor, consentimento explícito e fail-closed permanecem obrigatórios.
- Transfer UI usa apenas IPv4 privado literal e peer previamente pareado; listener de uso único, timeout 60s, sem DNS/public IP/cleartext/trust-all/downgrade.
- Envio lê SAF, cria cópia temporária privada limitada pelo espaço de cache com reserva de 64 MiB, nunca move/apaga original; receptor grava em `filesDir/phonebox`, limita a 512 MiB e mantém reserva de espaço, valida tamanho/SHA-256, promove e só então envia receipt positivo.
- CI de emulador não substitui QA físico Wi-Fi/Ethernet, OEM AndroidKeyStore, SAF provider, HDMI/USB-C, áudio, teclado/mouse e dispositivos alvo.

### Métrica oficial
- Global permanece **62,25%**. Nenhum percentual adicional foi creditado por PRs, branches, commits, CI ou APKs sem peso funcional pré-registrado no ledger e gates de aceitação correspondentes. Diferença para meta solicitada de 90%: **27,75 p.p.**
- Não arredondar nem converter testes/documentação em percentual. Mapear entregas ao roadmap ponderado somente após aceite e gates completos.

### Próximas ações
1. Acompanhar run `47662747466` (PR136) e auditar XML/APK se verde; se falhar, corrigir a causa sem retirar asserções.
2. Acompanhar run `47662855014` (PR138); corrigir compile/instrumentation com mudanças pequenas e revalidar até APK + XML + SHA.
3. Auditar o fluxo real em dois dispositivos na mesma rede privada, incluindo recepção, receipt, cancelamento, arquivo grande, espaço insuficiente, peer não pareado e fingerprint errado.
4. Atualizar os registros GitHub após cada gate, mantendo branches/PRs draft e sem merge automático.
