# DeX 100-point acceptance matrix — proposal for user approval

Status: DRAFT ONLY — NOT APPROVED. No score or percentage may be calculated from these weights until the user explicitly approves or edits this matrix.

Purpose: keep DeX readiness separate from the global Android app completion percentage. A pull request, document, emulator pass or APK build alone does not prove end-to-end DeX functionality.

## Proposed weights (sum = 100)

| Area | Proposed weight | Required evidence |
|---|---:|---|
| External display discovery and output routing | 14 | API 23+ policy tests, real secondary display discovery, correct default-display fallback, no duplicate surface |
| Desktop shell, workspaces and taskbar | 14 | Seven workspaces, navigation registry, active/selected semantics, focus and context-menu tests, usable layout at compact and wide dp sizes |
| Keyboard, mouse, pointer and touchpad | 14 | Hot-plug monitor lifecycle, Tab/arrows/Enter, F1–F6 and Ctrl+1–6, pointer click/hover/secondary click/scroll, no false externality claims on API 23–28 |
| Multi-display lifecycle and reconnect | 14 | Display add/change/remove, pending-to-active handoff, stale callback rejection, ID reuse, host stop/start, Activity/Presentation fallback |
| App launch and windowing behavior | 18 | Installed app catalog, launch intent result, unsupported-app fallback, resizable/freeform capability detection, app return and display ownership; do not claim universal app windowing |
| Audio and media continuity | 8 | Existing MediaSession remains single-owner, transport controls work, metadata/state sync and lifecycle without duplicate player |
| Web/PWA and TV browser fallback | 6 | Explicit opt-in, private-interface-only binding, bounded requests, token protection, reconnect behavior, HTTP limitation disclosed |
| Accessibility, compatibility and performance | 6 | TalkBack labels, touch targets, compact mode, minSdk 23, low-memory/low-end profile and no main-screen overflow |
| Physical device and adapter validation | 6 | Recorded tests on actual phone models and supported HDMI/USB-C/DisplayLink adapters, keyboard/mouse, audio and hot-plug; emulator does not count as physical proof |
| **Total** | **100** | |

## Scoring rules proposed

- Each area receives points only for evidence-backed acceptance criteria, not for implementation intent.
- Unit tests prove policy behavior; instrumentation proves Android integration; neither proves physical adapter compatibility.
- A CI run must be tied to the exact HEAD SHA and include successful compilation, unit tests, instrumentation, APK generation and inspectable XML.
- Physical validation points require a device/adapter test record with model, Android version, connection type and observed result.
- Missing, skipped, stale or unverified evidence earns zero for the affected criterion.
- A failed test is not converted into a pass by removing assertions or marking it skipped.
- Global Android completion and DeX score remain separate metrics.

## Approval required

The user must approve or edit the proposed areas and weights before the matrix becomes the official denominator. Until then, DeX status remains UNRATED and no percentage is claimed.
