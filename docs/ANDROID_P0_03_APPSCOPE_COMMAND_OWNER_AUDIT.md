# P0-03 — Auditoria de independência da área de trabalho externa

Data: 05/12/2026  
Branch isolada: `draft/android-p0-03-appscope-command-owner-audit`  
Base funcional/documental: `5658f07682eb477c530e890fd06f80ea5d266360`

## Objetivo do requisito do usuário

A área de trabalho externa do Lyravoxen deve continuar útil mesmo quando a Activity principal do telefone for destruída, recriada ou ficar indisponível. O modo externo pertence ao Android e não deve depender de Windows, Holyrics ou Rollerix. Deve preservar o único player Media3/MediaSession.

## Estado observado no código atual

### O que já existe
- `DesktopRepository` é um StateFlow process-scoped com estado de workspace, áudio, Bíblia, Pedidos, Offline e remoto.
- `ExternalDesktopSessionStore` é uma facade de sessão e compartilha o mesmo StateFlow.
- `ExternalDesktopActivity` é independente como Activity e consome snapshots de `DesktopRepository`.
- `ExternalDesktopActivity` conecta um `MediaController` ao `LocalAudioService` existente; não cria outro ExoPlayer nem outra MediaSession.
- `ExternalDesktopActionBus` separa ações de navegação de comandos com envelope/claim/release/complete e ACK após o Job do handler.
- O bus já tem comandos para pedidos, próxima música/fila, biblioteca offline, Bíblia e controle remoto.

### Bloqueador ainda visível
- O consumidor de comandos e os handlers concretos ainda são iniciados dentro do `LaunchedEffect(Unit)` da composição da MainActivity.
- Os handlers consultam listas e estados Compose locais (`requests`, `offlineCopies`, `bibleBooks`, status/busy e funções de tela) e dependem de stores/clientes capturados pela MainActivity.
- A Activity externa não é dona do processamento dos comandos; ela publica comandos e aguarda a MainActivity consumi-los.
- Se MainActivity apenas entrar em STOPPED, a composição pode continuar ativa e o consumidor pode continuar vivo; isso não equivale a independência. Se MainActivity for destruída enquanto ExternalDesktopActivity permanece, o consumidor e as dependências locais podem desaparecer.
- Portanto, o requisito “Activity externa continua após a principal ser destruída” não está comprovado pelo desenho atual.

## Arquitetura proposta para o próximo lote

Criar um grafo manual de dependências no escopo do processo usando apenas `applicationContext`, sem adicionar framework DI desnecessário:

1. `LyravoxenApplication` (ou inicializador equivalente) cria uma única instância de `LyravoxenAppGraph`.
2. `LyravoxenAppGraph` mantém os stores/repositories já existentes: `AndroidLibraryStore`, `CloudRequestStore`, `OfflineRequestStore`, `PreparedNextSongStore`, `BibleRepository`, vaults Keystore e executor remoto. Reutilizar instâncias e formatos; não criar cópias paralelas dos dados.
3. `DesktopCommandCoordinator` é process-scoped e consome `ExternalDesktopActionBus` independentemente de qualquer Activity. Move os handlers e readiness para serviços/repos que não capturem composables, Views, Activity ou Context não-app.
4. `DesktopRepository` publica estados por domínio após leitura/commit bem-sucedido; handlers retornam `Job`/resultado explícito e só confirmam envelope após operação terminar.
5. `MainActivity` e `ExternalDesktopActivity` tornam-se clientes de `DesktopRepository.state` e despacham comandos. Podem ser destruídas/recriadas sem perder o consumidor do processo.
6. SAF Activity Result continua sendo responsabilidade da Activity que abriu o picker; o processo recebe somente resultado serializável/URI e persiste permissões quando aplicável. Nunca guardar lambda de callback ou Activity no singleton.
7. O player permanece exclusivamente em `LocalAudioService` e MediaSession única; o coordenador usa APIs de player já existentes, sem instanciar player.

## Semântica e riscos
- Manter a garantia atual de entrega at-least-once durante a vida do processo; não prometer exactly-once ou recuperação após process death sem persistência adicional.
- Operações não idempotentes precisam de chave de deduplicação persistente ou desenho naturalmente idempotente antes de mover o handler.
- Nunca ACK se o Job falhar ou for cancelado; liberar claim para reentrega.
- Readiness deve ser publicada pelos próprios repositories depois de leitura estrita bem-sucedida. Erro de catálogo não pode desbloquear comandos com lista vazia.
- Erros devem ser estados de domínio, não mensagens guardadas apenas em Compose.
- Nunca apagar áudio/arquivo ou alterar fila Media3 como efeito colateral de atualização de workspace.
- Não mover launchers SAF para singleton; picker é Activity-scoped.

## Lotes e gates propostos

### Lote A — processo e estado independente
- Criar `LyravoxenAppGraph`/inicialização de processo.
- Mover criação de stores e `DesktopCommandCoordinator` para esse grafo.
- Coordenador inicia uma única vez, cancela apenas no fim do processo e não depende de lifecycle STARTED da MainActivity.
- Manter bus atual, readiness e semântica de ACK.
- Testes unitários: inicialização única; readiness estrita; cancelamento libera claim; falha não ACK; concorrência; reentrega.
- Instrumentação: destruir MainActivity mantendo ExternalDesktopActivity viva; confirmar que o comando é processado e estado atualizado.

### Lote B — migrar handlers por domínio
- Primeiro Pedidos e Biblioteca Offline: abrir/prepare/add/save offline/play/remove/refresh; stores existentes e resultados explícitos.
- Depois Bíblia: carregar livros/capítulos/versões.
- Depois controle remoto: readiness, token/PIN vault, execução e ACK.
- Migrar estados busy/status/listas para `DesktopRepository`; nenhuma UI pode ser a única proprietária de estado usado por outra Activity.
- Testes instrumentados para cada comando, Activity recriada, operação em andamento, erro/cancelamento e idempotência.
- Validar playback contínuo e fila no mesmo MediaSession.

## Matriz de aceitação
- [ ] MainActivity destruída; ExternalDesktopActivity permanece e recebe novo estado.
- [ ] MainActivity recriada; não inicia segundo consumidor nem duplica comandos.
- [ ] Pedidos externos abrem/adicionam/preparam/salvam sem depender de listas Compose antigas.
- [ ] Offline play/remove/refresh operam no mesmo catálogo e preservam arquivos em falha de readback.
- [ ] Bíblia carrega e troca versão com MainActivity destruída.
- [ ] Remote control aguarda readiness e não confirma comando antes do ACK real.
- [ ] CancellationException propaga; envelope é liberado, não perdido.
- [ ] Nenhum Activity/Context de UI/lambda Compose armazenado no grafo process-scoped.
- [ ] Um único LocalAudioService/MediaSession/ExoPlayer; áudio não interrompe ao recriar Activities.
- [ ] CI unitária + instrumentada API35; teste adicional API36 onde aplicável; APK do mesmo SHA e hash/ABIs verificados.
- [ ] Homologação física separada: monitor/adapter compatível, hot-plug, retorno do app e aparelho de baixo desempenho.

## Limites explícitos
- Emulador não comprova DP Alt Mode, HDMI/VGA, DisplayLink, compatibilidade por modelo/variante nem comportamento OEM.
- Não inferir saída de vídeo apenas de USB-C ou USB Host.
- Não declarar DeX completo até MainPanel/telas interativas compartilhadas, lifecycle, comandos e hardware físico passarem pelos gates.

## Estado e autorização
Este documento é auditoria/preparação do próximo fluxo, não implementação nem aprovação de merge. Não tem peso percentual pré-registrado e não recebe crédito. O PR #15/P2-11 permanece a etapa em andamento; não misturar os dois escopos no mesmo PR.

## Confirmação adicional do ponto de entrada Android

- `android/app/src/main/AndroidManifest.xml` não declara `android:name` no elemento `<application>`; não foi localizada classe Application customizada na árvore do projeto.
- A proposta de AppGraph pode, portanto, adicionar `LyravoxenApplication : Application` e registrar `android:name=".LyravoxenApplication"`, desde que a inicialização seja idempotente e use somente `applicationContext`. Antes de adicionar, procurar novamente classe Application e flavors/manifests em todos os source sets.
- O Application deve inicializar coordenador process-scoped; não deve abrir Activity, criar UI, chamar SAF picker, iniciar áudio automaticamente nem armazenar referências de Activity.

## Dependências locais confirmadas para extração

A composição da MainActivity cria com `remember`: `RemoteControlClient`, `RemoteControlCommandExecutor`, `CloudRequestStore`, `PreparedNextSongStore`, `ExternalDesktopCommandReadiness`, `ExternalDesktopCommandConsumer`, `OfflineRequestStore`, `CloudRequestsClient`, `BibleRepository`, além de mutexes/vaults e estados de UI. A prontidão de Requests é marcada após `requestStore.all()`; Offline após `purgeExpired()+allStrict()`; Remote após settings/PIN carregados. Essas condições devem migrar para repositories/coordinator de processo, não ser recriadas em cada composição.

Handlers que precisam sair do escopo de UI: `openRequest`, `prepareRequestAsNext`, `addRequestToQueue`, `saveRequestOffline`, `playOfflineCopy`, `removeOfflineCopy`, `refreshOfflineLibrary`, `loadBibleBooks`, `loadBibleChapterBySlug`, `selectBibleVersion` e `sendRemote`. A implementação deve preservar os mesmos stores e políticas atuais, mas trocar callbacks de UI por resultados tipados/StateFlow.

## Dependências de domínio e efeitos de UI — revisão de handlers

- `openRequest` usa `Intent.ACTION_VIEW`: não deve virar side effect invisível em Application. O coordenador valida o pedido e publica um efeito/evento de navegação com URI validada; Activity externa ativa consome o evento e abre o intent com tratamento de lifecycle. Não persistir URI não validada.
- `prepareRequestAsNext` e `addRequestToQueue` dependem de `address` e `pin` guardados em estado Compose local. Migrar origem para `AndroidSettingsRepository`/vault Keystore e fornecer snapshot mínimo ao serviço remoto; não copiar PIN para `DesktopUiState`, logs ou eventos.
- `saveRequestOffline`/refresh/remove dependem de `OfflineRequestStore`, TTL e leitura estrita; mover para serviço de domínio que publica catálogo/status somente após commit + readback. Manter `offlineBusyId` como estado de domínio, não estado local.
- `playOfflineCopy` e `removeOfflineCopy` acessam `audioController` da MainActivity. Criar gateway process-scoped para obter `MediaController` da mesma `LocalAudioService` via SessionToken; jamais criar ExoPlayer ou MediaSession adicional. A remoção deve preservar política de não remover faixa que está tocando sem pausa.
- Bíblia é relativamente isolada: `BibleRepository` + estado version/book/chapter/busy devem migrar para repository de domínio, sem Activity.
- ACK do bus deve aguardar Job real; efeitos de UI (abrir URL, abrir picker SAF, mensagens de tela) precisam ser separados de operações de domínio e publicados por canais/estado serializável.

## Decisões tecnológicas recomendadas para implementação

- Usar `Application` + grafo manual de dependências; evitar framework DI novo para este escopo e reutilizar stores já existentes.
- Coordenador com `CoroutineScope(SupervisorJob() + Dispatchers.Default)` pertencente ao grafo de processo. Não usar `lifecycleScope` de Activity nem `ProcessLifecycleOwner` como owner do consumidor: o modo externo pode continuar quando a Activity principal não está visível.
- `StateFlow` para estado persistente/atual; `SharedFlow` ou canal com replay/consumo definido para efeitos transitórios de UI (por exemplo abrir URL). Não colocar Intent, Activity, lambda ou PIN no estado público.
- `MediaController` com `SessionToken(applicationContext, ComponentName(applicationContext, LocalAudioService::class.java))` para operações de áudio; o serviço atual continua único dono do ExoPlayer/MediaSession.
- Manter stores de arquivo/SharedPreferences/Keystore existentes; não adicionar Room/DataStore só para mover handlers se os requisitos de consistência puderem ser atendidos pelas abstrações atuais. Se a fila de comandos precisar sobreviver a process death, aí sim avaliar persistência atômica (DataStore/Room) e pré-registrar novo escopo.
- Não usar WorkManager para comandos interativos de UI/controle remoto: ele é adequado para trabalho deferido/garantido, não para ações que exigem resposta imediata do desktop externo.
- Não prometer exactly-once. O bus atual é at-least-once dentro do processo; operações remotas precisam reconhecer ACK e deduplicação quando disponível. Persistência após process death é decisão separada.

## Cobertura de bus existente — não duplicar testes

A suíte `ExternalDesktopActionBusTest` já cobre cinco casos: release/reentrega após recriação, claim sem entrega concorrente, ACK somente após Job completar, falha de Job sem ACK e cancelamento do consumidor liberando envelope para recriação. O lote P0-03 deve estender esta suíte com inicialização idempotente do coordenador process-scoped, owner Application, destruição da MainActivity com Activity externa ativa, ausência de dois consumidores e nenhum ACK duplicado; preservar os cinco testes existentes.

## Limite de compatibilidade por API — não prometer paridade falsa

- API26+ pode usar `ExternalDesktopActivity` em display secundário quando o aparelho expõe `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS` e o display passa a policy de elegibilidade. É o caminho que pode manter uma Activity externa independente da MainActivity.
- API23–25 usa `Presentation` como fallback. Ela é hospedada/gerenciada pelo host Activity; não deve ser descrita como Activity externa autônoma nem como garantia de sobrevivência à destruição do host. Se MainActivity for destruída, o fallback Presentation deve fechar com segurança e o telefone mantém a UI principal.
- Em todos os níveis, não inferir DP Alt Mode/HDMI/VGA/DisplayLink apenas de USB-C/USB Host; a saída física depende de hardware/driver/variante e exige homologação.
- A meta de compatibilidade deve distinguir: (A) modo externo independente API26+ quando o hardware/feature permite; (B) apresentação espelhada/fallback API23–25, vinculada ao host; (C) aparelhos sem display secundário, experiência de telefone sem falha.

## Lacuna específica nos testes atuais de lifecycle

`ExternalDesktopControllerInstrumentedTest.externalDesktopFollowsSecondaryDisplayAndHostLifecycle` já simula display secundário, move o host task para background e confirma que ExternalDesktopActivity permanece se display continua válido (ou que Presentation fecha/migra corretamente). Isso não é o mesmo que finalizar/destruir a MainActivity. O teste P0-03 precisa explicitamente chamar `finish()`/destruir MainActivity mantendo o display e ExternalDesktopActivity ativos, enviar comando real pelo bus e verificar atualização/ACK sem consumidor da Activity principal. Para Presentation API23–25, esperar fechamento controlado, não sobrevivência.


## Lote P0-03A — AppGraph process-scoped inicial (05/12/2026)

Implementação inicial preparada em branch isolada `draft/android-p0-03-appgraph-process-scope`, commit `923887c40800decc4dbdc46fbd1f6c9a7137c4f8`.

- Adiciona `LyravoxenApplication : Application` e registra `android:name` no Manifest.
- Adiciona `LyravoxenAppGraph` manual, sem framework DI, criado uma vez no processo e usando apenas `applicationContext`.
- Migra para dependências estáveis do grafo: AndroidLibraryStore, AndroidSettingsRepository, RequestTokenVault, RemoteControlPinVault, CloudRequestStore, PreparedNextSongStore, OfflineRequestStore, CloudRequestsClient, BibleRepository, RemoteControlClient, RemoteControlCommandExecutor, ExternalDesktopCommandReadiness/Consumer e requestSyncMutex.
- MainActivity/Compose passam a consultar o grafo; estado de UI continua no Compose. Nenhum Activity, View, Intent, PIN, callback ou lambda Compose é armazenado no AppGraph.
- Um único RemoteControlCommandExecutor/mutex e as mesmas stores são reutilizados após recriação de Activity; o AppGraph não cria player, MediaSession ou serviço de áudio.
- Teste instrumentado `LyravoxenAppGraphInstrumentedTest` verifica a Application declarada no Manifest e identidade estável das dependências.

**Limite deliberado desta etapa:** o consumidor real e seus handlers ainda são iniciados no LaunchedEffect da MainActivity e continuam capturando estado/callbacks de UI. Portanto P0-03 não está concluído. Próxima etapa: extrair handlers de domínio para `DesktopCommandCoordinator` process-scoped, separar efeitos de UI (open URL/SAF) em eventos tipados, e só depois mover o loop de consumo para CoroutineScope(SupervisorJob()+Dispatchers.Default) da Application. Não prometer sobrevivência de API23–25 Presentation à destruição do host. Preservar os cinco testes atuais de ExternalDesktopActionBus.

CI, APK e testes ainda não validados para o commit 923887c...; não declarar esta etapa aprovada até executar e auditar o run completo.
