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


## 03/12/2026 — Barramento tipado de ações iniciado

- Novo ExternalDesktopActionBus baseado em Channel BUFFERED/receiveAsFlow; não guarda Activity, Context ou lambda Compose.
- Ações já implementadas: SelectWorkspace e StepLyricsBlock. ExternalDesktopActivity despacha eventos; MainActivity coleta e atualiza o estado Compose quando está ativa.
- Teste unitário typedDesktopActionsAreDeliveredWithoutRetainingUiOwners adicionado.
- Build #310 / run 47254342528 / SHA 32c8e0c45338e24ca029ca967f940ae602349462 está em andamento na compilação Kotlin; ainda sem resultado final.
- Próxima expansão: ações tipadas para Bíblia, Pedidos, Offline Library, Lyrics e remote control, com lógica movida para repository Application-scoped.
- Progresso global permanece 42% até CI #310 e integração maior.
- HEAD antes desta atualização documental: 32c8e0c45338e24ca029ca967f940ae602349462.
