# Arquitetura proposta — Activity própria no display externo

**Data:** 04/12/2026  
**Estado:** especificação técnica para a próxima etapa; ainda não implementada nem aprovada por CI.  
**Escopo:** Android-only, sem alterações Windows/PC, `main` ou merge.

## Problema observado no código atual

`ExternalDesktopController` cria uma `Presentation` para o display secundário e observa o lifecycle da Activity host. Em `Activity.ON_STOP`, fecha a Presentation. O teste instrumentado confirma esse contrato. Isso é adequado como fallback compatível, mas não atende ao requisito de manter o desktop Lyravoxen no monitor enquanto o usuário alterna para outros apps ou continua usando o telefone.

## Caminho técnico para API 26+

1. Verificar `PackageManager.FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`; não presumir suporte pelo simples fato de existir HDMI/USB-C.
2. Selecionar display público, válido, ligado e diferente do display da Activity host.
3. Criar Intent explícito para `ExternalDesktopActivity`, não exportada, com `ActivityOptions.makeBasic().setLaunchDisplayId(displayId)`.
4. API 29+: chamar `ActivityManager.isActivityStartAllowedOnDisplay(context, displayId, intent)` antes de iniciar; capturar `SecurityException`, `ActivityNotFoundException` e falhas OEM.
5. API 26–28: método `setLaunchDisplayId` existe, mas não há o mesmo preflight público API29; usar tentativa protegida e fallback Presentation em qualquer recusa.
6. A Activity externa deve ter lifecycle próprio, resizeable, UI adaptativa, JankStats na própria Window, e fechar ao remover/inutilizar o display.
7. Não fechar a Activity externa apenas porque MainActivity recebeu `ON_STOP`. A gestão de display deve ser process-scoped/idempotente e responder a hotplug; fechar por ação explícita do usuário, remoção de display ou encerramento real da sessão.
8. API 23–25: manter a Presentation atual, com a limitação de lifecycle documentada. Não elevar minSdk.

## Estado compartilhado — requisito de arquitetura

Não passar uma lambda Composable capturando estado de MainActivity para a Activity externa. Isso cria acoplamento e risco de referência à Activity destruída.

Criar uma camada de sessão process-scoped (repository/ViewModel compartilhado) com:
- `StateFlow<DesktopSnapshot>` para aba, música, intérprete, letras/blocos, Bíblia, pedidos e estado de áudio;
- eventos tipados de UI (trocar aba, bloco anterior/próximo, play/pause, faixa anterior/próxima);
- callbacks/eventos consumidos por um único owner da sessão;
- atualização imutável/coalescida do snapshot, sem polling de UI;
- persistência apenas dos dados necessários à recuperação, não de credenciais ou conteúdo sensível desnecessário.

A Activity externa observa o StateFlow e emite eventos; MainActivity continua sendo a tela de controle. Se MainActivity for recriada, o repository mantém o último estado e reconecta o owner sem duplicar listeners.

## Áudio

- `LocalAudioService` continua como único proprietário do ExoPlayer e MediaSession.
- MainActivity e ExternalDesktopActivity criam MediaController para a mesma SessionToken; nunca criar outro ExoPlayer na Activity externa.
- Playback deve continuar durante troca de Activity/display e background, respeitando foreground service e políticas de áudio do Android.
- A UI externa apenas envia comandos e observa estado.

## Fallback e compatibilidade

- API 26+ com feature e autorização de display: Activity própria.
- API 26+ sem feature ou com restrição OEM/security: Presentation fallback, sem alegar independência.
- API 23–25: Presentation.
- Se o Android não expuser display secundário, não existe como criar HDMI por software; informar que o hardware/transporte não foi reconhecido.
- DP Alt Mode continua dependente do modelo, SoC, firmware e dock. USB Host não gera sinal DisplayPort.
- DisplayLink Direct não será integrado sem autorização escrita para runtime/redistribuição e custos.

## Testes obrigatórios

### Unitários
- Política de seleção do display; display host nunca escolhido.
- feature ausente/API <26 → Presentation.
- API26+ feature presente → tentativa Activity.
- API29+ bloqueio por `isActivityStartAllowedOnDisplay` → fallback seguro.
- display removido, inválido, desligado ou trocado → encerrar/reavaliar sem duplicar Activity.
- chamadas repetidas start/stop/toggle → idempotência.
- reconexão após Activity host recriada → um owner, um MediaController por UI, uma MediaSession.

### Instrumentados
- Testar a política de Activity em display público/suportado pelo emulador ou hardware; overlay privado do teste de Presentation não prova permissão de lançamento de Activity.
- Iniciar Activity no display secundário; verificar displayId.
- Colocar MainActivity em background/ON_STOP; Activity externa continua visível e recebe input.
- Navegar no telefone enquanto monitor externo continua atualizando.
- Remover/reconectar display; verificar encerramento/recuperação.
- Áudio ativo durante troca de Activity e tela; confirmar mesma sessão/player.
- FrameHealth/JankStats inicia e encerra no lifecycle da Activity externa.
- API23/25 fallback Presentation permanece aprovado.

### Homologação física
- Aparelhos com DP Alt Mode documentado e variantes exatas.
- Samsung DeX/Ready For e demais OEMs somente como ambientes; não assumir API/feature uniforme.
- Testar dock PD, HDMI/DP, 720p/1080p, teclado/mouse, sleep/wake, hotplug e áudio 30–60 min.

## Fontes oficiais consultadas

- `ActivityOptions.setLaunchDisplayId(int)`, API 26, e condição de `FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS`: https://developer.android.com/reference/android/app/ActivityOptions
- Política de lançamento em múltiplos displays e restrições de segurança; Android 10+ `isActivityStartAllowedOnDisplay`: https://source.android.com/docs/core/display/multi_display/activity-launch
- Teste de ambientes multi-display AOSP: https://source.android.com/docs/core/display/multi_display/testing-dev-environment
- Multi-window Android: https://developer.android.com/develop/ui/views/layout/support-multi-window-mode
- MediaSessionService/background playback: https://developer.android.com/media/media3/session/background-playback

## Decisão e status

Esta é a arquitetura recomendada para satisfazer o requisito de independência. Não foi implementada ainda. A próxima alteração de código deve começar pela política pura/testável e o repository de sessão; só depois adicionar Activity/Manifest e integrar controller. Não migrar tudo de uma vez e não remover Presentation até a Activity externa ter CI e teste de fallback verde.


## 03/12/2026 — Activity externa integrada em código; CI #302 pendente

## Implementação inicial adicionada (ainda aguardando CI #302)

- ExternalDesktopActivity registrada como não exportada, resizeable, singleTop e com taskAffinity exclusiva.
- ExternalDisplayLaunchPolicy decide entre Activity secundária e Presentation. O controller consulta FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS; API29+ usa ActivityManager instance method isActivityStartAllowedOnDisplay; qualquer recusa/erro volta para Presentation.
- A Activity identifica o display com API30+ Activity.display e fallback WindowManager.defaultDisplay em API26–29.
- ExternalDesktopSessionStore guarda DesktopSnapshot em StateFlow, display ativo/pendente, close request e fechamento manual.
- ExternalDesktopActivity conecta MediaController à LocalAudioService já existente; não instancia ExoPlayer nem MediaSession.
- DisplayListener encerra Activity ao remover ou desligar o display; JankStats/FrameHealthMonitor segue onStart/onStop.
- A primeira UI independente é DesktopWorkspace baseada em snapshot. Ainda é necessário extrair/migrar o MainPanel completo para UI compartilhada orientada ao estado, sem reter lambda Compose capturando MainActivity.
- CI #300: Kotlin compile SUCCESS; instrumentação ainda pendente na consulta. #301 e #302 ainda pendentes. Sem validação física.


## 03/12/2026 — Build #305 aprovada e Kotlin 2.4 validado na compilação

## Validação automatizada
Build #305 passou 91/91 (67 unitários + 24 instrumentados), incluindo o teste que aceita Activity secundária quando permitida e Presentation fallback quando negada. O teste confirma que a Activity externa permanece quando o host do telefone vai para background e encerra após remoção do display.

## Estado atual e limites
- A Activity é independente do lifecycle do MainActivity e usa taskAffinity própria.
- O áudio é controlado por MediaController conectado à sessão LocalAudioService existente.
- O snapshot e comandos de UI são process-scoped; o conteúdo renderizado é DesktopWorkspace simplificado.
- O MainPanel completo ainda não foi extraído para UI compartilhada; não declarar paridade completa.
- #308 está validando Kotlin/Compose 2.4.0 e instalação resiliente do Emulator; instrumentação pendente.
- Nenhum monitor físico foi testado nesta etapa.


## 03/12/2026 — Build #308 aprovada; toolchain e instrumentação verdes

## Validação #308
- 91/91 testes passaram; 67 unitários + 24 instrumentados; zero falhas/erros/ignorados.
- APK e relatórios publicados.
- Toolchain Kotlin/Compose 2.4.0 eliminou os avisos D8 de metadata: zero warnings do tipo parsing/rewrite em #308, contra 1.269 em #305.
- Retry de instalação do Emulator passou.

## Próxima etapa
Migrar o MainPanel avançado para arquitetura state-driven conforme docs/ANDROID_EXTERNAL_DESKTOP_UI_MIGRATION.md. Não reter lambda Compose da MainActivity. Depois completar Pedidos/Offline e homologar em aparelhos reais.


## 03/12/2026 — Barramento tipado de ações iniciado

- Novo ExternalDesktopActionBus baseado em Channel BUFFERED/receiveAsFlow; não guarda Activity, Context ou lambda Compose.
- Ações já implementadas: SelectWorkspace e StepLyricsBlock. ExternalDesktopActivity despacha eventos; MainActivity coleta e atualiza o estado Compose quando está ativa.
- Teste unitário typedDesktopActionsAreDeliveredWithoutRetainingUiOwners adicionado.
- Build #310 / run 47254342528 / SHA 32c8e0c45338e24ca029ca967f940ae602349462 está em andamento na compilação Kotlin; ainda sem resultado final.
- Próxima expansão: ações tipadas para Bíblia, Pedidos, Offline Library, Lyrics e remote control, com lógica movida para repository Application-scoped.
- Progresso global permanece 42% até CI #310 e integração maior.
- HEAD antes desta atualização documental: 32c8e0c45338e24ca029ca967f940ae602349462.

## 04/12/2026 — Ações tipadas #310 e evolução

#310 confirmou o barramento Channel BUFFERED/receiveAsFlow com `SelectWorkspace` e `StepLyricsBlock`. A Activity externa ainda atualiza o store diretamente e dispara o evento; isso deve migrar para chamadas em um DesktopRepository process/Application-scoped como autoridade única. Ações com efeitos (Bíblia, Pedidos, Offline, Remote) não podem depender de um collector da MainActivity; repository deve ser o consumidor estável e sobreviver ao lifecycle das duas Activities.

Contrato sugerido por domínio (nomes são proposta arquitetural, não APIs já implementadas): Workspace.Select; Lyrics.StepBlock/SelectBlock/Update; Bible.LoadBooks/LoadChapter/ChangeVersion; Requests.Refresh/Accept/Reject; Offline.Refresh/Download/Import/Remove/Play; Remote.Connect/Refresh/Send. Operações de rede/arquivo devem ser IO e os estados Busy/Error expostos no DesktopUiState. Validar o conteúdo e as permissões no repository, não na camada visual. Não armazenar PIN/token em DesktopUiState nem registrar secrets em logs.

## 04/12/2026 — Reducer de ações externas (código aguardando CI)

O commit `d999ede31039b9a75b069b0c79de952f44b7babe` adiciona `ExternalDesktopSessionStore.reduce` para seleção de workspace e navegação de blocos. O barramento aplica o reducer no processo antes de publicar ao collector da MainActivity. A Activity externa não muta mais diretamente o snapshot para esses comandos. Isso corrige a perda de interação da tela externa quando MainActivity está STOPPED para as duas ações atuais. Não é ainda a migração completa: a UI principal mantém estado Compose local e os domínios Bible/Requests/Offline/Remote ainda precisam ser movidos para repository estável.


## Atualização arquitetural 04/12/2026

O canal buffered foi removido como transporte principal após falha reproduzível por evento residual entre consumidores. `ExternalDesktopActionBus` agora aplica comandos tipados diretamente no reducer de `ExternalDesktopSessionStore`; `snapshot` StateFlow é observável por MainActivity e ExternalDesktopActivity. Não armazena Activity/Context visual. Ainda é uma etapa intermediária: o próximo passo é extrair `DesktopRepository` e `DesktopUiState` abrangente Application-scoped, centralizar operações e remover estado duplicado. A única autoridade de áudio segue LocalAudioService/MediaSession/ExoPlayer.


## Auditoria de energia e frame health — 04/12/2026

JankStats é monitorado por Window em MainActivity, ExternalDesktopActivity e Presentation fallback. AndroidPowerMonitor, porém, está ligado à MainActivity; se ela para enquanto a Activity externa permanece ativa, o monitor térmico/bateria pode desligar. Criar DevicePowerRepository process-scoped com um único AndroidPowerMonitor, StateFlow e consumidores lifecycle-aware/ref-counted. A Activity externa deve continuar recebendo estado térmico sem duplicar listeners. DevicePowerPolicy atualmente só altera polling de pedidos; ainda não aplica redução visual nem adiamento de tarefas não essenciais. Preservar áudio e comandos ao vivo.


## Validação #316 — 04/12/2026

A arquitetura parcial de ações tipadas + StateFlow passou em build completa: 71 unitários e 24 instrumentados, inclusive teste de display secundário. Ainda falta consolidar DesktopRepository/ DesktopUiState, impedir sobrescrita por snapshots obsoletos e compartilhar monitor térmico/bateria entre MainActivity e ExternalDesktopActivity.


## Validação #317

Build #317 passou 98/98 testes, incluindo display secundário. Reducer é atômico e overflow-safe. A próxima lacuna é compartilhar AndroidPowerMonitor entre MainActivity, ExternalDesktopActivity e LocalAudioService com um único listener e ref-count; a consolidação de DesktopRepository ainda está pendente.


## Monitor compartilhado implementado — aguardando #318

DevicePowerRepository process-scoped e PowerMonitorLeaseCounter foram adicionados. MainActivity, ExternalDesktopActivity e LocalAudioService (durante isPlaying) adquirem leases sobre um único AndroidPowerMonitor. O estado térmico continua monitorado quando o telefone vai para STOPPED e o display externo permanece ativo; playback em segundo plano também mantém o monitor. CI #318 pendente.


## Desktop shell / lançamento de aplicativos externos — lote #320

O desktop shell ganha app drawer e busca a partir de PackageManager MAIN/LAUNCHER. Lançamento para o display externo usa API pública ActivityOptions.setLaunchDisplayId (API26+) e preflight ActivityManager.isActivityStartAllowedOnDisplay (API29+), sempre condicionado a FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS. Android WindowManager continua gerindo tasks/janelas e segurança; o app não cria overlays para simular outras janelas. API23–25 segue Presentation. #320 aguarda CI; verificar manifest queries e instrumentação.
