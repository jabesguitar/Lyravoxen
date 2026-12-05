# P0-03D — Lote B: SaveRequestOffline / ImportRequestOffline — plano test-first

**Status: implementação inicial concluída em branch draft; CI e revisão técnica pendentes.** Baseia-se no Lote A (PR #20), tecnicamente validado em SHA próprio e preservado sem merge automático. Esta implementação não altera a branch de produção nem soma pontos automaticamente.

## Código auditado no SHA base PR #19

- `OfflineRequestStore.saveDirectAudio(requestId, title, sourceUrl, ttlDays, maxBytes)`: valida ID/TTL/limite, rejeita YouTube e URL insegura, baixa HTTP(S) direto, valida HTTP/MIME/tamanho, stream em blocos, SHA-256, fsync, sniff de áudio, grava arquivo parcial, rename final, escreve catálogo e mantém recuperação.
- `OfflineRequestStore.importAudio(requestId, title, uri, ttlDays, maxBytes)`: valida ID/TTL/limite, verifica MIME/extensão, abre ContentResolver InputStream, stream limitado, SHA-256 e gravação transacional.
- `MainActivity.saveRequestOffline(SongRequest)` e `importRequestOffline(SongRequest, Uri)`: hoje executam operações em Dispatchers.IO, leem allStrict e atualizam Compose state local.
- Serviço Lote A: `OfflineLibraryRefreshService` process-scoped, StateFlow, Mutex, `refresh()` em processScope e IO. No Lote B, o mesmo serviço e o mesmo store devem ser reutilizados; não criar store ou scope paralelo.

## Objetivo

Mover Save e Import para o serviço process-scoped. A Activity só envia DTOs/valores e observa o snapshot; não guarda callback/Activity no serviço. A gravação continua atômica, o pedido remoto não é removido, o catálogo é relido estritamente antes de publicar a cópia.

## Contrato proposto

- `saveDirectAudio(requestId, title, sourceUrl, ttlDays): OfflineMutationResult`.
- `importAudio(requestId, title, uri, ttlDays): OfflineMutationResult`.
- Resultados explícitos implementados: Saved(copy, snapshot), Failed(reason), RecoveryRequired(copy, reason). Não transformar falha de rede, URL inválida ou tipo inválido em sucesso vazio.
- A operação executa no processScope e Dispatchers.IO; o waiter UI pode desaparecer sem interromper gravação segura.
- Mesma Mutex do serviço serializa refresh/save/import para que o snapshot seja coerente. O lock interno de OfflineRequestStore continua sendo a última barreira de integridade.
- Após sucesso, executar refreshStrict e publicar snapshot somente quando o catálogo for relido e validado. Se a gravação foi commitada mas a leitura estrita falhar, preservar os bytes e informar resultado indeterminado recuperável; não repetir automaticamente download/import sem consultar o catálogo.
- TTL permitido continua 7/14/30 dias; limite de bytes atual; YouTube/streaming page continuam não baixáveis; sem API paga.
- Importação usa URI do SAF; investigar e testar grant de leitura após Activity recreation antes de mover para processScope. Não armazenar URI ou título sensível em logs. Não exigir permissão ampla de arquivos.
- UI mantém mensagens em português e estado busy; não bloquear a thread principal. Erros de validação não liberam ACK de sucesso.

## Matriz de testes obrigatória

| ID | Cenário | Aceite |
|---|---|---|
| OFF-SAVE-01 | URL HTTPS direta com áudio MP3/WAV | bytes e SHA corretos, catálogo relido, snapshot contém item |
| OFF-SAVE-02 | URL YouTube / página streaming | rejeição, nenhum arquivo parcial ou catálogo alterado |
| OFF-SAVE-03 | HTTP status não 2xx / redirect inseguro | rejeição, nenhum arquivo final, desconexão |
| OFF-SAVE-04 | MIME não áudio / octet-stream sem extensão segura | rejeição |
| OFF-SAVE-05 | Content-Length ou stream excede limite | cancelamento/erro, temporário removido, arquivo anterior preservado |
| OFF-SAVE-06 | stream interrompido ou vazio | nenhum item parcial visível, temporário limpo |
| OFF-SAVE-07 | erro ao gravar/renomear/catalogar | preservar última cópia válida e backup; não remover áudio recuperável |
| OFF-SAVE-08 | mesmo requestId já tem cópia íntegra não expirada | operação idempotente, não duplicar bytes |
| OFF-SAVE-09 | cópia existente expirada/corrompida | política explícita; nunca sobrescrever bytes corrompidos sem preservar recuperação |
| OFF-IMPORT-01 | URI SAF válida MP3/WAV | importar, calcular SHA e publicar snapshot após readback |
| OFF-IMPORT-02 | MIME/extensão incompatível ou conteúdo inválido | rejeitar e preservar cópia anterior |
| OFF-IMPORT-03 | URI sem grant/arquivo indisponível | erro claro, sem arquivo parcial |
| OFF-IMPORT-04 | Activity recriada durante importação | processo conclui; novo UI recebe snapshot |
| OFF-IMPORT-05 | cancelamento do waiter | processo continua; sem ACK antes de concluir |
| OFF-MUT-01 | Save/Import concorrente com refresh | serialização, catálogo coerente, nenhuma perda |
| OFF-MUT-02 | duas ações iguais simultâneas | idempotência e sem cópia duplicada |
| OFF-MUT-03 | erro estrito de catálogo após commit | nenhum sucesso falso; bytes preservados e recuperação possível |
| OFF-MUT-04 | API23 e API35 | compatibilidade e ausência de permissão ampla |

## Gating

1. Lote A PR #20 precisa compilar e passar testes completos antes de basear o código B em seu SHA verde.
2. Adicionar testes primeiro e preservar a contagem/asserções existentes.
3. Instrumentar rede local com MockWebServer somente se já disponível; não introduzir dependência paga ou instável. Alternativa: HttpServer local de teste, sem rede externa.
4. Testar SAF com ContentProvider de teste e ActivityScenario para grant/recreate.
5. Toda escrita/IO/hash fora da main thread; StrictMode.
6. CI completa, APK do mesmo SHA, quatro ABIs, tamanho, SHA-256, XMLs e relatórios.
7. PR draft separado; sem merge automático.

## Dependências e risco

O Lote A precisa publicar snapshot correto e não liberar readiness antes de refresh. O Lote B não pode reintroduzir leitura/atualização Compose como fonte canônica. A autorização deste Lote B será solicitada depois da conclusão técnica e revisão do Lote A.



## Auditoria adicional SAF — 05/12/2026

O picker atual de importação de pedido usa `ActivityResultContracts.OpenDocument()` com filtro `audio/*` e chama `contentResolver.takePersistableUriPermission(uri, FLAG_GRANT_READ_URI_PERMISSION)` antes de `onImportAudio`. A concessão persistível já está tentada, mas o resultado é envolvido em `runCatching` e ignorado. O Lote B deve tornar o resultado explícito: se o grant persistível falhar, não enviar a URI para uma operação que pode sobreviver à Activity sem garantia de leitura; mostrar erro claro ou usar uma política segura de cópia imediata enquanto a Activity ainda possui grant. Testes devem validar grant real de OpenDocument, Activity recreation e perda/negação do grant. Não solicitar permissão ampla de armazenamento.



## Auditoria detalhada Store — 05/12/2026

Confirmações source-backed adicionais:
- `openConnection()` desativa redirects automáticos, limita a 5 saltos e valida cada destino via `validateDirectDownloadUrl`; apenas HTTPS é aceito inclusive após redirect. Preservar e testar redirect HTTP/HTTPS misto, host proibido, loop e Location ausente.
- `saveDirectAudio()` chama `findAny(requestId)` antes de baixar e reutiliza cópia íntegra não expirada (idempotência). Cópia anterior corrompida não deve ser apagada na substituição; manter bytes para recuperação.
- `importAudio()` aceita MIME audio/* ou extensões MP3/WAV/M4A/AAC/OGG/FLAC, mas `writeCompletedCopy()` faz sniff do cabeçalho, streaming limitado, SHA-256, fsync, rename e gravação de catálogo; em falha apaga apenas parcial/final recém-criado e mantém cópia anterior.
- `writeCompletedCopy()` faz commit de catálogo sob `synchronized(lock)`, substitui registro do requestId e só então apaga a cópia anterior se ela passar integridade. O serviço do Lote B deve manter este contrato e serializar mutações com refresh usando a mesma Mutex do serviço.

Adicionar à matriz: redirects 301/302 até 5 saltos, downgrade HTTPS→HTTP rejeitado, redirect para YouTube/host não permitido rejeitado; cópia existente íntegra não expirada não duplica download; substituição de cópia antiga corrompida preserva os bytes anteriores; falha no catálogo não remove áudio antigo. SAF grant falho não deve ser silenciosamente ignorado.


## Auditoria read-only da base P0-03D após fechamento do Lote A — 05/12/2026

### Grafo e serviço existentes no HEAD validado c489650

- `LyravoxenAppGraph.kt` mantém uma única propriedade lazy `offlineRequestStore` e instancia `OfflineLibraryRefreshService(offlineRequestStore, processScope)`; o `processScope` é `SupervisorJob() + Dispatchers.Default`.
- `OfflineLibraryRefreshService.kt` mantém Mutex, StateFlow e dispatcher IO injetável. O método público atual é `refresh()`; ainda não há mutações process-scoped Save/Import. Lote B deve ampliar este serviço, não criar outro serviço/store/scope.
- `MainActivity.kt` ainda executa `saveDirectAudio` e `importAudio` em `withContext(Dispatchers.IO)` dentro de `rememberCoroutineScope`/scope da UI e atualiza `offlineCopies`/warnings localmente após `allStrict()`. Este é o acoplamento que B precisa remover: Activity deve apenas iniciar operação e observar snapshot.
- Os métodos de Store atuais retornam `Result<OfflineRequestCopy>`; o serviço deve transformar isso em resultado de domínio explícito e sempre publicar snapshot após commit + readback bem-sucedidos.

### SAF: comportamento exato observado

Em `MainActivity.kt`, picker `OpenDocument()` para importar áudio chama `takePersistableUriPermission(uri, FLAG_GRANT_READ_URI_PERMISSION)` dentro de `runCatching` e ignora o resultado antes de chamar `onImportAudio`. Há o mesmo padrão nos pickers de áudio da fila. Portanto, o desenho já aponta o risco corretamente.

Decisão técnica a validar nos testes: se a mutação process-scoped vai abrir a URI depois que o callback da Activity terminar, o grant persistível precisa ser confirmado antes de entregar a URI ao serviço. Se o grant falhar, não prosseguir com URI de duração incerta; alternativa segura é abrir/capturar o InputStream imediatamente no callback e transferir uma entrada controlada para o serviço, sem reter Activity/Context de UI. Nunca ignorar a falha silenciosamente. Liberar grants persistidos quando não forem mais necessários, se aplicável.

### Cobertura existente confirmada

- Instrumentados Store cobrem catálogo corrompido e backup, preservação de áudio, purge/remove idempotentes, falha de commit mantendo bytes, recuperação de índice, path traversal para fora do diretório privado e import por ContentResolver com provider de teste.
- Unitários Policy cobrem TTL 7/14/30, fronteira de expiração, bloqueio de YouTube/URL inválida e MIME/nome.
- Instrumentados do serviço A cobrem cancelamento do waiter sem cancelamento do refresh, publicação de snapshot, falha do catálogo preservando último snapshot e IO fora da main.
- Não há ainda testes de serviço para Save/Import process-scoped; esses precisam ser adicionados primeiro no Lote B, sem apagar as assertions existentes.

### Riscos e cenários adicionais para B

1. **Process death durante streaming:** `writeCompletedCopy` cria `.part`; o catch limpa falhas Kotlin, mas morte abrupta do processo pode deixar temporários órfãos. Definir recuperação/limpeza segura de `.part` em startup/refresh, com idade mínima e sem apagar arquivos indexados. Criar teste de temporário órfão e garantir que nunca apareça no snapshot.
2. **MIME genérico:** `sniffAudioMime` valida assinaturas fortes para extensões conhecidas; para extensão desconhecida, atualmente aceita qualquer byte não vazio quando MIME declarado começa com `audio/`. Avaliar lista explícita de formatos e assinaturas permitidas; adicionar teste de payload inválido com MIME audio/* e extensão desconhecida. Não enfraquecer compatibilidade de formatos já aceitos sem decisão registrada.
3. **Corrida de substituição:** dois Save/Import simultâneos para o mesmo requestId devem ser serializados pelo Mutex do serviço. O lock interno do Store continua obrigatório. Testar mesmo ID e IDs diferentes, com refresh concorrente.
4. **Falha pós-commit / readback:** se bytes e catálogo forem commitados, mas refresh/readback falhar, não apagar a cópia nem iniciar download duplicado. Retornar estado recuperável/indeterminado e permitir refresh explícito.
5. **Cancelamento do waiter:** cancelar a Activity não pode cancelar o trabalho já aceito no processScope. Testar Save e Import, não somente Refresh.
6. **Redirects:** manter no máximo 5 redirects, bloquear downgrade HTTPS→HTTP, YouTube/host proibido, Location ausente e loop; testar sequência e disconnect de cada conexão.
7. **Limite de stream:** Content-Length ausente/mentiroso, stream maior que limite, vazio e leitura interrompida; limpar apenas temporário novo e preservar cópia válida anterior.

### Gate técnico preservado

Na data desta auditoria, nenhuma alteração B havia sido feita. Depois disso, o usuário autorizou explicitamente a implementação em branch independente baseada no SHA verde c489650. Testes físicos não foram executados nem alegados.


## Implementação Lote B — 05/12/2026

Branch: `draft/android-p0-03d-lot-b-save-import`, baseada no SHA validado `c4896501dc31ddde515871a852c3291b59e9a819`.

Implementado nesta rodada:
- `OfflineLibraryRefreshService` agora expõe `saveDirectAudio` e `importAudio`, usando o mesmo `refreshMutex`, `processScope`, dispatcher IO e instância única de `OfflineRequestStore`.
- Resultado de domínio explícito: `Saved`, `Failed` e `RecoveryRequired`. A operação só publica sucesso depois de `refreshResult()`/readback estrito e da cópia aparecer no snapshot.
- Se o commit do Store ocorre mas a confirmação estrita falha, o serviço preserva os bytes e devolve `RecoveryRequired`; UI orienta atualizar a biblioteca em vez de repetir cegamente o download/import.
- `MainActivity` encaminha Save/Import pelo serviço process-scoped e continua observando StateFlow. A Activity não executa mais diretamente as mutações do Store.
- Picker SAF agora exige que `takePersistableUriPermission` tenha sucesso antes de enviar a URI ao processo. Falha é exibida e não inicia importação.
- Testes instrumentados novos: importação publica snapshot após readback; cancelar waiter da Activity não cancela importação process-scoped; URL YouTube é rejeitada sem criar cópia; importações concorrentes para o mesmo requestId resultam em um único registro; falha de catálogo após commit retorna RecoveryRequired e preserva os bytes de áudio.

Pendências obrigatórias antes de declarar B concluído:
1. Compilar Kotlin/Compose e compilar AndroidTest.
2. Executar unitários e instrumentados API35, verificar relatórios e APK.
3. Acrescentar/confirmar teste de grant SAF negado no nível do picker, se viável sem introduzir dependência instável.
4. Confirmar o teste instrumentado de pós-commit/readback falho e preservação de bytes.
5. Conferir as duas chamadas de RequestsScreen e todas as rotas de importação.
6. Não mesclar PR20 nem PR B automaticamente.
