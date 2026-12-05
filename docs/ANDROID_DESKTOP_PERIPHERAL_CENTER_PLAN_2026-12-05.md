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