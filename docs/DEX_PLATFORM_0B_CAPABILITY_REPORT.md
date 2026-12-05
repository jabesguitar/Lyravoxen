# DEX-PLATFORM-0b — Capability report and fallback policy
Date: 2026-12-05
Status: implementation branch created from PR22; unit + instrumentation test sources are present; CI evidence pending.

## Goals
Produce an honest, low-cost capability report for each runtime device/display and select fallback paths using public APIs only. No hidden framework APIs, no root/Shizuku, no paid services, minSdk 23, targetSdk unchanged at 35.

## Existing base reused
- ExternalDisplayCapabilitiesReader and ExternalDisplayCapabilityPolicy.
- ExternalDisplayLaunchPolicy (API 23-25 Presentation; API 26+ secondary activities only where feature/preflight allow).
- ExternalInputDeviceMonitor for input hotplug and source inventory.
- DesktopWorkspace remains canonical; one Media3 session remains unchanged.

## Capability dimensions
- Platform: SDK, manufacturer, model, build fingerprint excluded from shared output by default; do not send device identifiers without consent.
- Display: valid/on/public/presentation, size/resolution/refresh/modes, connection path only where DeviceProductInfo exposes it; otherwise UNKNOWN. Never infer DP Alt Mode or HDMI from connector name.
- Windowing: secondary activities feature flag, launch preflight outcome when available, Secondary HOME manifest registered by app, physical system-decorations/home behavior remains UNKNOWN until observed on device.
- Input: keyboard/mouse/touchpad/gamepad/stylus presence from InputDevice sources; externality tri-state, unknown on old API.
- Launch: platform capability + preflight outcomes; do not promise all apps can launch to an external display.
- Orientation/adaptive: window size/density measured at runtime; do not infer app orientation override control.
- Performance: use existing Lite/Balanced/Premium detection; do not over-sample thermal/battery or sensor data.

## Report output
Data classes should be serializable/plain Kotlin, stable field names and explicit UNKNOWN/UNSUPPORTED/BLOCKED/SUPPORTED values. Provide a human-readable fallback reason. No automatic upload; export/share only after explicit user action. Avoid IMEI, MAC, IP, serial, advertising IDs.

## Fallback priority
1. Native Android connected-display desktop windowing, if observed and eligible.
2. SECONDARY_HOME Activity path when Android resolves the secondary home on a system-decorated display.
3. Secondary Activity on public presentation display when launch preflight permits.
4. Presentation-owned DesktopWorkspace when display can show presentation but cannot host app Activity.
5. Main-device compact control mode / explicit no-external-display guidance.
Do not create private virtual displays for third-party task hosting.

## Tests
- Pure unit tests for API, feature flag, preflight true/false/null, display validity, public/private, connection type unknown, input-source combinations, and truthful report statuses.
- Instrumented test collects a report on emulator and verifies no unique-device-identifier keys; `secondaryHomeManifestEntry` is distinguished from actual OEM system selection, which stays UNKNOWN unless observed.
- Existing assertions are additive; never remove or weaken.

## Integration gate — required before DEX-PLATFORM-0b can be marked complete
- `DesktopCapabilityReportReader` exists and has unit/instrumented coverage, but currently is not yet wired into `ExternalDesktopActivity` or the in-app diagnostic export/report surface. This is an intentional gate: the UI/diagnostic must expose API/display counts/backend/fallback reason with user-triggered export; do not mark deliverable complete based on data classes alone.
- Wiring must be read-only and lifecycle-safe: collect current `ExternalInputDeviceMonitor` snapshot, provide display-specific Activity launch preflight only for eligible displays/API29+, keep `resolvedSecondaryHome` UNKNOWN until the app can observe actual system HOME selection through a reliable public signal. Do not set it true from own manifest query.
- Avoid collecting raw MAC/IP/serial/display address/build fingerprint in shareable output. Manufacturer/model visible only in local report; export action explicit and includes privacy warning.
- Existing in-app diagnostics/diagnostic export may have been introduced in P2-11. Reuse its collector and redaction path; no second diagnostics exporter.
- UI must distinguish `secondaryHomeManifestEntry=SUPPORTED` from `secondaryHomeResolution=UNKNOWN`; no green 'DeX supported' badge unless hardware/system proves it.
- Add instrumented tests to exercise the Activity path and assert the report shown corresponds to display/session; preserve all existing test assertions.


## Validation result — 2026-12-05
Status: CI-validated on exact SHA d23db57577a3ae39cfc844ddd03fe109b23eb169, run 47560396236 SUCCESS. Test reports manually inspected: 199 unit + 98 instrumented, zero failures/errors/skips. APK artifact 15950008500; ZIP SHA256 0fb671bd888620c933b6c559fd53793b1ecacf2afd4525bceebcc1ba4da486ec; extracted APK SHA256 f1862feceb8ada5a3b23dbe318d4dd0d097a285de2d8d8ee5ed56296b1f11ffe. The reader is integrated into AndroidDisplayDiagnostics and user-triggered HelpScreen report export. Physical OEM Secondary HOME remains UNKNOWN pending device homologation.


## Correção de auditoria — integração do preflight DEX-PLATFORM-0b (05/12/2026)
Na revisão de código após o run 47560396236, foi detectado que AndroidDisplayDiagnostics chamava DesktopCapabilityReportReader sem fornecer launchPreflightByDisplay. Portanto o relatório aparecia na UI e tinha 297 testes aprovados, mas a capacidade de iniciar Activity por display elegível permanecia UNKNOWN e o backend poderia cair em Presentation mesmo quando o preflight público pudesse ser consultado. Não considerar o DEX-PLATFORM-0b integralmente fechado nem creditar os 8 pontos propostos ainda.

Correção publicada em PR30, branch feature/android-dex-0b-launch-preflight, SHA c392c0818d736ee572903312156697393c7a2675, run CI ainda aguardando. Agora enumera displays elegíveis e chama ActivityManager.isActivityStartAllowedOnDisplay via DesktopCapabilityReportReader; API 26–28 continua UNKNOWN; Secondary HOME continua UNKNOWN até observação confiável do sistema/OEM. Só após CI deste SHA e revisão dos relatórios reavaliar o gate 0b.

Métrica: global Android 62,25% continua separada. Métrica oficial DeX continua NÃO CLASSIFICADA; matriz 100 pontos é proposta. O valor 8/100 não deve ser exibido como progresso validado até o PR30 passar. Não declarar 70%.


## Continuidade da rodada — novos lotes DEX (05/12/2026, atualização posterior)

- PR30 DEX-PLATFORM-0b preflight por display: branch feature/android-dex-0b-launch-preflight, HEAD 4cca419c480bfbdf35338cc03e12a168ac9b34bd. Run 47562683907 #555 QUEUED no último check. Commit anterior c392c0818d736ee572903312156697393c7a2675 run 47562569398 #552 em andamento; df1509cf0f6c6f9d290e1fdfbe10072c3e447b44 run 47562663071 #554 em andamento. Não usar SHA anterior como validação do HEAD atual.
- PR31 DEX-APP-1B recents: branch feature/android-dex-app1-recents, HEAD 392fb7c7d99c98c03f157255a6df6c642ca305a3, run 47562895138 #556 em andamento. Histórico local de 12 pacotes, newest-first, aplicado apenas após lançamento externo confirmado; grid ordenado recentes primeiro. Favoritos e fallback de display ainda faltam.
- PR25 DEX-APP-1A continua run 47561992204 #546 em instrumentação após compilação verde. PR26 PBOX-1B run 47562102996 #547 em instrumentação após compilação verde. PR27 PBOX-2 run 47562161893 #548 em instrumentação após compilação verde. PR28 PBOX-3A run 47562232694 #549 em instrumentação após compilação verde. PR29 PBOX-3B run 47562311447 #550 em instrumentação após compilação verde; o commit docs-only posterior tem run 47562623303 #553.
- PR24 PBOX-1 é o único lote PhoneBox novo integralmente CI-validado até aqui: run 47561639538 #542 SUCCESS; 208 unitários + 98 instrumentados; APK gerado e hash documentado.

### Critério de métrica atualizado
DEX-PLATFORM-0b não deve receber ainda os 8 pontos propostos: a revisão encontrou ausência de launchPreflightByDisplay no caminho do diagnóstico. PR30 fecha essa lacuna com preflight público por display e JSON por display. Até o run #555 passar, DeX oficial permanece NÃO CLASSIFICADO e 70% não pode ser declarado. O 62,25% geral Android permanece separado.
