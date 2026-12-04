# Checkpoint atualizado — 04/12/2026 — #321 validada / #325 pendente

## Branch e restrições
- Repository jabesguitar/Lyravoxen; branch feature/android-foundation.
- HEAD de código conhecido: 5beb17368b9f4b8303081eaa2b519331dd750f69.
- Não alterar main, Windows/PC ou merge.

## #321 fechada
- Run 47262593493 / SHA 944998786c89668adc3f099ef5b26072743ebf4c: SUCCESS.
- 78 unit +25 instrumented =103/103; zero failures/errors/skipped.
- APK artifact 15806474323; ZIP 16.721.914 bytes; ZIP SHA fc2cf20a34256bded1732c278eee8cd99a378705fc2ed17d5817c7b20adebeb9.
- APK interno 17.420.476 bytes; SHA256 a9ad4ed3079f8c337531a82542adc01d39d6934a24dc9d9f2b97aba0732056a1.
- Reports artifact 15807887847; ZIP 111.889 bytes; SHA d76fef18af645e471cb8aad8cb125811394122983aa50d0ac282965aaca9bc96.
- Artifacts expiram em 18/12/2026. Emulador API35; nenhum hardware físico validado.

## Lote posterior #321
- c123d40: DesktopPerformanceProfile LITE/BALANCED/PREMIUM.
- 93cadfb: 3 testes.
- 8718a06: revalidação PackageManager antes de launch.
- 5beb173: ajuste de critério Premium.
- #322–324 canceladas; #325/run47265793373 estava in_progress em compile/unit na última consulta.
- O perfil ainda não está integrado à UI; largeMemoryClass deve ser refinado contra RAM física.

## Estado e pendências
- Drawer/catalogue CI aprovado, porém app-third-party launch/return e áudio na troca pendentes.
- DesktopWorkspace externo é resumido; MainPanel não migrado.
- StateFlow/reducer cobre workspace/bloco; updates completos obsoletos ainda podem sobrescrever campos de áudio.
- P0: DesktopRepository/DesktopUiState com ações e patches por domínio; preservar única LocalAudioService/MediaSession/ExoPlayer.
- Dock/Start/favorites/clock/status/accessibility incompletos.
- Otimizar catálogo com ícones lazy e cache limitado.
- Compatibilidade DP Alt Mode/USB-C por modelo/SKU, não presumir em todo aparelho.

## Preview
- Guia docs/ANDROID_PREVIEW_GUIDE.md.
- Appetize upload manual https://appetize.io/upload. Não há sessão automática.
- Web emulator não valida HDMI/DP Alt Mode nem Activity real em display secundário; Firebase Device Streaming é alternativa via Android Studio/cotas.

## Progresso
- Global 42% concluído /58% restante, último valor reconciliado.
- Fases últimas registradas P0 57%, P1 45%, P2 23%, P3 0%, não recalculadas.
- P3 hardware físico 0%; não declarar 65%.

## Próxima ordem
1. Fechar #325, extrair logs/relatórios/APK/hash.
2. Revisar tier com RAM física e policy pura/testável.
3. Integrar perfil à UI e lazy icons.
4. Implementar DesktopRepository/DesktopUiState e evitar snapshot overwrite.
5. Dock/Start/favorites/clock/status/busca/accessibility.
6. Teste real app launch/return e áudio único.
7. Migrar MainPanel/domínios ao desktop externo.
8. CI vertical e atualizar registros.

# Checkpoint — Lyravoxen Android + Desktop — 04/12/2026

## Estado do repositório
- Repository: https://github.com/jabesguitar/Lyravoxen
- Branch: `feature/android-foundation`
- HEAD documental/código na criação deste checkpoint: `4fdff0bd773a0dd392a143dc680150939f56fc8f`
- Último commit de código enviado: `944998786c89668adc3f099ef5b26072743ebf4c` (#321)
- Não houve alteração em `main`, merge ou projeto Windows.

## Build e validação
- Última build integral verde: #319 / run `47260568004` / SHA `1dc91b409f69e9cc308e509fb30edd4d4191cd48`.
- #319: 79 unitários + 25 instrumentados = 104/104, 0 falhas, 0 erros, 0 ignorados.
- APK extraído #319 SHA-256: `dedd4d277b73ce33885ba86f210554f52e1073e0dfcd3e4ecc1bc518cb35ee91`.
- #320 / run `47262193465` / SHA `1883ffbcceabaabbefa7858c6fbefbcf29eeeb3e`: falhou em compile por política `ExternalDisplayLaunchPolicy` duplicada e chamada `canLaunch` inexistente. Nenhum APK válido.
- #321 / run `47262593493` / SHA `944998786c89668adc3f099ef5b26072743ebf4c`: compile Kotlin/Compose SUCCESS; KVM/TCG setup SUCCESS; instrumentação em display secundário IN_PROGRESS na última consulta; assembleDebug e uploads ainda pendentes. Não declarar #321 verde antes de conclusão.

## Código enviado em #320/#321
- `InstalledAppCatalog`: consulta apps com ACTION_MAIN/CATEGORY_LAUNCHER; remove o próprio app; labels/ícones; deduplica e ordena.
- `DesktopWorkspace`: botão Todos os apps, busca e grade de ícones.
- `ExternalDisplayAppLauncher`: tenta lançar o app no display usando ActivityOptions.setLaunchDisplayId.
- Reutiliza a policy existente `ExternalDisplayLaunchPolicy.resolve(ExternalDisplayLaunchCapabilities)`; API 26+, feature de Activities em display secundário, preflight de segurança API29+.
- Testes de policy cobrem API25, feature ausente, API26–28, aprovação e bloqueio API29+.
- Manifest contém `<queries>` limitado a MAIN/LAUNCHER; não solicita QUERY_ALL_PACKAGES.
- Catálogo/ícones carregam sob demanda ao abrir drawer; drawer fica oculto na Presentation fallback.
- Abertura de apps, janelas livres, minimizar/maximizar e taskbar dependem de permissões e recursos do Android/OEM; ActivityOptions não cria freeform por si só.

## Pesquisa e decisão Desktop
- Criado `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`.
- Direção: shell desktop premium próprio em Compose/Material 3; Android WindowManager controla as tasks/janelas reais. Não simular janelas, não usar hidden APIs e não exigir root/Shizuku/ADB no modo normal.
- Taskbar (Apache-2.0, minSdk21) é a melhor referência para launcher/dock/app drawer, mas libtaskbar adiciona SYSTEM_ALERT_WINDOW/PACKAGE_USAGE_STATS e exige launcher padrão/Developer Options; não integrada.
- XDesk, Dextop e MagicDesk GPL-3.0; apenas referência sem copiar código. DroidOS sem LICENSE verificável; não reutilizar código.
- Backends: Android 16 QPR3+ em aparelhos/OEM compatíveis usa desktop nativo; API26+ com feature secundária permite tentar abrir apps em display; API23–25 mantém Presentation; aparelhos sem saída de vídeo precisam de alternativa wireless/receiver para a interface Lyravoxen, sem prometer multitarefa de terceiros.
- Hardware: FAQ Xiaomi informa Redmi Note 13 4G consultado sem wired video output; Moto G9 Play e Moto G7 Play sem A/V out listado; Moto G32 ainda não confirmado; Samsung 2018 depende do SKU (S8/S9/Note8/Note9 são compatíveis com DeX). Fontes no relatório Desktop Product Vision.

## Progresso
- Último percentual global reconciliado: 42%, anterior ao lote #320.
- Não incrementar automaticamente por commit ou build verde; recalcular com o roadmap ponderado.
- Fases registradas anteriormente: P0 57%, P1 45%, P2 23%, P3 0% — precisam de reconciliação com o escopo Desktop ampliado.
- Meta urgente do usuário: buscar 65% real até amanhã, sem inflar métricas.

## Próxima ação obrigatória
1. Poll run #321 `47262593493` até status final.
2. Se instrumentação falhar, baixar logs e corrigir causa sem remover testes.
3. Se #321 verde, extrair XMLs e confirmar contagens, falhas, APK e SHA-256.
4. Adicionar teste instrumentado do InstalledAppCatalog e fluxo app launch/return se viável; testar app removido entre scan e launch.
5. Preservar estado do DesktopWorkspace e reprodução única Media3 ao alternar app.
6. Lote seguinte: dock/favoritos/Start menu e capability diagnostics, sem dependências grandes.
7. Depois, consolidar DesktopRepository/DesktopUiState por domínio e resolver snapshots obsoletos.
8. Atualizar comando de retomada, roadmap, paridade, plano de testes e progresso real.

## Documentos atualizados
- `RETOMADA_ATUAL.md`
- `MEMORIA_CONTINUA.md`
- `docs/ANDROID_BUILD_INDEX.md`
- `docs/ANDROID_COMPLETION_ROADMAP.md`
- `docs/ANDROID_FEATURE_PARITY.md`
- `docs/ANDROID_FUNCTIONAL_TEST_PLAN.md`
- `docs/ANDROID_EXTERNAL_ACTIVITY_ARCHITECTURE.md`
- `docs/ANDROID_ACCELERATED_DELIVERY.md`
- `docs/ANDROID_DESKTOP_PRODUCT_VISION_2026-12-04.md`
- `docs/COMANDO_RETOMADA_LYRAVOXEN_ANDROID.md`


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
