

## 04/12/2026 — Perfil de desempenho aplicado ao app drawer

- DesktopPerformanceProfile será consumido pela ExternalDesktopActivity e pelo DesktopWorkspace.
- InstalledAppCatalog deve retornar metadados, não carregar Drawable para todos os aplicativos. Ícones são carregados sob demanda para itens visíveis na LazyVerticalGrid.
- LruCache limitada por iconCacheEntries e Semaphore limitada por maxConcurrentVisualTasks; trim events evictam/encolhem cache. Lista completa de apps permanece disponível.
- Em pressão, usar placeholders e adiar preload; nunca reduzir fonte/canvas, cortar letras, interromper áudio ou atrasar ACKs.



## 04/12/2026 — Integridade do estado e adaptação por hardware

- DesktopSnapshot é process-scoped. Atualizações de workspace (letras, seção, Bíblia, busca) e áudio (título, playback, fila) devem ser patches atômicos independentes; não substituir o objeto inteiro por uma superfície.
- O áudio continua pertencendo ao MediaSession/LocalAudioService único. Activity externa apenas observa/controla via MediaController.
- O tier LITE/BALANCED/PREMIUM e a geometria do display são independentes. Pressão transitória não pode reduzir fontes/canvas nem cortar conteúdo essencial.
- A integração real do orçamento de ícones/cache/concorrência continua pendente após CI #335.



## 04/12/2026 — Adaptação visual e orçamento por hardware

- Geometria de janela continua independente do tier: DesktopLayoutProfile usa dp/medidas do display; não reduzir fontes/canvas por pressão transitória.
- LITE/BALANCED/PREMIUM deve ajustar apenas cache de ícones, preload, concorrência visual, efeitos e tarefas não essenciais. Memória/temperatura transitórias apertam o budget sem rebaixar o tier-base.
- A classe de perfil recebe o sinal de trim de memória, mas a aplicação efetiva no app drawer/ícones/caches ainda precisa ser integrada e testada. Não marcar a adaptação visual completa nesta etapa.

# Lyravoxen Android — Desktop Visual Design Specification
Updated: 2026-12-04
Branch: feature/android-foundation

## Product direction (user requirement)
Build a beautiful, modern, elegant, sophisticated, calm, minimal, first-class desktop workspace inside the Android APK. It must feel like a real computer desktop, not like a remote control for the Windows edition and not like an artificial dashboard full of cards, buttons, neon, or decorative effects. It must be easy to learn and comfortable for long work sessions. The user explicitly asks that research, decisions, implementation, tests, and progress remain documented in this repository, and that every conversation handoff include a complete continuation command.

## Visual principles
1. Quiet confidence: generous negative space, disciplined alignment, restrained depth, subtle surfaces, no excessive borders or glowing effects.
2. Clear hierarchy: desktop canvas first; app icons and names concise; dock/taskbar compact; system status secondary; Start/app library searchable but not permanently occupying the workspace.
3. Familiar computer interaction: desktop shortcuts, single clear launcher, taskbar/dock, app switching, keyboard focus, pointer hover/focus states, context actions only where functional.
4. Consistency: one icon family and optical sizing; consistent spacing/radii/type scale; predictable selected/hover/pressed/disabled states.
5. Accessibility: readable text at common monitor distances, sufficient contrast, scalable density, keyboard navigation, TalkBack semantics, touch targets where touch is used.
6. Restraint: avoid emoji and arbitrary Unicode glyphs as final product icons; use coherent vector assets or Material Symbols/Icons already available and license-reviewed. Avoid gratuitous animation.
7. Performance: one APK with automatic LITE/BALANCED/PREMIUM behavior; no large wallpaper/video/blur dependency; lazy icon decoding, bounded caches, reduced motion/effects on low-RAM devices.

## Proposed visual language (assistant proposal; not yet user-approved as immutable)
- Deep graphite / midnight blue foundation with soft neutral surfaces; one controlled cool accent (cyan/blue) used for active state and primary action only.
- Wallpaper: understated abstract gradient or softly textured composition, low contrast behind shortcuts; no fake glass blur that burdens low-end hardware.
- Typography: native Android sans-serif with clear title/body/label hierarchy; avoid tiny all-caps labels as primary navigation.
- Desktop canvas: uncluttered, optional small set of pinned Lyravoxen shortcuts, user can add/remove/reorder later.
- Dock: centered or edge-aligned according to aspect ratio, compact app shortcuts, active indicator, launcher button, currently playing indicator; no duplicate navigation rails plus duplicate bottom buttons.
- Start/app drawer: searchable, categorized or alphabetically organized installed apps; app icons and labels, no excessive cards.
- Workspace content: Lyravoxen modules open in focused, adaptive work areas; preserve the existing single audio engine/session.
- Status area: discreet clock/date, display/connection status, audio state and system controls only when available.

## Desktop structure and interaction
- Desktop home: wallpaper/canvas, few shortcuts, context menu, optional workspace switcher.
- Dock/taskbar: Start, pinned Lyravoxen modules, running/active marker, audio mini-control, clock/status.
- Start: keyboard-first search, installed-app list, Lyravoxen module shortcuts, recently used only if backed by real state.
- App drawer: responsive grid based on available dp width; lazy loading and real package/activity revalidation at launch.
- Windows: only actual supported Android activities/windows or Lyravoxen-owned module windows. Never fake windows for third-party apps or imply OEM capabilities not available.
- Input: mouse hover/click, keyboard navigation and shortcuts, focus restoration, touch fallback.
- Responsive: derive layout from current window/display size and density, not a cached Display object; support 4:3, 16:9, ultrawide and compact fallback.

## Engineering standards
- Preserve minSdk 23 and one APK. Do not add mandatory paid APIs, root, Shizuku, QUERY_ALL_PACKAGES, hidden APIs, or privileged assumptions.
- Do not add Material 3 Adaptive or other dependencies without checking current Gradle catalog, minSdk/API behavior, transitive size, license, maintenance, and tests. Prefer existing Compose primitives until a dependency has a clear measurable benefit.
- Use Android window size classes/adaptive principles where compatible with minSdk 23. Avoid orientation locks, hard-coded monitor pixel dimensions, stretched content and assumptions that Display is constant.
- Use dp/sp, query current display/window configuration, handle configuration and hotplug changes, mouse/keyboard and focus.
- Desktop session must not own a second audio player. Keep one LocalAudioService/MediaSession/ExoPlayer.
- Separate content state and audio state using domain patches/reducers so stale external-activity snapshots cannot overwrite current audio state.
- Keep LITE/BALANCED/PREMIUM in the same APK; LITE limits visual effects, icon decoding/cache and background work, not core usability.
- Preserve the API 23 Presentation fallback; modern desktop windowing is used only when the OS/OEM provides it.

## Acceptance checklist
- [ ] First screen reads as a polished computer desktop, not a control panel.
- [ ] No duplicated navigation surfaces competing for attention.
- [ ] Final icons are coherent vector assets, not placeholder glyphs/emoji.
- [ ] Start search filters actual installed apps and Lyravoxen modules.
- [ ] Dock shortcuts work and active state is truthful.
- [ ] Clock/date and connection state are real, not hardcoded.
- [ ] Desktop shortcuts are actionable; no fake functionality.
- [ ] App drawer handles empty/loading/error/search states.
- [ ] Layout responds to compact, medium, expanded, 4:3, 16:9 and ultrawide windows.
- [ ] Mouse, keyboard, focus and TalkBack semantics are tested.
- [ ] LITE devices remain smooth and readable.
- [ ] Audio continues through navigation/app launch and remains a single session.
- [ ] CI compiles, unit tests and instrumented tests pass; APK artifact and SHA-256 are recorded.
- [ ] Physical tests are separately recorded by model, Android version, cable/connection mode, monitor resolution and observed limitations.
- [ ] Appetize preview is reviewed, but is not treated as physical USB-C/HDMI or OEM desktop validation.

## Research and implementation references
- Android Developers, connected displays and desktop windowing (2026-03-03): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Android adaptive do's and don'ts: https://developer.android.com/develop/adaptive-apps/guides/adaptive-dos-and-donts
- Android support different display sizes: https://developer.android.com/develop/adaptive-apps/guides/support-different-display-sizes
- Android keyboard/mouse Compose codelab: https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose
- AOSP desktop windowing overview: https://source.android.com/docs/core/display/desktop-windowing
- Taskbar open-source project (UX reference only; do not add as dependency without review): https://github.com/farmerbb/Taskbar

## Platform truth / compatibility
Android 16 QPR3 connected-display desktop sessions are available only on supported Pixel/Samsung hardware, not universally. Android 17 per-display desktop windowing and OEM eligibility are not a baseline for minSdk 23. On unsupported devices, keep the Lyravoxen-owned Presentation-based workspace where external presentation is possible; if video output itself is not supported by the hardware, do not promise HDMI/USB-C desktop mode. Investigate wireless display paths separately and clearly disclose OEM/network requirements.

## Current implementation status
- Initial shell and launcher/dock/start menu were introduced in commit 26c0b195c8380cade18f9d574446b8290eb2039b.
- That commit's CI #326 failed at compile due to missing Compose Box import (three unresolved Box references). No APK was generated and tests did not run.
- Fix commit: 3969fa177d84337400d5bd28f8c227c3b41c0fd1 adds the missing import. CI  #327 run 47268265723 is in progress; Kotlin/Compose compile active at the time of this document; not yet validated.
- The shell is a foundation, not the final design. Unicode glyph placeholders, duplicated rail/dock navigation, hardcoded status and static cards require refinement before visual acceptance.
- User's Appetize feedback remains binding: prior Android UI looked like a basic Windows remote-control panel; the real desktop design was missing and must be visibly elevated.

## Next engineering sequence
1. Close CI #327; if green, download APK, verify size/hash and inspect test counts; if red, diagnose logs and fix without deleting tests.
2. Refactor shell visual hierarchy: remove duplicate nav, replace placeholder glyphs with coherent vector icons, add a restrained wallpaper/canvas and desktop shortcuts.
3. Make Start search functional across apps and modules; make dock state real; add actual clock and display/connection state.
4. Add persistence for pinned shortcuts only after a state/data migration and test plan.
5. Implement workspace/module windows only for Lyravoxen-owned modules and actual Android-supported app windows.
6. Fix stale snapshot risk with domain-specific content/audio patches and unit tests.
7. Validate on emulator and physical device separately; no physical pass until tested on real hardware.


## Additional research decision — icons and adaptive Compose (04/12/2026)
- Android Developers now recommends Material Symbols Vector Drawable XML assets instead of adding the full legacy Material Icons library. The extended icon dependency is large and can increase APK size/build time; do not add it wholesale to this low-end-device APK. Select only the required Material Symbols SVG/XML assets, keep one visual style/weight, and preserve attribution/license notes (Apache 2.0).
- Material 3 Adaptive is the official route for canonical adaptive panes and window-size classes. Evaluate it only after inspecting compatible versions/minSdk and actual benefit; do not blindly add dependencies while the shell/CI baseline is unstable. Existing Compose primitives can cover the initial desktop shell.
- References: https://developer.android.com/develop/ui/compose/resources ; https://developer.android.com/jetpack/androidx/releases/compose-material3 ; https://developers.google.com/fonts/docs/material_symbols ; https://github.com/google/material-design-icons
- This supports the user's preference for premium, consistent icons without importing a large icon pack or making the APK heavy.

## DeX-inspired adaptive desktop mode — user requirement added 04/12/2026

The user wants the Android app to recognize a compatible external display when an HDMI/USB-C adapter is connected, assess the phone's capability, and automatically open a desktop workspace. The desktop should remain beautiful, modern, elegant, sophisticated, minimal and easy to use on all supported devices, while reducing unnecessary workload on modest phones to limit heat and battery use.

### Product decision: one identity, adaptive presentation
Do NOT create three unrelated desktop designs. Keep one coherent design system, typography, icon family, interaction model and information architecture. Adapt layout to the actual available app window/display size, and adapt visual/performance budget independently:
- LITE: same desktop identity; simpler background (static/low-cost), no blur/heavy shaders, minimal motion, smaller bounded icon cache, lazy app icon decoding, conservative preloading and limited concurrent expensive tasks. Preserve readability, shortcuts, dock, search and core workflow.
- BALANCED: standard desktop composition, moderate transitions, bounded prefetch and normal multitasking budget.
- PREMIUM: same design language, fuller desktop canvas, more optional workspace panes/animations only when measured performance and thermal headroom allow it.
- Window-size class determines layout geometry (compact/medium/expanded/large/extra-large), not the device's marketing tier. A modest phone connected to a 1080p monitor can still use the full external desktop canvas, while using the LITE rendering budget. A powerful phone in a narrow window should not force a desktop layout.
- Do not lower output resolution arbitrarily or shrink UI to "save pixels"; reduce expensive effects, overdraw, decode/preload work, animation and concurrency. Respect Android display density and monitor mode. Never make text tiny.

### Automatic connection flow
1. App is running visibly; DisplayManager listener is registered.
2. Adapter/dock/display link makes Android expose a valid logical external display eligible for presentation.
3. OnDisplayAdded / OnDisplayChanged re-queries DisplayManager and selects an eligible presentation display (never assume every added display is external).
4. Detect device capability profile once at startup and refresh it when meaningful conditions change; compute the UI performance budget.
5. Query live display bounds/density/mode; calculate window-size class independently from performance tier.
6. Open the Lyravoxen-owned external desktop automatically on the eligible display. Prefer supported secondary-display Activity where the platform/OEM permits it; fall back to Presentation. Do not start a competing second audio engine.
7. On display removal, close/recover gracefully, retain phone session and audio, and avoid stale display references.
8. If app is backgrounded, do not force an Activity launch against Android background-start restrictions. Show a notification/entry point or wait until the user returns, depending on supported system behavior. If the app is visible, automatic opening can proceed.
9. If a cable/adapter does not expose a logical display, do not claim HDMI desktop detection. Show a truthful explanation; USB-C connector presence alone is not proof of DP Alt Mode or video output.

### Device capability assessment — no model-name guessing
Use a conservative capability score/profile built from:
- ActivityManager.isLowRamDevice()
- ActivityManager.MemoryInfo.totalMem and availMem/lowMemory (API 16+, minSdk23 compatible)
- ActivityManager.memoryClass; treat largeMemoryClass only as app heap budget, NOT physical RAM.
- available CPU core count/ABI only as secondary hints, not as sole classifier
- screen/display/window metrics, refresh rate and actual available display bounds
- API capabilities and OEM/platform support for external Activity/windowing
- live thermal state/headroom where available (PowerManager thermal APIs API29+/30+), with graceful fallback on older APIs
- current memory pressure and battery saver state where relevant
Do not rely on device marketing name or a hard-coded whitelist. Do not infer GPU power from wide-gamut support. Use stable conservative thresholds and tests; allow dynamic downgrade from PREMIUM to BALANCED/LITE when memory pressure or thermal conditions rise, with hysteresis/debounce to avoid tier flapping. Upgrading can wait until the device is cool/stable.

### Current implementation evidence (inspect current branch before changing)
- ExternalDesktopController already implements DisplayManager.DisplayListener, registers it in start(), re-queries presentation displays, handles onDisplayAdded/onDisplayChanged/onDisplayRemoved and calls openIfAvailable(). When the host lifecycle is STARTED, it automatically opens a supported secondary-display Activity or Presentation. This is the beginning of the requested plug-and-open flow, not yet a complete DeX product.
- Current ExternalDesktopController dismisses Presentation on host ON_STOP; this is a known independence/lifecycle issue. A separate Activity path is attempted only on supported API/OEM combinations; keep Presentation fallback.
- DesktopPerformanceProfile exists, but its current detect() uses lowRam + memoryClass and (API S + largeMemoryClass >= 256) for PREMIUM. This is not a robust physical-RAM/thermal-aware classification. Fix it using MemoryInfo.totalMem and conservative evidence, then add tests. Do not confuse largeMemoryClass with device RAM.
- Do not implement the new profile algorithm while build #327 is running; close CI first.

### Thermal-aware behavior
- Use PowerManager.addThermalStatusListener from API29 and getThermalHeadroom only API30+; avoid frequent polling (headroom sensor is slow-moving and calls too often can return NaN).
- When thermal state/headroom worsens: stop optional animation, defer icon preloads, reduce nonessential background work and concurrent decode, but never stop audio, break lyrics projection, or make essential controls disappear.
- Avoid asserting this guarantees lower device temperature. It reduces app workload; actual heat depends on OEM, charging, screen brightness, radio and environment.
- Keep UI smooth; do not continuously rebuild/reclassify on every sensor event.

### Acceptance checklist additions
- [ ] With app foregrounded, connect a supported video adapter: DisplayManager event is received and desktop opens automatically on eligible external display.
- [ ] Unplug display: desktop closes/recover safely, phone UI remains usable, audio session remains intact.
- [ ] Unsupported adapter/device: no false-positive, no crash, clear explanation/fallback.
- [ ] Same design identity across LITE/BALANCED/PREMIUM; only capability-appropriate density of features/effects changes.
- [ ] LITE connected to large monitor still uses full readable external workspace while limiting effects/memory/preload.
- [ ] Window size class and performance tier are tested independently.
- [ ] Thermal downgrade uses listener/headroom where supported and does not flap; fallback on API23–28.
- [ ] Background connection obeys Android activity launch restrictions; no forced pop-up over another app.
- [ ] Profile tests cover low-RAM flag, total RAM boundaries, memory pressure, API levels and thermal capability absence.
- [ ] No claims of universal DP Alt Mode/HDMI or Samsung DeX integration. This is Lyravoxen's own DeX-inspired workspace.

### Research references
- DisplayManager / display events: https://developer.android.com/reference/android/hardware/display/DisplayManager and https://developer.android.com/reference/android/hardware/display/DisplayManager.DisplayListener
- Physical RAM info: https://developer.android.com/reference/android/app/ActivityManager.MemoryInfo
- Thermal status/headroom: https://developer.android.com/reference/android/os/PowerManager and https://developer.android.com/games/optimize/adpf/thermal
- Adaptive window sizing: https://developer.android.com/develop/adaptive-apps/guides/use-window-size-classes and https://developer.android.com/develop/adaptive-apps/guides/adaptive-dos-and-donts
- Background activity launch restrictions: https://developer.android.com/guide/components/activities/secure-bal

### Adaptive presentation matrix (one design system)

| Dimension | LITE | BALANCED | PREMIUM |
|---|---|---|---|
| Wallpaper | static, low-cost | static with subtle depth | subtle depth/optional restrained motion |
| Blur/shaders | off | only if cheap and measured | optional, never required |
| Icons | lazy decode, small bounded cache | lazy decode + modest prefetch | bounded cache + selective prefetch |
| Motion | reduced | short, restrained transitions | same restrained motion; no gratuitous effects |
| Multitasking | core workspace, conservative concurrency | normal workspace and bounded tasks | optional additional Lyravoxen panes if measured |
| Essential features | all retained | all retained | all retained |

The external display layout itself is selected independently by current available window bounds and density. The same LITE phone can render a wide desktop canvas on a supported monitor; it simply avoids expensive optional effects and preloading.

### Plug-and-open interaction contract
- Default behavior: automatic desktop opening is enabled when the Lyravoxen app is visible and Android reports an eligible external presentation display.
- A user who manually closes the desktop for the current connection must not have it immediately forced open again; preserve the existing manual-dismiss protection.
- When the monitor disconnects, return to the phone experience without interrupting the audio session or losing the current workspace.
- When the app is not visible, respect Android background-activity launch rules; don't force the app over another foreground application.
- If display detection succeeds but Activity-on-secondary-display is rejected by the OEM, transparently fall back to Presentation. If neither works, report the real limitation.

### Initial classification policy — provisional, must be calibrated
Use physical RAM from MemoryInfo.totalMem as a primary coarse signal, combined with isLowRamDevice, current memory pressure, app memoryClass, supported APIs and thermal budget. Initial bands may be tested around <=3 GB (LITE), 3–6 GB (BALANCED), and >=6 GB (candidate PREMIUM), but these are not final universal thresholds. Validate against representative low/mid/high devices and revise using measured frame stability, memory pressure and thermal behavior. A low-RAM flag or sustained pressure overrides an otherwise high RAM band. largeMemoryClass is an app heap allowance, not device RAM. Wide-gamut support is a display color capability, not GPU performance. CPU core count/ABI are weak secondary hints only.

### Audit of current performance-tier tests (04/12/2026)
The current DesktopPerformanceProfileTest only checks enum names and manually constructed profile values; it does not exercise detect() or prove that physical RAM, memory pressure or thermal changes choose the correct tier. Replace/extend it with a pure policy that can be tested without Android Context:
- input signals: total physical RAM MB, low-RAM flag, memoryClass, available RAM/lowMemory, API level, optional thermal status/headroom;
- output: LITE/BALANCED/PREMIUM plus resource budget;
- test boundary values, low-RAM override, pressure downgrade, unsupported thermal APIs and stable hysteresis;
- Context/ActivityManager adapter only collects signals; pure policy classifies.
Do not use wide gamut as a GPU benchmark. The current supportsWideGamut field may remain display metadata but must not drive performance tier.


### Implementação de performance — checkpoint 04/12/2026
A política pura separa orçamento de desempenho da geometria do monitor. Inputs incluem RAM do kernel (`MemoryInfo.totalMem`), `availMem`, `lowMemory`, `isLowRamDevice`, `memoryClass` auxiliar e thermal status/headroom quando suportados. `largeMemoryClass` é diagnóstico, wide-gamut é metadado. Limites de 3/6 GiB são provisórios. Pressão reduz efeitos, cache, preloads e tarefas simultâneas sem reduzir desktop canvas/tipografia ou tocar áudio/projeção/letras/controles críticos. Ainda falta conectar atualizações térmicas/memória em runtime ao orçamento process-scoped com histerese.


### Regra de execução em lotes — 04/12/2026
Mudanças de design, performance e interação devem ser planejadas e implementadas em lotes coerentes com testes e documentação, evitando fragmentação. Um commit por lote, revisão integral e CI antes de avançar. Preservar a identidade visual única entre LITE/BALANCED/PREMIUM; adaptar somente o orçamento de renderização, nunca reduzir arbitrariamente fontes ou canvas externo.


## 04/12/2026 — Preservação visual sob pressão
O tier é orçamento de execução, não geometria de desktop. Sob pressão térmica/memória reduzir efeitos, animações, preloads, cache e concorrência visual. Preservar canvas, fontes legíveis, área de navegação, blocos de letras, controles, áudio e projeção. Não esconder apps; carregar ícones sob demanda.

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
