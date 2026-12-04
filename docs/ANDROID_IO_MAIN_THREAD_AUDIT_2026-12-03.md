# Lyravoxen Android — auditoria de I/O e persistência fora da main thread

**Data:** 03/12/2026  
**Branch:** `feature/android-foundation`  
**Base funcional anterior:** build #243, commit `f3db4a1`  
**Estado desta etapa:** implementação enviada; GitHub Actions dos commits `3820b25` a `4333549` em execução na última consulta. Não declarar aprovada antes dos resultados finais.

## 1. Objetivo

Eliminar I/O e parse JSON síncronos das rotas de biblioteca musical e pedidos remotos, sem alterar o formato persistido, sem perder pedidos e sem afetar áudio, MediaSession, fila, letras, ACKs ou Biblioteca Offline.

## 2. Alterações implementadas

### AndroidLibraryStore.kt
- API pública `all()`, `save()`, `delete()` convertida para `suspend`.
- Leitura, parse JSON e gravação executados em `Dispatchers.IO`.
- Mutex serializa as operações de leitura-modificação-gravação.
- `SharedPreferences` e chave `songs` preservadas.
- Schema JSON mantido, incluindo id, title, artist, url, lyrics, updatedAt e audioUris.
- Escrita usa `commit()` dentro de IO para garantir conclusão observável antes da próxima mutação protegida.

### CloudRequests.kt — CloudRequestStore
- `all()`, `cloudVersion()`, `setCloudVersion()`, `merge()` e `remove()` convertidos para `suspend`.
- I/O e parse JSON executados em `Dispatchers.IO`.
- Mutex serializa mutações sobre pending, seen_cloud_ids, seen_urls e cloud_version.
- Dedupe de IDs e URLs, retenção do histórico recente e formato JSON preservados.
- ACK não foi alterado: este store não deve confirmar pedido remoto; manter a política ACK existente.

### MainActivity.kt
- Estados iniciais de biblioteca e pedidos começam vazios e carregam via `LaunchedEffect`.
- Salvamento, exclusão e remoção de pedido são executados em coroutines.
- UI é atualizada após a operação terminar e apresenta erro sem descartar o estado anterior.
- Call sites síncronos antigos foram removidos nas três composições MainPanel.

### Novo teste
`android/app/src/androidTest/java/com/lyravoxen/android/data/AsyncPersistenceInstrumentedTest.kt`
- 24 gravações concorrentes de músicas e verificação de integridade.
- Exclusão individual sem apagar as demais.
- Confirmação do schema JSON persistido.
- Merge e dedupe de pedido recebido.
- Persistência de cloud version e remoção do pedido.

## 3. Commits desta etapa

- `3820b25` — mover persistência da biblioteca para IO.
- `ab1e72f` — tornar persistência de pedidos assíncrona.
- `a573573` — importar Mutex.withLock.
- `5b5a7c4` — carregar biblioteca/pedidos de forma assíncrona na UI.
- `bc7f413` — encaminhar todos os deletes da biblioteca pelo repositório IO.
- `4333549` — adicionar testes instrumentados de persistência concorrente.

## 4. Pendências encontradas na auditoria

- `RequestTokenVault.load/save/clear/hasLegacyPlaintext` ainda executam sincronamente. A criptografia AES/GCM e acesso ao Android Keystore devem migrar para API suspensa/IO, com migração do token legado preservando a regra: nunca apagar plaintext antes de confirmar ciphertext.
- `OfflineRequestStore` tem métodos de arquivo síncronos, mas os call sites de salvar/importar/remover/purgar examinados estão envolvidos em `Dispatchers.IO`. Confirmar todos os caminhos e evitar double-dispatch desnecessário.
- Leituras de preferências pequenas em composição (tema, URL, TTL e flags) ainda devem ser avaliadas; não presumir que cada getter é o gargalo principal. Preferir DataStore para preferências após mapear migração compatível.
- `ExternalDesktopController` ainda vincula Presentation ao lifecycle da Activity hospedeira e fecha em ON_STOP. Não remover essa proteção até construir e testar Activity/task separada em display secundário.
- `AndroidPowerMonitor`/ `DevicePowerPolicy` ainda não possuem histerese completa.

## 5. Validação obrigatória

Para o commit final desta sequência:
1. Kotlin/layout compile verde.
2. Instrumentação em emulador secundário verde.
3. Novos testes de AsyncPersistenceInstrumentedTest presentes nos XMLs.
4. Zero falhas, erros e testes ignorados inesperados.
5. APK debug gerado e artifact publicado.
6. Inspecionar relatórios XML e logs antes de declarar aprovação.

Build verde em emulador não equivale a homologação em Moto G32, Xiaomi Note 13, Moto G9 Play, Moto G7 Play ou Samsung antigo. Testes físicos de áudio contínuo e desktop externo continuam pendentes.

## 6. Próxima ordem

1. Fechar CI desta refatoração e corrigir falhas se houver.
2. Refatorar RequestTokenVault para suspend + IO e testar migração/keystore.
3. Revisar I/O da Biblioteca Offline e preferências.
4. Instrumentar ANR/Jank/Perfetto e criar Macrobenchmark para abertura, navegação, Pedidos e Biblioteca.
5. Planejar Activity/task independente no display externo, com Presentation fallback e detecção de capacidade.
6. Completar histerese térmica, memória, ARR, rede/USB e recuperação.

## 7. Restrições permanentes

- Somente `feature/android-foundation`.
- minSdk 23.
- Sem root, Shizuku ou serviços pagos.
- Não alterar `main`, não alterar Windows e não fazer merge.
- Preservar áudio, MediaSession, fila, letras/sincronização, Pedidos, ACKs, Biblioteca Offline e estado do desktop.


## 8. Complemento — Android Keystore fora da main thread

Após a auditoria complementar, `RequestTokenVault` também foi convertido para API suspensa:
- `load()`, `save()`, `clear()` e `hasLegacyPlaintext()` usam `Dispatchers.IO`.
- A migração do token legado chama a rotina interna de gravação dentro do mesmo contexto IO.
- O token legado só é removido quando o ciphertext foi confirmado por `commit()`.
- `MainActivity` carrega o token e o estado de migração em `LaunchedEffect`.
- O botão de salvar configuração executa Keystore/AES-GCM em coroutine e só atualiza o estado após sucesso.
- `RequestTokenVaultInstrumentedTest` foi atualizado para exercitar a API suspensa via `runBlocking`.

Commits: `debc5b0` (vault IO), `c5be4de` (MainActivity), `1a1bb87` (testes).

## 9. Desktop externo — pesquisa complementar

Foi criado `docs/LYRAVOXEN_EXTERNAL_DISPLAY_RESEARCH_2026-12-03.md`. A recomendação é Activity externa nativa + ActivityOptions em API26+, detecção de feature/capacidade e Presentation fallback em API23–25. XDesk e DroidDesk foram avaliados como referências GPL-3.0, sem copiar código; MagicDesk/Dextop/DexDroid dependem de runtime privilegiado em partes relevantes e não atendem ao requisito de não usar Shizuku/root. A arquitetura deve continuar baseada em APIs públicas, Media3 MediaSessionService e estado compartilhado não visual.


## 10. OfflineRequestStore — construção sem I/O

A auditoria encontrou criação de diretório via `mkdirs()` no inicializador de `OfflineRequestStore`, executado quando o objeto é lembrado pela composição. A criação foi removida do construtor; a pasta é criada no caminho de gravação, já executado em `Dispatchers.IO`. Leitura/importação/salvamento/remoção/purga permanecem nos caminhos IO identificados. Commit: `944a2d5`.


## 11. Correção de compilação — build #253 / #254

O build #253 (run 47211676249, commit 944a2d5) falhou em compileDebugKotlin porque a substituição automatizada gravou os caracteres literais `\\n` no comentário da declaração `root`, comentando a propriedade e gerando erros derivados de referências File/root. Corrigido em `75d0ba7`: comentário e declaração agora estão em linhas separadas e a propriedade `root` foi verificada novamente no HEAD. Build #254 / run 47212056124 valida essa correção; estado pendente até CI completo.


## Atualização — Build #254 aprovado e auditoria pós-CI (03/12/2026)

- Run: https://github.com/jabesguitar/Lyravoxen/actions/runs/47212056124 — build #254 — `completed / success`.
- Commit de código validado: `75d0ba7be33f867f6f7857552d58c6bda1165b3f`; checkout do job confirmou a branch `feature/android-foundation` e exatamente esse SHA.
- Job Build Android APK ID `144631745452`: compile Kotlin/layout, emulador secondary-display, instrumentação, assembleDebug e uploads concluídos.
- XMLs inspecionados diretamente no artifact de relatórios: 50/50 unitários e 17/17 instrumentados; zero failures, errors ou skipped. Os 17 instrumentados incluem AsyncPersistenceInstrumentedTest (2), ExternalDesktopController (1), OfflineRequestCleanupWorker (1), OfflineRequestStore (10) e RequestTokenVault (3).
- Testes novos de persistência confirmam concorrência de gravações, schema preservado, dedupe/cloudVersion; os testes offline cobrem integridade, recuperação de índice, confinamento de paths e TTL; Keystore cobre migração e ausência de plaintext.
- APK artifact: `Lyravoxen-Android-APK-debug`, ID `15777249784`, ZIP 15.780.234 bytes. APK interno extraído: 16.411.414 bytes; SHA-256 `2643c704260df56a70e1417e56ed1da82719216ee9e45a6bee00dfa6be662977`. Reports artifact: ID `15779835043`, ZIP 104.107 bytes. Ambos com retenção informada até 17/12/2026.
- Aprovação válida para CI/emulador. Não equivale a release assinado, inspeção de instalação em aparelhos físicos ou homologação DeX real.
- O log tem avisos não bloqueantes: setup-java@v4 deprecated e actions ainda direcionadas a Node 20 sendo executadas com Node 24. Registrar como manutenção futura do workflow Android; não alterar workflow nesta etapa.
- Nenhuma alteração de código após `75d0ba7` foi feita nesta continuação; nenhuma alteração em main/Windows e nenhum merge.


## 12. Auditoria residual no HEAD #254

A refatoração assíncrona de AndroidLibraryStore, CloudRequestStore e RequestTokenVault foi validada por CI no #254. AsyncPersistenceInstrumentedTest passou 2/2; o conjunto completo instrumentado passou 17/17.

Pontos ainda abertos observados no MainActivity.kt:
- `getSharedPreferences("lyravoxen_settings", MODE_PRIVATE)` é criado durante composição; getters síncronos `getBoolean/getString/getInt` alimentam estados iniciais (tema, endereço, PIN, TTL, URL de pedidos, auto sync, URIs/nome da fila).
- `prefs.edit().apply()` permanece em funções de salvar configurações e callbacks (por exemplo, seleção de áudio e persistência de URIs). apply() agenda escrita assíncrona, mas getters continuam síncronos e schema é legado.
- O StrictMode atual é ativado em onCreate apenas para debuggable; deve ser mantido como detector, não como substituto de profiling release.
- OfflineRequestStore permanece com construtor sem criação de diretório; criação ocorre em caminho de gravação IO. Não mover novamente mkdirs para composição.

Plano: inventariar chaves e todos os call sites; preservar exatamente nomes/valores existentes; desenhar migração DataStore com leitura do legado, gravação confirmada, rollback/compatibilidade e testes de upgrade. Não adicionar DataStore nem mudar schema até esse inventário estar completo.


## Atualização incremental após #254 — correção I/O da reprodução offline (03/12/2026)

- Auditoria do MainActivity.kt identificou `File(copy.localPath).isFile` em `playOfflineCopy()`, executado diretamente no callback de UI. Essa consulta ao filesystem foi movida para `withContext(Dispatchers.IO)`.
- Commit de código: `776d6443b4609d568e43059d9978a5885ad3affa` — `fix(android): move offline file check off main thread`.
- A função agora valida existência do arquivo em IO, retorna à main thread para atualizar status e controlar Media3 via MediaController; mantém mensagens e lógica de fila/reprodução. Nenhuma alteração de schema ou player/MediaSession.
- Importante: build #254 valida o commit anterior `75d0ba7`, NÃO este novo commit. Consulta ao GitHub Actions por eventos push, pull_request e workflow_dispatch não encontrou run associado a `776d644` no momento da atualização; combined status também ainda não apresenta checks. Portanto, a correção está enviada, mas ainda NÃO validada por CI.
- Próxima ação obrigatória: obter/acompanhar um Android APK build para o HEAD que contém `776d644`; conferir compile, 50 unitários, 17 instrumentados (ou novas contagens), XMLs e APK artifact. Não declarar #255 aprovado antes disso.


## 04/12/2026 — atualização de auditoria

- Commit `776d6443b4609d568e43059d9978a5885ad3affa`: `playOfflineCopy()` agora verifica `File(copy.localPath).isFile` em `withContext(Dispatchers.IO)`; só depois retorna à coroutine de UI para atualizar estado e controlar MediaController. Preserva mediaId, fila e tratamento de erro. Build #255/run 47239595317 estava em execução, sem artifacts na última consulta.
- Inventário SharedPreferences em MainActivity confirmado: `light`, `pc_address`, `pc_pin`, `offline_request_ttl_days`, `requests_url`, `requests_auto`, `local_audio_uris`, `local_audio_name`. Reads iniciais estão dentro do Composable/remember e são síncronos; gravações usam apply() em handlers. PIN exige análise de segurança separada. Token Pedidos não deve migrar para DataStore; permanece RequestTokenVault/Android Keystore.
- Plano de migração: Preferences DataStore estável + SharedPreferencesMigration explícita/idempotente, mantendo defaults, chaves e grants SAF; testes de upgrade/rollback antes de remover acesso legado. Não iniciar migração sem cobrir todas as chaves/call sites no módulo.
- Referência completa: `docs/ANDROID_GUARDIAN_TECHNICAL_ROADMAP_2026-12-04.md`.
