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
