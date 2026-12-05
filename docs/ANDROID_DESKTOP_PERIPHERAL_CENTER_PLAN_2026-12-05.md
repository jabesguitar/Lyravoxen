# Lyravoxen Android Desktop — Peripheral Center & Phone Input
Date: 2026-12-05
Status: user-approved product direction; architecture plan, implementation not yet validated.

## User-confirmed direction
The user explicitly approved using the phone itself as a keyboard and touchpad for Desktop Space, alongside physical keyboard/mouse auto-detection and manual selection. The phone should reduce dependency on hubs/accessories without making physical peripherals unsupported. Also add phone-origin audio output selection (wired/Bluetooth headset when Android exposes the route) and an optional peripheral center.

## Existing implementation discovered
- ExternalInputDeviceMonitor already enumerates non-virtual InputDevices and observes add/remove/change through InputManager callbacks.
- Existing descriptors include keyboard, mouse, touchpad, virtual/external facts, with externality marked unknown below API 29.
- ExternalDesktopActivity lifecycle owns the monitor and publishes connected-device state.
- DesktopWorkspace remains canonical; do not fork another workspace or instantiate a new Media3 player/session.
- Current app: minSdk 23, targetSdk 35, compileSdk 37. Keep Lote B immutable; evaluate targetSdk 36 in an isolated later experiment.

## Proposed implementation tracks
### DEX-INPUT-1 — Phone input surface (priority)
- Opt-in phone-side controller: Touchpad, Keyboard, Media controls, Navigation/shortcuts.
- Gestures: pointer movement over Lyravoxen-owned surfaces, tap/click, two-finger scroll, long-press/right-click affordance, drag, sensitivity/reversal options.
- Keyboard: text entry for focused Lyravoxen-owned fields; shortcut strip (Esc, Tab, arrows, Enter, Backspace, Ctrl/Alt/Meta combinations when safe).
- Physical keyboard/mouse automatically take precedence in Auto mode; manual choices: Auto / Physical / Phone / Mixed.
- Bridge input through process-scoped typed actions and existing desktop action bus.
- This does not claim system-wide HID or arbitrary input injection into third-party apps. Normal Android sandbox cannot control arbitrary other apps. Optional AccessibilityService is a separate future experiment with explicit user consent and disclosure, never a base dependency.
- Pair control with explicit local session token. Any network transport needs authenticated pairing, expiry, nonce and disconnect semantics; no unauthenticated LAN control.
- Stop capture on pause/disconnect; avoid polling/background drain; Lite profile reduces animation and disables continuous sensor streams.

### DEX-INPUT-2 — Physical peripheral intelligence
- Reuse InputManager listener; classify keyboard, mouse, touchpad, gamepad, stylus and d-pad.
- Do not infer USB vs Bluetooth from device name; rely on exposed platform facts or mark unknown.
- Show auto-detected devices, hotplug, and source choice Auto / Physical / Phone / Mixed.

### DEX-AUDIO-1 — Audio output picker
- Read-only route inventory through AudioManager.getDevices(GET_DEVICES_OUTPUTS) and device callbacks: built-in speaker, wired headset, USB audio, Bluetooth and HDMI/display audio only when Android reports them.
- Keep the single Media3 LocalAudioService/MediaSession. No second ExoPlayer or MediaSession.
- Use system media routing for ordinary playback. AudioManager.setCommunicationDevice is for voice/video communication, not a generic media output selector.
- Respect system route-selection policies; fallback if disconnected; no hidden API/root/Shizuku.

### DEX-DEVICE-1 — Phone sensor/peripheral bridge
- Optional microphone input only after runtime permission and clear foreground capture disclosure; never activate implicitly.
- Camera/webcam via supported Android camera/USB APIs and app-specific integrations; do not promise system-wide webcam replacement.
- Gyroscope as optional pointer/presentation remote, off by default.
- Haptics, phone battery/thermal status.
- USB OTG inventory and file transfer via SAF; do not assume every USB-C port supports video/DP Alt Mode.
- Clipboard/file handoff only on app-owned surfaces and explicit user action.

### DEX-PLATFORM-0b — Capability report
- Public APIs only: API, manufacturer/model (local report; never auto-share), display facts, InputDevice facts, audio route types, app-launch preflight, observable freeform/secondary-home state, orientation/density and selected fallback.
- Explain why a capability is unavailable. Never infer OEM support only from model name.

## UX decisions
- DesktopWorkspace remains canonical.
- Phone controller is a dedicated companion phone UI rather than a permanent panel stealing desktop space. Where two simultaneous activity surfaces cannot be kept alive, offer explicit mode switch or compact in-app controller.
- Quick choices: Automatic, Physical peripherals, Use this phone, Mixed.
- Show keyboard/pointer/touchpad/audio route/battery status.
- Lite devices: no continuous sensors; no costly animations or polling.

## Open-source/license audit
- Taskbar: Apache-2.0; study UX/shell patterns, no broad code import without NOTICE/dependency review.
- Dextop: GPL-3.0-or-later; reference only unless licensing decision.
- Android Display Extend: GPL-3.0; full feature path uses Shizuku; cannot be mandatory.
- MagicDesk: GPL-3.0-only; selected branch requires Android 14+ for APK and Shizuku/root for managed desktop. Not suitable for minSdk23 base.
- XDesk (n2ray/xdesk): GPL-3.0; highly relevant phone-as-touchpad/keyboard/gamepad workflow; reference only, no code copying absent GPL decision.
- FreeformShell: experimental with Shizuku/Binder/ADB privileged paths; reference only.
- FranCastLauncher: Apache-2.0, Shizuku-centric; study only optional/architectural ideas.
- Any source reuse requires file inventory, LICENSE/NOTICE and dependency audit, and formal licensing decision before copying.

## Technical evidence and constraints
- Android 16 QPR3 connected-display desktop windowing provides freeform/resizable/maximized windows and improved mouse/keyboard/peripheral behavior on supported Pixel/Samsung devices; not universal hardware support.
- AOSP SECONDARY_HOME works on displays configured for system decorations; target activity must permit multiple instances and not be singleTask/singleInstance. System restricts launcher visibility on virtual displays.
- InputDevice exposes keyboard, mouse, touchpad, gamepad, stylus and related sources; InputManager provides lifecycle-bound hotplug.
- AudioManager output inventory is public; setCommunicationDevice is specifically for communication use cases.
- No paid APIs, no mandatory root/Shizuku, keep minSdk23 and Lite path.

## Execution queue
1. Finish PR #21/#22 evidence and external-display proof for DEX-PLATFORM-0.
2. DEX-PLATFORM-0b capability report and policy tests.
3. DEX-PLATFORM-1 universal app catalog lifecycle/favorites/recents.
4. DEX-INPUT-1 phone touchpad/keyboard and typed action bridge.
5. DEX-INPUT-2 auto-detection/selection of physical inputs.
6. DEX-AUDIO-1 route inventory and Media3-preserving audio behavior.
7. DEX-PLATFORM-2 horizontal windows and API/OEM fallback.
8. DEX-PLATFORM-3 taskbar/start/workspaces/multi-window state.
9. DEX-PLATFORM-4 multi-display hotplug/input handling and phone companion.
10. DEX-DEVICE-1 sensors/mic/camera/USB/clipboard optional APIs.
11. DEX-PLATFORM-5 Web/PWA and file/intent bridge.
12. DEX-PLATFORM-6 Linux GUI experiment isolated from Lite.
13. DEX-PLATFORM-7 physical device certification matrix.
14. Isolated targetSdk36 experiment; never change Lote B.

## Verified CI baseline
- PR #21 HEAD 7cec0d5f3367e141010ec69e9fb5bafdd7a11a47, run 47556493667 SUCCESS: 191 unit tests + 93 instrumented tests, zero failures/errors/skips; APK artifact 15948387667, ZIP 17,056,215 bytes, SHA256 b733239e481a68f85ef4d1cd0394f854d4580f221824595921a18e9fe678ee61.
- PR #22 HEAD d4d69c11dd0aa6318519f240f850396840e7d094, run 47556708848 SUCCESS: 191 unit + 95 instrumented tests, zero failures/errors/skips; APK artifact 15947948272, ZIP 17,056,345 bytes, SHA256 284b84d7e34fe8e622c0e109a36723ee44205ece534115a150c69cd2dcfe375b.
- PR #22 instrumented two Secondary HOME checks: alias resolution and no primary CATEGORY_HOME. Does not prove physical OEM display-home selection.
- Both PRs remain draft and stacked; do not merge automatically.


## Métrica separada — Lyravoxen Android Desktop Platform (05/12/2026)

Para evitar confusão com a métrica global do aplicativo Android (que em registros anteriores marcava 62,25%), foi criada uma escala separada para a plataforma DeX. Ela mede somente as 10 frentes desktop desta iniciativa; não converte automaticamente testes gerais do app em progresso DeX.

| Frente DeX | Peso | Estado | Crédito atual |
|---|---:|---|---:|
| DEX-PLATFORM-0 — external display + Secondary HOME spike | 10% | Manifest + secondary-display emulator test passed; physical OEM HOME not homologated | 5% |
| DEX-PLATFORM-0b — capability report/fallback | 8% | Code + unit/instrumented tests added; CI in progress, no credit until green | 0% |
| DEX-APP-1 — universal app catalog/launch lifecycle | 15% | Existing partial catalog/launch groundwork; no complete dedicated DeX gate | 0% |
| DEX-INPUT-1 — phone touchpad + keyboard | 15% | User-approved, plan only | 0% |
| DEX-INPUT-2 — physical input auto-detection/mode choice | 8% | Existing physical input monitor partial; UI selection and integration pending | 0% |
| DEX-AUDIO-1 — phone audio output routing | 8% | Research/plan only; Media3 single-session restriction | 0% |
| DEX-WINDOWS-2 — horizontal/resizable/maximize/minimize/fallback | 12% | Research/plan only | 0% |
| DEX-SHELL-3 — taskbar/start/favorites/recents/workspaces | 10% | Existing DesktopWorkspace only partial; no complete shell gate | 0% |
| DEX-MULTI-4 — multiple displays/hotplug/input reconnection | 7% | Partial display controller; no full multi-display certification | 0% |
| DEX-EXT-5 — Web/PWA/Linux experimental/peripheral extensions/device matrix | 7% | Research and requirements only | 0% |

**Progresso DeX estimado por entregas comprovadas: 0,5%?** Não. Para não dar falsa precisão, o DEX-PLATFORM-0 ainda não possui um conjunto de aceitação completo com peso independente aprovado; therefore the official credited percentage at this checkpoint is **0% validated completion**. The 5% entry above is a provisional scope-completion estimate within the first workstream, not an earned project credit, and must not be added. The official project completion for DeX remains **not yet rated** pending approval of this denominator. CI #22 is evidence of a manifest spike, not a complete platform deliverable.

Rule: only increment the DeX percentage after end-to-end behavior, tests/CI, APK and device-specific claims are independently validated. Record code status separately from percentage.

## Lotes prontos para preparar durante CI 47558868487 (sem alterar android/** na branch ativa)

### DEX-INPUT-1 — especificação de teclado e touchpad no telefone
- Modos AUTO, PHYSICAL, PHONE, MIXED; persistência local sem mascarar hotplug.
- Touchpad: 1 dedo move ponteiro somente em superfícies Lyravoxen; toque curto clique primário; 2 dedos scroll; long-press secundário; drag; cancelar gesto em lifecycle; sensibilidade ajustável.
- Teclado: entrada para foco do app com IME Android e barra Esc/Tab/Enter/Backspace/setas/atalhos internos. Não fabricar KeyEvent global.
- Transporte inicial por ExternalDesktopActionBus e ações tipadas; eventual companion por rede local exige pairing, token com expiração e nonce. Sem root/Shizuku.
- Limite: Activity comum não gera HID USB universal nem injeta input arbitrário em apps de terceiros. AccessibilityService só experimento futuro separado, com opt-in/disclosure.
- Lifecycle: sem polling; encerrar stream em onStop/disconnect; limitar/cosear pointer moves; Lite reduz animações/atualizações.

### DEX-INPUT-1 — testes propostos
1. Auto usa teclado/mouse físico quando detectado; alterna para telefone após remoção.
2. PHYSICAL ignora gestos virtuais como entrada primária; PHONE seleciona telefone; MIXED permite teclado virtual com mouse físico.
3. Coalescência de movimento preserva último ponto; cancelamento não deixa botão/drag preso.
4. Click/secondary/scroll/drag despacham somente ações do app, nunca input de terceiros.
5. Teclado respeita foco Compose/IME/seleção; atalhos sem duplicação de repeat.
6. Token ausente/expirado/sessão errada é rejeitado; reconexão exige pairing.
7. UI se adapta a display externo e telefone; se duas Activities no mesmo aparelho não forem viáveis, oferecer troca explícita de modo.

### DEX-AUDIO-1 — saída do fone do telefone
- Inventariar AudioManager.getDevices(GET_DEVICES_OUTPUTS) e getAudioDevicesForAttributes(AudioAttributes.USAGE_MEDIA); usar callback de add/remove quando disponível.
- Exibir tipo/label/availability e rota de mídia prevista sem serial/address; desconhecido continua UNKNOWN.
- Respeitar MediaRouter/Media3 e o seletor de áudio do Android. Se API pública não permitir troca explícita, oferecer caminho de configuração do sistema.
- Não usar setCommunicationDevice como seletor de música. Preservar único LocalAudioService/ExoPlayer/MediaSession; não criar AudioTrack paralelo.

### DEX-AUDIO-1 — testes
- Built-in speaker/USB/Bluetooth/wired/HDMI só quando AudioDeviceInfo reportar tipos reais.
- Bluetooth disconnect atualiza estado e não mantém rota stale.
- Rota prevista consultada com AudioAttributes de mídia sem mutação indevida.
- Identidade do único Media3 player/session permanece durante hotplug.
- Lista vazia/unavailable é UNKNOWN; nunca crash.

### DEX-PLATFORM-2 — janela horizontal e fallback
- Não forçar orientação de aplicativos terceiros. Shell e painéis do Lyravoxen devem ser responsivos/resizáveis.
- Apps terceiros só via PackageManager/Intent/ActivityOptions se OS/OEM permitir; sem manipular seu layout interno.
- TargetSdk36 é experimento isolado: Android 16 ignora orientation/resizability/aspect ratio em telas >=600dp por padrão; manter 35 até regressão.
- Maximizar/minimizar/resize aproveitam o windowing nativo quando exposto pelo OS; em Presentation fallback só layout próprio, sem alegar mover apps terceiros.

## Plano de lotes adicionais para ambiente multiaplicativo

### DEX-APP-1 — catálogo universal e ciclo de vida
- Inventário via PackageManager e respeitar package visibility; não assumir lista de todos os pacotes.
- Abrir via launcher intent resolvido; distinguir sem intent, disabled, hidden e SecurityException/ActivityNotFound; comunicar fallback.
- Favoritos e recentes internos do Lyravoxen guardam metadata local; não duplicar Android Recents nem afirmar controle dos processos terceiros.
- Launch externo por ActivityOptions.setLaunchDisplayId só quando preflight confirma; fallback se OEM bloqueia. Intent emitido não prova que a task mudou de display.
- Universal launcher significa todos os apps instalados com launcher intent visível e permitido; não inclui todo serviço/widget/work profile/hidden app.

### DEX-APP-1 — testes
1. Launcher intent ausente/disabled, SecurityException, ActivityNotFound e package visibility restrita.
2. App lançável abre no display esperado quando preflight confirma; fallback sem crash.
3. Favoritos e recentes persistem sem dados de conta ou hardware.
4. Não usar killBackgroundProcesses, força de fechamento, APIs privadas de task stack.
5. LITE respeita budgets de cache e lista abre antes de preload de ícones.

### DEX-PLATFORM-3 — shell e workspaces
- Start/taskbar próprios no display secundário só quando o sistema delega home stack; caso contrário DesktopWorkspace é shell interno, não HOME.
- Favoritos e atalhos próprios; Android Recents continua sob controle do sistema.
- Workspaces persistem layout e seção do Lyravoxen, não coordenadas internas de janelas de outros apps sem API pública.
- Preservar wallpaper aprovado. Em displays múltiplos usar contexto daquele display; Display ID não é estável entre boots.

### DEX-PLATFORM-4 — múltiplos monitores/reconexão
- DisplayManager.DisplayListener e InputManager.InputDeviceListener lifecycle-bound, sem polling.
- Sessões por displayId atual; fechar corretamente em disconnect e migrar apenas para display válido.
- Não persistir display address sem justificativa/consentimento; IDs dinâmicos.
- Reconexão revalida isValid/state/flags/preflight e reconecta DesktopRepository/SessionStore, sem player Media3 adicional.
- Testes: remove/re-add, duas telas, ordem de reconexão diferente, perda de foco, Activity recreation e hotplug de teclado/mouse.

### DEX-PLATFORM-5 — Web/PWA
- Abrir PWA via intent/Custom Tabs/WebView apenas por ação do usuário; nenhuma instalação silenciosa.
- Janela nativa depende de browser/Android; não forçar apps Web em janela flutuante.
- Bridge com allowlist de origens HTTPS para abrir links/compartilhar arquivo/texto; não expor bridge JavaScript ampla a sites não confiáveis.

### DEX-PLATFORM-6 — Linux gráfico experimental
- Módulo opcional, disabled by default, separado do APK Lite; sem Termux/Proot/Wayland/X11 como dependência do Desktop base.
- Auditar cada licença/distribuição/servidor; não copiar componentes GPL como closed-source sem decisão.
- Começar apenas no perfil ARM64 de teste, validar GPU/ABI/armazenamento/thermal; sem promessa em SoCs modestos.
- Download de imagem grande somente com consentimento, espaço e rede apropriados; sem root/Shizuku obrigatório.

### DEX-PLATFORM-7 — matriz física
- Dispositivos citados: Moto G32, Moto G9 Play, Moto G7 Play, Xiaomi Note 13, Samsung de 2018 (modelo pendente).
- Por aparelho: fabricante/API/firmware, suporte real de vídeo USB-C/adapter, display enumerado, resolução, system decorations, Secondary HOME, Presentation, Activity launch, mouse/keyboard hotplug, Bluetooth audio, USB OTG, thermal/memória.
- Resultado por feature WORKS / PARTIAL / UNSUPPORTED / NOT TESTED; não extrapolar para todos os Androids.
 
## PhoneBox module
The user asked to add a PhoneBox option. The module is specified in docs/ANDROID_PHONEBOX_MODULE_PLAN_2026-12-05.md; it is optional within Lyravoxen Desktop, not a separate heavyweight APK. PhoneBox Lite is internal-only by default; Desktop integrates with DesktopWorkspace; Expanded accepts only user-selected SAF/SD/USB/document providers actually available. It must not claim to create storage capacity, use all-files permission, auto-delete originals, duplicate large media, run continuous background scanning or require cloud/root/Shizuku. Use quota + existing OfflineLibrary TTL, URI-backed references, explicit imports/exports, and reuse the Peripheral Center/one Media3 session.


## DeX validation checkpoint — 2026-12-05
DEX-PLATFORM-0b is CI-validated on SHA d23db57577a3ae39cfc844ddd03fe109b23eb169 (run 47560396236): 199 unit + 98 instrumented tests; APK hash evidence recorded in docs/DEX_PLATFORM_0B_CAPABILITY_REPORT.md. On the proposed 100-point DeX denominator this represents 8 points. The denominator remains a proposal, not an approved official metric. Keep the official DeX completion “not rated” until the user approves the denominator. Do not use the app-wide Android 62.25% figure. Physical OEM Secondary HOME and hardware matrix remain unvalidated.

DEX-APP-1A: PR25 branch feature/android-dex-app1-catalog-refresh, current SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57; package lifecycle refresh and launch catalog filtering implemented; run 47561992204 in progress after import fix. Favorites/recents and phone-display fallback remain pending.


## Correção de auditoria — integração do preflight DEX-PLATFORM-0b (05/12/2026)
Na revisão de código após o run 47560396236, foi detectado que AndroidDisplayDiagnostics chamava DesktopCapabilityReportReader sem fornecer launchPreflightByDisplay. Portanto o relatório aparecia na UI e tinha 297 testes aprovados, mas a capacidade de iniciar Activity por display elegível permanecia UNKNOWN e o backend poderia cair em Presentation mesmo quando o preflight público pudesse ser consultado. Não considerar o DEX-PLATFORM-0b integralmente fechado nem creditar os 8 pontos propostos ainda.

Correção publicada em PR30, branch feature/android-dex-0b-launch-preflight, SHA c392c0818d736ee572903312156697393c7a2675, run CI ainda aguardando. Agora enumera displays elegíveis e chama ActivityManager.isActivityStartAllowedOnDisplay via DesktopCapabilityReportReader; API 26–28 continua UNKNOWN; Secondary HOME continua UNKNOWN até observação confiável do sistema/OEM. Só após CI deste SHA e revisão dos relatórios reavaliar o gate 0b.

Métrica: global Android 62,25% continua separada. Métrica oficial DeX continua NÃO CLASSIFICADA; matriz 100 pontos é proposta. O valor 8/100 não deve ser exibido como progresso validado até o PR30 passar. Não declarar 70%.


## Auditoria de lotes CI concluídos — 05/12/2026

### APKs e relatórios conferidos manualmente
- PR25 DEX-APP-1A, SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57, run 47561992204 #546 SUCCESS: 203 unit + 99 instrumentados = 302, 0 falhas/erros/ignorados. APK artifact 15951156502, ZIP SHA256 3297e02464eaccd2be49bb7c7911b2f10077a78cdb3837e0956366da65c655b3, APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B, SHA bff794d715cf2a86560700cec3d09f1fc1594a3b, run 47562102996 #547 SUCCESS: 208 unit + 99 instrumentados = 307, 0 falhas/erros/ignorados. APK artifact 15951301289, ZIP SHA256 afa5099445b3f6d1ee725b59b26f751278e7fa64615899aae5250064ac2110a7, APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 SAF, SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0, run 47562161893 #548 SUCCESS: 212 unit + 100 instrumentados = 312, 0 falhas/erros/ignorados. APK artifact 15950642351, ZIP SHA256 64d097f01e1d928f64ce1a7fb3e17ce4833b16e9bc59d4f80166d9021d1cfb81, APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A stream + SHA256, SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a, run 47562232694 #549 SUCCESS: 217 unit + 100 instrumentados = 317, 0 falhas/erros/ignorados. APK artifact 15950661765, ZIP SHA256 d5768ec8ee2cb06527184c55857996a02820a230cb6c9ab94e78538066bce208, APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B dedup/expiry policy, SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5, run 47562311447 #550 SUCCESS: 223 unit + 100 instrumentados = 323, 0 falhas/erros/ignorados. APK artifact 15950198565, ZIP SHA256 2f07f2000be82eaafd9a78a2b2c01aeba084fff47045249dc68653cb03ee1f31, APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.

### Lotes ainda em validação
- PR30 DEX-PLATFORM-0b per-display launch preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd, run 47562683907 #555 em andamento; versões anteriores c392 (#552) e df1509 (#554) também foram iniciadas. Somente o SHA mais novo poderá validar o HEAD atual.
- PR31 DEX-APP-1B recent apps, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento.
- PR32 PBOX-3C catálogo atômico, HEAD aaa08838923bb983fe7d93605bb6c5c84c760d9b, run 47563087616 #558 em andamento.
- PR29 docs-only HEAD atual contém correções de continuidade; o run #550 valida o SHA de código da PR29 antes da atualização documental, sem alterações Kotlin depois dele.

### Métrica
O Android geral permanece com seu número histórico de 62,25%; ele não é uma métrica DeX. DeX continua oficialmente NÃO CLASSIFICADO porque a matriz de pesos é proposta e DEX-PLATFORM-0b ainda aguarda o preflight público por display no PR30. Não declarar 70% nem atribuir os 8 pontos propostos antes da CI do SHA 4cca419c.


## Validação confirmada após conclusão dos runs — 05/12/2026

### Lotes concluídos com APK + relatórios inspecionados
- PR25 DEX-APP-1A — run #546 / 47561992204 SUCCESS; SHA 4e4f159a4ca4145dd5da76f5dc247ed458c88a57; 203 unit + 99 instrumentados = 302; APK SHA256 29c08526921508d0d75218d6c32ad0047ac6409938bf475d2370ff242f8daa4e.
- PR26 PBOX-1B — run #547 / 47562102996 SUCCESS; SHA bff794d715cf2a86560700cec3d09f1fc1594a3b; 208 + 99 = 307; APK SHA256 d71f06c38c1c41c6218e4b1c1aebc996cf46d4fbace40493cc3ba106425ed6d0.
- PR27 PBOX-2 — run #548 / 47562161893 SUCCESS; SHA c4e4a0ff9358cba9d1f7924cb40c523a9aba16e0; 212 + 100 = 312; APK SHA256 8b1bcdf28ef6920987779d2e4ed6bd08241f370d36652b162885237be2f26589.
- PR28 PBOX-3A — run #549 / 47562232694 SUCCESS; SHA 3ba8dbab745ddda023313c6dcf664b1ad639647a; 217 + 100 = 317; APK SHA256 43c8c8132e100c5e51f47836aefc64673d237c549bea749aedb820a51770f62e.
- PR29 PBOX-3B — run #550 / 47562311447 SUCCESS; SHA da2a5bebdcabb5f8788c7360380ba754aa014ee5; 223 + 100 = 323; APK SHA256 c8f2e7896b1f9bed3a2a792800f14879afad495e23bb7a3e536548fe0319e164.
- PR30 DEX-PLATFORM-0b preflight — run #555 / 47562683907 SUCCESS; SHA 4cca419c480bfbdf35338cc03e12a168ac9b34bd; 199 + 98 = 297; APK SHA256 57f1da8343f7e887b4f1d5a9ac150abb897db126b71a59b670d1de2b9557b72b. Report JSON inclui resultado por display; API <26 UNSUPPORTED, API 26–28 UNKNOWN, API 29+ usa ActivityManager público. Secondary HOME continua UNKNOWN.

Todos os resultados acima têm 0 falhas, 0 erros e 0 testes ignorados. Os APKs e relatórios foram baixados dos artefatos correspondentes e os hashes dos APKs extraídos foram calculados localmente.

### Ainda em andamento
- PR31 DEX-APP-1B recents: run #556 / 47562895138, SHA 392fb7c7d99c98c03f157255a6df6c642ca305a3.
- PR32 PBOX-3C catálogo atômico: run #558 / 47563087616 valida SHA aaa08838923bb983fe7d93605bb6c5c84c760d9b; atualização documental HEAD 8f22dca856e2c4de5052fd8e152fd28427b91d37 em run #559 / 47563303030.
- PR33 DEX-APP-1C favoritos: run #560 / 47563461667, SHA f2332aa4f2825d146eb19016c542ae6ef5996a84.

### Métrica honesta
DEX-PLATFORM-0b agora cumpre o lote de 8 pontos na matriz DeX proposta, após PR30 SUCCESS. Isso é 8/100 pontos propostos, não 70%. O progresso oficial DeX permanece não classificado até aprovação do denominador. O 62,25% Android geral continua isolado e não é reutilizado. Não houve homologação física de OEM, USB-C/HDMI, DeX-like behavior, multi-window ou third-party app windows.

### PhoneBox
PBOX-1, PBOX-1B, PBOX-2, PBOX-3A e PBOX-3B passaram CI integral e geraram APK. PBOX-3C aguarda CI. Catálogo e política não autorizam ainda exclusão automática; falta integração end-to-end do copy transaction com TTL da OfflineLibrary. PBOX-4, PBOX-5 e PBOX-6 permanecem pendentes.


## Atualização de continuidade — rodada de expansão DeX + PhoneBox (05/12/2026, checkpoint posterior)

### Novos lotes com CI + APK + relatórios inspecionados
- PR33 DEX-APP-1C favoritos — SHA 793aefcb34d02543391db0895ecde3d1b72a087e; run #563 / 47563745611 SUCCESS; 208 unitários + 100 instrumentados = 308; zero falhas/erros/ignorados; APK SHA-256 6af628e69049e3f77f957cd9edf2f2c519d22c424c0903e35208de57d9c869a5.
- PR34 PBOX-3D OfflineLibrary → PhoneBox catalog — SHA 1228c6b86b08581a44bc8dc8e0948d656f6d9425; run #567 / 47565266238 SUCCESS; 224 + 106 = 330; APK SHA-256 847b27bfcc674316ab68e5b9d473daa023f88d3b85cdb57d8f9a4acfc665007e.
- PR35 DEX-INPUT-1A — SHA 317f9edf66791dce12990767b863469d1e9d2512; run #573 / 47566327816 SUCCESS; 214 + 101 = 315; APK SHA-256 2ac16e7dc3fd280e62ebfda43a4b6c81077ab1a1fc2b39daa92a8ce36d7212b2. Implementa modos AUTO/PHYSICAL/PHONE/MIXED, inventário físico lifecycle-bound, touchpad de navegação e texto IME restrito ao Lyravoxen.
- PR37 PBOX-4A DesktopWorkspace — SHA f6ade308147e9f13d02c4e98753ed09a44bc2827; run #570 / 47566057305 SUCCESS; 224 + 107 = 331; APK SHA-256 7aebcca1e8acecb66edeffb0ff91a4956ffec00c4c99a64fbc60f001863c6d6e.
- PR38 PBOX-5A reconexão SAF/hotplug — SHA a4c7c953347cdb4c4d34a5c95041a9989eed550d; run #574 / 47566485026 SUCCESS; 225 + 108 = 333; APK SHA-256 e8dd449f0f9977b6413399ff6b5dd83e2737c122a7b96cf0e9133962572c873c.

Os cinco runs acima tiveram zero falhas, erros ou testes ignorados. Artefatos e APKs foram baixados; hashes foram calculados sobre os APKs extraídos.

### PRs abertas e validação pendente
- PR36 DEX-AUDIO-1A — branch feature/android-dex-audio1-route-inventory, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6; ainda sem run CI associado na última consulta. Não creditar.
- PR39 PBOX-6A pairing seguro — branch feature/android-phonebox-pbox6-secure-pairing, HEAD ed14976a94dbc325168d484ad685e3e072ec6d35; run #577 / 47566870726 em instrumentação. Não creditar antes do APK/relatório do SHA atual.
- PR40 DEX-INPUT-1B ponteiro do celular — branch feature/android-dex-input1b-phone-pointer, HEAD 54c58832579d6ea0a0a7cf693022ae899dfd431e; run #576 / 47566816999 em instrumentação. Não creditar antes do APK/relatório.
- PR41 PBOX-5B exportação SAF — branch feature/android-phonebox-pbox5b-saf-export, HEAD 38584325fb196de24f2010d8ceb6c5e15e5a6543; run #582 / 47567243064 em instrumentação. Run #578 falhou antes em dependência indevida de PhoneBoxSharePolicy; corrigido removendo a dependência e definindo limite local de exportação. A nova execução precisa validar o HEAD atual.
- PR42 DEX-APP-1D fallback explícito para abrir app no celular — branch feature/android-dex-app1-phone-fallback, HEAD 68f11250731d6e2e952e980af41b678ffe46f47e; sem CI associado na última consulta. Não creditar.

### Escopo funcional entregue nesta rodada
- PBOX-3D: catálogo PhoneBox espelha snapshots verificados da OfflineLibrary; OfflineRequestStore continua autoridade de TTL e exclusão.
- PBOX-4A: PhoneBox aparece no DesktopWorkspace canônico como painel de cota, espaço, integridade e status SAF.
- PBOX-5A: observação de reconexão sem polling, com estados distintos PERMISSION_REVOKED e TEMPORARILY_UNAVAILABLE.
- PBOX-5B: exportação streaming para árvore SAF, SHA-256, limite de bytes, rollback do destino se falhar e origem interna preservada; botão adicionado à Biblioteca Offline.
- PBOX-6A: token de pareamento efêmero, expiração, nonce anti-replay e política de conteúdo; ainda não existe servidor de rede nem transferência de bytes.
- DEX-INPUT-1A/1B: controle por gestos/teclado IME e ponteiro limitado ao DesktopWorkspace; não injeta eventos em apps terceiros.
- DEX-AUDIO-1A: inventário público de saídas e handoff para configurações do Android; não presume rota selecionada nem força roteamento.
- DEX-APP-1D: fallback explícito para display principal após bloqueio no display externo; aguarda CI.

### Métrica e meta de 70%
A métrica oficial DeX continua NÃO CLASSIFICADA até o denominador/pesos serem formalmente aprovados. O 62,25% do Android geral não é reutilizado. Os 8 pontos de DEX-PLATFORM-0b continuam sendo 8/100 da matriz proposta, não 70%. Os novos lotes com CI aprovada demonstram avanço de implementação, mas não homologam comportamento OEM, apps de terceiros, USB-C/HDMI, áudio Bluetooth/USB/HDMI ou janelas multi-app em aparelhos físicos. Não declarar 70% sem scorecard aprovado e evidência por critério.

### Próximas ações prioritárias
1. Concluir runs #577, #576 e #582 e obter run para PR36/PR42.
2. Corrigir qualquer falha sem retirar assertions; baixar APK/relatórios e calcular SHA do APK.
3. PBOX-5B: testar exportação com SAF provider real em SD/USB e validar rollback/duplicata.
4. PBOX-6B: somente depois, implementar transporte local criptografado autenticado, limites e consentimento explícito; não abrir HTTP simples.
5. DEX-INPUT-1C: hit-testing de conteúdo interno e integração de teclado com mais campos Lyravoxen.
6. DEX-WINDOWS-2, DEX-SHELL-3, DEX-MULTI-4 e homologação física continuam pendentes.

Nenhuma PR foi mesclada automaticamente. PR21, PR22, PR23 e PR24–PR42 permanecem preservadas.

## Validação adicional confirmada — runs #576, #577 e #582 (05/12/2026)

- PR39 PBOX-6A pairing seguro: run #577 / 47566870726 SUCCESS no SHA de código ed14976a94dbc325168d484ad685e3e072ec6d35; 226 unitários + 110 instrumentados = 336; zero falhas/erros/ignorados; APK SHA-256 723b106a0c2bfca47c47b3f1014f49c620a45a61d9979b4717b89699cbff9dc0. HEAD documental posterior eba9bc88faf7ba74c02dadd5d93548bda8553b84 contém somente atualização de documentação.
- PR40 DEX-INPUT-1B ponteiro: run #576 / 47566816999 SUCCESS no SHA 54c58832579d6ea0a0a7cf693022ae899dfd431e; 216 unitários + 102 instrumentados = 318; zero falhas/erros/ignorados; APK SHA-256 3ec4cf1f898ed4152a757a63b50cfa55fe4f8c58c8437244bfefc3784a359cd8.
- PR41 PBOX-5B exportação SAF: run #582 / 47567243064 SUCCESS no SHA 38584325fb196de24f2010d8ceb6c5e15e5a6543; 225 unitários + 110 instrumentados = 335; zero falhas/erros/ignorados; APK SHA-256 b32cf80a6206667329a2a8e34494832c21ec2c73658d88df89fa5fb308db493e.

Os três relatórios e APKs foram baixados dos artefatos e inspecionados; hashes calculados localmente.

### PRs ainda sem CI/execução associada
- PR36 DEX-AUDIO-1A, HEAD 4d12b3f60fdee94220b1c877fb2d937cdc613ea6: sem run associado; não creditar.
- PR42 DEX-APP-1D fallback, HEAD bbf3b64d0323755df39325f1af3b304da63ecd58: sem run associado; não creditar.
- PR43 DEX-WINDOWS-2A, HEAD 679ff910db071e2e34d1f21df23049a60009612d: sem run associado; não creditar.
- PR44 PBOX-6B AES-GCM frames, HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605: sem run associado; não creditar.

### Estado dos lotes funcionais
PBOX-5B agora possui botão de exportação na Biblioteca Offline, streaming para SAF com SHA-256, tamanho limitado, rollback de destino em falha e preservação da origem. Não há exclusão automática em SD/USB.
PBOX-6A + PBOX-6B oferecem token efêmero, nonce anti-replay e codec AES-GCM; não há servidor LAN nem transmissão de arquivos ativa.
DEX-INPUT-1A/1B passou CI e oferece modos, gestos, texto IME e ponteiro limitado à navegação do DesktopWorkspace.
DEX-AUDIO-1A e DEX-WINDOWS-2A aguardam CI. Nenhum desses diagnósticos comprova roteamento real ou janela livre OEM.

### Métrica
O total de lotes CI-validados aumentou, mas não equivale ao percentual de compatibilidade DeX. A métrica DeX permanece NÃO CLASSIFICADA até aprovar denominador e pesos; os 62,25% Android geral não são reutilizados. Nenhum valor de 70% será declarado sem critério aprovado e evidência. Homologação física ainda pendente.
