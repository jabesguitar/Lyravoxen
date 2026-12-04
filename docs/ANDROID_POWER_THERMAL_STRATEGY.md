

## 04/12/2026 — Memory Guardian C2 planejado após CI #336

- CI #335 valida ComponentCallbacks2 process-scoped e DevicePowerPolicy MEMORY_PRESSURE; CI #336 valida patches atômicos de estado.
- Próxima integração: MutableSharedFlow de trim events com replay, LruCache de Drawable limitado por iconCacheEntries, Semaphore limitado por maxConcurrentVisualTasks, app drawer com loadIcon lazy apenas para itens visíveis.
- UI_HIDDEN deve limpar cache reconstruível; RUNNING_LOW/MODERATE/CRITICAL reduz cache conforme severidade; onLowMemory esvazia cache. Nunca apagar arquivos do usuário, letras, fila ou dados persistentes.
- DesktopPerformanceProfile deve ser detectado uma vez por Activity/sessão, sem polling de thermal headroom. A pressão transitória não muda o tier-base nem reduz fontes/canvas.



## 04/12/2026 — CI #335 aprovada / Memory Guardian inicial

- ComponentCallbacks2 process-scoped está implementado em DevicePowerRepository e validado pela CI #335 (98 unit +25 instrumented).
- RUNNING_MODERATE/LOW/CRITICAL e níveis de background relevantes ativam pressão transitória. UI_HIDDEN é diferenciado como sinal de liberação de caches, mas a liberação efetiva ainda não está conectada.
- Recuperação é verificada ao adquirir lease com lowMemory=false e >=512 MiB. O estado é preservado em updates de bateria/temperatura.
- DevicePowerPolicy MEMORY_PRESSURE ajusta polling de Pedidos para 60s; THERMAL_GUARD mantém prioridade com 90s.
- DesktopPerformancePolicy/Profile aceitam o sinal, porém o app drawer/Compose ainda precisa consumir cache/concorrência/preload na prática.



## 04/12/2026 — Memory Guardian process-scoped (commit 5869a1c)

- DevicePowerRepository registra uma única instância de ComponentCallbacks2 no applicationContext; sem polling contínuo e sem Activity/View retida.
- RUNNING_MODERATE/LOW/CRITICAL e níveis de background relevantes ativam pressão transitória. UI_HIDDEN é distinguido como sinal para liberar caches, não prova de pressão. onLowMemory ativa o guard.
- Estado de memória é preservado quando AndroidPowerMonitor publica bateria/temperatura. A recuperação é verificada em aquisição de lease, com lowMemory=false e pelo menos 512 MiB disponíveis.
- DevicePowerPolicy adiciona MEMORY_PRESSURE (poll de Pedidos 60s) e mantém THERMAL_GUARD prioritário (90s). Áudio, ACKs e dados não são cancelados.
- DesktopPerformancePolicy/Profile aceitam o sinal de trim sem alterar o tier-base. Integração de cache/UI e teste instrumentado do callback permanecem pendentes; CI #335 valida a implementação atual.

# Estratégia de energia, temperatura e desempenho — Lyravoxen Android / DeX

Atualizado em 03/12/2026. Branch: feature/android-foundation. minSdk 23 preservado.

## Implementado nesta etapa

- DevicePowerPolicy.kt: política pura NORMAL / BATTERY_SAVER / THERMAL_GUARD.
- AndroidPowerMonitor.kt: monitora bateria, carregamento, Battery Saver e status térmico.
- MainActivity.kt: inicia/encerra monitor conforme lifecycle e ajusta polling de Pedidos.
- DevicePowerPolicyTest.kt: cinco testes unitários.
- androidTestImplementation kotlin-stdlib 2.5.0: runtime explícito no APK instrumentado.

Política atual:
- NORMAL: polling de Pedidos 20 s.
- BATTERY_SAVER: 60 s quando Battery Saver ativo ou bateria <=20% sem carregar.
- THERMAL_GUARD: 90 s quando thermal status >= MODERATE (Android value 2).
- Nível de bateria desconhecido não é tratado como baixo.
- Carregamento desativa a condição automática de bateria baixa.
- Proteção térmica tem prioridade.

## Próximas camadas

1. Seletor Automático / Economia / Normal, persistido e visível nas configurações.
2. Reduzir animações, efeitos decorativos e atualizações não essenciais no modo econômico.
3. Adiar tarefas não essenciais em background; preservar áudio solicitado, ACKs e sincronização ao vivo.
4. Exibir diagnóstico de bateria, perfil ativo e estado térmico sem expor temperatura física.
5. Testes instrumentados de lifecycle, Battery Saver e callbacks térmicos.
6. Medir consumo e temperatura em aparelhos reais, comparando baseline e modo econômico.
7. Testar 720p/1080p, monitor, Wi-Fi, áudio e dock/Power Delivery.

## Tecnologias e referências

- PowerManager: Battery Saver, getCurrentThermalStatus (API 29+), getThermalHeadroom (API 30+) e listeners térmicos (API 29+). Headroom não deve ser consultado continuamente; pode retornar NaN sem suporte.
- PerformanceHintManager (API 31+): informa ao sistema a duração-alvo de workloads; não controla clocks nem substitui proteção térmica.
- Android Adaptive Performance Framework: amostra oficial Google com monitoramento térmico e ajuste de workload/frame rate.
- Media3 MediaSessionService: manter áudio iniciado pelo usuário em segundo plano.
- WorkManager: trabalho adiável e persistente, não substitui sincronização em tempo real.

Fontes:
- https://developer.android.com/reference/android/os/PowerManager
- https://developer.android.com/reference/android/os/PerformanceHintManager
- https://developer.android.com/topic/performance/background-optimization
- https://developer.android.com/about/versions/17/changes/bg-audio
- https://github.com/android/games-samples/tree/main/agdk/adpf

## Limites de engenharia

Um app comum não controla diretamente CPU/GPU/clocks e não pode garantir que o aparelho nunca aqueça. O Android e o fabricante mantêm o controle térmico final. HDMI/DP Alt Mode, brilho, rede, codec, carregamento e DisplayLink podem elevar consumo. Não manter wakelocks permanentes nem desabilitar proteções térmicas. DisplayLink exige hardware genuíno e validação própria.

## Critérios de aceite

- Sem perda de fila, letra, estado ou ACK ao alternar perfis.
- Sem crash em API 23–28; nesses aparelhos o monitor térmico fica indisponível.
- Sem regressão no Media3 em segundo plano.
- Redução mensurável de trabalho não essencial antes de throttling severo.
- Nenhum percentual de economia divulgado sem medições repetíveis.


## Expansão proposta: Lyravoxen Device Guardian

Proposta registrada em 03/12/2026; ainda não aprovada para implementação. Documento completo: [docs/LYRAVOXEN_DEVICE_GUARDIAN_PLAN.md](LYRAVOXEN_DEVICE_GUARDIAN_PLAN.md). Inclui Thermal Guard com histerese/headroom opcional, Battery & Charging Guardian, Adaptive Rendering/ARR, Memory Guardian, CPU/workload hints, Storage Integrity, Connectivity/USB Guardian, Session Recovery, Perfetto/Macrobenchmark/Baseline Profiles. Manter minSdk23 e feature detection; não controlar clocks/corrente, não prometer evitar todo aquecimento. O usuário ainda decidirá quais blocos aprova.

## 2026-12-03 — aprovação e integração com Freeze Guardian

O usuário aprovou todas as camadas Device Guardian. A estratégia energética passa a operar em conjunto com o Freeze Guardian, documentado em docs/LYRAVOXEN_DEVICE_GUARDIAN_AND_FREEZE_PROTECTION.md. A política deve preservar áudio/MediaSession, fila, letras, Pedidos/ACKs e desktop externo antes de reduzir animações, previews, polling ou tarefas adiáveis.

A proteção anti-travamento inclui main-thread/ANR (StrictMode em debug e I/O fora da UI), Compose tracing, FrameTimeline/Perfetto, Macrobenchmark/Baseline Profiles, limites de concorrência/backpressure, lifecycle do Media3 separado da Activity, continuidade de áudio e recuperação idempotente do display externo. Nenhuma dessas camadas deve ser presumida pronta apenas por constar no plano: cada uma exige implementação, testes, CI e medição física.

Build #238 foi auditada e falhou em 1/15 instrumentados por NoClassDefFoundError kotlin.jvm.internal.Intrinsics no provider de teste. O provider Kotlin foi substituído por Java nos commits 4a9996f e 9fa3e47; a nova CI ainda precisa confirmar a correção.


## 04/12/2026 — Tier-base e pressão transitória
LITE/BALANCED/PREMIUM descreve capacidade sustentada do hardware. Memória disponível/lowMemory e thermal status não reclassificam o tier; reduzem temporariamente cache, preload, concorrência e trabalho não essencial. Android recomenda ComponentCallbacks2.onTrimMemory para sinais de memória, evitando polling repetitivo de getMemoryInfo. Commit A1 22250d2 aguarda CI.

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
- Última leitura da API GitHub: run `in_progress`; checkout, JDK17, SDK, pacote emulator e Gradle SUCCESS; `1 - Compile Android layout and Kotlin sources` IN_PROGRESS desde `2026-12-04T14:44:36Z`; updated_at do run não avançou além de `14:44:04Z`. Sem artifacts disponíveis; logs não retornaram enquanto job continua ativo.
- Não interpretar IN_PROGRESS como sucesso nem como falha. A sessão GitHub conectada não expõe cancelamento de run nem workflow_dispatch; não foi possível forçar retry pelo agente. Aguardar atualização ou o usuário pode abrir Actions e cancelar/reexecutar #344 se continuar sem heartbeat.
- HEAD documental atual antes do próximo registro: `3ac990ea057978dff0dd474be6d752572f945987`; commit funcional alvo de CI segue `d847356f0a4bd47118fec0fcf82f5d73415efaa6`.
- Progresso global permanece 42%; sem aumento enquanto o gate estiver inconclusivo.
