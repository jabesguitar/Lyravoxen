# DEX-SHELL-3B — internal taskbar and focus contract

Status: implementation preparation on top of PR50 corrected head e85f67f99f42e8c20f3065ddc890d87676dff452. Android-only follow-up; no OS window manager change or OEM freeform claim.

## Objective
Turn the existing seven-workspace rail into a usable in-app desktop taskbar while preserving phone layout and minSdk 23.

## Required behavior
- Keep one stable allow-list: Ao vivo, Letras, Próxima, Bíblia, Pedidos, Biblioteca Offline, Ajuda.
- Expose the active workspace as selected and retain it when toggling taskbar visibility.
- Keyboard: Tab/Shift+Tab traverse rail items; Enter/Space activates; visible focus indication; Escape closes transient popover without changing workspace.
- Mouse: hover does not change active workspace; primary click activates; secondary click opens only that workspace's context menu when available.
- Touch targets >=48dp; no hover-only affordances.
- Accessibility: content descriptions, selected semantics, announced state changes and no inaccessible icon-only controls.
- Compact phone mode: collapse to existing navigation affordance; do not force desktop chrome or vertical overflow.
- External desktop: persistent rail only while external-display layout is active; no synthetic desktop taskbar on phone-only fallback.
- Installed-app launcher remains separate from workspace IDs.
- Focus is UI-scoped, not a global mutable singleton; restore only an allow-listed section after lifecycle changes.

## Implementation slices
A. Add pure Kotlin taskbar state/reducer with selected section, expanded state, focused section and transient menu state; reject unknown names. Unit tests.
B. Bind to existing DesktopWorkspace rail with semantics/testTags while preserving callbacks. Instrument keyboard, mouse, accessibility, selection, expand/collapse and compact layout.
C. Add display host gate: external display uses desktop taskbar; default display uses phone navigation. Do not infer hardware capabilities from connector type.
D. Validate Activity recreation, display removal/migration, focus reset and no orphan state. No second window manager.

## Acceptance
- Unit and Compose instrumentation pass with no ignored tests.
- Tests prove seven entries, unique identities, focus semantics and callbacks.
- Phone fallback remains phone-sized without additional scrolling.
- Secondary-display virtual test proves taskbar interactions externally.
- Exact gate SHA has APK, extracted APK SHA-256, artifact SHA-256, minSdk verification and Manifest review.
- No physical mouse/keyboard, OEM freeform, DeX, HDMI or DisplayLink claim without hardware validation.

## Guardrails
No main/Windows/PC edits, no network/PhoneBox transport, no Manifest permissions, no cleartext change, no media-session change. No merges. Never remove assertions to get green CI.

## Execution record — PR61 gate #634 and correction
- The initial validation of this PR failed one unit test, not compilation: the complete Kotlin main source compilation passed.
- Failure was in `DesktopShellPolicyTest.recreationDropsTransientFocusAndMenuAndRejectsRemovedWorkspace`: assertion expected `Bíblia`, actual `Ao vivo`.
- A follow-up code commit b0659a5dcc3ba24926dc5c82bc165e8e7d10b94f changed restore ordering to use the stable order from `DesktopShellPolicy.sections`; the assertion remains intact.
- The failed gate ran against previous PR head/merge ref, so the correction is not yet accepted. Re-run unit, emulator instrumentation, APK, and XML is required before moving from draft.
- Taskbar remains partially integrated; don't claim full keyboard focus traversal, mouse integration, or full shell acceptance.