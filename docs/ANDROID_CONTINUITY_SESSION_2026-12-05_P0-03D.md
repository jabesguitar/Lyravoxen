# Continuidade Lyravoxen Android — 05/12/2026 — P0-03D Lote A implementado

## Repositório e estado

Repo: https://github.com/jabesguitar/Lyravoxen
Branch de continuidade/documentação: `feature/android-foundation`.
Branch de implementação: `draft/android-p0-03d-offline-refresh`.
PR: https://github.com/jabesguitar/Lyravoxen/pull/20
Head do PR no último registro: `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`.
Base empilhada: `draft/android-p0-03-command-error-boundary` (PR #19).
PR #20 permanece draft e não pode ser mesclado automaticamente.

## Código entregue

- `OfflineLibraryRefreshService.kt`: serviço process-scoped, StateFlow de snapshot imutável, Mutex; trabalho real no processScope do Application graph e Dispatchers.IO. Cancelar o waiter UI não cancela o trabalho de processo.
- `LyravoxenAppGraph.kt`: propriedade lazy singleton do serviço, reutilizando a mesma instância OfflineRequestStore e processScope.
- `OfflineRequestStore.kt`: `refreshStrict()` executa purgeExpired + allStrict sob o mesmo lock, mantendo commit/readback antes da remoção de bytes.
- `MainActivity.kt`: observa snapshots; readiness só é liberada após refresh estrito bem-sucedido; handler aguarda resultado; falha propaga e não pode ser ACKada como sucesso.
- Testes: `LyravoxenAppGraphInstrumentedTest` (snapshot, concorrência e Activity recreation); `OfflineRequestStoreInstrumentedTest` (fresh install); novo `OfflineLibraryRefreshServiceInstrumentedTest` (cancelamento do waiter e catálogo corrompido preservando snapshot anterior).

## CI

- Run #47549593424: SHA `a846e9cd75d347ef15e4b01534b38c6240f694a6`, run anterior ao teste extra, status IN_PROGRESS no último polling.
- Run #47549603262: SHA atual `ee9c0136351a5e1313af8019d528c2bbef1c4ba2`, status IN_PROGRESS no último polling, compilação em execução.
- Os dois runs devem ser preservados. Não cancelar.
- PR tem 7 arquivos alterados, 252 adições, 27 remoções. Tree tem 9 XMLs; nenhum XML foi modificado.
- Ainda sem resultado integral, APK e SHA-256 deste head. Não declarar sucesso nem crédito.

## Próxima preparação

Lote B Save/Import Offline process-scoped tem plano test-first em:
`docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`.
É somente preparação; aguardar o fechamento técnico do Lote A e autorização explícita antes de código. A auditoria cobriu URL direta, streaming, MIME, tamanho, TTL, SHA-256, persistência SAF URI/grant, Activity recreation, idempotência e recuperação.

## Métrica

Global oficial 62,25%. Crédito funcional já aceito nesta conversa +2,50 p.p.; faltam +2,50 p.p. para a meta +5,00. P0-03D é hardening, sem pontos funcionais pré-registrados. Não creditar até CI completa e aceitação. P1-03/P1-04/P1-05/P2-06/P2-05A já aceitos/creditados; não repetir.

## Comando integral para a próxima conversa

```text
CONTINUE LYRAVOXEN ANDROID A PARTIR DO ESTADO EXATO DO GITHUB. NÃO RECOMECE.

REPO: https://github.com/jabesguitar/Lyravoxen
PR #20: https://github.com/jabesguitar/Lyravoxen/pull/20
IMPLEMENTATION BRANCH: draft/android-p0-03d-offline-refresh
EXPECTED HEAD AT HANDOFF: ee9c0136351a5e1313af8019d528c2bbef1c4ba2
DOCS BRANCH: feature/android-foundation
BASE STACK: draft/android-p0-03-command-error-boundary / PR #19

PRIMEIRO:
1. Confira o HEAD real da branch PR20 e metadados do PR.
2. Consulte Actions runs #47549593424 e #47549603262. O segundo SHA ee9c013 é o head atual. Não cancelar nem ignorar.
3. Se CI estiver ativa, continue trabalho independente; não sobrescreva o SHA em validação.
4. Leia docs/ANDROID_EXECUTION_QUEUE.md, docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03D.md, docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md, docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md, docs/ANDROID_CONVERSATION_PROGRESS_METRIC.md, docs/ANDROID_COMPLETION_ROADMAP.md, docs/ANDROID_CONTINUITY_REQUIREMENTS_TECHNOLOGY_LEDGER.md, docs/ANDROID_BUILD_INDEX.md, RETOMADA_ATUAL.md e MEMORIA_CONTINUA.md.

P0-03D LOTE A:
Código já aplicado em PR20. Auditar e corrigir qualquer falha real. Não declarar pronto até:
- build Kotlin/Compose;
- toda instrumentação completa, zero failures/errors/skipped;
- baseline + novos testes preservados;
- APK baixado do mesmo SHA;
- tamanho, SHA-256, ABIs;
- XMLs conferidos;
- falha do refresh não ACKada;
- processo não reter Activity e refresh continuar se waiter cancelado.
Runs a preservar: #47549593424 (SHA a846e9c anterior) e #47549603262 (SHA ee9c013 atual).

Após CI verde, revisar PR20 e registrar resultado. Não mergear automaticamente.

PRÓXIMA FRENTE: Lote B Save/Import Offline process-scoped. O desenho de testes está em docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md. Auditar grants SAF/URI e operações Store. Só implementar após concluir Lote A e obter autorização explícita para Lote B.

REGRAS:
- Não parar a conversa porque CI está ativa.
- Preparar próximo lote em branch independente quando apropriado.
- Não cancelar runs.
- Não alterar main/Windows.
- Não apagar assertions.
- Não criar segundo OfflineRequestStore ou MediaSession.
- Sem APIs pagas, root ou Shizuku.
- Kotlin/Compose/Material3/JDK17/minSdk23.
- Não atribuir pontos a hardening.
- Preservar todos os projetos e decisões anteriores.
- Atualizar registros GitHub e gerar novo comando de retomada ao final.
```



## Atualização do head — 05/12/2026

Head atual PR #20: `cd2fa7fe8ca96f3041fa54495a3217236473ece2`. Run novo #47549874988 em andamento para este SHA. Preservar também #47549547728 (eb11e75), #47549593424 (a846e9c) e #47549603262 (ee9c013), sem cancelar. Correção adicional: handler RefreshOfflineLibrary converte falha recuperável em Job cancelado com causa, permitindo ao coordinator verificar `isCancelled` e liberar retry sem exceção launch não tratada. O comando integral abaixo deve considerar cd2fa7f como head esperado.

Comando curto corrigido: `CONTINUE LYRAVOXEN ANDROID. Confira PR #20 e branch draft/android-p0-03d-offline-refresh; head esperado cd2fa7fe8ca96f3041fa54495a3217236473ece2. Consulte runs #47549874988, #47549603262, #47549593424 e #47549547728 sem cancelar. Leia docs/ANDROID_EXECUTION_QUEUE.md, este registro, docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md e docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md. Concluir build/testes/APK/hash de Lote A; depois solicitar autorização para Lote B. Não recontar P1-03/P1-04/P1-05/P2-06/P2-05A; não alterar main/Windows.`



## Último teste e HEAD corrigido — 05/12/2026

Head atual PR #20: `18843e2f954e121a4eae9a69db902fafad41fa38`. Run #47549962870 foi iniciado para esse SHA. Teste instrumentado adicional afirma que o dispatcher do refresh executa fora da main thread. Runs anteriores: #47549547728 (eb11e75), #47549593424 (a846e9c), #47549603262 (ee9c013), #47549874988 (cd2fa7f); preservar todos.

Comando de retomada corrigido: `CONTINUE LYRAVOXEN ANDROID. PR #20 branch draft/android-p0-03d-offline-refresh; HEAD esperado 18843e2f954e121a4eae9a69db902fafad41fa38. Verificar run #47549962870 e anteriores #47549874988/#47549603262/#47549593424/#47549547728 sem cancelar. Ler docs/ANDROID_EXECUTION_QUEUE.md, docs/ANDROID_CONTINUITY_SESSION_2026-12-05_P0-03D.md, docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md, docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md e demais registros de continuidade. Concluir CI integral e APK/hash do head atual; só então fechar Lote A e pedir autorização para Lote B. Não recontar pacotes concluídos, não alterar main/Windows.`



### Preparação Lote C

Também publicado `docs/ANDROID_P0_03D_LOT_C_REMOVE_MEDIA3_TEST_DESIGN.md`: arquitetura e 12 testes para remover cópias offline sem apagar arquivo enquanto faixa toca e sem criar segundo ExoPlayer/MediaSession. É somente preparação; Lote C depende de A/B e autorização explícita.



### Preparação Lote D

Publicado também `docs/ANDROID_P0_03D_LOT_D_PLAY_OFFLINE_TEST_DESIGN.md`: reprodução offline process-scoped usando a sessão Media3 existente, com 12 cenários de teste. Sem código e sem autorização ainda.



## Correção de instrumentação — JUnit exige void — 05/12/2026

Runs #47549547728 (eb11e75) e #47549603262 (ee9c013) falharam na etapa instrumentada com `InvalidTestClassError: Method ... should be void`. O teste Graph e os dois testes do novo service usavam expression-body `= runBlocking { }`; a assinatura JVM não atendia ao contrato JUnit. Corrigido para métodos @Test com corpo explícito e runBlocking interno. Head corrigido `cf803e1e08424d4f8ff7e7a3fa2da8a8b76206e5`; run #47550293541 em andamento. Preservar runs anteriores; não cancelar.

Comando atualizado: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; HEAD cf803e1e08424d4f8ff7e7a3fa2da8a8b76206e5. Conferir run #47550293541 e anteriores. Corrigir qualquer falha nova; não cancelar CI. Ler queue/session e desenhos A/B/C/D. Não declarar Lote A concluído até CI integral e APK/hash do mesmo SHA. Depois preparar próxima etapa com autorização explícita.`



### Runs JUnit históricos encerrados

#47549547728 (eb11e75), #47549593424 (a846e9c) e #47549603262 (ee9c013) encerraram FAILURE na instrumentação pela assinatura JVM não-void do método @Test expression-body runBlocking. Correção aplicada nos dois arquivos de teste em head cf803e1. #47549874988 (cd2fa7f) e #47549962870 (18843e2) ainda em andamento no último polling. #47550293541 valida head corrigido.



## Correção adicional: WorkManager usa o serviço único — 05/12/2026

Auditoria detectou que `OfflineRequestCleanupWorker` criava um OfflineRequestStore separado, fora do AppGraph. Agora o Worker chama `LyravoxenApplication.graph.offlineLibraryRefreshService.refresh()`; store expõe `refreshResult()` com contagem de removidos, e snapshot inclui `expiredRemovedCount`. Testes de Worker validam instalação nova, remoção de expirado e publicação no StateFlow. Head atual PR20 `6c6151cc150a85e76ed8bb46eab387a147f06b81`. Runs #47550658081 (94add91) e #47550665793 (06a597b) validam commits intermediários; preservar #47550293541 e os demais. Aguardar run para head 6c6151.

Comando atualizado: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; head esperado 6c6151cc150a85e76ed8bb46eab387a147f06b81. Auditar runs #47550658081/#47550665793 e #47550293541, sem cancelar. Worker WorkManager agora usa o serviço process-scoped do Application graph. Ler docs/ANDROID_EXECUTION_QUEUE.md, esta sessão, desenhos Lot A/B/C/D. Corrigir falhas e validar CI integral, APK e SHA-256. Não alterar main/Windows; sem merge automático.`



### Run do head atual 6c6151c

Run #47550686545 valida `6c6151cc150a85e76ed8bb46eab387a147f06b81`, com compile step em andamento no último polling. Preservar #47550658081 (94add91), #47550665793 (06a597b), #47550293541 (cf803e1) e todos os anteriores. O head atual contém integração WorkManager/serviço e assertions do Worker.

Comando de retomada corrigido: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; HEAD 6c6151cc150a85e76ed8bb46eab387a147f06b81. Conferir run #47550686545 e anteriores #47550658081/#47550665793/#47550293541. Não cancelar. Validar instrumentação completa, APK e SHA-256; depois decidir próximo lote. Ler queue, sessão e desenhos A/B/C/D.`



### Matriz de testes atualizada

A matriz Lote A foi ampliada de 14 para 16 cenários com WorkManager (OFF-REFRESH-15/16). Consulte `docs/ANDROID_P0_03D_LOT_A_OFFLINE_REFRESH_TEST_DESIGN.md` atualizado.



### Resultado intermediário verde — SHA cf803e1

Run #47550293541 SUCCESS: 191 unitários +87 instrumentados API35=278/278, zero falhas/erros/skipped. APK #15944864251: 17.748.456 bytes, SHA-256 `2834957f1b2a58b01159fc939dd282cafcdc5369318ee55b45ea3f38fa7ad792`, ABIs arm64-v8a/armeabi-v7a/x86/x86_64. Reports #15944849433. Este SHA não contém integração final do WorkManager; continuar validação do head 6c6151c e não marcar lote concluído ainda.



### Teste extra de recuperação WorkManager

Novo teste Worker: catálogo corrompido -> WorkManager RETRY; arquivo de áudio permanece idêntico byte a byte e JSON corrompido é preservado. Head atual `352acd2c680b890755044cea10076f8fd8456888`. Esperado 191+88=279 testes, a confirmar por CI; preservar runs anteriores.

Comando atualizado: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; head 352acd2c680b890755044cea10076f8fd8456888. Conferir Actions para esse SHA e anteriores #47550686545/#47550665793/#47550658081/#47550293541, sem cancelar. Validar relatório, APK, ABIs e SHA do head exato. Lote A segue em validação; Lotes B/C/D têm apenas planos, não implementar sem autorização.`



### Correção WorkManager Context cast

Run #47550686545 (6c6151c) falhou em dois testes Worker por cast direto do Context para LyravoxenApplication. Corrigido para `applicationContext.applicationContext as LyravoxenApplication`, preservando a exigência de sucesso/removed_count e retry em catálogo corrompido. Head atual `3ecc4cc1f9cb3ffd6d18254480ee6820dfff45b4`; aguardar run para esse SHA. Run #47551322481 valida SHA anterior 352acd2, preservar.

Comando corrigido: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; HEAD 3ecc4cc1f9cb3ffd6d18254480ee6820dfff45b4. Conferir run novo para esse SHA e preservar #47551322481/#47550686545/#47550665793/#47550658081/#47550293541. Corrigir falhas reais, nunca relaxar asserts. Validar CI integral e APK/hash do mesmo SHA. Ler queue e desenhos A/B/C/D.`



### Head de diagnóstico Worker

O head mais recente é `c4896501dc31ddde515871a852c3291b59e9a819`; catch do Worker registra classe/mensagem para diagnóstico sem logar URLs ou conteúdo de áudio. #47551428325 valida 3ecc4cc e #47551322481 valida 352acd2; preservar ambos. Aguardar CI do head c489650.

Comando corrigido: `CONTINUE LYRAVOXEN ANDROID. PR20 branch draft/android-p0-03d-offline-refresh; HEAD c4896501dc31ddde515871a852c3291b59e9a819. Conferir Actions para esse SHA, além de #47551428325/#47551322481. Não cancelar. Analisar logs do Worker; se falhar, corrigir causa real e manter testes. Validar 191+88=279, zero failures/errors/skipped, APK e SHA do mesmo head. Lotes B/C/D apenas planos.`



## Lote A validado no head final — 05/12/2026

PR #20 draft, head `c4896501dc31ddde515871a852c3291b59e9a819`, run #47551640067 SUCCESS. Relatórios verificados: 191 unit +88 instrumentados API35=279/279, zero failures/errors/skipped. APK #15946530581: 17.748.456 bytes, SHA-256 `dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770`; ABIs arm64-v8a, armeabi-v7a, x86, x86_64. Reports #15945608576. Lote A está tecnicamente validado; PR ainda draft, sem merge. Nenhum teste físico em aparelhos reais foi alegado.

Lote B Save/Import está preparado em `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`; precisa de autorização explícita antes de código. Lote C/D: desenhos em `docs/ANDROID_P0_03D_LOT_C_REMOVE_MEDIA3_TEST_DESIGN.md` e `docs/ANDROID_P0_03D_LOT_D_PLAY_OFFLINE_TEST_DESIGN.md`. Métrica funcional permanece 62,25%; P0-03D hardening não recebe pontos.

Comando atualizado: `CONTINUE LYRAVOXEN ANDROID. Repo jabesguitar/Lyravoxen. PR20 https://github.com/jabesguitar/Lyravoxen/pull/20, branch draft/android-p0-03d-offline-refresh, head c4896501dc31ddde515871a852c3291b59e9a819. Lote A validado no run #47551640067: 279/279, APK SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770, quatro ABIs. PR continua draft, não mesclar sem autorização. Próximo: revisar Lote B Save/Import e solicitar autorização explícita antes de código. Consultar queue, build index, métrica, roadmap, ledger, desenhos A/B/C/D, RETOMADA_ATUAL e MEMORIA_CONTINUA. Não recontar P1-03/P1-04/P1-05/P2-06/P2-05A. Não alterar main/Windows; preservar CI ativa; atualizar todos os registros e novo comando ao final.`



### Lote B — revisão de segurança concluída

Plano B atualizado após auditar redirects, MIME/sniff, SHA-256, fsync, idempotência, substituição segura e SAF grant. Inclui rejeitar HTTPS downgrade, hosts proibidos e preservar cópia anterior em falha. Ver `docs/ANDROID_P0_03D_LOT_B_SAVE_IMPORT_TEST_DESIGN.md`. Ainda sem código e requer autorização explícita.



## Checkpoint de continuidade — 2026-12-05

### Checkpoint de retomada — Lote A validado / Lote B pronto para autorização

PR #20 mantém draft e HEAD `c4896501dc31ddde515871a852c3291b59e9a819`, branch `draft/android-p0-03d-offline-refresh`, base `draft/android-p0-03-command-error-boundary`. Run `47551640067` SUCCESS, 279/279, zero falhas/erros/skips. APK 17.748.456 bytes, SHA-256 `dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770`, quatro ABIs, artifact APK `15946530581`, reports `15945608576`. Nenhum teste físico declarado.

Lote B test design foi consultado. A auditoria planejada inclui validação HTTPS/redirects (sem downgrade), streaming limitado, MIME/content sniffing, SHA-256, TTL 7/14/30 dias, substituição atômica/recuperação, idempotência, preservação do pedido original, SAF OpenDocument + grant persistível explícito, Activity recreation/grant revocation, snapshot StateFlow e exatamente um OfflineRequestStore. O histórico afirma que picker existente ignora falha de takePersistableUriPermission via runCatching: esse ponto é risco prioritário e deve ser verificado diretamente antes da alteração.

**Gate de autorização:** a instrução anterior exige autorização explícita para implementar B. O usuário pediu continuidade em lotes, mas ainda não escreveu confirmação inequívoca para começar a alterar código B. Portanto, neste checkpoint, implementação está aguardando; não confundir desenho ou preview com aprovação de código.

Lote C: remoção segura de cópia offline; respeitar faixa em reprodução e usar Media3/MediaSession já existente, sem novo ExoPlayer/Session. Lote D: reprodução offline process-scoped com sessão existente, verificação hash/TTL, mediaId idempotente, playlist, Activity recreation e falhas do controller. Ambos permanecem planos, não implementados.

Prévia de design DeX criada nesta sessão: desktop Lyravoxen com ondas azul-claro/verde-água suavizadas, dock inferior, navegação lateral, painel central e preview de projeção. É mockup ilustrativo; não é screen implementada. Direção de produto deve preservar Android multi-display, sem depender de Samsung DeX/Windows. Restrições de plataforma registradas: API26+ Activity independente em display secundário elegível; API23–25 Presentation vinculada ao host; não inferir DP Alt Mode/HDMI/VGA/DisplayLink sem suporte do aparelho/adaptador. Ver documento visual direction.

Comando para retomada: conferir HEAD PR20 e run #47551640067, manter PR draft, ler queue/session/designs B/C/D/ledger/roadmap/build index/métrica/RETOMADA/MEMORIA. Fazer auditoria read-only do Lote B. Solicitar confirmação explícita antes do primeiro commit de código B. Não alterar main, Windows, PR20 validado nem apagar assertions; não duplicar OfflineRequestStore, ExoPlayer ou MediaSession; minSdk23, Kotlin/Compose/Material3, JDK17, APIs gratuitas, sem root/Shizuku. Continuar frentes documentais/DeX independentes, registrar cada gate e gerar comando completo ao final.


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
