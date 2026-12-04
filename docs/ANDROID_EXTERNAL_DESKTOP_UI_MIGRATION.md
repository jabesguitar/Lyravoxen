# Plano de migração — UI desktop externa completa

**Estado:** Activity externa inicial validada em #305 (91/91); o painel avançado ainda não foi migrado.
**Objetivo:** permitir que MainActivity e ExternalDesktopActivity exibam e controlem os mesmos fluxos sem reter uma lambda Compose que captura a Activity principal.

## Decisão arquitetural

Não reutilizar a lambda `desktopContent` atual na Activity externa. Ela captura estado, callbacks, launchers e operações vinculadas à MainActivity; mantê-la em um singleton criaria risco de leak, composição duplicada e chamadas a uma Activity destruída.

Usar três camadas:

1. **Estado imutável:** `DesktopUiState` / `DesktopSnapshot` em StateFlow, contendo apenas dados serializáveis/imutáveis (música, artista, letra, bloco atual, lista de blocos, busca, conexão, Bíblia, pedidos, offline, fila e estado de áudio).
2. **Comandos tipados:** `DesktopAction` sealed interface em SharedFlow ou métodos explícitos no repository. Nenhuma lambda composable nem referência a Activity deve entrar no estado.
3. **Repository de aplicação:** escopo de Application, responsável por DataStore, CloudRequestsClient, biblioteca offline/WorkManager, sincronização, Bíblia e conexão remota. Media3 continua tendo um único LocalAudioService/MediaSession.

## Fases

### Fase A — contrato de estado
- Definir `DesktopUiState` completo, sem tipos Android View/Activity e sem composable.
- Adicionar subestados de Requests, Offline Library, Bíblia, Próxima, Live e Lyrics.
- Usar IDs estáveis para músicas, pedidos e arquivos; não transportar objetos grandes de mídia no StateFlow.
- Criar reducers puros e testes para atualização de cada área.

### Fase B — comandos
- Definir ações tipadas: SelectWorkspace, UpdateLyrics, SaveLyrics, SelectBlock, SearchNext, ConnectRemote, RefreshRemote, SendRemoteCommand, LoadBibleChapter, ChangeBibleVersion, AcceptRequest, RejectRequest, DownloadOffline, DeleteOfflineCopy, PlayOffline e QueueAudio.
- Validar entrada e autorização no repository, não apenas na UI.
- A Activity externa envia ação; repository atualiza StateFlow; ambas as UIs recebem o mesmo estado.

### Fase C — extrair componentes Compose
- Mover MainPanel e telas compartilhadas para pacote `ui/workspace`.
- Tornar MainPanel uma função interna/pública do módulo que recebe `DesktopUiState` e `DesktopActionDispatcher`.
- Eliminar dependência de `MainActivity`, contextos capturados e lambdas composable vindas da composição principal.
- Manter pickers/SAF específicos em cada Activity: a UI envia pedido de seleção e recebe resultado por contrato Activity Result.

### Fase D — integrar duas Activities
- MainActivity e ExternalDesktopActivity coletam o mesmo StateFlow.
- Ambos despacham ações para o repository; nenhuma Activity é dona do estado.
- ExternalDesktopActivity continua em taskAffinity separada e pode permanecer quando MainActivity recebe ON_STOP.
- Áudio é controlado por MediaController conectado à mesma LocalAudioService.

### Fase E — validação
- Host Activity em background/finish/recreate enquanto o display externo permanece.
- Alternância de workspace e atualização de letras/Bíblia/Pedidos/offline em ambas as telas.
- Playback contínuo, seek e troca de faixa sem segundo player.
- Hot-plug, rotação, density/configuration changes, display privado e fallback Presentation.
- LeakCanary/StrictMode em debug; Macrobenchmark e JankStats em jornadas principais.
- Homologação física em aparelhos API26+ com saída externa compatível e fallback API23–25.

## Critérios de conclusão
- Nenhuma referência forte à MainActivity armazenada em objeto process-scoped.
- MainPanel compartilhado por ambas as Activities sem duplicar side effects.
- Ações essenciais funcionam mesmo com MainActivity destruída.
- 100% dos testes de estado/ações verdes; instrumentação de lifecycle e áudio verde.
- APK final validado e testado em hardware compatível.

## Pendências atuais
- Activity externa inicial usa `DesktopWorkspace` snapshot simplificado.
- `Pedidos` exibe apenas o status atual, não a lista interativa completa.
- `Biblioteca Offline` e ações avançadas ainda precisam ser conectadas ao contrato de estado/ações.
- MainPanel e telas completas ainda não foram extraídos.
- Não declarar paridade DeX completa até fechar as fases A–E.


## 04/12/2026 — Resultado confirmado da build #310

- #310 / run 47254342528 no código 32c8e0c45338e24ca029ca967f940ae602349462: SUCCESS; 24 testes instrumentados executados no emulador secundário; Kotlin compile, assembleDebug e uploads concluídos.
- Ações atuais: SelectWorkspace e StepLyricsBlock; teste typedDesktopActionsAreDeliveredWithoutRetainingUiOwners.
- A próxima fase deve remover a dupla autoridade (Activity altera snapshot e também despacha para MainActivity), criar repository Application-scoped e reducer único; em seguida portar Letras, Bíblia, Pedidos, Offline e remote control por domínio.
- Ação com efeito deve ter consumidor estável independente do estado STARTED de MainActivity. Não armazenar Activity/Context não-app/lambdas no singleton.
- Manter contratos existentes: BibleRepository cache/versões; CloudRequestStore bearer token/version/ACK; OfflineRequestStore HTTPS/MIME/integridade/TTL 7/14/30/managed path/SAF; áudio em única LocalAudioService/MediaSession.
- Contagem de testes unitários #310 ainda pendente de inspeção XML. Não declarar total agregado.
- Último progresso: 42%, não recalculado após #310; nenhum hardware homologado.

## 04/12/2026 — Primeira fatia de estado compartilhado

- Implementado reducer process-scoped para SelectWorkspace e StepLyricsBlock.
- Dispatch agora reduz o estado antes de publicar ao collector da MainActivity.
- ExternalDesktopActivity despacha ações sem escrever snapshot em paralelo.
- Próximo: migrar fonte de verdade da MainActivity para DesktopUiState e repository; não declarar Application-scoped completo ainda.


## Estado da migração — 04/12/2026

Navegação de workspace e bloco de letra avançam para reducer + StateFlow; MainActivity observa snapshot compartilhado, e ExternalDesktopActivity já consome esse estado. Isto não significa que MainPanel e todos os módulos foram migrados. Faltam DesktopRepository/Application-scoped, estado de Bíblia/Pedidos/Offline/Próxima/remote, tratamento central busy/error, migração completa de UI e testes físicos. O relatório de pesquisa open source está em `docs/ANDROID_ARCHITECTURE_OPEN_SOURCE_RESEARCH_2026-12-04.md`.


## Gate de validação #316

A implementação parcial de workspace/bloco compartilhados passou 95/95 testes em #316. Próxima etapa não é declarar migração concluída: migrar o estado local duplicado do MainActivity para DesktopRepository, em seguida letras/workspace, Bíblia, Pedidos, Offline, Próxima e remoto. Homologação física continua 0%.


## Gate #317

O fluxo de workspace/bloco passou 98/98 testes. A próxima migração estrutural é consolidar DesktopRepository/DesktopUiState e, antes disso, garantir monitor de energia/thermal compartilhado quando MainActivity está STOPPED, a Activity externa está ativa ou o áudio segue em segundo plano. Homologação física continua pendente.


## Power monitoring — lote #318

A implementação do DevicePowerRepository compartilhado foi enviada; ainda não está validada até CI #318. Depois de verde, a próxima migração estrutural será DesktopRepository/DesktopUiState e updates por domínio para impedir sobrescrita de snapshots obsoletos.
