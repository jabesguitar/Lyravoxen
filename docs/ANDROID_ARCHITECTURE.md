# Lyravoxen Android — arquitetura e plano de paridade

## Decisão arquitetural
O aplicativo Android será um projeto nativo Kotlin + Jetpack Compose em `/android`, independente do desktop WPF em `/src/Lyravoxen.Desktop`. Não compartilhar assemblies WPF, APIs Windows, WinForms, WebView2 ou serviços dependentes de Windows com o Android.

A identidade visual segue o produto: azul-noite, ciano neon, azul e violeta, cantos arredondados, marca Lyravoxen e temas claro/escuro. A preferência de tema é persistida localmente.

## Camadas planejadas
- **presentation**: telas Compose (Ao vivo, Cadastro de letras, Próxima música, Bíblia, Ajuda), componentes de prévia e navegação.
- **domain**: modelos e casos de uso independentes de plataforma (música, metadados, estrofes, marcações, fila, referência bíblica e projeção).
- **data**: repositórios locais, preferências, biblioteca/histórico e adaptadores de serviços externos.
- **player**: player oficial incorporado do YouTube e reprodução de mídia permitida, sem extrair/baixar áudio do YouTube.
- **sync**: sincronização por marcação manual, tempos LRC/SRT e reconhecimento local quando tecnicamente viável no Android.
- **projection**: prévia e saída para tela externa compatível; integração opcional com Holyrics pela rede.
- **remote**: cliente HTTP opcional para o servidor Windows existente, com PIN.

## Estado implementado nesta fundação
- Projeto Android Gradle independente, Kotlin 2.0.21, AGP 8.7.3, JDK 17 e compileSdk 35.
- Ícone adaptativo vetorial próprio, com símbolo de lira/equalizador.
- Esqueleto Compose com cinco áreas principais e paleta Lyravoxen.
- Alternância claro/escuro persistida em SharedPreferences.
- Cliente HTTP para comandos já expostos pelo servidor remoto Windows (`/api?pin=...&c=...&a=...`).
- Workflow de GitHub Actions para compilar APK debug e publicar artefato.

## Compatibilidade da integração Windows
O servidor atual do Windows aceita requisições GET em `/api` autenticadas por PIN. O cliente Android usa somente comandos existentes (`state`, `playnext`, `endlive`, `lyricsnow`, `setnext`, `ref`). A ligação por IP é um modo complementar; o app Android deve continuar iniciando e evoluindo mesmo sem PC na rede.

## Etapas de desenvolvimento
1. **Fundação e CI** — projeto, tema, navegação, ícone, cliente de rede e workflow APK.
2. **Biblioteca local** — modelos, banco local, histórico, pastas, pesquisa e persistência offline.
3. **Player** — player oficial YouTube incorporado, pesquisa, fila e metadados.
4. **Letras e sincronização** — editor, marcação ao vivo, LRC/SRT, prévia configurável e sincronização.
5. **Bíblia e projeção** — leitura local/licenciada, seleção de referência, prévia, apresentação e tela externa.
6. **Controle remoto e integração** — ampliar cliente HTTP, reconexão, feedback e QR/PIN.
7. **Qualidade e distribuição** — testes em aparelhos reais, acessibilidade, consumo de CPU/bateria, assinatura release e APK/AAB de distribuição.

## Não implementado ainda
A primeira fundação não entrega paridade funcional com Windows. Não estão implementados player Android, busca integrada, banco de dados, sincronização efetiva, reconhecimento de áudio, biblioteca offline, leitura bíblica, projeção local nem build release assinado. O workflow atual gera APK debug para validação inicial.


## Requisito novo confirmado — desktop autônomo e compatibilidade ampla de monitor (03/12/2026)

O usuário confirmou que o Android deve ser totalmente independente do Windows e do Holyrics e que o próprio Lyravoxen deve oferecer uma área de trabalho em monitor externo, sem exigir Samsung DeX ou desktop do fabricante.

A arquitetura de saída deve aceitar múltiplos transportes:
- USB-C DisplayPort Alt Mode quando o aparelho suportar vídeo nativo.
- USB DisplayLink como alternativa cabeada condicionada a adaptador com chipset DisplayLink real, USB Host/OTG, energia e software Presenter de terceiro.
- Receptor Web local por Wi-Fi/LAN para Smart TV/TV Box/navegador quando o telefone não tiver saída física de vídeo.
- Miracast/cast como opção oportunista, nunca como requisito universal.
- Workspace em paisagem no próprio telefone como fallback.

A pesquisa técnica e a matriz de compatibilidade estão em [ANDROID_EXTERNAL_DISPLAY_COMPATIBILITY.md](ANDROID_EXTERNAL_DISPLAY_COMPATIBILITY.md).

### Restrições que não podem ser ocultadas
- Um hub HDMI/VGA genérico não cria sinal de vídeo se o telefone não oferece DP Alt Mode.
- DisplayLink requer hardware próprio e tem limitações no Android; não presumir que o driver proprietário possa ser incorporado ao APK.
- Um receptor Web precisa de outro dispositivo com navegador e rede local; não equivale a HDMI direto.
- Não exigir root, Shizuku ou ADB como condição padrão para usuários de baixa renda.
- Não prometer compatibilidade universal sem testes em aparelhos reais.

### Nova prioridade técnica
1. Desacoplar toda a interface e funções essenciais de RemoteControlClient/servidor Windows.
2. Criar detector de monitor e workspace externo completo (não somente texto de letras).
3. Criar receptor Web local seguro como rota de compatibilidade para telefones sem DP Alt Mode.
4. Testar DisplayLink com hardware genuíno, sem recomendar compra antes da validação.
5. Preservar o código Windows e não fazer merge em main sem aprovação.

## Implementação inicial de saída desktop externa (03/12/2026)

- `ExternalDesktopController` observa displays Presentation do Android e cria uma área externa Compose com navegação, cartões e conteúdo sincronizado por snapshot.
- `WebDesktopReceiver` disponibiliza um receiver local opt-in para TV/TV Box por navegador, com token temporário e endpoint de estado somente leitura.
- O modo cabeado continua condicionado ao hardware de vídeo do telefone ou a um adaptador DisplayLink compatível.
- O receiver Web é alternativa de compatibilidade por rede local; não é HDMI e ainda não transmite ações de controle para o app.
- Essa primeira implementação é uma prova de conceito visual; a paridade funcional e a remoção das dependências Windows ainda são tarefas obrigatórias.

## Atualização de implementação — 03/12/2026

O ExternalDesktopController foi conectado ao estado real da MainActivity: navegação no display externo altera a seção selecionada no telefone, e os controles de bloco anterior/próximo alteram o bloco ativo e a projeção local. DesktopSnapshot compartilha a lista de blocos e o índice selecionado. Isso é uma etapa funcional da apresentação de letras, não paridade total com Windows. CI #38 (run ID 47011760096) aguardava execução na última consulta.

### Próxima camada local-first
A implementação do player Android deve usar AndroidX Media3/ExoPlayer e MediaSessionService, com seleção de áudio por Storage Access Framework e permissões URI persistentes. Essa arquitetura dá reprodução em segundo plano e integração com controles de mídia do sistema sem depender do Windows. Dependências devem permanecer em versões compatíveis com minSdk 26 e ser avaliadas para tamanho/consumo em aparelhos econômicos.
## Diretriz atualizada — desktop físico estilo DeX (03/12/2026)

A primeira rota de uso deve ser o telefone conectado fisicamente a um monitor por dock/adaptador. O app cria seu próprio desktop em `Presentation` quando o Android disponibiliza um display secundário; não deve exigir Samsung DeX nem o desktop de sistema do fabricante.

Transportes de vídeo em ordem de prioridade: (1) USB-C DisplayPort Alt Mode com hub HDMI/VGA/USB/Ethernet/PD; (2) USB Graphics DisplayLink com Presenter Android e USB Host/OTG para ampliar compatibilidade em aparelhos sem DP Alt Mode; (3) MHL/SlimPort/MyDP apenas em modelos antigos explicitamente compatíveis. Receptor Wi-Fi/LAN permanece alternativa secundária.

DisplayLink Presenter é um app/driver de terceiro e exige hardware DisplayLink genuíno. A documentação de suporte indica Android 5.0+, USB OTG e 1080p para um monitor; a ficha Play Store atual anuncia 4K, portanto 1080p é a meta conservadora. Ethernet do dock não funciona pelo Presenter e alimentação simultânea depende do modelo. O Lyravoxen não deve incorporar código proprietário nem assumir que pode controlar o Presenter.

Android 16 QPR3 connected display e AOSP desktop windowing são recursos do sistema em modelos suportados; não são universais. O desktop Lyravoxen próprio deve funcionar pelo API pública `Presentation` quando houver display secundário, inclusive sem o modo DeX do fabricante.

Referências: https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays ; https://source.android.com/docs/core/display/desktop-windowing ; https://developer.android.com/reference/android/hardware/display/DisplayManager ; https://www.synaptics.com/products/displaylink-graphics/downloads/android ; https://support.displaylink.com/knowledgebase/articles/557862-known-issues-and-limitations-with-displaylink-for

## Camada de reprodução local — implementação inicial (03/12/2026)

A versão Android começou a incorporar reprodução de arquivos locais com Media3 ExoPlayer e MediaSessionService, usando Storage Access Framework para selecionar áudio sem permissões amplas de armazenamento. A UI básica de reproduzir/pausar fica na área Letras; o URI e o acesso persistente são armazenados em preferências. A arquitetura mantém o arquivo na origem selecionada, não copia nem baixa áudio protegido. O serviço foi configurado para reprodução em segundo plano e integração com controles de mídia do sistema.

Estado: implementação submetida ao CI #56 (run ID 47015797001); compilação ainda não confirmada na última consulta. Não tratar como funcionalmente validada até build bem-sucedido e teste em aparelhos reais. Próximas extensões: playlist/metadata, busca de áudio local, estado compartilhado com Presentation e integração com a fila de músicas.


## Estado após CI #56 — 03/12/2026

A implementação inicial Media3 local-first compila e empacota: CI #56 (47015797001) passou no commit 0b152728e9b1bbf8f08cdeb39f3f31da0a5d31d1; artefato ID 15676901156, SHA-256 5b0b3dd83c948ab8d8d154c5b7d28984571e0fc42028b0a397d9be17949db218. O app seleciona áudio local com SAF, mantém URI e permissão persistente nas preferências e envia playback ao MediaSessionService/ExoPlayer. O próximo estágio deve validar no hardware e ampliar playlist/metadados e estado compartilhado entre telefone e Presentation. CI não prova compatibilidade física nem comportamento em segundo plano real.


## Atualização — fila local após CI #60

A camada de player local evoluiu para seleção múltipla SAF, MediaItems com metadados de título, fila e comandos anterior/próxima/play/pause. CI #60 (47016349727) passou; artefato ID 15677895643, SHA-256 d40cd5668fa64c7bfbf159d11f1ebc93947c3d76662f35568df14e974a6960bd. A fila é atualmente substituída ao selecionar outro conjunto; o próximo refinamento é reconciliar fila persistida e fila do serviço sem reiniciar a reprodução quando já forem iguais.


## Atualização após CI #62

A restauração da fila local é agora idempotente: compara a lista de URIs persistidas com a lista ativa de MediaItems e só reconstrói quando necessário. CI #62 passou (47016799403), artefato ID 15676766606, SHA-256 fa69dc48cca3ccfa74f919a8c430491c15f72e0e2c4870a52824adbc8a8bcde0. Próxima extensão é conectar play/pause e metadados do MediaSession ao shell Presentation sem duplicar o player.


## Estado após CI #67

A janela Presentation externa está conectada ao MediaSession do telefone: título da faixa e estado de reprodução aparecem no rodapé, o botão Tocar/Pausar e a tecla Media Play/Pause usam o mesmo controlador. CI #67 passou (47017463145), artefato ID 15677534196, SHA-256 5f5d6babaca345b60386776b5b5a4d9a401815c6f6d421b1fdeceda352cab651. CI #66 falhou por import Context faltante e foi corrigido no commit subsequente. Próxima extensão: navegação anterior/próxima no desktop e testes físicos.


## Estado após CI #72

O desktop externo agora compartilha o transporte do MediaSession: mostra título/estado e controla anterior, play/pause e próxima; os controles de navegação são desativados quando a fila contém até uma faixa. Teclas multimídia do teclado também funcionam. CI #72 passou, artefato ID 15677653006, SHA-256 434e4fb70e91d892175168c84e214529025836fc8c4ab83d497a95c39034ccf7. Próximo foco: testes automatizados da lógica de estado e validação de layout por densidade/resolução.


## Testes automatizados de fila

O módulo Android possui AudioQueueStore sem dependência Android para persistência e comparação de URIs SAF. Quatro testes JUnit cobrem round-trip e ordem, valores vazios/brancos, remoção de duplicatas e correspondência exata de fila. O workflow executa :app:testDebugUnitTest antes de assembleDebug. CI #78 aprovou, artefato ID 15678635589, SHA-256 42c93a02c80502c0fe1fe6f71080abbff79cd9e59734cd8d399305d53a17099e. Isso cobre regras puras da fila, não reprodução real nem conexão física a monitores.


## Atualização CI #85 — biblioteca com mídia local

Cada música salva no Android pode guardar as URIs SAF da fila de áudio associada. Ao carregar uma música, a fila correspondente é reconstruída e preparada; se não houver áudio associado, a fila anterior é pausada/limpa. Registros JSON antigos continuam carregando com áudio vazio. CI #85 aprovado, artefato ID 15677649969, SHA-256 3011d712427161d5e4fb2073674c79926c9800debb88d9dc33c35238b2ba7541. Falta testar persistência real de permissões SAF após reinício e em diferentes provedores.


## Arquitetura Android — limpeza offline e credenciais (03/12/2026)

### Limpeza em segundo plano

- `OfflineRequestCleanupWorker` é um CoroutineWorker que executa `OfflineRequestStore.purgeExpired()` em Dispatchers.IO.
- `OfflineRequestCleanupScheduler` usa trabalho periódico único de 24 horas e `ExistingPeriodicWorkPolicy.KEEP`.
- Não depende de rede; os dados e arquivos permanecem no armazenamento privado do app. A limpeza disparada na abertura da biblioteca permanece como caminho imediato.
- Dependências WorkManager 2.11.2 e work-testing 2.11.2; manter minSdk 23.

### Credenciais de Pedidos

- `RequestTokenVault` mantém a chave AES no Android Keystore e usa AES/GCM/NoPadding, IV de 12 bytes, tag de 128 bits e AAD vinculado ao pacote/preferência.
- Migração do valor plaintext usa commit antes de remover o legado; em falha, mantém o legado e apresenta aviso. O token não é mais salvo por rememberSaveable.
- Testes instrumentados round-trip, migração e clear passaram 3/3 em #225.

### Estado de validação

#225 comprovou 45/45 unitários e 13/15 instrumentados. Worker 1/1 e Keystore 3/3 passaram. As duas falhas eram lifecycle do Presentation e diretório de fixture SAF; correções aguardam #230. Emulador não equivale a homologação física.


## Energia, temperatura e multitarefa DeX — 03/12/2026

- DevicePowerPolicy e AndroidPowerMonitor adicionados; MainActivity ajusta polling de Pedidos a 20/60/90 s conforme perfil normal, economia e proteção térmica.
- Battery/Saver monitor compatível API23+; thermal listener API29+. Cinco testes unitários puros.
- A política reduz trabalho do próprio app; não controla clocks CPU/GPU nem substitui proteções térmicas do Android.
- Integração completa de efeitos, tarefas adiáveis e seletor manual Automático/Economia/Normal ainda pendente. Ver docs/ANDROID_POWER_THERMAL_STRATEGY.md.
- Requisito telefone-livre: Presentation atual é encerrada em ON_STOP. Para manter desktop enquanto o telefone executa outros apps, priorizar Connected Display/Desktop Windowing Android 16 QPR3 e Activity/task real no display externo quando suportado; Presentation fallback. Testar chamadas, WhatsApp, notificações, tela interna e reconexão.
- #233 identificou ausência de Kotlin stdlib no APK androidTest; dependência explícita adicionada. As novas classes e dependência aguardam CI no HEAD atual.


## CHECKPOINT CONTÍNUO — 04/12/2026 — CI #337 E PRÉ-CARREGAMENTO NÃO BLOQUEANTE

- Branch obrigatória: `feature/android-foundation`; sem alteração de `main`, sem merge e sem escopo Windows/Desktop PC. minSdk 23 e APK Android único.
- CI #337 / run `47277611001` / código `9bc6691ff2d530da10607d64a972dd9921a6ab42`: **SUCCESS**. Kotlin/Compose compile, instrumentação em display secundário, geração/upload do APK e upload de relatórios concluídos.
- Relatórios JUnit analisados do artifact: **101 testes unitários + 25 instrumentados = 126/126**, zero falhas, erros ou ignorados. A instrumentação ocorreu em emulador; não é homologação física.
- APK extraído: `17.469.628` bytes; SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Artifact ZIP APK ID `15813933129`, ZIP SHA-256 `8fcefb696ab35fa5fcf1358bbf619f4cc5c8f575391e467298d3b5102c8a0f5f`.
- Reports artifact ID `15813943198`, ZIP 111.183 bytes, SHA-256 `097df66f2b292137a876b86b32c688fd8c69d4f22fdb4a686b9f09534c49a149`. Artifacts expiram em 18/12/2026 UTC.
- Próximo commit funcional `6d6d61f0ea8e618a3c12d5ea36cf9ad70151253d`: catálogo de aplicativos é publicado na UI antes de iniciar preload de ícones PREMIUM em job independente; preload é cancelado em trim-memory, onStop e onDestroy. Não altera áudio, MediaSession, fila, letras, projeção ou ACKs.
- A CI correspondente ao commit `6d6d61f` ainda não foi encontrada nas consultas de runs/status; portanto **não declarar este commit validado** nem iniciar lote dependente até confirmar a CI.
- Revisão adicional pendente: corrigir o cache LruCache para que trim reduza o limite real (resize, não apenas trimToSize), validar recuperação/restauração do budget e integrar a atualização de perfil com o snapshot térmico/memória sem polling. O código atual de Activity mantém o tier/profile lazy da sessão; runtime tier/budget completo ainda não está fechado.
- Pesquisa oficial confirma que `ComponentCallbacks2.onTrimMemory` deve liberar alocações reconstruíveis e UI_HIDDEN é oportunidade para liberar bitmaps/UI; níveis são ordenados, valores intermediários podem surgir e COMPLETE/MODERATE/RUNNING_* foram depreciados no API 35 e não são notificados desde API 34. Ajustar a policy para comparações por faixas/ordem sem depender de igualdade exata. Fonte: https://developer.android.com/reference/android/content/ComponentCallbacks2.html
- Pesquisa oficial confirma `ActivityOptions.setLaunchDisplayId` desde API 26, mas exige display permitido/FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS e tratamento de exceções; não prova suporte físico a DP Alt Mode. Fonte: https://developer.android.com/reference/android/app/ActivityOptions
- Progresso global de referência permanece **42% concluído / 58% restante**; não recalcular sem roadmap objetivo e critérios de aceite completos. Nenhuma homologação física declarada.


## LOTE VALIDÁVEL — PERFIL RUNTIME, CACHE E RECUPERAÇÃO — COMMIT 1a3c00f

- Commit funcional único: `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`; branch `feature/android-foundation`. Este é o commit substituto revisado do mesmo lote; não usar o SHA anterior `628e86e`.
- Escopo: 8 arquivos Android de produção/teste. A lista de aplicativos é publicada sem esperar por ícones; perfil é reavaliado quando mudam sinais process-scoped de memória/temperatura; preload e ícones visíveis são cancelados/desabilitados fora do ciclo STARTED ou sob pressão. LITE/BALANCED continuam carregando ícones visíveis sob demanda, sem preload; o limite de concorrência permanece do tier.
- Cache: capacidade-base LITE/BALANCED/PREMIUM separada do limite transitório, LruCache.resize aplica o teto real, trim libera entradas reconstruíveis, retorno ao foreground/recuperação restaura capacidade. Pressão interrompe trabalho visual opcional.
- Memória: níveis intermediários são classificados por faixas ordenadas; UI_HIDDEN libera cache sem classificar pressão global; sinais críticos liberam caches; recuperação é observada no callback do monitor de energia existente, sem criar segundo loop de polling.
- Térmica: DesktopPerformanceProfile recebe separadamente thermalGuardActive com histerese do DevicePowerRepository; não confundir thermal guard com memoryPressure. O tier de hardware permanece estável e só o orçamento não essencial muda.
- Testes adicionados: faixas intermediárias de trim, liberação de cache em níveis críticos e thermal guard filtrado que reduz orçamento opcional sem alterar tier nem forjar pressão de memória. Nenhum teste foi removido.
- Pesquisa de display: ActivityOptions.setLaunchDisplayId (API 26+) depende de FEATURE_ACTIVITIES_ON_SECONDARY_DISPLAYS; ActivityManager.isActivityStartAllowedOnDisplay (API 29+) deve ser verificado e SecurityException tratado. Isso não comprova DP Alt Mode nem saída de vídeo via USB-C. Referências: https://developer.android.com/reference/android/app/ActivityOptions ; https://developer.android.com/reference/android/app/ActivityManager .
- Projetos open source estudados: https://github.com/jqssun/android-display-extend (DisplayManager; Shizuku para funções privilegiadas), https://github.com/mekhontsev/magicdesk (APK Android 14+, Desktop gerenciado Android 15+, fora do contrato minSdk 23), https://github.com/n2ray/xdesk (UX multi-display/telefone como dispositivo de entrada). São referências arquiteturais; nenhuma dependência foi incorporada.
- CI do commit `1a3c00f`: **PENDENTE**. Consultas de workflow runs e status não retornaram execução. O workflow `.github/workflows/android-build.yml` contém `workflow_dispatch`; iniciar em Actions → Android APK build → Run workflow → branch `feature/android-foundation`. A integração GitHub desta sessão lê runs/logs e altera arquivos/commits, mas não oferece ação de dispatch. Não declarar verde até compile, unit tests, instrumented tests, APK, relatórios, tamanho e SHA-256.
- CI #337 / run `47277611001` permanece a última base validada: 126/126 testes, APK extraído 17.469.628 bytes, SHA-256 `a0e27dbba20f0f238505317ea4bbd11abe0157a07cdc8babe2cd2b73507818a7`. Não atribuir esses resultados ao commit novo.
- Progresso global continua em 42% até validar este lote e recalcular por pesos/aceite do roadmap. Não declarar homologação física; emulador não substitui Moto G32/G9/G7, Xiaomi Note 13 e adaptadores reais.


## CI #343 — GATE PARCIAL ATUALIZADO

- Run `47354747949` / workflow Android APK build #343 / SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5` / branch `feature/android-foundation`.
- Checkout, JDK 17, Android SDK, setup Gradle, `:app:processDebugResources`, `:app:compileDebugKotlin` e `:app:testDebugUnitTest`: **SUCCESS**. A etapa de compilação/testes unitários concluiu em 2m23s.
- KVM/TCG setup: SUCCESS. Instrumentação em display secundário: **IN_PROGRESS** na última consulta. APK generation/upload e reports upload ainda pendentes. Artifacts e hashes ainda não existem para este run.
- Não atribuir os resultados do CI #337 ao SHA #343. Não marcar lote concluído nem aumentar o progresso global antes de instrumentação, APK, reports, size e SHA-256.
- Próximo passo: acompanhar run `https://github.com/jabesguitar/Lyravoxen/actions/runs/47354747949`; se falhar, obter logs e corrigir sem remover testes. Se verde, acrescentar teste instrumentado direto de DesktopAppIconCache/trim/recovery e avançar para a capability matrix do display externo usando APIs públicas, sem duplicar ExternalDisplayLaunchPolicy.
- Progresso global continua em **42% / 58%** conforme metodologia ponderada P0 40%, P1 35%, P2 15%, P3 10%; último quadro P0 57%, P1 45%, P2 23%, P3 0%. Recalcular somente após gate e revisão dos critérios.
- Nenhuma homologação física. Emulador de display secundário não confirma DP Alt Mode, HDMI/VGA, adaptadores ou compatibilidade por SKU.


## CI #343 — SUCCESS / APK E RELATÓRIOS VERIFICADOS

- Run `47354747949` SUCCESS no SHA funcional `1a3c00f2e4ea5955b3f76ec016894e488e9d1ad5`, branch `feature/android-foundation`.
- Relatórios XML extraídos e somados: **103 testes unitários +25 instrumentados =128/128**, zero failures, errors ou skipped; 19 arquivos XML analisados.
- APK extraído: `17.469.629` bytes; SHA-256 `de0b0314c2e8741f12cf37f6824c6af3fe0deaffd7d0d62b27943b4930894d18`.
- Artifact ZIP APK `15851662241`: 16.768.018 bytes; SHA-256 `061f7c030cf4fe356833261f165542e3b9ca0427fd3b18ad445e4700b4a47d1e`.
- Artifact ZIP reports `15851327348`: 111.970 bytes; SHA-256 `9b62088d4d85ac52a673383a395529d9d77b6b80fea37c76f9c4206b4dfdc678`.
- Artifacts expiram em `2026-12-18T14:39Z`. Os hashes foram calculados nos ZIPs e no APK extraído, separadamente.
- Lote de perfil runtime/cache/lifecycle/histerese térmica está validado por CI #343. Ainda falta teste instrumentado direto do LruCache real e fluxo de trim/recovery; não declarar toda a memória guardian concluída.
- Próximo lote dependente liberado: teste instrumentado do DesktopAppIconCache/trim/recovery + capability snapshot de display externo, usando as políticas já existentes e sem duplicar controlador. Manter minSdk23 e não inferir suporte físico de USB-C.
- Progresso global de referência ainda precisa ser recalculado pelo roadmap ponderado; não usar commits/docs como pontos. Nenhuma homologação física foi feita.


## LOTE D — CACHE INSTRUMENTADO E CAPABILITIES DE DISPLAY — COMMIT d847356

- Commit funcional: `d847356f0a4bd47118fec0fcf82f5d73415efaa6`; base `81d270e581799bff4d4cee134f3bbc6b034a8ef4`; branch `feature/android-foundation`.
- CI #344: run `47357057877`, https://github.com/jabesguitar/Lyravoxen/actions/runs/47357057877. Último estado observado: checkout/JDK/SDK/emulador/Gradle SUCCESS; compilação Kotlin IN_PROGRESS; instrumentação/APK/artefatos pendentes.
- Cache: zero-entry executa evictAll e reduz o maxSize real ao mínimo permitido pelo LruCache (1, pois a API exige maxSize positivo); probes internal somente para testes; instrumentação usa Activity real do APK para verificar trim moderado, UI_HIDDEN, evicção e recuperação.
- DevicePowerRepository: instrumentação testa publicação de onTrimMemory/onLowMemory no SharedFlow e sinalização memoryPressure.
- Display: ExternalDisplayCapabilitiesReader coleta validade, estado, FLAG_PRESENTATION, FLAG_PRIVATE, Display.Mode e DeviceProductInfo API31+ quando disponível. ExternalDesktopController usa os fatos na seleção; displays privados/inválidos/off/host não devem ser selecionados. Teste usa overlay display e teste unitário cobre elegibilidade.
- Não inferir HDMI, USB-C DP Alt Mode ou qualidade do adaptador por DisplayManager. DeviceProductInfo pode informar DIRECT/TRANSITIVE/BUILT_IN/UNKNOWN, mas pode ser null e descrever dispositivo intermediário. Modos lógicos não provam compatibilidade física de cabos.
- Referências: https://developer.android.com/reference/android/view/Display ; https://developer.android.com/reference/android/hardware/display/DeviceProductInfo ; https://developer.android.com/reference/android/view/InputDevice ; https://developer.android.com/reference/android/hardware/input/InputManager ; https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose ; https://developer.android.com/develop/ui/compose/touch-input/keyboard-input/commands .
- Próxima etapa após CI #344 verde: baixar XMLs/artefatos, conferir failures/errors/skipped, tamanho e SHA-256 do APK; não presumir total de testes igual ao #343.
- Próximo lote: detecção dinâmica de teclado/mouse/trackpad via InputManager.InputDeviceListener (API16+) e InputDevice.supportsSource; isExternal é API29+ e exige fallback desconhecido em API23–28. Integrar foco visível, Tab/setas/Enter, hover, clique direito e scroll; preservar DesktopKeyPolicy e atalhos. Testar periféricos conectados/removidos.
- Roadmap: P0-04 recebeu leitura/capability de display, aguardando CI #344 e testes físicos; P0-05 recebeu instrumentação direta do cache e eventos, aguardando CI #344 e continua parcial até logs de transição/recovery e validação física; P0-06 continua com foco/hover/teclado/mouse pendentes.
- Progresso global permanece **42% /58%** até CI #344 verde e reconciliação objetiva. Não aumentar por commit ou código não validado. Nenhuma homologação física.
- Regra: um commit funcional por lote; documentação separada quando necessário; não alterar main, não fazer merge, Android APK apenas, minSdk23, não remover testes, preservar áudio/MediaSession/letras/projeção/fila/ACKs e área útil.


## OBSERVAÇÃO CI #344 — JOB DE COMPILAÇÃO SEM NOVA ATUALIZAÇÃO

- Run `47357057877` / job `145124288744` / commit funcional `d847356f0a4bd47118fec0fcf82f5d73415efaa6`.
- Última leitura: run `in_progress`; checkout, JDK17, SDK, pacote emulator e Gradle SUCCESS; `1 - Compile Android layout and Kotlin sources` IN_PROGRESS desde `2026-12-04T14:44:36Z`; updated_at não avançou além de `14:44:04Z`. Sem artifacts; logs indisponíveis enquanto job permanece ativo.
- Não interpretar IN_PROGRESS como sucesso ou falha. Integração GitHub conectada não expõe cancelamento nem workflow_dispatch; não foi possível forçar retry pelo agente. Aguardar atualização ou cancelar/reexecutar #344 pelo GitHub Actions UI se continuar sem heartbeat.
- HEAD documental anterior: `3ac990ea057978dff0dd474be6d752572f945987`; commit funcional alvo permanece `d847356f0a4bd47118fec0fcf82f5d73415efaa6`.
- Progresso global permanece 42%; sem aumento enquanto o gate estiver inconclusivo.
