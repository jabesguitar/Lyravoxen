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


## Retomada PR50 / gates #592–#595 — 05/12/2026

### Estado comprovado dos gates
- #592 / run 47570994340 / PR45 SHA a62035ad86269d64b41c1633510b245bd862865e: job SUCCESS; 216 unitários + 102 instrumentados = 318/318, zero falhas/erros/ignorados; APK artifact 15954373611, ZIP 17.110.458 bytes, digest do artifact ZIP 9d1699c54cda32e5b63543f438b9dedb20fd7ca2179429deeab03b317ae37bd2.
- #593 / run 47571028034 / PR48 SHA 7d09026336730e555cbcc74586ce7c01e8e66ff0: job SUCCESS; 230 unitários + 113 instrumentados = 343/343, zero falhas/erros/ignorados; APK artifact 15953583225, ZIP 17.123.374 bytes, digest do artifact ZIP 3a02e8142d891b9fe271e466da574b1653a1f386cc36194cf673f3048eaa9372.
- #594 / run 47571115865 / PR49 SHA a04be95a53628ea88da14d610282f3ba196ded3e: job SUCCESS; XML unitário 216 e instrumentado 102 = 318/318, zero falhas/erros/ignorados; APK artifact 15953668732, ZIP 17.087.339 bytes, digest ZIP a007a1764da034c436adb36ef6d1e28691770c51faace8db12f7d82e34dcb7bf.
- #595 / run 47571288328 / PR50 SHA d320a8f46eeb18738258c87b9db35a5702ad301d: compilação principal e unitários SUCCESS; unitário XML 219/219; instrumentação 101/102 (uma falha); APK skipped. Failure: DesktopWindowingCapabilityReaderInstrumentedTest.readerReportsPublicActivityStateAndStableDisplayId — ActivityScenario.onActivity attempted access after Activity destroyed. Relatórios artifact 15954562630, digest ZIP c92e2764cd61eaaf725e85666c3698c48a596cd1026a3466f8a89745b82e7a92.
- PR50 correção enviada em 86a47549526311d18b9ecffbe4d298224f66cc65: captura um DesktopWindowingCapabilitySnapshot imutável no callback enquanto Activity vive; após fechamento valida objeto capturado, com assertNotNull e as três assertions originais. Nenhuma assertion removida. Novo CI deste SHA pendente.

### PhoneBox security gate
- Manifest lido na branch PR46/PR48: android:name=.LyravoxenApplication; android:usesCleartextTraffic=true, uma ocorrência. O transporte PBOX-6C continua bloqueado até auditoria dos endpoints HTTP/HTTPS legados, política de Network Security Config e migração verificada; não adicionar listener/socket enquanto isso estiver presente.
- PR46 é arquitetura/threat model apenas. PR48 é política pura; não prova autenticação de peer nem rede executável.
- PhoneBox deve continuar opt-in, zero listener por padrão, mTLS com confirmação de fingerprint dos dois lados, AES-256-GCM/HKDF-SHA256 no envelope, staging privado, hash, fsync, promoção atômica; apenas cópias gerenciadas verificadas, sem tocar originais.

### Próximos passos ordenados
1. Aguardar gate do novo SHA PR50, inspecionar 100% XMLs e APK/hash se integral verde.
2. Continuar DEX-INPUT-1C-B integração IME no teclado do telefone -> campos app-owned com foco real, composição, cancelamento e limite; sem injetar em apps externos.
3. Abrir lote DEX-SHELL-3B para taskbar interna real (janela de workspace dentro do app, não prometer window manager OS): seção ativa, foco por teclado/mouse, acessibilidade, atalho de alternância e estado adaptável; instrumentar fluxo.
4. Abrir DEX-MULTI-4A para lifecycle/reconnect em display secundário: display add/remove/change, Activity/API23 Presentation fallback, idempotência, migração para display elegível e teardown total; validar virtual display e limites físicos.
5. PBOX-6C: auditoria de endpoints e cleartext primeiro; depois mTLS/cert pin/fingerprint e transporte opt-in em lotes isolados. Não fazer HTTP fallback.
6. DEX-AUDIO-1A tem gate #602 verde segundo histórico ampliado na sequência; route selection e reconexão continuam pendentes de hardware físico.
7. Percentual global Android 62,25% continua o último oficialmente aceito; DeX continua não classificado até aprovação formal da matriz ponderada. Não transformar número de PRs/testes em percentual. Meta 90% preparada não equivale a 90% funcional.


## Execução parcial DEX-SHELL-3B-A — código e testes adicionados

Branch `feature/android-dex-shell3b-taskbar-focus`, PR #61 (draft; sem merge).
- `DesktopShellPolicy.kt`: adicionado `DesktopTaskbarState` e `DesktopTaskbarPolicy`, com seleção ativa allow-listed, foco, estado expandido/recolhido, menu contextual e restauração após recriação.
- Testes `DesktopShellPolicyTest.kt`: 9 casos adicionais para workspace inicial, rejeição de ID externo, seleção, foco/menu, colapso/expansão e restauração de seção removida/ausente.
- Commits: e1872620860f4d052fbcbcbeb0b0762a070bf53e (política); 3fd22a9ee74f62ca284406bd316f39b8b94503e (testes).
- PR #61 renomeada para DEX-SHELL-3B-A. A integração visual Compose, teclado/mouse e instrumentação ainda não foi feita. Não declarar taskbar concluída nem creditar percentual antes de CI integral e artefato.
- `minSdk=23` e `targetSdk=35` conferidos em `android/app/build.gradle.kts`. Sem alterações no Manifest.

## PBOX-6C-B — auditoria de endpoints em PR #62

Branch `feature/android-phonebox-pbox6b-endpoint-audit`, PR #62 draft/sem merge.
- CloudRequestsClient exige HTTPS e envia token por Authorization Bearer, sem token na query.
- RemoteControlClient legado aceita HTTP e HTTPS e envia PIN na query string `GET /api`; sem bloqueio explícito de redirecionamento.
- Manifest ainda declara `usesCleartextTraffic=true` global.
- Nenhum socket/listener criado. Não alterar Windows, não remover ainda cleartext global, não ativar transporte local até migração/testes compatíveis.
- PR #62 e documento `docs/PHONEBOX_PBOX6B_ENDPOINT_CLEARTEXT_AUDIT.md`; commit inicial 94a6959d18b7100a3944e7a2ef04118783490eb5, revisão de detalhe dccda4fb3c18ef4b28afce9f1dd032ede1ec86f5.


## Retomada de execução PR50/PR61/PR62 — 05/12/2026 (BRT)

### Gates PR45/48/49 com APK hash interno
- PR45 #592: unit 216 + instrumented 102 = 318, zero falhas/erros/skips. APK 17,814,096 bytes; SHA-256 f696b53cadd07c9e84a69be125bfc0351df7dfcde9a29da9e56ba6498966e441.
- PR48 #593: 230 +113 =343, zero falhas/erros/skips. APK 17,830,480 bytes; SHA-256 a107c88284893d9eb3377bba8cca4b7fc9eae949c5370364d8847139f3edb73c.
- PR49 #594: 216 +102 =318, zero falhas/erros/skips. APK 17,781,325 bytes; SHA-256 be93e6b098f21936aa48dd1d008ee177245d03977e0e9ae39b40a1771c52ff61.
- Esses digests foram calculados extraindo app-debug.apk de cada ZIP Actions. Não são os digests dos ZIPs.
- minSdk23 e targetSdk35 conferidos no android/app/build.gradle.kts.

### PR50 e runs corretivos
- PR50 ainda aberta e não mesclada.
- #595 / run47571288328 / SHA d320a8f... falhou com 1/102 instrumentados em ActivityScenario destruído. Nenhum APK foi produzido.
- Correção do teste enviada no commit 86a47549526311d18b9ecffbe4d298224f66cc65 preservando assertions e capturando snapshot durante lifecycle ativo.
- Run #612 / 47589321251: compilação success; instrumentação ainda em andamento na última leitura.
- Atualizações documentais posteriores dispararam run #616 / 47589375093: compilação success; instrumentação ainda em andamento.
- Ambos aguardam XML/artefatos/APK; não creditar como green.

### PR61 — DEX-SHELL-3B-A
- Branch feature/android-dex-shell3b-taskbar-focus; PR #61, open/draft/not merged.
- Contrato + policy real em DesktopShellPolicy.kt: DesktopTaskbarState e DesktopTaskbarPolicy para allow-list, seleção, foco, expand/collapse, menu contextual e restauração após recreação.
- 9 unit tests adicionados cobrindo estado inicial, rejeição de IDs não permitidos, seleção, foco/menu, recolhimento e restauração.
- Integração começou em ExternalDesktopController.kt: seleção de workspace de um seletor comum através dos pontos de navegação do rail, shortcuts da barra inferior, painel externo e menu Iniciar; sincronização de snapshot externo; semantics de acessibilidade contentDescription e selected; alvo min 48dp; Enter/Numpad Enter/Space e botão secundário existentes.
- Instrumented file DesktopTaskbarInstrumentedTest.kt adicionado com testes de semântica selected, clique e Enter; o teste não valida ainda navegação integrada no controller nem Tab focus traversal. A instrumentação Compose ainda precisa gate.
- Commits importantes: e187262... / 3fd22a... (policy e unit tests); fac1200... (integração inicial); 202c482... (seleção uniforme); 1eccec... (semantics/touch target); atualizações posteriores documentadas pelo HEAD atual.
- Ainda falta integração completa do focus state com callback onFocusChanged e context menu state centralizado; taskbar não concluída.

### PR62 — PBOX-6C-B endpoint audit
- Branch feature/android-phonebox-pbox6b-endpoint-audit; PR #62 aberta/draft/not merged.
- Requests service via CloudRequestsClient: HTTPS-only, bearer token em Authorization header, timeout 6/12s.
- RemoteControlClient legado ainda aceita HTTP e HTTPS, passa PIN pela query GET /api e não configura rejeição de redirect explícita.
- AndroidManifest tem usesCleartextTraffic=true global, uma ocorrência.
- Não abrir listener nem ativar transporte LAN; não alterar Windows; planejar versão de protocolo/segurança compatível antes de restringir cleartext.
- PR #62 doc commit inicial 94a6959... e atualização dccda4f...

### Métrica e próximos
- Global Android permanece último percentual aprovado 62,25%. DeX segue NÃO CLASSIFICADO até matriz de 100 pontos ser aprovada. Não atribuir % a documentação, número de PR ou testes.
- Meta do usuário é >=90% preparado até meia-noite BRT; isso não permite declarar 90% funcional sem métricas aprovadas.
- Próximo: verificar #612/#616, inspecionar logs/XML e APK; depois PR61 CI; integrar focus callback sem regressão; abrir lote Multi-display 4A após inspecionar ExternalDesktopController lifecycle; PhoneBox mantém gate seguro.
## DEX-SHELL-3B-A gate #634 — correção de assertion
- Run #634 / 47590002378 validou merge ref com HEAD PR61 anterior 37050e6b146fceb7edb41deebe059221ef9d6753. Kotlin compile SUCCESS; unit tests 225/226 com uma falha; instrumentação e APK skipped.
- Falha exata: DesktopShellPolicyTest.recreationDropsTransientFocusAndMenuAndRejectsRemovedWorkspace, expected Bíblia but was Ao vivo (line 82). XML artifact 15962347190; unit suite 226 tests total, 1 failure, zero errors/skips.
- Commit corretivo b0659a5dcc3ba24926dc5c82bc165e8e7d10b94f preserva assertion e determina fallback pela primeira workspace disponível na ordem oficial do registry.
- A consulta Actions listou #633, #634, ambos disparados antes do commit corretivo. Nenhum novo run apareceu até o checkpoint; esperar/forçar nova validação via push de correção na branch sem alterar workflow/main. PR61 continua draft, sem merge, sem APK aprovado.
- Gate #634 não deu crédito de conclusão para PR61. Não omitir nem converter falha em skip.
## Checkpoint incremental — 05/12/2026 BRT — PR61/62/63

### PR61 — DEX-SHELL-3B-A (draft; sem merge)
- HEAD corrigido mais recente: 4f1368195545d6373e7a0836fde80135568be85a.
- Correção da asserção: quando a seção anterior foi removida e as seções Ao vivo + Bíblia permanecem disponíveis, fallback oficial determinístico é Ao vivo (primeira entrada do registry). A assertion foi mantida e o teste atualizado para Ao vivo. Commit de teste 4f136819...
- DesktopTaskbarPolicy oferece active/focus/expanded/context-menu e restauração allow-listed; 9 testes base + 2 regressões para ordem e preservação da seção válida.
- ExternalDesktopController roteia navegação dos sete workspaces pelo reducer, sincroniza snapshot externo, expõe semantics selected/contentDescription e targets >=48dp; rail workspace passa foco e menu contextual para reducer. Apps permanece separado.
- DesktopTaskbarInstrumentedTest cobre selected semantics, click e Enter. Ainda não valida tab traversal real do rail completo, integração de host externa completa ou todos os caminhos de mouse.
- ExternalDisplaySessionPolicy + ExternalDesktopSessionStore integrado no HEAD PR61: estado único imutável sincronizado; transitions para pending/active, dismiss, frame lease, callbacks stale e close. Store tem testes antigos +2 novos para close repetido e stale close.
- CI #617–#634 são todos de commits intermediários e falharam. #634 falhou unitário por expected Bíblia/actual Ao vivo; correção do teste no commit 4f136819. Nenhum run observado ainda para o HEAD corrigido; PR61 não aprovada.

### PR62 — PBOX-6C-B (draft; sem merge)
- Auditoria confirma CloudRequests HTTPS + Bearer header, RemoteControlClient legado aceita HTTP e coloca PIN em GET query, Manifest mantém usesCleartextTraffic=true global.
- WebDesktopReceiver LAN existente: ServerSocket 8765, bind sem interface explícita, URL HTTP e token em query, timeout 4s e sem limites explícitos de concorrência/request/header. MainActivity.onDestroy chama stop, mas lifecycle/opt-in/interface ainda exigem auditoria.
- Nenhum listener novo criado; nenhum cliente/Manifest/Windows foi alterado. PBOX-6C ainda bloqueado até hardening/migração segura.

### PR63 — DEX-MULTI-4A (draft; sem merge)
- HEAD d5d5b0e10436f5be35cac31445bca83cc3cfa98c, branch feature/android-dex-multi4a-session-reconnect, base PR61 head a82592f... (base no momento da abertura).
- PR63 é incremental: reducer/store de sessão externa são herdados da base PR61; PR63 adiciona 7 testes de policy, 2 testes adicionais de store para handoff stale/close idempotente e contrato docs. Diff verificado.
- Runs #640 (47590876063), #641 (47590898784), #642 (47590922136) em andamento; #642 corresponde ao HEAD d5d5b0e e ainda estava na compilação na última consulta. Sem XML/APK ainda.
- Não dizer que multi-display está aprovado até #642 concluir unit, instrumentação secundária, APK e reports.

### Métrica
- Global Android continua último percentual aceito 62,25%. DeX permanece NÃO CLASSIFICADO porque matriz formal de 100 pontos ainda não foi aprovada. Meta 90% até meia-noite é preparação, não autorização para inventar conclusão funcional.
- minSdk 23; targetSdk 35. Não houve homologação física de HDMI/USB-C/DisplayLink/mouse/keyboard nessa rodada.

## Checkpoint de continuidade — ciclo de lotes 63–72 (05/12/2026 BRT)

### Correção do gate #642 e taskbar callback contract
- #642 / run 47590922136 / SHA d5d5b0e10436f5be35cac31445bca83cc3cfa98c: tentativa 2 falhou em compileDebugKotlin por chamadas DesktopRailItem com trailing lambda após parâmetros opcionais. Erros: No value passed for onClick / Too many arguments. Não foi falha do AGP.
- PR64 DEX-SHELL-3C: reordenou assinatura para onClick ser o último parâmetro, preservando trailing lambda. Commit de assinatura c7214bccfb094fca804a2a02a177bba7c4c4b840; teste adicional 97b7d19fe1b6635ba76508a5f67d90a9a1ff2aae; depois DesktopRailItem passou de private para internal para ser acessível pelos testes instrumentados (commit c9fc9817713d825e79dcaa83a605348184363340).
- PR65 DEX-SHELL-3D: teste de foco ganho via SemanticsActions.RequestFocus; HEAD 8f4b379977198faaa6f71d935c3f788d4ae08df8.
- PR68 DEX-SHELL-3E: teste de clique secundário/context menu; HEAD 34202da992e40eb6a138e521698113e46e15f6a5.
- PR70 DEX-SHELL-3F: teste de perda de foco via ClearFocus; HEAD 81cf52ec93e307bc57b8d642f72447ec6a8b3c7e.
- Runs #644/#645/#646 falharam em compileDebugAndroidTestKotlin porque DesktopRailItem era private. A correção internal está incluída nos HEADs seguintes, gates #651–#654. Não remover testes.

### Multi-display e reconexão
- PR63 DEX-MULTI-4A retargeted para base PR64. HEAD atualizado 1d9b44b9058e872f48869f9e0473d6f523d596b2 contém assertion corrigida de fallback Ao vivo, não Bíblia.
- PR66 DEX-MULTI-4B retargeted para base PR64; HEAD 57d7a66460d3611c8d17ec391aad04f446747f8e; assertion pending -> active.
- PR67 DEX-MULTI-4C retargeted para base PR64; HEAD 7db39d37414f21abaf0b0efe418e063abfd8a050; teste de reuso do display ID após remoção.
- PR71 DEX-MULTI-4D; HEAD 9c4911c3e5d605df53713d16a3b4b50b7ffff205; teste de migração de display e callback stale da tela anterior.
- PR72 DEX-MULTI-4E; HEAD a5861776325dbe63444b5666d6b84f9eae5b1336; guarda de IDs inválidos. Stack inclui a correção da assertion antiga e os lotes anteriores.
- #647/#648 falharam por carregar cópia antiga do teste que ainda esperava Bíblia; XML confirmou expected Bíblia / actual Ao vivo. Os branches PR63/66/67/71 foram corrigidos para Ao vivo. Não creditar aprovação.

### PhoneBox / receptor Web LAN
- PR69 PBOX-6C-C; HEAD 6e5ed2a34ac7c502ad0153a08a3ea12eb63e6d90. Receptor Web opt-in agora vincula somente IPv4 site-local, usa fragmento da URL + Authorization Bearer em /state, parser HTTP limitado (request line 2 KiB, 32 headers, total 8 KiB), pool 4 workers + fila 16 e aviso claro de HTTP sem criptografia.
- Não é mTLS e não é o transporte PhoneBox. Manifest usesCleartextTraffic, RemoteControlClient legado e Windows não foram alterados. Não abrir listener PhoneBox nem declarar transporte seguro concluído.

### Gates atuais por SHA
- #650 / 47592243001 / PR69 SHA 6e5ed2a: compile SUCCESS; instrumentação secondary-display IN_PROGRESS; sem APK/XML final.
- #651 / 47592293409 / PR64 SHA c9fc981: compile SUCCESS; instrumentação IN_PROGRESS.
- #652 / 47592298579 / PR65 SHA 8f4b379: compile SUCCESS; instrumentação IN_PROGRESS.
- #653 / 47592302322 / PR68 SHA 34202da: compile SUCCESS; instrumentação IN_PROGRESS.
- #654 / 47592336008 / PR70 SHA 81cf52e: compile SUCCESS; instrumentação IN_PROGRESS.
- #655 / 47592350420 / PR71 SHA bebfa9c: compile SUCCESS; instrumentação IN_PROGRESS.
- #656 / 47592430731 / PR64 HEAD documental 3a0f5e7: compile IN_PROGRESS na última consulta.
- #643–#648 são falhas históricas de versões intermediárias; não usar como gate dos HEADs corrigidos.
- Nenhum APK/Manifest/SHA novo foi validado para estes lotes ainda.

### Matriz DeX
- Criado docs/DEX_100_POINT_ACCEPTANCE_MATRIX_PROPOSAL.md em PR64 branch, pesos propostos totalizando 100, explicitamente DRAFT/NOT APPROVED. Nenhuma pontuação DeX deve ser calculada até aprovação do usuário.

### Métrica e limites
- Global Android: último percentual aceito 62,25%. Não aumentar por PRs, commits ou CI parcial.
- DeX: UNRATED até aprovação da matriz.
- minSdk 23, targetSdk 35. Sem homologação física de HDMI/USB-C/DisplayLink nesta rodada.
- Todas PRs 61–72 permanecem draft/abertas/não mescladas. PRs anteriores PR21–PR50 preservadas. Não alterar main/Windows.


## Correções instrumentadas adicionais — 05/12/2026 BRT

- #653 / run 47592302322 / PR68 falhou em compileDebugAndroidTestKotlin: `rightClick` não estava resolvido no helper Compose; #654 também mostrou `SemanticsActions.ClearFocus` inexistente. Nenhuma assertion foi removida.
- Correção aplicada nos ramos PR68, PR70 e PR73: clique secundário agora usa `click(button = MouseButton.Secondary)`; foco perdido é comprovado transferindo o foco para um segundo item e verificando callback false no primeiro.
- Commits corretivos: PR68 `e93890bb246480937be23be29ea31ec550e14094`; PR70 `159522761533eee19b075e292d20256e22b5ec90`; PR73 `9889f870cfc94b39c014fb9656e75b2c109ea281`.
- Novos runs após correção: #662 (PR68), #663 (PR70) em andamento; #661 (PR73) ainda valida SHA anterior. Não declarar instrumentação aprovada.
- #650 (PR69) compile SUCCESS e instrumentação IN_PROGRESS. #651/#652/#655 compile SUCCESS e instrumentação IN_PROGRESS. #657/#658/#659/#660 também em execução; sem APK/XML final na última consulta.
- PR72 HEAD atualizado `babe854e3b3067107846f14373ae319f5e5f41a7` com teste de dismiss manual e reconexão; nenhum run associado observado até agora.


## DEX-SHELL-3C / 3D full gates — 05/12/2026 BRT

- PR64 #669 / run_id 47593164624 / SHA 561b5aa41c7b80bf62236d581d7816d1e748d5f0: SUCCESS. Unit XML 237/237, connected instrumentation 105/105, combined 342/342, failures=0/errors=0/skipped=0. APK size 17,814,102 bytes; SHA-256 703e6b080efa34dc7a46510345d55f1d725a7deab290bb20a606235a81138fd1.
- PR65 #670 / run_id 47593168963 / SHA 1174a220ddc815f758d817bed4d1be8889587c92: SUCCESS. Unit XML 237/237, connected instrumentation 106/106, combined 343/343, failures=0/errors=0/skipped=0. APK size 17,814,103 bytes; SHA-256 18b08edbe6dc20b7e4413c286bf8a322df2b5c3172a88af49a52a0d17455f426.
- These gates validate the taskbar callback signature correction and trailing-lambda regression (PR64), plus focus-request callback instrumentation (PR65). They do not prove physical keyboard/mouse or HDMI compatibility.
- Older #651/#652 failures were from a static selected=false test fixture; assertions were retained and the fixture now uses mutableStateOf so the click action updates selected semantics. The corrected HEADs are #669/#670 and both are fully green.
- #671/#672 were intermediate failures due unsupported Compose mouse helper names; corrected branches now use MouseInjectionScope press/release with MouseButton.Secondary. New runs #676/#677 remain in progress.


## Full gates #675–#677 — Multi-display and taskbar pointer/focus

- PR75 DEX-MULTI-4G #675 / run_id 47593518044 / SHA 99bc8679317813437e542b70a1c576ca2b8411df: SUCCESS. Unit 245/245 + connected instrumentation 105/105 = 350/350; failures=0, errors=0, skipped=0. APK size 17,814,107 bytes; SHA-256 f5e51c439e1419c9448dfb93bd98f7449b3dbf3b77e655f57126891a9724976a.
- PR68 DEX-SHELL-3E #676 / run_id 47593622429 / SHA 77b8707d897ee05bd8fc82e08d932656646769e0: SUCCESS. Unit 237/237 + instrumentation 107/107 = 344/344; failures=0, errors=0, skipped=0. Secondary pointer press/release invokes context-menu callback. APK size 17,814,102 bytes; SHA-256 b397797c8dcf8b396994e0a568298f45c21ba1489f2892011d6ad21b7ba387a6.
- PR70 DEX-SHELL-3F #677 / run_id 47593625459 / SHA 598fbe2c3a5b039459697cb6c885ff442e3bffbd: SUCCESS. Unit 237/237 + instrumentation 108/108 = 345/345; failures=0, errors=0, skipped=0. Focus transfer emits focus-loss callback; primary and secondary pointer behavior remains distinct. APK size 17,814,100 bytes; SHA-256 56672718d46b8d7d738899a3c5db98eaafa9063abc1666e59fbd4b56fd504521.
- PR75's consolidated tests cover pending/active handoff, display ID reuse, migration, stale close, invalid IDs, dismissal and late-open callback rejection. These are emulator + unit results; physical HDMI/USB-C reconnection remains untested.

## Checkpoint de gates completos — PR64/69/77/78/79/80 — 06/12/2026 BRT

### Evidência extraída dos XMLs e APKs internos
- PR64 DEX-SHELL-3C, run #688 / 47594527722 / branch SHA `cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681`: unit 237/237 + instrumentação secundária 105/105 = 342/342; failures=0, errors=0, skipped=0. APK interno `app-debug.apk`: 17.814.103 bytes; SHA-256 `fe94ebbc29539696446b167988d1a3440d3f0e33cfa7b64a21bafa79962ad938`.
- PR69 PBOX-6C-C harden opt-in receiver, run #683 / 47594171812 / SHA `83c3ecc63782cb2531df74f3efc9ffdecfdb676b`: unit 230/230 + instrumentação 114/114 =344/344; zero failures/errors/skips. APK 17.830.486 bytes; SHA-256 `d50367bd1b6b42be5652403e8cea7fa14250d5ae1cd459b62abb5c0f34dbf698`.
- PR77 PBOX-6C-E staging integrity verifier, run #680 / 47594065201 / SHA `83f1ae1042c24d03bdc145b288ec063685751dfc`: unit 239/239 + instrumentação 114/114 =353/353; zero failures/errors/skips. APK 17.830.489 bytes; SHA-256 `1191fd6d1eafbeb60462ffa974ee3255149c143cf3855486fb5ad61701f0a144`.
- PR78 integration foundation, run #689 / 47594883886 / SHA `c78c3997f2506b10624bbe220ad6bf9408bf3f88`: unit 250/250 + instrumentação 106/106 =356/356; zero failures/errors/skips. APK 17.830.485 bytes; SHA-256 `d30a255a6ddc884cf190a6416dbd5e3d32a943ebfbb60187d126fcae588298d5`.
- PR79 PBOX-5C SAF staging export, run #691 / 47595139848 / SHA `d6ff4ec138debb2184bf21405a4bccc747e9bb7e`: unit 244/244 + instrumentação 114/114 =358/358; zero failures/errors/skips. APK 17.830.482 bytes; SHA-256 `ffbf20d41765f9a960be1c5064657868e779f4192c8f7fa223c1dd16ec05cc9e`.
- PR80 ANDROID-INTEGRATION-2, run #694 / 47595320541 / SHA `51b49bccd8bd7f45252e1365c9306c3da6954733`: unit 255/255 + instrumentação 106/106 =361/361; zero failures/errors/skips. APK 17.830.488 bytes; SHA-256 `f4452742193ca59173eda05b6802e74be360a022e20c0b742401db3dbb691f69`.
- Os hashes acima são do APK extraído do ZIP de artifact, não do ZIP. Os XMLs foram somados por categoria para evitar contar apenas a suíte top-level.

### Manifest/plataforma no HEAD PR80
- `minSdk=23`, `targetSdk=35`, `compileSdk=37`.
- Manifest ainda tem uma ocorrência de `android:usesCleartextTraffic="true"`. PR69 hardena o receptor LAN opt-in, mas isso NÃO autoriza remover o flag global enquanto `RemoteControlClient` e demais endpoints cleartext não forem migrados e testados. Não abrir listener adicional.
- PR80 altera apenas `PhoneBoxSafStagingExporter.kt` e seu teste. A integração herda fundamentos DeX/PhoneBox das branches-base; não tratar PR80 isoladamente como validação de todo o produto físico.

### Interpretação e limites
- Esses seis gates são verdes e incluem compilação, instrumentação secundária, geração e upload de APK e relatórios.
- Isso valida software em emulador/CI, não HDMI/USB-C/DisplayLink, compatibilidade OEM, mouse/teclado físicos ou mTLS em rede física.
- Global Android permanece 62,25% até aprovação explícita de nova matriz ponderada. Métrica DeX segue sem classificação formal; não atribuir 90% com base no número de PRs ou testes.
 
## Fila incremental — 07/12/2026

1. PBOX-6S / PR #139: aguardar CI #908 run 47851549518; compile/unit passaram, instrumentação secundária ainda pendente. Não repetir 481/481 de #906. Se #908 falhar, corrigir a falha específica.
2. PBOX-6T: branch feature/android-phonebox-pbox6t-transfer-recovery-verification, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a. Depois de #908 verde, abrir PR draft base PR #139; testar política de grants, races de metadata, output-open/write failures, protocol reject, symlink e SAF non-deletion.
3. PBOX-6U: branch feature/android-phonebox-pbox6u-send-cache-lifecycle, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1. Depois de PBOX-6T green, abrir PR draft empilhado; testar cleanup de cache privado em mTLS connection failure, cancellation, consent/pin rejection.
4. Docs/paridade: branch feature/android-continuity-pbox6s-20261207; concluir matriz Windows→DeX, registrar checkpoints/artefatos/tecnologias, atualizar RETOMADA/MEMORIA/BUILD_INDEX/QUEUE/METRIC/COMMAND. Não tocar main/Windows.
5. Métrica: 62,25% global, meta 75%, gap 12,75 p.p.; sem crédito antecipado; DeX sem classificação oficial.

 
## Continuidade adicional — PRs #139–#141 / CI #908–#910 — 07/12/2026

- PR #139 PBOX-6S, HEAD cf5a181c83debec0c24f675393f914c14d4f4966, CI #908 run 47851549518: compile/unit SUCCESS; instrumentação secondary-display em andamento na última consulta; APK pendente.
- PR #140 PBOX-6T, HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a, CI #909 run 47853146906: em execução.
- PR #141 PBOX-6U, HEAD 565c2535a04e58b8a8024de12a87183cc21615f1, CI #910 run 47853194870: queued na última consulta.
- O workflow android-build.yml usa concurrency group independente por ref e run ID, com cancel-in-progress=false; os três gates podem ser acompanhados em paralelo, sem cancelar o run anterior.
- Todos os PRs permanecem open/draft/not merged. A sequência é #139 → #140 → #141; documentação fica empilhada após PBOX-6U.
- Branch documental feature/android-continuity-pbox6s-20261207 foi atualizada com commit 52638dfd88d07bcf5b1026a7259a70afb222779c, incluindo roadmap, implementation log, functional test plan e matriz Windows→DeX.
- Progresso global funcional segue 62,25%, meta 75,00%, gap 12,75 p.p. Sem crédito antecipado; DeX sem percentual aprovado.

 
## Atualização após gates #908–#910 — 07/12/2026

- #908 / PR #139 PBOX-6S: SUCCESS. Auditoria dos XMLs: 359 unitários +125 instrumentados =484/484, zero failures/errors/skips. APK artifact 16075695198, 18.027.907 bytes, SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59; reports artifact 16075400760.
- #909 / PR #140 PBOX-6T: ainda IN_PROGRESS; compilação/unit success e instrumentação secondary-display em andamento na última consulta.
- #910 / PR #141 PBOX-6U: primeira tentativa falhou antes de compilar por resolução transitória do plugin com.android.application 9.1.1 no android/build.gradle.kts:1. Nenhum APK/teste foi gerado. Solicitado rerun apenas do job falho; attempt 2 está em andamento na etapa de compile.
- PBOX-6V preparado na branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation, HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508: teste instrumentado para confirmar que refresh inicial do painel limpa apenas PhoneBox .partial e preserva arquivos finais/hidden não relacionados. Ainda sem PR/CI próprio.
- PR #142 documentação permanece draft, sem merge. A branch documental será atualizada novamente com o resultado final dos CIs.
- Progresso funcional global permanece 62,25%, meta 75,00%, gap 12,75 p.p.; sem crédito por testes/builds/documentação isolados.

 
## Atualização de lotes e CIs — 07/12/2026 — PR #143

- PR #139 / PBOX-6S / CI #908 SUCCESS: 359 unit +125 instrumented =484/484. APK 18.027.907 bytes; SHA-256 35c45101c609ff875a5cea11dbff78c63811119cd96f9c2349aa42f322618a59.
- PR #140 / PBOX-6T / CI #909: compile/unit SUCCESS; instrumentação secondary-display IN_PROGRESS.
- PR #141 / PBOX-6U / CI #910 attempt 1: plugin resolution 9.1.1 failure before compile; only failed job retried. Attempt 2: compile stage SUCCESS; instrumentação secondary-display IN_PROGRESS.
- PR #143 / PBOX-6V: branch feature/android-phonebox-pbox6v-startup-cleanup-instrumentation, HEAD eed6ff3cb91b675d8c1b5f54adc7c025e0d9c508; CI #911 run 47854729249 QUEUED. Teste instrumentado do startup/refresh sweep: remove só .partial PhoneBox e preserva final/hidden não relacionados.
- PR #142 documentação segue draft, atualizada com este checkpoint. Todos os PRs #139–#143 permanecem draft/sem merge.
- Progresso global 62,25%; meta 75%; gap 12,75 p.p.; sem crédito antecipado.

 
## Resultado PBOX-6T — CI #909 — 07/12/2026

- PR #140 / PBOX-6T / run 47853146906: SUCCESS no HEAD ea97fe66f899cc0f5f0e5c5275b5463a50543a3a.
- Auditoria independente: 366 unitários em 62 XMLs +125 instrumentados em 39 suites =491/491 PASS, zero failures/errors/skips.
- APK artifact 16075089684; app-debug.apk 18.027.911 bytes; SHA-256 e6724dc2c3be25cede329cfee56d7315303e53f3154ae199cbfaff0651e8bba1. ZIP SHA-256 6004b0ee16966b34bbe60e95fd053270751ea576f0595cb828238d889abfc7f5.
- Reports artifact 16074244176; ZIP SHA-256 87ec27acc0ec1b03b3037a89f09065e7b556913f9dc994cb4c7b524349d470c9.
- PBOX-6U / PR #141 / CI #910 attempt 2: compile/unit success; instrumentação secondary-display em andamento.
- PBOX-6V / PR #143 / CI #911: compile/unit success; instrumentação secondary-display em andamento.
- PBOX-6S #908 também validado com 484/484; nenhum percentual funcional foi creditado sem peso oficial.

 
## PBOX-6U — CI #910 concluído — 07/12/2026

- PR #141 / PBOX-6U / run 47853194870 attempt 2: SUCCESS no HEAD 565c2535a04e58b8a8024de12a87183cc21615f1.
- Auditoria independente: 369 unitários em 63 XMLs +125 instrumentados em 39 suites =494/494 PASS, zero failures/errors/skips.
- APK artifact 16076260990; app-debug.apk 18.027.910 bytes; SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464.
- ZIP APK SHA-256 907c57a81be987a74d26fde66100526645cb96532f0896db6cbadef6e397f183.
- Reports artifact 16076600455; ZIP SHA-256 de34ba8572b752cca851906d2df52c8aff3393bfb0a4b2c16a98561c7d3073ff.
- CI #910 attempt 1 falhou por plugin 9.1.1 não resolvido antes do compile; attempt 2 repetiu apenas o job falho e passou.
- PBOX-6V / PR #143 / CI #912: compile Kotlin em andamento após correção de import assertFalse no commit 2a20848989044890ad9fc975fc4bf3928199e5a5. CI #911 anterior falhou somente por esse import ausente.
- Progresso global funcional segue 62,25%; meta 75%; gap 12,75 p.p.; sem crédito antecipado.

 
## Lote E — PBOX-6W / PR #144 — 07/12/2026

- Branch feature/android-phonebox-pbox6w-active-staging-leases, HEAD 6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5; PR #144 aberto/draft, base PBOX-6V.
- Adicionado PhoneBoxInternalStagingLeaseRegistry process-wide com lock compartilhado; create/register, rename/release, delete/release e cleanup/sweep são serializados para evitar que outro painel apague staging ativo.
- Catalog sweep ignora URI com lease ativo; após process death, registro em memória reinicia e o sweep pode remover resíduos abandonados. Teste novo verifica que outra instância de catalog não apaga staging ativo.
- CI #913 run 47857030547 está em setup do pacote Android Emulator; compile/unit/instrumentation pendentes.
- PR #143 / PBOX-6V / CI #912: compile/unit SUCCESS; instrumentação secondary-display em andamento após correção do import assertFalse (commit 2a20848989044890ad9fc975fc4bf3928199e5a5).
- #910 PBOX-6U SUCCESS 494/494, APK SHA-256 32e7c34736943d61dc7626c71b4d4cde7718120046e17621b3c68bacb3c9a464.
- Progresso global permanece 62,25%, meta 75%, gap 12,75 p.p.; sem crédito até gates e pesos oficiais.

 
## PBOX-6V validado e PBOX-6W em CI — 07/12/2026

- PR #143 / PBOX-6V / CI #912 SUCCESS no HEAD 2a20848989044890ad9fc975fc4bf3928199e5a5.
- Auditoria independente: 369 unitários em 63 XMLs +126 instrumentados em 39 suites =495/495 PASS, zero failures/errors/skips. O 126º teste é panelStartupCleansOnlyPhoneBoxPartialFilesAndPreservesFinalAndUnrelatedHiddenFiles.
- APK artifact 16077466350; app-debug.apk 18.027.909 bytes; SHA-256 9f7ee88b6c6e8750227d86cc9384a1f8a073708f310e86707fffb860076db783. ZIP SHA-256 ec795de6120604af7009f5e0a7399354d565225fffc3d2bd4b7e176ac445b9ec.
- Reports artifact 16076223040; ZIP SHA-256 a596974f54cc6ce7d53de864315eaea6771b822b94c478864e6d5b140a210ff5.
- PR #144 / PBOX-6W / CI #913: compile/unit SUCCESS; instrumentação secondary-display IN_PROGRESS.
- PBOX-6W implementa lease global e sincronizado para impedir que refresh de outro painel remova staging ativo; teste unitário de dois catálogos.
- Progresso global permanece 62,25%; meta 75%; gap 12,75 p.p.; sem crédito antes de pesos/gates oficiais.


---

## Fila atualizada — 08/12/2026

1. **SYNC-J23 — paridade Windows→Android**: portar `WordCue.SectionId`, `OccurrenceId`, `Layer`, validação de timeline e comparação LCS por identidade de ocorrência/camada, preservando fallback legado quando não houver identidade. Base: PR #144 HEAD `6eb02fb7ed3b546a1f0800ecbd3eab3221f895f5`; Windows fonte: commit `36ce1a22a0532e1944239c4afc31b1ba969c0edb`. Ainda não implementado.
2. **PhoneBox**: PRs #138–#144 permanecem draft/sem merge; PBOX-6W CI #913 concluída 622/622. Manter segurança, SAF não destrutivo, mTLS e lease de staging.
3. **DeX**: continuar lotes de entrada, hotplug, multi-display, shell e integração; manter DesktopWorkspace como arquitetura preferencial quando superar reutilização de layout WPF.
4. **Paridade Windows→DeX**: auditar commits de ambas as variantes Windows (Principal/Original e Equipe) e portar todo recurso/correção aplicável, incluindo MyA quando seu contrato for localizado.
5. **Pesquisa tecnológica**: comparar soluções open-source públicas, licenças, benchmarks, custo de RAM/CPU/bateria, API 23 e viabilidade sem root/Shizuku/serviços pagos.
6. **Métrica**: 62,25% funcional global; alvo 75%; gap 12,75 p.p.; DeX sem métrica oficial aprovada. Não atribuir pontos por CI/documentação isolados.

Ver `docs/ANDROID_CONTINUITY_CHECKPOINT_2026-12-08_PBOX-6W_SYNC-J23.md` para o checkpoint completo, evidências de CI/APK, regra permanente Windows→DeX e próxima sequência.


---

## Lotes de paridade IA Windows→Android — 08/12/2026

- **J23 / SYNC-J23 — PR #145 / CI #914**: portagem de WordCue, SectionId, OccurrenceId, Layer, validador, comparador LCS e indexador lexical para Kotlin. Run #914 está IN_PROGRESS; aguardar compile, unitários, instrumentação, APK e XML.
- **J21/J22 — próximo pacote**: portar BenchmarkCorpusManifest schema 2 para Android: três gravações e arquivos de letra distintos, consentimento/direitos, hashes SHA-256 de áudio/letra, caminhos SAF/app-private confinados, rejeição de symlink/traversal/duplicata. Não enviar corpus ao GitHub.
- **J19/J20 — runtime AI safety**: criar equivalente Android para lease/cancelamento, path guard, staging/atomic promotion, preservação de backup completo/incompleto e recuperação; respeitar sandbox Android e não copiar APIs Windows.
- **J22 — aceite local**: desenhar fluxo dentro da aba IA para seleção local de 3 gravações autorizadas, duas execuções por gravação, anotação humana independente/adjudicação e exportação local; nenhum áudio/letra protegidos no repositório.
- **J17/J18**: auditar histórico de backup/rollback e preservar componentes órfãos; não declarar equivalência até comparar todos os contratos.
- **MyA**: localizar recurso na origem Windows; literal não encontrado até agora, não inferir significado.
- Pesquisa de tecnologia: consultar docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.



## Atualização adicional — AI-02 / PR #146 / CI #915 (08/12/2026)

- PR #146: https://github.com/jabesguitar/Lyravoxen/pull/146
- Branch: feature/android-ai-corpus-integrity-j21; HEAD: f8e2338a89f1aa4c7941aa9373df58b337c12317; base: PR #145 / SYNC-J23.
- Run Android #915 / ID 48095756929: QUEUED na última consulta; não declarar build/teste até estado terminal.
- Implementados contrato BenchmarkCorpusManifest schema 2, validador local de exatamente três gravações pt-BR, consentimento/direitos, caminhos e documentos distintos, SHA-256 streaming de áudio, hash de letra, UTF-8 estrito e limite de 4 MiB para arquivo de letra.
- SafCorpusDocumentResolver percorre a árvore SAF segmento por segmento, sem concatenar caminhos arbitrários; a UI de seleção/permissão persistente ainda não foi implementada.
- Testes com fake resolver cobrem corpus válido, hash duplicado, caminho repetido/traversal, hash divergente, consentimento/direitos ausentes, áudio vazio, UTF-8 inválido e schema/idioma incorretos.
- CI #914 / run 48094839798 da PR #145 continua IN_PROGRESS na última consulta; os dois runs validam SHAs diferentes e não devem ser confundidos.
- Novo roadmap completo: docs/ANDROID_AI_ENGINE_PARITY_ROADMAP.md. Pesquisa: docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md.
- Próximos pacotes depois dos gates: AI-03 runtime/modelo seguro (J17-J20), AI-04/05 ASR + forced alignment local, AI-06 coordinator/cache/modos, AI-07 fingerprint, AI-08 integração produto e AI-09 aceite físico/acústico.



## Auditoria de encadeamento PhoneBox — 08/12/2026

Foi comparado o conteúdo real das branches PR #136 e PR #138. Os blobs são idênticos para:
- PhoneBoxTransferSendCoordinator.kt — `6c645b0d23d39226a29a5e2e31a183fed5ffc031`.
- PhoneBoxTransferSender.kt — `90d5381769180038ad35740820a7aae3f571e077`.
- PhoneBoxTransferSourceStager.kt — `f9972ac2a76bc8e678af4a995e2218443ec1bd8d`.
- PhoneBoxMutualTlsServer.kt — `7ec6c39c16d49c9e2c73d2db075b0259b553071e`.

Portanto, a transferência pareada PBOX-6P/N/M do PR #136 não foi perdida: os mesmos componentes estão presentes na cadeia de UI PBOX-6R PR #138 e, por encadeamento #138→#139→#140→#141→#143→#144, entram na validação #913. Também foi confirmado que PhoneBoxAndroidKeyStoreIdentity.kt em PR #89 e PR #138 possui o mesmo blob `a9a4d83b00b0d2174fae06e6efc0096422ab96b6`; o código contém PhoneBoxPinnedAliasKeyManager e seleção explícita do alias em chooseClientAlias/chooseServerAlias. O conector de PR #138 acrescenta a interface PhoneBoxPeerConnector e é diferente do conector antigo de PR #89.

Não abrir retrabalho do mTLS já validado. PR #136 e #89 permanecem draft/sem merge como branches históricas paralelas; a cadeia integrada mais recente é PR #144/#913. Não fazer merge nem fechar PRs sem autorização.



## Resultado terminal — SYNC-J23 / PR #145 / CI #914 — 08/12/2026

- Run #914 / ID `48094839798`: COMPLETED / SUCCESS; SHA `fe267a4cdce225dedf28fd2e61080be521e8a02f`.
- XMLs auditados diretamente do artifact `16185035298`: 64 XML unitários =379 testes; 1 XML instrumentado =126 testes; total 505/505, 0 failures, 0 errors, 0 skipped.
- APK artifact `16183114354`: ZIP 17.349.584 bytes; APK interno 18.060.679 bytes; SHA-256 APK `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`; SHA-256 ZIP `71946f52c61c24a2910e85c560c0f0c1791d9f67af4dc50df5c32332cfc79e8b`.
- Reports ZIP SHA-256 `ff6126cd146e7fa81c883ef25ea8403dde8acae0e3b31762fd0f4b4275bd52a0`.
- Este gate valida a fundação J23 e o APK, não a precisão de sincronização em áudio cantado nem a integração com engine real. Homologação acústica/física permanece pendente.

## Falha encontrada e correção rastreada — AI-02

- CI #916 / run `48096054810`, SHA `42f6a2e41a4724ee3e8dbcce5bdd5512c0567ab0`: FAILURE em 1 de 385 testes unitários. A compilação Kotlin passou; falhou `VocalAlignmentComparisonServiceTest.normalizesAccentedPortugueseAndRejectsMultipleWords` na asserção de token com separador de pontuação.
- Causa: normalização já preservava separadores como espaços para paridade com Windows, mas a validação ainda não rejeitava espaço gerado pela normalização.
- Correção enviada: exigir `token.contains(' ')` além de whitespace original; aplicada em PR #146 commit `769dbdc199489c1b448210261c673c4cdd587484` e repetida no ramo empilhado PR #147 commit `3381e6460bad1dd51f408434c7931068cb11ac46`.
- Runs #918 (PR #146, SHA #769dbd) e #919 (PR #147, SHA #3381e6) iniciados; aguardar resultados terminais. Não tratar #916 como aprovado nem esconder a falha.
- PR #145 permanece base validada; a correção de paridade de pontuação está no follow-up #146/#147. Não mesclar PR #145 isoladamente antes de resolver a pilha completa.

## Estado de pilha atual

- PR #145 SYNC-J23: CI #914 SUCCESS 505/505; APK auditado.
- PR #146 AI-02: branch `feature/android-ai-corpus-integrity-j21`, HEAD atualizado após correção #769dbd; run #918 em andamento.
- PR #147 AI-03: branch `feature/android-ai-runtime-safety-j19-j20`, HEAD #3381e6; run #919 em andamento.
- Runs antigos #915/#916/#917 validam SHAs anteriores; não usar como validação dos HEADs atuais.



## Status de execução — AI-01/02/03 (08/12/2026)

- AI-01 / SYNC-J23 PR #145: CI #914 SUCCESS, 379 unitários +126 instrumentados =505/505, APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Foundation validada; integração acústica ainda não.
- AI-02 / PR #146: latest HEAD 769dbdc199489c1b448210261c673c4cdd587484; run #918/48096935178 IN_PROGRESS. Run #916 anterior falhou em um teste de token com hífen; correção adicionou validação do espaço produzido pela normalização. Aguardar #918.
- AI-03 / PR #147: latest HEAD 3381e6460bad1dd51f408434c7931068cb11ac46; run #919/48096942789 IN_PROGRESS. Foundation de leases/path guard/promoção/rollback ainda não validada.
- Run #915 valida SHA antigo do PR #146 e não substitui #918; run #917 valida SHA antigo do PR #147 e não substitui #919.
- Progresso funcional oficial continua 62,25%; não atribuir pontos até integração e aceite ponderado.



## Diferenças entre as duas branches Windows — auditoria de paridade (08/12/2026)

- J17/J18: feature/ai-sync-original-left contém RuntimeModelPathGuard.cs e AsyncSemaphoreLease.cs; os mesmos arquivos não foram encontrados em feature/ai-sync-equipe-right. Android está portando a semântica segura de ambas: caminho canônico sem symlink/traversal e lease suspensivo/cancelável com liberação única. O registry Android é por processo; cross-process será necessário somente se o engine for movido a processo separado.
- J19/J20: AtomicRuntimePromotion.cs difere entre Original e Equipe. A versão Original protege melhor pares de backup/manifesto durante limpeza e recuperação; a versão Equipe tem caminho de limpeza distinto. Android adotará a regra conservadora: não sobrescrever backup existente, não excluir backup incompleto, quarentenar runtime inválido e restaurar somente backup validado. Ainda falta adicionar manifesto/pares de arquivos e política de retenção validada.
- J21/J22: BenchmarkCorpusManifest.cs possui blob idêntico nas duas branches Windows; Android AI-02 porta schema 2 para SAF e hashes em streaming.
- J23: WordCue e VocalAlignmentComparisonService diferem entre branches; a identidade section/occurrence/layer foi encontrada na Equipe, não na Original. Android porta a capacidade mais completa e mantém fallback legado.
- Builds Windows confirmados: Equipe #2998 / run 48089131301 SUCCESS (SHA 36ce1a22...); Principal #2996 / run 48087894135 SUCCESS (SHA dd241278...). Não alterar nenhuma das branches Windows. Manter a matriz por SHA, não assumir paridade automática entre os layouts.



## AI-05 — CTC Viterbi / WordCue — PR #148 — 08/12/2026

- PR #148: https://github.com/jabesguitar/Lyravoxen/pull/148
- Branch: feature/android-ctc-viterbi-ai05; latest HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; base PR #147 / runtime safety.
- Run #938 / ID `48100000959` valida SHA anterior `cdb095aab3da1fd87b96a0c53953e79013663d9b`; o HEAD atual após comentário/semântica de score requer run subsequente #939 (aguardar). Não declarar CI final ainda.
- CtcViterbiAligner recebe log-softmax por frame + sequência de tokens conhecida; implementa hold max(blank, token), STAR wildcard para gaps/ad-libs e backpointers bit-packed (1 bit/célula, teto 16 MiB). Não executa ASR nem reescreve letra.
- CtcWordCueBuilder agrupa tokens em WordCue e exige sectionId/occurrenceId/layer; confidence=1.0 porque a letra é fornecida; alignmentScore armazena log-likelihood bruto médio, não probabilidade, conforme contrato Windows.
- Nenhum modelo/peso foi incluído. Inferência ONNX, tokenizer/vocab, agrupamento por seção, gate acústico, NeedsReview e integração UI permanecem pendentes.
- Referência de algoritmo: LoggeL/turbo-lyrics (MIT), sem Python/Torch/NumPy no APK; o modelo PT-BR wav2vec2 tem licença Apache-2.0 separada e permanece opcional/experimental, pesado e treinado para fala.

## Estado consolidado dos gates atuais

- SYNC-J23 PR #145 / CI #914: SUCCESS, 505/505 (379 unitários +126 instrumentados), APK SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475.
- AI-02 PR #146: CI #918 SUCCESS em SHA anterior; PR atual inclui guard local-only e teste de provedor remoto; run #924 / SHA 83e290d7f5cb23ca1edb3a655caf74bfae7297fc IN_PROGRESS. Run #923 falhou porque o FakeResolver não implementava isLocalOnly; correção incluída no #924.
- AI-03 PR #147: CI #919 SUCCESS em SHA anterior; run #927 / SHA 424f3f931f76f7aef894958de43c3d8cdec33fd7 IN_PROGRESS para lease corrotina/cancelamento, API 23 e promoção/rollback. Runs #917 falhou antes da correção do normalizador; #920–#926 validam SHAs intermediários.
- AI-05 PR #148: runs #928–#938 validam SHAs intermediários; acompanhar #939 para HEAD atual.
- Não atribuir pontos de progresso funcional até gates terminais e integração. Percentual oficial continua 62,25%.



## Atualização de auditoria — CI #927 e pilha AI-05/06/07 — 08/12/2026

### AI-03 / PR #147 — gate integral aprovado no SHA atual da pilha
- CI #927 / run `48098731178`, SHA `424f3f931f76f7aef894958de43c3d8cdec33fd7`: SUCCESS.
- XMLs do artifact `16185711199`: 396 unitários +126 instrumentados =522/522; 0 failures, 0 errors, 0 skipped.
- APK artifact `16185927698`: `app-debug.apk` 18.077.062 bytes; SHA-256 `497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464`.
- ZIP APK SHA-256 `9caa0974e03849a9160f0ca017e41926426db37a83404bb7180be4820ad84558`; ZIP reports SHA-256 `8bd3aee2d414bb20c75e4531eb2eb34c667a5311c3e1dd452878a406e98ae6f8`.
- Este SHA valida leases corrotina/API23, app graph, path guard, promoção/rollback e estados de falha sem runtime anterior. Não valida ainda o HEAD posterior do PR #147? O HEAD #424f3 é o gate #927; commits posteriores só devem ser contados após novo run.

### AI-05 / PR #148 — CTC Viterbi
- Run #928 / `48099353300` SUCCESS em SHA inicial `54c3e27974055b7ad5531ebebe039ba165ad46a0` (alinhador base, antes do WordCueBuilder).
- Run #933 / `48099792799` SUCCESS em SHA `5d681ee64a923c70f90e884b0e70cb42e4d8c8c2` (confinamento monotônico do builder).
- Run #936 / `48099907626` SUCCESS em SHA `82dd1d735c2f49a1ef6ab216b4ae9b82457c3f97` (score CTC bruto separado da probabilidade).
- Run #937 falhou por indisponibilidade transitória de resolução do plugin Gradle 9.1.1; não é falha de teste do código. Runs #938/#939 ainda em andamento para o HEAD mais recente `effb69cde0b085ffb7f36c8274fc423801dbe2e1`. Aguardar #939 antes de declarar o PR integralmente validado.

### AI-06 / PR #149 — modo e status feed
- Run #940 / `48100577552`, SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compilação/unitários SUCCESS; instrumentação secundária em andamento. Ainda sem gate integral.

### AI-07 / PR #150 — single-flight
- Run #941 / `48101657616`, SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: setup de JDK/SDK concluído; instalação/validação do emulador em andamento. Aguardar XMLs e APK.

### Falhas intermediárias documentadas, não ocultadas
- AI-02 #923: falhou porque FakeResolver de teste não implementava a nova propriedade `isLocalOnly`; o teste/implementação foi corrigido antes do SHA mais recente #924.
- AI-05 #932: teste de timeline esperava rejeição de overlap abaixo da tolerância; a asserção foi corrigida para usar overlap acima da tolerância e o builder passou a rejeitar tokens fora de ordem.
- AI-05 #935: teste esperava probabilidade em `alignmentScore`; o contrato Windows define esse campo como score bruto. Implementado `meanPathLogProbability` e ajustado o teste para -0,2.
- AI-05 #937: falha de resolução do plugin Gradle, sem evidência de erro de código.
- Não usar runs intermediárias como validação do HEAD atual.

### Progresso
- Progresso funcional global Android permanece 62,25%; DeX permanece sem percentual oficial aprovado. Não creditar pontos por quantidade de PRs, commits ou CIs isoladas. Os pacotes AI-01/02/03/05/06/07 ainda precisam de integração funcional e peso oficial.



## Gates integrais concluídos — AI-02 e AI-05 — 08/12/2026

### AI-02 / PR #146 — CI #924 SUCCESS
- SHA `83e290d7f5cb23ca1edb3a655caf74bfae7297fc`; run `48098495249`.
- XMLs artifact `16185851716`: 386 unitários +126 instrumentados =512/512, 0 failures, 0 errors, 0 skipped.
- APK artifact `16185876669`: 18.060.682 bytes; SHA-256 `a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189`.
- ZIP APK SHA-256 `0540a8c3ecb32b5e06571bdd2be96daf386332797b739055c15f1a5054827dfa`; ZIP reports SHA-256 `c1ed1e335b3d36bc8e8ff06d19d818a430b9775be7410c2e94433eb84e140c7c`.
- Confirma schema 2, hash streaming, validação de manifesto e rejeição fail-closed de providers SAF não locais. Não é ainda UI SAF nem corpus PT-BR de produção.

### AI-05 / PR #148 — CI #939 SUCCESS
- SHA `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; run `48100024483`.
- XMLs artifact `16187515104`: 407 unitários +126 instrumentados =533/533, 0 failures, 0 errors, 0 skipped.
- APK artifact `16187620416`: 18.077.057 bytes; SHA-256 `2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d`.
- ZIP APK SHA-256 `9461e292a4a1209021615a6e581a2d0c00cbc7a2baf85ac9568d2549618bd159`; ZIP reports SHA-256 `b0bd769fd2888941d4723aa1a90d38b327ea659e1a9d7c11551e3554357c26c4`.
- Confirma CTC Viterbi bit-packed, STAR, score bruto log-likelihood e conversão de tokens para WordCue com section/occurrence/layer. Ainda não há ONNX inference, tokenizer/model weights, integração pipeline/UI ou validação acústica real.

### AI-06/AI-07 em validação
- PR #149 / CI #940 / SHA `6387993df2dbe2def28401fd75f5a7d963480361`: compile + unit SUCCESS; 126 instrumentados em execução.
- PR #150 / CI #941 / SHA `fbebef13479a7dd2343ca0c30971231daadf8746`: compile + unit SUCCESS; instrumentação secundária iniciada.
- Aguardar os dois gates terminais e auditar XML/APK/hash. Não atualizar percentuais por estes resultados isoladamente.



## AI-06 / PR #149 — CI #940 SUCCESS — 08/12/2026
- SHA 6387993df2dbe2def28401fd75f5a7d963480361; run 48100577552.
- XMLs artifact 16186339251: 413 unitários +126 instrumentados =539/539, 0 failures, 0 errors, 0 skipped.
- APK artifact 16184984878: 18.093.444 bytes; SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533.
- ZIP APK SHA-256 e59492aa7147e95cc2369834b2d0c8ef535ecd995e64cb2326d6d035856f6b01; ZIP reports SHA-256 fbd6db17ec93c84fdc79b531308b69e6966e730ca083c0e6f0d9b6afe1a1ce78.
- Modos Offline/Hybrid/Online, bloqueio de rede em Offline, SharedPreferences, StateFlow limitado a 200 e prioridade foram validados. Pipeline concreta ainda pendente.

## AI-07 / PR #150 — CI #941
- SHA fbebef13479a7dd2343ca0c30971231daadf8746; compile/unit SUCCESS; instrumentação em execução na última consulta. Aguardar XML/APK e não fazer push até o run terminar.
- Progresso global Android continua 62,25%; DeX sem percentual oficial. Não atribuir pontos por CI isolada.


# CHECKPOINT DE CONTINUIDADE — 08/12/2026 — AI-05 → AI-11

## Estado real do GitHub
- PR #145 SYNC-J23: HEAD `fe267a4cdce225dedf28fd2e61080be521e8a02f`; CI #914 SUCCESS, 505/505; APK 18.060.679 bytes; SHA-256 `d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475`.
- PR #146 AI-02: HEAD `83e290d7f5cb23ca1edb3a655caf74bfae7297fc`; CI #924 SUCCESS, 512/512; APK 18.060.682 bytes; SHA-256 `a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189`.
- PR #147 AI-03: HEAD `424f3f931f76f7aef894958de43c3d8cdec33fd7`; CI #927 SUCCESS, 522/522; APK 18.077.062 bytes; SHA-256 `497e865064c42fea544c59f3c9feb48545e4cdc0139e3378ba62cb3d57fc2464`.
- PR #148 AI-05: HEAD `effb69cde0b085ffb7f36c8274fc423801dbe2e1`; CI #939 SUCCESS, 533/533; APK 18.077.057 bytes; SHA-256 `2fa75d61898cce1a187f49f1a74e84af8d0bb28bb861e7cb963da6b100e2a49d`.
- PR #149 AI-06: HEAD `d68837e094dc03a3e2e3bdfeb245e4c81a580a08`; CI #942 SUCCESS, 413 unitários +126 instrumentados =539/539; zero falhas/erros/skips; APK 18.093.455 bytes; SHA-256 `f180e31652cf54ad27ec6887aa0e6e69790a73ee756361a3ea65ac633c4ebbe4`. Artifact reports `16185873217`; APK `16185998181`.
- PR #150 AI-07: HEAD atual `1103819ba75ce4dc910079bf93b19b1ed4648fb0`. CI #941 SUCCESS em SHA anterior `fbebef13479a7dd2343ca0c30971231daadf8746` com 423 unitários +126 instrumentados =549/549; APK 18.093.438 bytes; SHA-256 `8328ea3853746c10bacf8450ef543b0433e35f837431405a017b4983daab3d4b`. Run #944 em andamento no SHA intermediário `c6025819e5fa1dbdf55a1cca16ce71c3fbb5a951`; ainda falta CI do HEAD #1103819.
- PR #152 AI-08: HEAD `ab05cec754c9733a49985e99667d38c8c84f167c`; CI #945: compilação passou, instrumentação secondary-display em andamento.
- PR #153 AI-09: HEAD `b0652b1b992d71fe3d53379e10ca007d8ffe4ace`; CI #946: compilação em andamento.
- PR #154 AI-10: HEAD `312a3f320f53e48f314a9b1f5faba7b839206cc4`; CI #947 em andamento.
- PR #155 AI-11: HEAD `cb3c72eae774b8a89ffe8cd65e60b42320b6103d`; CI #948 em andamento.
- PR #151 é duplicata de AI-07, foi fechada sem merge. CI #943 falhou na branch duplicada; não faz parte da pilha oficial e não substitui PR #150.
- Todas as PRs acima permanecem draft/sem merge. Não mesclar nem fechar PRs de produção sem autorização.

## Novas entregas desta sessão
- AI-06: modo Offline/Hybrid/Online, persistência e status feed. Online desativa busca de letras na biblioteca local, mas mantém busca de perfis locais validados, como Windows.
- AI-07: single-flight por vídeo/modo/fingerprint/revisão, prioridade CurrentPlayback > Next > Request > Background, concorrência limitada, waiter handles e cancelamento.
- AI-08: cache privado AtomicFile, schema 2, TTL 30 dias, hash, modo, versão de engine, fingerprint, revisão, WordCue, metadados; só Ready/NeedsReview; force bypass.
- AI-09: integração com AndroidLibraryStore e PreparedNextSongStore; ID YouTube validado, falha fechada para IDs ambíguos; perfis exigem fingerprint + revisão exatos. Provedores online e perfil real ainda são contratos injetados.
- AI-10: seletor visual OFFLINE/HÍBRIDO/ONLINE e status feed na nova tela de letras. O painel salva preferência e observa status; ainda não inicia busca sozinho.
- AI-11: manifesto de modelo, licenças permitidas, SHA-256, HTTPS, tamanho, idioma PT, sample rate/frame step, API/RAM e política CPU/XNNPACK/NNAPI. Catálogo de pesos de produção permanece vazio até aprovação PT-BR canto/licença/benchmark.
- PR #151 fechada para evitar duas implementações duplicadas de AI-07; usar PR #150.

## Pesquisa técnica atualizada
- ONNX Runtime Android: pacote oficial Maven; CPU baseline, XNNPACK opcional e NNAPI opcional. NNAPI só API 27+; nunca assumir aceleração sem benchmark modelo/dispositivo.
- whisper.cpp: ASR separado de forced alignment. Modelos tiny 75 MiB/base 142 MiB; Q5_1 tiny ~31 MB/base ~57 MB. Modelos são opcionais e não devem ser empacotados no APK base. O exemplo C++ Android atual usa minSdk 26; preservar minSdk 23 e validar qualquer build NDK antes.
- CTC Viterbi implementado é algoritmo, não modelo acústico. Nenhum peso PT-BR singing está aprovado.
- Fontes, limites e licenças em `docs/ANDROID_OPEN_SOURCE_TECHNOLOGY_RESEARCH_2026-12-08.md`.

## Regra permanente Windows → DeX/Android — reforço obrigatório
1. Toda mudança/tecnologia/feature feita na versão Windows, independentemente de ter sido criada antes ou depois do início do DeX, deve ser auditada e portada para o produto Android/DeX.
2. Comparar as duas branches Windows `feature/ai-sync-original-left` e `feature/ai-sync-equipe-right`, registrar SHA e comportamento. Não modificar essas branches nesta trilha Android.
3. Portar funcionalidades, algoritmos, correções, automações, IA, comandos, metadados e integrações; preservar diferenças de UI somente quando justificadas pelo shell DeX.
4. Se reutilizar visual Windows, usar exclusivamente o layout novo: Principal com navegação à esquerda e Equipe com navegação à direita. Proibido recuperar layout legado.
5. O shell desktop DeX próprio pode permanecer quando oferecer melhor experiência em monitor externo; nesse caso, portar todas as funções sem forçar o layout Windows.
6. Para toda nova atualização Windows detectada em retomadas futuras, adicionar item na matriz `docs/WINDOWS_TO_DEX_PARITY_MATRIX.md`, com SHAs de origem, arquivos Android correspondentes, testes e pendências.
7. Pesquisar repositórios globais/engenharia reversa quando necessário; nunca incorporar código/pesos sem licença compatível e sem validar API 23, RAM, ABI, segurança e desempenho.

## Continuidade automática — comando canônico
Quando o usuário enviar somente a última compilação/ação do GitHub, não pedir uma nova mensagem de retomada. Identificar o run e o PR, buscar o HEAD real da branch, verificar se a compilação corresponde ao HEAD atual, ler artifacts, XMLs, APK e hashes; depois ler os documentos de continuidade, contextualizar e seguir do último estado validado. Se o run enviado for antigo, consultar a execução mais recente e explicar a diferença. Não reiniciar nem repetir lotes concluídos.
Executar o máximo de lotes coerentes e independentes que for seguro em cada conversa; continuar após o primeiro CI verde, sem aguardar confirmação intermediária para operações de leitura, auditoria, testes e commits Android permitidos. Não fazer merge, não alterar main, não tocar Windows/PC. Antes de encerrar, atualizar memória, fila, roadmap, métrica, índice de builds, matriz de paridade e comando canônico. Nesta sessão foi solicitado também um comando manual porque o usuário fará uma pausa.

## Progresso
- Android global oficial: permanece **62,25%**. Não houve reponderação aprovada; não somar commits, PRs, testes unitários ou documentação como pontos funcionais automaticamente.
- DeX: percentual oficial ainda não calculado/aprovado. Não transferir o percentual Android para DeX.
- Próxima meta: completar gates dos HEADs atuais #150/#152/#153/#154/#155; depois integrar pipeline real com providers licenciados, CTC ONNX e ASR opcional, validação acústica PT-BR e testes físicos DeX.


# CHECKPOINT ADICIONAL — 08/12/2026 — AI-05 → AI-14 / últimas CIs

## CIs auditadas por XML e APK
- AI-06 / PR #149 / run #942 / SHA `d68837e094dc03a3e2e3bdfeb245e4c81a580a08`: 539 testes, 413 unitários +126 instrumentados, 0 falhas/erros/skips. APK 18.093.455 bytes, SHA-256 `f180e31652cf54ad27ec6887aa0e6e69790a73ee756361a3ea65ac633c4ebbe4`. Reports SHA-256 `1a49a9b1f7cd110227f688f2b21b06c1d7bfb39450eac819ac45023d88bde68b`.
- AI-07 / PR #150 / run #944 / SHA intermediário `c6025819e5fa1dbdf55a1cca16ce71c3fbb5a951`: 549 testes, 423 unitários +126 instrumentados, 0 falhas/erros/skips. APK 18.093.445 bytes, SHA-256 `8a35dad7f8a1592649d5aa43b88241f3de3926b1cae3a5263c7e4e360521ccb6`. Reports SHA-256 `ade26ab9d875d000ec33df65d7fb0f67c207b35be38d5d2c8590077d2ff3b7b9`. O HEAD #150 posterior `1103819...` está incluído como base no CI #945 e teve ajuste documental final; #944 sozinho não valida esse HEAD exato.
- AI-08 / PR #152 / run #945 / SHA `ab05cec754c9733a49985e99667d38c8c84f167c`: 554 testes, 426 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.109.824 bytes, SHA-256 `3443ffc753d496016e14717004d8a7b3fbc5cf9fde1b59d60e97553519d40a23`. Reports SHA-256 `3ec67177fc5d41bad049d3bddf15d0a7dc6fdfc8bd0a2c140c04423427233f6b`.
- AI-10 / PR #154 / run #947 / SHA `312a3f320f53e48f314a9b1f5faba7b839206cc4`: 561 testes, 433 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.126.216 bytes, SHA-256 `d0b1c6f63a66c8d4e2909de04ce63cbc1fc58430f3ab6f86762d40dcde214522`. Reports SHA-256 `325f4f3b343473af23265788c43c96fbfd44ebaed0aa39033ec9294695d488a7`.
- AI-11 / PR #155 / run #949 / SHA `cf7e89bd2bde4c9749064968551459b125f21a21`: 567 testes, 439 unitários +128 instrumentados, 0 falhas/erros/skips. APK 18.142.601 bytes, SHA-256 `e3b9dc6f35e7947246f050f4ab953f7f0524d14ac96d1ba9d6ef3b25463162a9`. Reports SHA-256 `2ccf6cb5eb1efba3d24e88d0ee2564cd1677578945ade091dc13a0fafaaa43af`. HEAD atual #155 `19fe2e98...` moveu as constantes MIB/GIB/MAX para antes do primeiro uso; run #951 valida esse SHA e está em andamento.

## CIs pendentes / falhas rastreadas
- AI-05 / PR #148: HEAD atual `c4fe36d7184afd8c61bab6d184b6ee8a450e0731`; runs #961/#962 em andamento. #956/#957 falharam no teste de memória porque o fixture repetia o mesmo token 1.000 vezes em 1.000 frames, o que passou a ser corretamente impossível após a regra CTC de blank obrigatório entre rótulos iguais. O fixture foi corrigido para 1.000 classes/labels distintos; não remover a regra de blank.
- AI-09 / PR #153: HEAD atual `7d5208b254b160a95d1820106bea3e69385ae0a1`; runs #963/#964 em andamento. #946 compilou código principal mas falhou em teste UI PhoneBox por race; #952/#953 falharam na compilação AndroidTest por import Compose `assertExists` inexistente. O teste agora usa `fetchSemanticsNode()` e scrollIntoView antes de clicar; aguardar nova CI.
- AI-11 / PR #155: HEAD `19fe2e98a67939b857332fef4db2963e2d41555d`; #949 passou no SHA anterior com 567/567; #951 em andamento no HEAD atual.
- AI-12 / PR #156: HEAD `99942c6aa07140bd9ca60ceb557212b2c1ceabcb`; #960 compilou e está na instrumentação; #958 também em andamento no mesmo SHA. #955 é execução antiga SHA `7a2498...`.
- AI-13 / PR #157: HEAD `1ad49c7b5556a5e30e6c767d1bdcb05ed1c64c99`; #959 em andamento.
- AI-14 / PR #158: HEAD `5d4e4e1ce76a6e00bddf20d5d7b1cc8e8d67320f`; aguardando CI.
- AI-10 / PR #154: #947 aprovado e auditado acima.
- AI-11 #948 falhou por ordem de inicialização das constantes; correção está em HEAD 19fe e #949/#951 validam a correção.

## Lotes AI-12 a AI-14
- AI-12: instalador privado de modelo com streaming, limite de tamanho, SHA-256, manifesto, lease e promoção/rollback atômicos. Fonte de entrada é injetada (SAF ou futuro HTTPS); nenhuma rede é executada por esse instalador.
- AI-13: manifesto CTC exige fingerprint SHA-256 do vocabulário, classCount e blankId; tokenizer BPE/SentencePiece é injetado e nunca substituído por split ingênuo.
- AI-14: quality gate calibrável com média/pior score, taxa de tokens fracos e cobertura não-wildcard. Sem thresholds de dataset real não há aprovação; mesmo um gate aprovado exige revisão humana.
- Não há pesos de produção aprovados; catálogo continua vazio. ASR PT-BR e singing alignment permanecem separados.

## Próximas ações imediatas
1. Fechar #961/#962 do CTC, corrigir sem remover o blank obrigatório e validar o SHA atual.
2. Fechar #951/#958/#959/#963/#964; corrigir falhas com testes reproduzíveis.
3. Abrir CI para AI-14 quando a PR #158 estiver pronta; auditar XML e APK de cada gate final.
4. Portar a pipeline de áudio/encoder ONNX somente após modelo PT-BR e licença aprovados; calibrar qualidade com corpus de canto e vozes retidas.
5. Executar testes físicos: Moto G32, Redmi Note 13, Moto G9 Play, Moto G7 Play e Samsung 2018; HDMI/USB-C, troca de display, áudio, memória/temperatura e continuidade de reprodução.



---

## RETOMADA AUTOMATICA — CHECKPOINT ANDROID DeX / IA — 08/12/2026

### REGRA PERMANENTE DE RETOMADA
A partir desta atualização, em TODA retomada do projeto o usuário enviará SOMENTE a última compilação/execução do GitHub Actions (título, link, run ID ou trecho de resultado). Não exigir comando textual adicional, nome do repositório, branch, preferências ou repetição do histórico.

Ao receber a última compilação:
1. Identificar run ID/número, PR, branch, HEAD SHA, conclusão, workflow, artefatos e data.
2. Consultar GitHub diretamente; conferir o HEAD atual do PR/branch e distinguir o SHA realmente validado do HEAD atual. Um run antigo não valida alterações posteriores.
3. Ler RETOMADA_ATUAL.md, MEMORIA_CONTINUA.md, docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md, roadmap, build index, implementation log, feature parity, functional test plan, progress metric e execution queue. Atualizar o contexto a partir dos arquivos e do GitHub.
4. Retomar do ponto mais recente sem reiniciar, descartar implementação aprovada ou repetir gates já verdes no mesmo SHA.
5. Classificar falhas em código/teste, infraestrutura/runner, dependência e ambiente. Abrir logs/relatórios, corrigir a causa comprovada e preservar assertions; nunca declarar sucesso baseado em outro SHA.
6. Executar lotes em sequência e em paralelo quando forem independentes; não enviar commit para a mesma branch/head enquanto seu CI estiver validando. Nunca cancelar, sobrescrever ou invalidar CI em curso.
7. Atualizar os registros cronológicos e o estado compacto do projeto após checkpoints relevantes. Sempre mostrar progresso, itens validados, pendências e próxima ação.
Esta regra substitui comandos antigos que pediam um comando de retomada separado.

### ÚLTIMOS RUNS RECEBIDOS E CONFERIDOS DIRETAMENTE
| CI | Run ID | PR | Lote / branch | SHA validado | Resultado |
|---|---:|---:|---|---|---|
| #965 | 48107742687 | #158 | AI-14 / feature/android-ctc-quality-gate-ai14 | 5d4e4e1ce76a6e00bddf20d5d7b1cc8e8d67320f | SUCCESS |
| #964 | 48107478265 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #963 | 48107441041 | #153 | AI-09 / feature/android-ai-local-library-pipeline-ai09 | 7d5208b254b160a95d1820106bea3e69385ae0a1 | SUCCESS |
| #962 | 48107417461 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #961 | 48107038893 | #148 | AI-05 / feature/android-ctc-viterbi-ai05 | c4fe36d7184afd8c61bab6d184b6ee8a450e0731 | SUCCESS |
| #960 | 48106639783 | #156 | AI-12 / feature/android-ai-model-installer-ai12 | 99942c6aa07140bd9ca60ceb557212b2c1ceabcb | FAILURE |

Importante: AI-12 #955 (run 48105934182) foi SUCCESS, mas no SHA antigo 7a2498083f53292365b28353a415f596a5755bd0. Não valida o HEAD atual 99942c6...; #958 e #960 falharam no HEAD atual.

### SITUAÇÃO DOS LOTES
- AI-05 / PR #148: #961 e #962 SUCCESS no SHA c4fe36d.... A correção mantém a regra CTC de blank obrigatório entre rótulos repetidos; o fixture do teste de memória foi ajustado, sem remover a regra algorítmica.
- AI-09 / PR #153: #963 e #964 SUCCESS no SHA 7d5208b.... Código integra busca local por YouTube ID validado, comportamento Offline/Hybrid/Online, gate de fingerprint/revision e fallback de metadados da próxima música. Confirmar PR HEAD atual e auditar XML/APK/hash antes de aceite do lote completo.
- AI-14 / PR #158: #965 SUCCESS no SHA 5d4e4e1.... Quality gate CTC calibrável; mede log-probability média/pior, razão de tokens fracos e cobertura não-wildcard; rejeita spans malformados, sobrepostos ou fora dos limites. Resultado positivo significa ACCEPTED_FOR_HUMAN_REVIEW, não aprovação automática, gravação automática de timestamps ou dispensa da revisão humana. Sem thresholds ligados a corpus real, o gate não pode aceitar produção.
- AI-12 / PR #156: HEAD conhecido 99942c6...; #960 FAILURE e #958 FAILURE. Obter logs e corrigir causa real; #955 verde é SHA antigo.
- AI-13 / PR #157: estado registrado anteriormente como HEAD 1ad49c7... e #959 FAILURE. Verificar novo HEAD/run antes de mexer, e validar o contrato exato de vocabulário/tokenizer.
- AI-11 / PR #155: correção de inicialização de constantes no HEAD cf7e89b...; #951 SUCCESS no SHA 19fe2e... foi registrado no histórico. Consultar o HEAD mais recente e confirmar identidade do SHA validado.
- AI-10 / PR #154: #947 SUCCESS no SHA 312a3f3...; confirmar artifact/hash na auditoria do PR se necessário.
- AI-08 / PR #152: #945 SUCCESS no SHA ab05cec...; cache atômico local, chaveado por vídeo/modo/fingerprint/revisão/engine.
- AI-07 / PR #150/#151: #944 e #941 SUCCESS em SHAs anteriores; validar HEAD atual e política Online antes de aceitar.
- AI-06 / PR #149: #940 SUCCESS, 539/539 (413 unitários +126 instrumentados); APK 18.093.444 bytes, SHA-256 da00023e0eed322f6a0ff0ef7b5fc52066d8dafffb91069ddd3c61e11e893533.
- AI-02 / PR #146: #924 SUCCESS, 512/512 (386 unitários +126 instrumentados); APK 18.060.682 bytes, SHA-256 a53e2e26340ce65346d755090db2c27ef46cd987e4e23225f4a2d21a5cde3189.
- AI-01 / SYNC-J23 PR #145: #914 SUCCESS, 505/505 (379 unitários +126 instrumentados); APK 18.060.679 bytes, SHA-256 d50329fb079e6e3a9c7f2220a577ff8e9f5b6fe3636ad8f1bcbfd011b69f0475. Comparação diagnóstica de ocorrências/camadas; não comprova precisão de sincronização acústica.
- AI-03 / PR #147: consultar status terminal do HEAD atual; não aceitar run de SHA antigo como validação do atual.

### PROGRESSO — NÃO INVENTAR
- Último percentual global funcional oficial encontrado nos registros: 62,25%, com meta anterior de checkpoint em 75,00%. Este é o último valor histórico oficialmente documentado, não um recálculo atualizado depois dos lotes AI-01–AI-14.
- Os cinco CIs verdes desta mensagem validam código/testes nos SHAs indicados, mas não provam sozinhos engine acústica integrada, modelo/pesos PT-BR aprovados, precisão em canto real, validação física ou experiência DeX completa.
- DeX continua sem percentual oficial auditável enquanto a matriz de 100 pontos não tiver pesos/aceite definidos. Não atribuir 90%, 95% ou progresso com base em contagem de PRs, commits ou workflows.
- Na próxima retomada, recalcular pelos pesos/checklists aprovados com evidência. Requisito sem peso ou critério auditável deve ficar marcado como não pontuado até sua formalização.
- Meta de trabalho definida pelo usuário: lotes contínuos, preferencialmente 2+ independentes por ciclo, buscando +5,00 p.p. por conversa (ideal +7–10 p.p.) quando houver entrega funcional mensurável. Isso é meta, não crédito garantido.

### PRÓXIMAS AÇÕES
1. AI-12: abrir logs de #960 (e #958), encontrar a causa, corrigir em branch adequada e executar gate completo no novo HEAD: compile, unit, AndroidTest, XML, APK e SHA-256.
2. AI-13: consultar status atual/erro de #959 e HEAD; corrigir apenas a causa observada e validar novo SHA.
3. AI-09: registrar #963/#964 verdes, inspecionar PR #153 e confirmar a integração das dependências; não repetir CIs verdes.
4. AI-14: registrar #965 verde e manter a exigência de calibração real + revisão humana.
5. Reconciliar a pilha AI-07→AI-14 para integração final de produto; manter ASR/transcrição, CTC forced alignment e revisão humana como etapas distintas. Ainda não há pesos de produção aprovados.
6. Em seguida: avaliação acústica com cantores/vozes não vistas, modelo/tokenizer com licença e SHA aprovados, instalação em aparelhos reais e regressão DeX/HDMI/USB-C/áudio/display/temperatura.
7. Continuar a linha PhoneBox/PBOX já validada sem retrabalho: preservar originais SAF, integridade, consentimento, AndroidKeyStore, mTLS e limpeza segura de staging.

### REGRAS DE CONTINUIDADE E ESCOPO
- Projeto: Lyravoxen Android / DeX. Não misturar ArteMica, quizzes ou outros projetos.
- GitHub é fonte da verdade. Manter PRs em draft e sem merge salvo autorização expressa. Não alterar main.
- Esta linha é Android-only: não modificar Windows/PC. Consultar o Windows como referência de paridade quando necessário, sem alterar suas branches.
- Preservar o shell Android DeX/DesktopWorkspace novo; não substituir pelo layout WPF/Windows antigo.
- minSdk 23; compatibilidade com aparelhos antigos e CPU; versão leve; sem root/Shizuku obrigatório, APIs pagas ou serviços pagos.
- Não descartar implementação validada nem repetir gate verde no mesmo SHA. Mudanças funcionais devem atualizar Ajuda/testes e documentos pertinentes.
- PhoneBox: nunca apagar arquivo SAF/original do usuário; manter mTLS AndroidKeyStore TLS 1.2/1.3, pin SHA-256, pares previamente confirmados e consentimento explícito.
- Não tratar likelihood CTC como probabilidade calibrada; revisão humana permanece obrigatória.
- Sugestões são propostas até confirmação expressa do usuário.

