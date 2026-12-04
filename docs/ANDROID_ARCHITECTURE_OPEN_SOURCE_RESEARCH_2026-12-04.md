# Lyravoxen Android — Arquitetura, pesquisa open source e aceleração

**Data:** 04/12/2026  
**Branch:** `feature/android-foundation`  
**Escopo:** Android APK, desktop externo independente, estabilidade, áudio e compatibilidade com aparelhos modestos.  
**Regra:** não alterar `main`, não misturar Windows, não introduzir serviço pago sem aprovação e não reduzir testes para acelerar CI.

## 1. Estado validado no início deste checkpoint

- Build #310 — sucesso, código `32c8e0c45338e24ca029ca967f940ae602349462`.
- APK #310 SHA-256: `d218b75aad431c8506191ff1af42da03eae8436c3a14c9b0fd968c9035c5cb61`.
- Relatórios #310 reextraídos: 68 testes unitários + 24 instrumentados = 92, todos aprovados (0 falhas, 0 erros, 0 ignorados).
- Build #311 — falhou na etapa agregada de compilação/testes, mas a compilação Kotlin passou. O relatório foi baixado e analisado: 70 testes unitários, 69 aprovados, 1 falha, 0 erros e 0 ignorados. A falha foi `typedDesktopActionsAreDeliveredWithoutRetainingUiOwners`: o Channel recebeu `StepLyricsBlock(delta=1)` residual quando o teste esperava `SelectWorkspace("Bíblia")`. Isso demonstrou que o canal buffered podia preservar eventos entre consumidores/testes sem identidade de sessão.
- Build #311 não chegou aos testes instrumentados nem à geração do APK.
- Artefato de relatórios #311: ID `15804995758`, SHA-256 `28444ab8ede431fd0bc1777b3b0bed97c1bd4569b3cb1f00a44e454f76c5e099`, expira em 18/12/2026.

## 2. Código alterado nesta etapa

Commits na branch:
- `d999ede31039b9a75b069b0c79de952f44b7babe` — reducer process-scoped para seleção de workspace e avanço de bloco.
- `350e1e4375045d7dca3dfaa05a646a13d4eba721` — comandos tipados deixam de depender de Channel buffered; StateFlow é a via de entrega durável.
- `5bc60bb0755a226147561dab2c067bc7a85d6d21` — MainActivity passa a observar o snapshot compartilhado.
- `9aa5d372e1ea9206870fbd016176b82cb3367c34` — testes atualizados para estado compartilhado e limites.
- `18044ad9f3424f93a320228279cecc7e48b7aece` — correção do import de ExternalDesktopSessionStore; HEAD de código conhecido neste checkpoint.

### Comportamento implementado
- `ExternalDesktopActionBus.dispatch()` encaminha comandos tipados diretamente ao reducer process-scoped.
- `ExternalDesktopSessionStore.snapshot` (`StateFlow<DesktopSnapshot>`) passa a ser a fonte compartilhada observável.
- MainActivity observa o estado compartilhado mesmo quando não há evento enfileirado; sincroniza workspace, bloco ativo e texto projetado.
- ExternalDesktopActivity segue consumindo o snapshot e aplicando comandos pelo reducer.
- Áudio continua fora desse estado: a única autoridade de reprodução permanece `LocalAudioService` / MediaSession / ExoPlayer.
- Testes adicionados/reescritos: coletor tardio, emissão de estado, avanço de bloco sem MainActivity, limites de índice, ciclo de vida e fechamento manual.

### Limites ainda existentes
- Isto ainda NÃO é um DesktopRepository completo com estado imutável abrangente, operações assíncronas, busy/error e escopos de aplicação.
- MainActivity ainda possui estado Compose local amplo e lógica de negócio concentrada em um arquivo grande.
- ExternalDesktopController ainda possui callbacks e estado próprio para Presentation fallback.
- A sincronização bidirecional integral de Bíblia, Pedidos, Offline, Próxima e controles remotos ainda não está migrada.
- A mudança mais recente precisa de CI verde antes de ser considerada concluída.

## 3. Build de validação atual

- Build #315 — run `47256821876`, commit `18044ad9f3424f93a320228279cecc7e48b7aece`, cancelada antes de concluir por correção adicional do teste.
- Build #316 — run `47257311688`, commit `f6843a2f65c2bf53028d90c7184f54638129be67`, em andamento.
- URL: https://github.com/jabesguitar/Lyravoxen/actions/runs/47256821876
- Status no momento deste checkpoint: em andamento.
- As builds #312, #313 e #314 foram canceladas porque commits sucessivos na mesma branch dispararam execuções substituídas; #315 é a execução relevante para o HEAD atual.
- Não declarar aprovação, APK ou testes instrumentados antes do resultado final da #315.

## 4. Pesquisa open source e decisões tecnológicas

A pesquisa deve orientar implementação por evidência, não adição indiscriminada de dependências.

### 4.1 Referências prioritárias
1. **Android official performance samples** — https://github.com/android/performance-samples  
   Exemplos de Macrobenchmark, Microbenchmark, JankStats, recomposition tracing, Perfetto e geração de Baseline Profiles. Licença Apache-2.0. Usar como padrão para medir cold start, navegação, rolagem, composição e jank.
2. **Android adaptive apps samples** — https://github.com/android/adaptive-apps-samples  
   Referência para layouts adaptáveis em telefone, tablet, desktop windowing e diferentes tamanhos de tela. Reaproveitar princípios de UI adaptativa, sem confundir WindowManager/foldables com API de monitor externo.
3. **Android platform samples — WindowManager** — https://github.com/android/platform-samples/tree/main/samples/user-interface/windowmanager  
   Referência de integração Jetpack WindowManager. Útil para postura/foldables e janelas; não substitui DisplayManager, Presentation ou ActivityOptions.setLaunchDisplayId.
4. **Digi Secondary Display sample** — https://github.com/digi-embedded/android-sample-secondarydisplay  
   Exemplo focado em controlar conteúdo em display secundário via APIs nativas. É antigo e voltado a hardware SBC específico; usar apenas como referência conceitual, nunca copiar sem revalidar APIs e licença.
5. **ScreenMaster** — https://github.com/Inokinoki/ScreenMaster  
   Referência comunitária de DisplayManager, ActivityOptions.setLaunchDisplayId e multi-display. Auditar licença, compatibilidade e comportamento real antes de aproveitar código.
6. **AndroidX Media3** — https://github.com/androidx/media  
   Fonte primária para MediaSessionService, MediaController e ExoPlayer. A documentação do Media3 recomenda normalmente um único serviço de sessão por app. Preservar a arquitetura de player único.
7. **Microsoft Surface Duo samples** — https://github.com/microsoft/surface-duo-window-manager-samples  
   Exemplos de dual-screen/foldable com WindowManager. Aplicar apenas conceitos de adaptação de layout, não assumir que cria HDMI ou desktop externo.

### 4.2 Documentação oficial que orienta decisões
- Android architecture recommendations: https://developer.android.com/topic/architecture/recommendations
- WindowManager / Presentation: https://developer.android.com/reference/android/view/WindowManager
- Macrobenchmark: https://developer.android.com/topic/performance/benchmarking/macrobenchmark-overview
- Baseline Profiles: https://developer.android.com/codelabs/android-baseline-profiles-improve
- Media3 MediaSessionService: https://developer.android.com/reference/androidx/media3/session/MediaSessionService

### 4.3 Estratégia de estabilidade e desempenho
- Macrobenchmark em build próxima de release para startup, troca de abas, atualização de letra, scrolling e interação com monitor.
- Baseline Profile só depois de journeys estáveis e medição comparativa; não alegar ganho sem benchmark.
- JankStats e Perfetto para frame timing, frozen frames, main-thread stalls e recomposição.
- StrictMode somente em debug; manter verificação de I/O/rede na main thread.
- WorkManager para limpeza offline periódica e tarefas adiáveis; não usar para playback contínuo nem para polling em intervalos abaixo do mínimo do sistema.
- LeakCanary apenas em debug/testes, nunca no APK release.
- Testes de memória, lifecycle, hot-plug, display desligado, retorno de Activity, áudio durante troca de display e thermal throttling.
- Não manter Activity, View, Context visual, callbacks de Composable ou Presentation em singletons/repositórios.
- Operações de rede/arquivos em Dispatchers.IO; CPU pesada em Default; atualização de UI via StateFlow e coleta lifecycle-aware.
- Não adicionar Firebase, serviços de analytics ou crash reporting pagos/externos sem autorização.

## 5. Arquitetura alvo

### 5.1 Estado compartilhado
Criar `DesktopRepository` com escopo de processo/Application, contendo:
- `StateFlow<DesktopUiState>` imutável;
- reducer único de intents tipadas;
- estado de navegação/workspace;
- conteúdo de letra e índice de bloco;
- referência e texto bíblico carregado;
- fila/status de pedidos e biblioteca offline em metadados;
- estado remoto e diagnóstico;
- estado de operação `isBusy`, erro recuperável e timestamp de atualização;
- comandos de áudio enviados ao MediaController/MediaSession, nunca criar player dentro do repositório.

O repositório mantém apenas dados e dependências application-scoped. Activities/Presentation são consumidores e despachantes de intents; não são armazenadas.

### 5.2 Ciclo de vida e displays
- API 23–25: manter Presentation fallback.
- API 26+: tentar Activity em display secundário quando a plataforma autorizar; fallback para Presentation.
- Monitorar DisplayManager, estado, remoção, reconexão, densidade e modo.
- Evitar duas superfícies externas simultâneas; preservar política de dismissal manual.
- Não prometer saída de vídeo em telefone/adaptador que não exponha display ao Android.
- DisplayLink Direct continua candidato sujeito a SDK, licença, suporte ARM64, custo e homologação; não integrar até autorização e confirmação de termos.
- Receptor local Web permanece alternativa de rede e não equivale a HDMI/USB.

### 5.3 Mídia
- Uma única instância ExoPlayer dentro de LocalAudioService/MediaSession.
- UI do telefone e desktop externo usam MediaController.
- Cobrir áudio em background, perda/ganho de foco, headset, Bluetooth, fila, falha de fonte, retomada e encerramento do serviço.
- Nunca criar um segundo player para o monitor externo.

## 6. Plano de execução priorizado

### P0 — integridade do estado compartilhado
1. Fechar #315; corrigir todas as falhas sem remover testes.
2. Cobrir concorrência e lifecycle do StateFlow/reducer; definir comportamento para blocos vazios, letras substituídas e comandos rápidos.
3. Consolidar DesktopRepository e DesktopUiState Application-scoped.
4. Remover callbacks de UI de singletons e evitar retenção de Activities.
5. Garantir estado coerente com MainActivity STOPPED/destruída e ExternalDesktopActivity ativa.
6. Criar testes de processo/lifecycle e instrumentados de comandos nos dois sentidos.

### P1 — fluxos verticais
1. Letras: seleção, edição, sincronização, bloco ativo e pré-carregamento.
2. Bíblia: versão, livro, capítulo, texto e referência em ambas as telas.
3. Pedidos: sincronização, ACK seguro, fila e estados de erro.
4. Offline: download/importação, hash, TTL, expiração e reprodução.
5. Próxima música e controle remoto.
6. Estado de áudio refletido nas duas telas via MediaController.

### P2 — estabilidade/performance
1. Macrobenchmark de inicialização e jornadas essenciais.
2. Baseline Profile com jornadas comprovadas.
3. JankStats/Perfetto para frames e travamentos.
4. Thermal guard e política adaptativa de carga em aparelhos modestos.
5. Teste de memória/GC e ausência de leaks.
6. Redução de APK e startup sem retirar funcionalidades essenciais.

### P3 — homologação e distribuição
1. Matriz física: Moto G7 Play, G9 Play, G32, Redmi Note 13 e Samsung antigo (modelo a identificar).
2. Cabos/adaptadores USB-C DP Alt Mode, HDMI, hubs, mouse/teclado e energia.
3. Hot-plug, tela apagada, rotação, densidade, áudio e uso prolongado.
4. Receptor em TV/TV Box pela rede.
5. Teste de instalação/atualização APK, ícone, permissões, backup e recuperação.
6. Assinatura de release, política de privacidade e checklist de publicação.

## 7. Comandos de execução e validação

No GitHub Actions:
- Workflow: https://github.com/jabesguitar/Lyravoxen/actions/workflows/android-build.yml
- Branch: `feature/android-foundation`
- Validar primeiro: `Build Android APK` para o SHA exato do commit.
- Exigir compile, unit tests, instrumented tests de display secundário, assembleDebug e upload de relatórios/APK.

Localmente, em ambiente Android configurado:
```bash
cd android
./gradlew :app:clean :app:testDebugUnitTest
./gradlew :app:assembleDebug
./gradlew :app:connectedDebugAndroidTest
./gradlew :app:lintDebug
```
Para medições futuras, somente após adicionar/configurar o módulo benchmark:
```bash
./gradlew :macrobenchmark:connectedCheck
```
Perfetto e adb para diagnóstico físico:
```bash
adb shell dumpsys activity activities
adb shell dumpsys display
adb shell dumpsys media_session
adb shell dumpsys meminfo com.lyravoxen.android
adb shell dumpsys thermalservice
adb shell perfetto -o /data/misc/perfetto-traces/lyravoxen.perfetto-trace -t 15s sched freq idle am wm gfx view binder_driver
```
Os comandos de benchmark/Perfetto acima são roteiro futuro; não declarar que foram executados até haver logs/artefatos.

## 8. Progresso honesto

**Último percentual global validado antes das alterações ainda não aprovadas: 42%.** Não elevar até #315 e os testes associados ficarem verdes e o roadmap ser recalculado.

```text
Global (último validado) 42%  ████████░░░░░░░░░░░░
P0 Estabilidade           57%  ███████████░░░░░░░░░
P1 Fluxos essenciais      45%  █████████░░░░░░░░░░
P2 Paridade ampliada      23%  ████░░░░░░░░░░░░░░░
P3 Homologação física      0%  ░░░░░░░░░░░░░░░░░░░░
```

A alteração de StateFlow está commitada, mas a porcentagem permanece congelada até validação. A meta de curto prazo registrada pelo usuário é superar 65% de conclusão real; isso exige fechar P0 e implementar fluxos verticais de P1, não apenas escrever documentação.

## 9. Regras permanentes de continuidade e aceleração

- Toda continuação começa lendo `RETOMADA_ATUAL.md`, `MEMORIA_CONTINUA.md`, este documento, roadmap, build index, arquitetura, migração, plano de testes e protocolo de qualidade.
- Verificar o SHA atual da branch antes de editar; atualizar arquivos com SHA atual; conferir o novo HEAD após commit.
- Executar trabalho real: investigar, implementar, testar, corrigir, repetir CI e registrar resultados.
- Buscar referências open source e documentação oficial antes de adotar tecnologias; comparar licença, manutenção, minSdk, tamanho, consumo, segurança e compatibilidade.
- Preferir tecnologias nativas Android/AndroidX e bibliotecas gratuitas/open source.
- Não adotar dependência apenas por popularidade; justificar valor e custo de manutenção.
- Nunca reduzir cobertura, desabilitar testes, marcar teste flaky como ignorado ou declarar sucesso sem evidência.
- Separar concluído, em andamento, proposto e pendente. Ideias do ChatGPT não são aprovadas até confirmação do usuário quando envolverem custo, privacidade, SDK proprietário ou mudança de produto.
- Atualizar progresso em percentual e gráfico apenas com critérios do roadmap e evidências.
- Ao fim de cada etapa relevante, atualizar documentação GitHub e preparar checkpoint cronológico e compacto.
- Ao se aproximar do limite de conversa, atualizar novamente todos os registros e fornecer comando de retomada integral.

## 10. Próxima ação obrigatória

1. Acompanhar a build #315 (`47256821876`) até conclusão.
2. Se falhar, baixar artefato de relatórios, extrair XML e corrigir causa específica.
3. Se passar, registrar testes unitários/instrumentados, artefatos, SHA-256 e expiração.
4. Implementar o DesktopRepository real em pequenos lotes verificáveis, com testes antes de migrar telas.
5. Migrar primeiro Letras/workspace; depois Bíblia, Pedidos, Offline, Próxima e controle remoto.
6. Adicionar benchmark/performance somente quando houver módulo e baseline de medição.
7. Atualizar todos os documentos de continuidade e progresso.


### 4.4 Pesquisa adicional — limites e descarte de alternativas

- **AOSP multi-display test environment** — https://source.android.com/docs/core/display/multi_display/testing-dev-environment: usar display simulado do sistema e Developer Option Force desktop mode para validar Activity launch e janelas em CI/lab; confirmar depois em hardware real. Display virtual de app comum não é equivalente a display confiável do sistema.
- **FranCastLauncher** — https://github.com/wochgn/FranCastLauncher: usa Shizuku e privilégios para certas ações cross-display, com Android 12+ recomendado. Não adotar como dependência central: foge do alvo API 23 e acrescenta setup/permissões elevadas; apenas estudar conceitos se surgir requisito de controle privilegiado aprovado.
- **DisplayMaster** — https://github.com/Tidesx3/DisplayMaster e **DDisplay** — https://github.com/VedantJJA/DDisplay: projetos de segunda tela para PC Windows (driver/host Windows + cliente Android), não criam desktop Android autônomo nem habilitam HDMI no telefone. Não são solução direta para o objetivo do Lyravoxen; podem servir apenas como referência de protocolo de transporte em um projeto futuro separado.
- **ScreenMaster** — https://github.com/Inokinoki/ScreenMaster: API mínima documentada no README é API 26, enquanto Lyravoxen mantém API 23 com Presentation fallback. Usar como referência de implementação para dispositivos modernos, sem importar dependência ou permissões desnecessárias.
- **Digi Secondary Display** é útil como demonstração histórica da API, mas hardware e época são específicos; manter como leitura e não copiar código sem revisão de licença, compatibilidade e comportamento atual.
- **WindowManager/adaptive samples** ajudam layout adaptável, posture e desktop windowing; não substituem DisplayManager/Presentation e não garantem saída HDMI.


## 11. Stack Android observada no repositório

Valores lidos diretamente dos arquivos atuais em `android/app/build.gradle.kts` e `android/build.gradle.kts`:
- `minSdk 23`, `targetSdk 35`, `compileSdk 37`.
- JDK/JVM target 17.
- Android Gradle Plugin 9.1.1; Kotlin Compose plugin 2.4.0; Gradle CI 9.3.1.
- Compose BOM 2026.09.00; Activity Compose 1.10.0; Navigation Compose 2.8.5.
- Lifecycle Runtime KTX 2.8.7; DataStore Preferences 1.2.1.
- Media3 ExoPlayer e Session 1.11.1.
- Coroutines Android 1.9.0; WorkManager 2.11.2.
- AndroidX Metrics Performance 1.0.0 (JankStats).
- Testes: JUnit 4.13.2; AndroidX Test Core 1.7.0, ext JUnit 1.3.0 e Runner 1.7.0.

**Decisão:** não atualizar bibliotecas em massa nesta etapa. A stack é recente; a prioridade é estabilidade e regressão zero em API 23–25. Toda atualização futura deve verificar minSdk transitivo, tamanho DEX/APK, consumo, compatibilidade AGP/Kotlin/Compose/Media3 e passar CI. Macrobenchmark é módulo separado e ainda não está instalado no projeto.


## 12. Reavaliação atual do DisplayLink Direct (04/12/2026)

A documentação oficial e o repositório foram revistos novamente:
- Repositório: https://github.com/DisplayLink/displaylink-direct
- Release pública observada: v2.0.0 (02/10/2026), não 2.1.0.
- Android: ABI `arm64-v8a`, API level 21 como baseline de SDK.
- Documentação Android atual descreve integração non-rooted via `UsbManager`: pedir permissão USB, abrir `UsbDeviceConnection`, manter file descriptor aberto enquanto conectado, anexar/destacar via JNI e aguardar evento hot-plug. O documento antigo/indexado que dizia que modo non-rooted não era suportado está desatualizado em relação à página atual.
- O Android Video Wall sample exige Android 16/API 36, USB Host, ARM64 e hub alimentado; isso é requisito daquele sample, não necessariamente o min API geral do SDK.
- **Licença:** o README do SDK afirma explicitamente que as bibliotecas core são proprietárias/fechadas e distribuídas como binários de release. Não classificar DisplayLink Direct como open source integral só porque documentação e exemplos estão no GitHub.
- A página do software DisplayLink Android 4.2.0 inclui EULA que limita o uso a produtos com tecnologia DisplayLink e restringe modificação/redistribuição. Não incorporar APK/SDK proprietário ao Lyravoxen sem autorização escrita e confirmação dos termos comerciais.
- Limitação crítica para o público: SDK Android é apenas ARM64. Aparelhos Android 32-bit/ABI armeabi-v7a ficam fora, mesmo que tenham USB Host. A compatibilidade API 23–25 da app não resolve a falta de ABI.
- Limitações físicas continuam: precisa de adaptador/dock com chip DisplayLink, USB Host e alimentação suficiente; a saída nativa DP Alt Mode continua dependendo do modelo exato do telefone. DisplayLink pode exigir hub alimentado e pode consumir bateria.

**Decisão atual:** manter DisplayLink Direct como spike opcional de compatibilidade para dispositivos ARM64 e adaptadores DisplayLink específicos, nunca como requisito do APK. Não integrar agora. Primeiro solicitar à Synaptics confirmação por escrito de licença de incorporação/redistribuição em app gratuita, custo por instalação/dispositivo, suporte a produto final, versão SDK, ABI e matriz de adaptadores. Manter Presentation/API nativa e receptor Web como rotas independentes.


### 12.1 Comparação prática das rotas físicas de vídeo

| Rota | Compatibilidade/limite | Decisão |
|---|---|---|
| DisplayPort Alt Mode nativo por USB-C | Depende do SoC, porta e firmware do modelo; adaptador passivo não adiciona suporte ausente | Melhor rota quando o aparelho já suporta; testar modelo a modelo |
| Android DisplayLink app oficial | Página do fabricante declara Android 5+, USB Host, um display até 1920×1080; EULA limita uso a produtos DisplayLink e o fabricante documenta restrições de carga/energia | Não embutir no APK; documentar como alternativa de hardware externa se o usuário tiver dock compatível |
| DisplayLink Direct SDK | API 21+, somente ARM64, USB Host + integração JNI/NDK e chip DisplayLink; bibliotecas core proprietárias | Spike futuro opcional, após licença/termos escritos e prova em hardware |
| Presentation / Activity em display Android reconhecido | Nativo Android; API 23–25 mantém Presentation fallback | Rota primária do Lyravoxen; sem custo de SDK, mas só funciona quando Android reconhece um display secundário |
| Receptor Web local | Funciona por rede/Wi-Fi em navegador/TV Box compatível, não requer DP Alt Mode | Rota complementar para TVs sem USB-C DP; não é HDMI direto |

Não afirmar que um aplicativo consegue ativar saída HDMI nativa em qualquer celular. Se o aparelho não expõe DP Alt Mode e não há dock DisplayLink compatível, o caminho realista é receptor Web pela rede ou trocar o hardware.


### 7.1 Comandos GitHub CLI para continuidade

```bash
# Atualizar a branch de trabalho sem merge com main
git fetch origin
git switch feature/android-foundation
git pull --ff-only origin feature/android-foundation
git rev-parse HEAD

# Acompanhar as últimas builds Android da branch
gh run list -R jabesguitar/Lyravoxen --workflow "Android APK build" --branch feature/android-foundation --limit 10
gh run watch 47257311688 -R jabesguitar/Lyravoxen
gh run view 47257311688 -R jabesguitar/Lyravoxen --log

# Baixar APK e relatórios quando existirem
gh run download 47257311688 -R jabesguitar/Lyravoxen --name Lyravoxen-Android-APK-debug
gh run download 47257311688 -R jabesguitar/Lyravoxen --name Lyravoxen-Android-Test-Reports
```

Substituir o ID da run pelos valores mais recentes confirmados. Não usar `git push origin main`, não fazer merge e não promover APK sem aprovação/homologação.


## 13. Auditoria de estabilidade real — telefone, display externo e áudio

Leitura direta de `MainActivity.kt`, `ExternalDesktopActivity.kt`, `ExternalDesktopController.kt`, `FrameHealthMonitor.kt`, `AndroidPowerMonitor.kt` e `DevicePowerPolicy.kt` revelou:

### Já implementado
- JankStats por Window via `FrameHealthMonitor`: MainActivity liga/desliga o monitor no próprio lifecycle; ExternalDesktopActivity também monitora sua Window; Presentation fallback tem monitor separado.
- O callback por frame usa contadores atômicos e não faz I/O/log/alocação pesada; limite de frame congelado é 700 ms.
- AndroidPowerMonitor coleta bateria, Battery Saver e thermal status API 29+ com histerese de 30 s.
- DevicePowerPolicy adapta o intervalo de sincronização de pedidos em condições de bateria/thermal.
- LocalAudioService mantém player/session fora das Activities; a tela externa usa MediaController.

### Lacunas encontradas
- AndroidPowerMonitor está conectado ao lifecycle da MainActivity. Se MainActivity entra em STOPPED enquanto ExternalDesktopActivity está ativa, o monitor de bateria/thermal é desligado. A Activity externa ainda mede JankStats, mas não mantém o estado térmico.
- `DeviceWorkloadPolicy.reduceVisualEffects` e `deferNonEssentialWork` não aparecem consumidos no MainActivity; somente `requestPollIntervalMs` é utilizado. Portanto a política ainda não reduz, de fato, efeitos visuais nem adia tarefas não essenciais.
- O estado térmico não é centralizado entre telefone, Activity externa e Presentation.

### Próxima implementação P0/P2
1. Criar `DevicePowerRepository` process-scoped: uma única instância de AndroidPowerMonitor, StateFlow de DevicePowerSnapshot e assinaturas lifecycle-aware/ref-counted para MainActivity e ExternalDesktopActivity.
2. Não duplicar BroadcastReceiver/thermal listener quando as duas Activities estiverem ativas; remover monitor apenas quando o último consumidor sair.
3. Manter Presentation fallback ligada ao mesmo estado compartilhado, sem reter Activity.
4. Aplicar `reduceVisualEffects` a animações/efeitos não essenciais e `deferNonEssentialWork` a sync/refresh/scan que não sejam críticos; nunca atrasar controles de áudio, atualizações de playback, comandos de letra ao vivo ou ACK de segurança.
5. Registrar telemetria local mínima: thermal status, modo de carga, frames jank/frozen e transições; logs detalhados somente em debug, sem enviar dados a terceiros.
6. Testes: MainActivity STOPPED + ExternalDesktopActivity STARTED mantém monitor; ambos STOPPED encerra monitor; duas assinaturas não duplicam listener; thermal guard entra/sai por histerese; áudio segue tocando durante transições de estado térmico.

Não alterar o monitor atual sem teste de referência; fazer essa migração em lote vertical após build #316 verde.


### 13.1 Coleta de estado e lifecycle

A auditoria também observou `LaunchedEffect(Unit)` coletando o StateFlow da sessão e `collectAsState()` na Activity externa. A recomendação oficial Android é coleta lifecycle-aware (por exemplo, `repeatOnLifecycle(STARTED)` ou `collectAsStateWithLifecycle`). Próxima revisão deve:
- coletar estado visual apenas enquanto a respectiva tela está STARTED/RESUMED, conforme necessidade;
- manter o estado de domínio no repositório process-scoped, sem depender de collector ativo;
- não cancelar playback, comandos de áudio, ACK ou processamento que precisam sobreviver ao lifecycle;
- evitar adicionar dependência Compose lifecycle se o `repeatOnLifecycle` já resolver com as libs atuais; comparar custo e tamanho.


### 5.4 Diagrama da arquitetura alvo

```mermaid
flowchart LR
    Phone[MainActivity / Compose] --> Repo[DesktopRepository<br/>Application scoped]
    External[ExternalDesktopActivity] --> Repo
    Fallback[Presentation fallback] --> Repo
    Repo --> State[StateFlow DesktopUiState]
    State --> Phone
    State --> External
    State --> Fallback
    Phone --> Power[DevicePowerRepository]
    External --> Power
    Fallback --> Power
    Power --> Thermal[AndroidPowerMonitor<br/>one process instance]
    Phone --> Audio[MediaController]
    External --> Audio
    Audio --> Service[LocalAudioService<br/>one MediaSession + ExoPlayer]
    Service --> Output[Audio output]
```

Este é o destino arquitetural, não uma declaração de que todas as setas já estão implementadas. Hoje há reducer/StateFlow parcial para workspace e bloco de letra; DesktopRepository completo e DevicePowerRepository seguem pendentes.


### 7.2 Comandos de diagnóstico de travamento e display

```bash
# Capturar ANR, crashes, frames e eventos do monitor externo
adb logcat -c
adb logcat -v threadtime AndroidRuntime:E ActivityManager:E InputDispatcher:W LyravoxenFrameHealth:D LyravoxenExternalFrameHealth:D '*:S'

# Estado de displays, janelas, input e memória
adb shell dumpsys display
adb shell dumpsys window displays
adb shell dumpsys input
adb shell dumpsys activity activities
adb shell dumpsys meminfo com.lyravoxen.android

# Estado de sessão de áudio e energia
adb shell dumpsys media_session
adb shell dumpsys power
adb shell dumpsys thermalservice
adb shell dumpsys batterystats --charged

# Bugreport completo para falha que não aparece no logcat
adb bugreport lyravoxen-bugreport.zip
```

Não coletar ou compartilhar bugreports/logs sem revisar dados pessoais, nomes de redes, tokens, endereços IP e outros segredos. O APK release não deve imprimir tokens, URLs com chave ou conteúdo privado.


### 5.5 Próximo hardening do reducer

Após #316 verde:
- usar `MutableStateFlow.update { }` no reducer para transições atômicas sob chamadas concorrentes;
- calcular índice com `Long` antes de `coerceIn` para impedir overflow de `currentBlock + delta`;
- adicionar testes de delta `Int.MAX_VALUE`/`Int.MIN_VALUE`, lista vazia e rajadas concorrentes de comandos;
- impedir que atualização completa do snapshot sobrescreva transição mais recente com cópia obsoleta; centralizar merges no repository.


### 7.3 Verificação de hardware antes da homologação

```bash
# Arquiteturas suportadas pelo Android instalado
adb shell getprop ro.product.cpu.abi
adb shell getprop ro.product.cpu.abilist

# USB Host / dispositivos USB conectados
adb shell pm list features | grep -E 'usb.host|usb.accessory'
adb shell dumpsys usb

# Modelo, fabricante e versão Android
adb shell getprop ro.product.manufacturer
adb shell getprop ro.product.model
adb shell getprop ro.build.version.release
adb shell getprop ro.build.version.sdk
```

A presença de `arm64-v8a` é necessária para avaliar DisplayLink Direct; não prova compatibilidade do dock. DP Alt Mode não deve ser inferido apenas pelo formato USB-C ou por `usb.host`: confirmar especificação oficial do modelo e testar com cabo/adaptador conhecido. Guardar resultado por modelo exato e versão de firmware.


## 14.1 Atualização após #316 e código #317

#316 validou 95/95 testes e gerou APK. O commit #317 endurece o reducer com `MutableStateFlow.update`, aritmética Long para evitar overflow e testes concorrentes/extremos/lista vazia. O Help in-app agora informa corretamente DisplayLink Direct v2.0.0, proprietário/fechado e ARM64-only, sem sugerir que é open source ou que a integração foi aprovada. Build #317 precisa ficar verde antes de continuar.


### 13.2 Monitor durante áudio em segundo plano

Para cumprir o requisito de estabilidade quando o áudio continua tocando com as telas pausadas, o futuro `DevicePowerRepository` deve permitir que `LocalAudioService` mantenha uma lease enquanto o player estiver efetivamente reproduzindo (e libere ao pausar/parar/destruir o serviço). O contador ref-counted deve unificar MainActivity, ExternalDesktopActivity, Presentation host e LocalAudioService em um único AndroidPowerMonitor, sem criar receivers duplicados. O monitor não pode interromper playback nem segurar o serviço de áudio acordado por conta própria; apenas observa estado térmico/energia enquanto outro componente já mantém a aplicação ativa.


### 4.5 APIs que não substituem monitor físico

- `MediaProjection` é captura/espelhamento da tela e exige consentimento do usuário; não entrega uma segunda interface independente do telefone. Não usar como base do modo desktop.
- `VirtualDisplay` criado pelo app é uma superfície virtual para render/capture/encoder; não cria saída HDMI nem torna o display físico enumerável para outros apps.
- `Presentation` em display real e `ActivityOptions.setLaunchDisplayId` em display permitido são as APIs adequadas para a UI independente. A escolha entre Activity e Presentation continua dependente da versão Android e das capacidades do display.


## 14.3 DevicePowerRepository enviado para validação

Commit 50e6576862e9e108e7f23b4267718ffef8d6ea27 cria um único AndroidPowerMonitor process-scoped com leases/ref-count para Activities e LocalAudioService durante playback. MainActivity usa repeatOnLifecycle(STARTED); ExternalDesktopActivity e serviço de áudio mantêm monitor ativo conforme lifecycle/estado de reprodução. Build #318 precisa passar antes de declarar a lacuna térmica corrigida.


### 13.3 Hardening de falha parcial ao registrar o monitor

A revisão do `AndroidPowerMonitor.start()` mostra que `started` é marcado antes de concluir o registro de receiver e thermal listener. Se um registro lançar exceção, o lease counter não incrementa (corretamente), mas o monitor pode ficar marcado como iniciado sem ter todos os listeners. Próxima correção: tornar `start()` transacional, registrar flags locais de receiver/thermal, rollback/unregister em catch, limpar callback e só marcar `started=true` após todos os registros concluírem. Testar retry depois de falha simulada. Não considerar DevicePowerRepository completo até esse hardening.


## 14.4 Evidência de validação #318

Build #318 (47259530600) passou 102/102 testes: 78 unitários + 24 instrumentados. DevicePowerRepository/PowerMonitorLeaseCounter estão integrados a MainActivity, ExternalDesktopActivity e LocalAudioService durante playback. APK e reports enviados. Resta hardening de start/rollback do monitor Android antes de declarar a camada térmica completa.


## 14.5 Hardening #319 em validação

AndroidPowerMonitor.start() agora marca started somente depois de registrar receiver e thermal listener; em falha, desfaz callbacks e listeners, limpa callback e permite nova tentativa. Teste instrumentado usa ContextWrapper que falha uma vez no registerReceiver e confirma retry. Run #319 precisa concluir para validar.


### Limite atual da camada de energia

DevicePowerRepository observa e distribui estado térmico/energia; isso não reduz, por si só, CPU, animações ou trabalho de rede. Hoje a política altera polling de pedidos na MainActivity; `reduceVisualEffects` e `deferNonEssentialWork` ainda precisam ser conectados a trabalho realmente não essencial. Próximo lote deve aplicar essas flags de forma explícita e testada, sem atrasar áudio, sincronização crítica, comandos ao vivo ou ACK.


## 14.6 Evidência de validação #319

Build #319 (47260568004) passou 104/104 testes: 79 unitários + 25 instrumentados. O teste instrumentado confirmou rollback e retry real após falha de registerReceiver; APK e relatórios foram enviados. A camada de energia agora tem monitor process-scoped, leases e start transacional. Próximo foco: DesktopRepository e updates por domínio.


### Pesquisa de entrada física — 04/12/2026

Base oficial para o próximo lote: InputManager.registerInputDeviceListener (API16+) informa add/remove/change; InputDevice.supportsSource e fontes SOURCE_KEYBOARD/SOURCE_MOUSE/SOURCE_TOUCHPAD permitem classificar capacidades. SOURCE_TOUCHPAD aparece junto de SOURCE_MOUSE em getSources(), portanto não classificar trackpad como mouse simples. InputDevice.isExternal só existe API29+, com estado external desconhecido em API23–28; não bloquear funcionalidade por isso. MotionEvent ACTION_HOVER_* e ACTION_SCROLL cobrem hover e rodas/eixos. Compose oferece foco padrão Tab/Shift+Tab e setas; preservar comportamento nativo em TextField e só interceptar atalhos já definidos. Referências: https://developer.android.com/reference/android/hardware/input/InputManager ; https://developer.android.com/reference/android/view/InputDevice ; https://developer.android.com/reference/android/view/MotionEvent ; https://developer.android.com/develop/ui/compose/touch-input/focus/focus-traversal ; https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose.

### Ajuste de versão de SOURCE_TOUCHPAD — 04/12/2026

Documentação oficial confirma SOURCE_TOUCHPAD adicionado no API 9; minSdk23 pode detectar touchpad diretamente. O evento MotionEvent normalmente reporta SOURCE_MOUSE, mas getSources() do InputDevice inclui SOURCE_MOUSE | SOURCE_TOUCHPAD. Não inferir trackpad por MotionEvent.getSource isoladamente. SOURCE_MOUSE também representa outros apontadores indiretos. Referências: https://developer.android.com/reference/android/view/InputDevice ; https://developer.android.com/reference/android/hardware/input/InputManager ; https://developer.android.com/reference/android/hardware/input/InputManager.InputDeviceListener ; https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose.