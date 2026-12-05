# P0-03D — Lote A: contrato e matriz de testes para RefreshOfflineLibrary

**Status: preparação técnica somente. P0-03D continua NÃO APROVADO para implementação.**

Base de implementação auditada:
- PR #19, SHA `234dd229a3f04b7da0b7ca8fd4dc2138d894a68f`.
- `android/app/src/main/java/com/lyravoxen/android/MainActivity.kt`: `refreshOfflineLibrary()`, `LaunchedEffect(Unit)` de readiness e handler `ExternalDesktopCommand.RefreshOfflineLibrary`.
- `android/app/src/main/java/com/lyravoxen/android/data/OfflineRequestStore.kt`: `allStrict()`, `purgeExpired()`, `readRecords()`, `writeRecords()`.

## 1. Comportamento atual observado

`refreshOfflineLibrary()` hoje:
1. inicia uma coroutine ligada ao `rememberCoroutineScope()` da MainActivity;
2. em `Dispatchers.IO`, executa `offlineRequestStore.purgeExpired()`;
3. lê `allStrict()`;
4. calcula `unavailable` a partir de `File(localPath).isFile`;
5. atualiza `offlineCopies`, `offlineUnavailableIds` e `offlineStorageWarning` no estado Compose;
6. captura Exception, propaga CancellationException e mantém warning.

O `LaunchedEffect(Unit)` inicial também executa purge + allStrict antes de `desktopCommandReadiness.markOfflineReady()`; falha de leitura mantém comandos bloqueados e aplica retry. O coordinator process-scoped em PR #19 aguarda readiness e só ACK depois que o Job do subscriber termina.

## 2. Observação de código para resolver antes da migração

`OfflineRequestStore.allStrict()` chama `readRecords()`, filtra os registros por `hasVerifiedAudio` e só então retorna os válidos. Portanto, para o snapshot produzido por `allStrict()`, o cálculo posterior `strictRecords.filterNot { File(it.localPath).isFile }` tende a ser sempre vazio (exceto race de arquivo removido entre verificação e segundo acesso). Isso torna `offlineUnavailableIds` redundante/ineficaz para arquivos já ausentes ou com hash/tamanho inválido: eles são omitidos por allStrict e reportados via storageWarning. Antes de alterar o modelo, verificar os consumidores UI de `offlineUnavailableIds` e manter a mensagem de recuperação; não remover estado/testes sem provar que não há consumidor válido.

## 3. Primeiro serviço process-scoped candidato

Interface proposta (nomes ilustrativos; não criar antes da autorização):
- `refresh(): Result<OfflineLibrarySnapshot>` ou operação suspend com resultado tipado.
- Snapshot imutável: lista validada, aviso de armazenamento, contagem de itens omitidos/integridade e timestamp de atualização. Não expor paths absolutos desnecessariamente.
- `StateFlow<OfflineLibrarySnapshot>` pertencente ao grafo de Application.
- Operação protegida por Mutex de serviço; manter o lock interno já existente no OfflineRequestStore. Não criar dois stores independentes.
- `purgeExpired()` permanece em Dispatchers.IO. A função tem efeito colateral, mas é repetível: catálogo é gravado e relido antes de apagar arquivos; falha de gravação/readback deve preservar bytes.
- UI apenas observa o StateFlow e dispara refresh; nenhum serviço recebe Activity, Context de UI, Composable, Intent ou callback de View.
- ACK de `RefreshOfflineLibrary` somente após snapshot atualizado ou falha explicitamente classificada. Em erro de leitura/catálogo, não ACK de sucesso; propagar falha recuperável para reentrega/backoff.
- Inicialização/readiness: o grafo process-scoped não deve marcar offline-ready antes de concluir leitura estrita. Evitar corrida entre bootstrap e refresh acionado pelo display; serializar operações no serviço.

## 4. Matriz obrigatória antes de migrar

| ID | Cenário | Aceite |
|---|---|---|
| OFF-REFRESH-01 | Catálogo íntegro com vários áudios | snapshot contém todos, ordem savedAt descendente, nenhum byte alterado |
| OFF-REFRESH-02 | Registro expirado com arquivo íntegro | catálogo atualizado e relido antes de remover bytes; snapshot não inclui item |
| OFF-REFRESH-03 | Segundo refresh após limpeza | zero itens adicionais removidos; resultado idempotente |
| OFF-REFRESH-04 | Arquivo expirado corrompido | arquivo preservado e warning; nunca apagar bytes sem integridade |
| OFF-REFRESH-05 | JSON de catálogo corrompido | operação falha, bytes de áudio preservados, readiness não liberada e comando não ACKado como sucesso |
| OFF-REFRESH-06 | Catálogo ausente/instalação nova | snapshot vazio sem criar arquivo/catalogo indevidamente |
| OFF-REFRESH-07 | Arquivo não expirado ausente/hash divergente | item não aparece como tocável; warning preserva diagnóstico e bytes recuperáveis |
| OFF-REFRESH-08 | Dois refresh simultâneos (bootstrap + display) | serialização, um estado final consistente, sem deleção duplicada |
| OFF-REFRESH-09 | MainActivity destruída durante operação | serviço continua sem referência à Activity; nova Activity observa o mesmo snapshot/process owner |
| OFF-REFRESH-10 | Activity recriada após refresh | nenhum segundo coordinator/store; nenhum comando perdido/duplicado; ACK único |
| OFF-REFRESH-11 | Cancelamento durante leitura/refresh | CancellationException propaga; sem ACK; estado anterior não é substituído por lista vazia |
| OFF-REFRESH-12 | Erro IO no catálogo | falha tipada/recuperável, retry permitido, bytes não apagados |
| OFF-REFRESH-13 | Thread principal | StrictMode/instrumentação prova I/O e hashing fora da main thread |
| OFF-REFRESH-14 | API23 e API35 | comportamento equivalente, sem dependência de API recente |

## 5. Gates do lote

- Unitários para policy de resultado/snapshot, ordenação e idempotência.
- Instrumentados para diretório real, arquivo/JSON, corrupção e byte preservation.
- Instrumentado lifecycle: ActivityScenario.recreate + Application graph identity.
- Instrumentado coordinator: dispatch, readiness, pending, conclusão do handler e ACK; falha não confirma sucesso.
- Compilar Kotlin/Compose, executar toda suíte (não apenas testes novos), inspecionar todos os XMLs, confirmar zero failure/error/skipped, baixar APK do mesmo SHA e conferir tamanho/SHA-256 e ABIs.
- Comparar contagem de testes com baseline; nenhuma assertion/teste existente pode desaparecer.
- PR draft separado, sem merge automático.

## 6. Lotes seguintes, ainda não iniciados

Depois de aceitar o primeiro handler e revisar a arquitetura:
- Lote B: Save/Import Offline com catálogo estrito, TTL, streaming, cancelamento, readback e recuperação.
- Lote C: Remove Offline coordenado com MediaController; nunca apagar arquivo enquanto a faixa está em reprodução; preservar a única MediaSession.
- Lote D: Play Offline pelo MediaController existente, sem criar outro ExoPlayer.
- Lote E: Requests remotos e ACK externo, com política de idempotência e segredo isolado.
- Lote F: Bíblia como serviço/repository com StateFlow e navegação ainda na Activity.

Cada lote tem CI própria, SHA imutável, XMLs, APK e hash. A CI de um lote não impede preparar o seguinte; código só é enviado quando não conflitar com SHA/branch em validação.

**Decisão necessária para código:** autorização explícita do usuário para iniciar P0-03D, começando pelo Lote A. Até lá, este documento não altera produção nem recebe pontos funcionais.



## Extensão descoberta durante a implementação — WorkManager

Auditoria do `OfflineRequestCleanupWorker` encontrou que ele instanciava `OfflineRequestStore(applicationContext)` fora do AppGraph. Isso criava lock independente e não publicava StateFlow. O PR #20 corrigiu: Worker chama o mesmo `LyravoxenApplication.graph.offlineLibraryRefreshService.refresh()`. `OfflineRequestStore.refreshResult()` retorna cópias e contagem de expirados removidos no mesmo lock; snapshot inclui `expiredRemovedCount`.

Teste adicional (OFF-REFRESH-15): WorkManager em instalação nova retorna SUCCESS com removed_count=0 sem criar pasta/catálogo e publica snapshot no serviço do Application graph. Teste OFF-REFRESH-16: Worker remove exatamente um arquivo expirado íntegro, retorna removed_count=1 e o mesmo StateFlow passa a excluir o item. Este ponto estende a matriz original de 14 para 16 cenários.



## Resultado final da implementação — 05/12/2026

Os 16 cenários da matriz foram implementados/validados por CI em conjunto com testes existentes. PR #20 head c4896501dc31ddde515871a852c3291b59e9a819; run #47551640067 SUCCESS. Total suíte: 191 unitários +88 instrumentados API35=279/279, zero failures/errors/skipped. Inclui Worker fresh install, expiração e catálogo corrompido com preservação byte a byte; Activity recreation, cancelamento do waiter, concorrência e I/O fora da main thread. APK 17.748.456 bytes, SHA-256 dc8c5c7af2d38da15bf9868147b78acff6a4b832135b65bebf7e3e671caa8770. PR permanece draft e não mesclado; validação em emulador API35, não hardware físico.
