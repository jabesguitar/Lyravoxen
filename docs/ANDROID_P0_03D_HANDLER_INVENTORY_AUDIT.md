# P0-03D — inventário de handlers com evidência de código (preparação, não implementação)

**Status: DOCUMENTAÇÃO DE PREPARAÇÃO. PROPOSTA P0-03D NÃO APROVADA. Nenhuma implementação autorizada por este documento.**

Base: PR #19, SHA `234dd229a3f04b7da0b7ca8fd4dc2138d894a68f`.
Arquivos auditados:
- `MainActivity.kt`, blob `c2997ea6ec5980902b7ba2b083abc2e600cf4b2d`
- `DesktopCommandCoordinator.kt`, blob `107b0b13cb295770d322898e96562d47b5fbd5a5`
- `LyravoxenAppGraph.kt`, blob `14bfe15b38f5d49cdd81948b5588217a077e1c79`
- `LyravoxenApplication.kt`, blob `ba487de590b5beef8d7023713753b11dd9fa80cd`

## Estado confirmado
- `LyravoxenApplication.onCreate()` cria `LyravoxenAppGraph(applicationContext)` e inicia o coordinator process-scoped.
- `LyravoxenAppGraph` mantém stores, vaults, clients, BibleRepository, RemoteControlCommandExecutor, readiness, SupervisorJob/Dispatchers.Default e DesktopCommandCoordinator; não guarda Activity, View, estado Compose, Intent ou callback UI.
- `DesktopCommandCoordinator` consome o bus no processo, mantém SharedFlow replay=1, espera readiness, entrega PendingDesktopCommand ao subscriber da Activity e só confirma ACK após o Job recebido concluir. CancellationException propaga; falha sem ACK libera o envelope e aplica retry/backoff.
- A extração ainda não terminou: MainActivity mantém `LaunchedEffect(appGraph.desktopCommandCoordinator)` e um `when(command)` que chama funções locais dependentes de estado Compose. O consumer é process-scoped; vários handlers ainda não são.

## Inventário de handlers

| Comando | Handler atual | Dependência observada | Classificação preliminar |
|---|---|---|---|
| OpenRequest | `openRequest(SongRequest)` | `context.startActivity(Intent.ACTION_VIEW)`, status Compose | manter como evento de navegação/UI; serviço não retém Activity |
| PrepareRequestAsNext | `prepareRequestAsNext(SongRequest)` | request em Compose, address/PIN, RemoteControlCommandExecutor, removeRequest após ACK remoto | separar domínio; obter segredo de vault/configuração sem expor PIN |
| AddRequestToQueue | `addRequestToQueue(SongRequest)` | address/PIN, RemoteControlCommandExecutor, busy/status Compose | serviço candidato; definir idempotência do efeito remoto |
| SaveRequestOffline | `saveRequestOffline(SongRequest)` | OfflineRequestStore, TTL, catálogo estrito, offlineCopies/status/busy Compose | candidato process-scoped; preservar transação existente |
| PlayOfflineCopy | `playOfflineCopy(OfflineRequestCopy)` | verificação de arquivo/expiração + audioController e fila Media3 | gateway para a MESMA MediaSession/LocalAudioService; não criar player adicional |
| RemoveOfflineCopy | `removeOfflineCopy(OfflineRequestCopy)` | estado do player, bloqueio se faixa tocando, OfflineRequestStore e fila Media3 | transação coordenada; não remover faixa em reprodução |
| RefreshOfflineLibrary | `refreshOfflineLibrary()` | purgeExpired/allStrict/File.exists e estado Compose | candidato process-scoped, publicando snapshot imutável |
| LoadBibleBooks / LoadBibleChapter / SelectBibleVersion | funções locais Bible | BibleRepository + bibleBooks, bibleVersion, bibleBusy, índice/capítulo/status Compose | repository/service de domínio + estado observável; navegação na UI |
| RemoteControl | `sendRemote(RemoteControlAction)` | address/PIN, RemoteControlCommandExecutor, busy/status e refresh state | executor process-scoped candidato; PIN fora de DesktopUiState |

## Riscos e contratos antes de qualquer código
1. **ACK:** classificar cada comando como domínio concluído ou evento UI entregue. Não ACK de ação remota antes da confirmação real; OpenRequest precisa de contrato de evento de navegação.
2. **Retry/idempotência:** AddRequestToQueue, PrepareRequestAsNext, SaveRequestOffline, RemoveOfflineCopy e RemoteControl têm efeitos colaterais. Retry at-least-once pode duplicar operação; definir command ID/idempotência ou detectar estado aplicado.
3. **Estado canônico:** serviços não podem ler listas/vars Compose antigas. Usar stores/repositories e StateFlow com snapshots imutáveis.
4. **Media3:** operar por MediaController/SessionToken do applicationContext contra a única LocalAudioService/MediaSession; não criar Player, limpar playlist ou alterar localAudioUris global.
5. **SAF/navegação:** pickers, ACTION_VIEW e permissões temporárias ficam na Activity; serviço recebe URI/resultado validado, nunca Activity/launcher.
6. **Lifecycle:** testar destruição/recriação da MainActivity com display externo ativo, coordinator único, comando consumido uma vez, ACK correto e Presentation API23–25 fechada com segurança.
7. **Falhas:** CancellationException propaga; Exception recuperável não confirma ACK; Error fatal não é absorvido. Testar readiness, timeout, subscriber ausente, processo ativo e Activity recriada.
8. **Privacidade:** PIN, token, endereço remoto e URIs privadas não entram em DesktopUiState, logs, diagnóstico ou mensagens de erro.

## Sequência de preparação (sem execução de código)
- A: inventariar contratos/efeitos colaterais e classificar UI vs domínio (este documento).
- B: após autorização, avaliar RefreshOfflineLibrary como primeiro handler candidato, verificando efeito de purgeExpired e readiness.
- C: definir resultado tipado (Completed/NotFound/RetryableFailure/Rejected) e política ACK/retry.
- D: acrescentar testes de processo/recriação antes de migrar handlers com efeitos externos.
- E: migrar separadamente Offline, RemoteControl, Requests e Bíblia; cada lote com CI, XMLs, APK e SHA próprios.

**Decisão pendente:** solicitar autorização explícita para implementar P0-03D. Até lá, este arquivo é somente auditoria e preparação; não criar classes nem alterar handlers.
