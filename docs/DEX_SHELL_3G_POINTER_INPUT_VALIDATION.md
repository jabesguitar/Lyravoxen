# DEX-SHELL-3G — primary/secondary pointer and focus regression on validated DeX Shell 3D

## Base and scope
- Stacked on PR #92 DeX Shell 3D taskbar branch.
- Reuses the validated DesktopRailItem implementation and adds regression coverage only.
- Keeps PR #73's original branch intact; this branch ports the corrected tests onto the current validated shell base to avoid depending on older stacked code.

## Coverage
1. Accessible selected semantics.
2. Enter activation and pointer click remain functional.
3. Trailing onClick lambda source compatibility with optional focus/context callbacks.
4. RequestFocus emits focus gain.
5. Moving focus to a second workspace emits focus loss for the first.
6. Primary mouse click invokes workspace action exactly once and never invokes context callback.
7. Secondary mouse click invokes context callback exactly once and never activates workspace.
8. Context menu appears after right-click; selecting “Abrir seção: Letras” invokes workspace callback exactly once.

## Acceptance gates
- Compile Android and AndroidTest sources.
- Run all unit tests and secondary-display instrumentation.
- Generate APK and audit XMLs on the exact PR head.
- Physical mouse/touchpad and external-monitor acceptance remains separate from emulator CI.

No production behavior changes in this PR. Draft; no merge. Do not modify main or Windows/PC.
