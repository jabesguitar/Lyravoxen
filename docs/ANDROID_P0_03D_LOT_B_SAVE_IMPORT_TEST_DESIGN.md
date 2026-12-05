# P0-03D — Lote B: SaveRequestOffline / ImportRequestOffline — plano test-first

**Status: próximo lote preparado; não implementado.** Depende do Lote A (PR #20) ser validado e integrado na cadeia. Esta preparação não autoriza alterar a branch de produção nem somar pontos.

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
- Resultados explícitos: Saved(copy, snapshot), Rejected(reason), RetryableFailure(reason). Não transformar falha de rede, URL inválida ou tipo inválido em sucesso vazio.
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
