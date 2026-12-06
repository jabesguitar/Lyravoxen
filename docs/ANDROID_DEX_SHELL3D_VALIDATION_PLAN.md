# DEX-SHELL-3D — taskbar focus and callback validation

Date: 2026-12-06 (UTC; Brazil local date 2026-12-05 evening)

## Branch and ancestry
- Branch: `feature/android-dex-shell3d-next-taskbar-validation`
- Parent: `feature/android-dex-shell3c-rail-callback-contract`
- Parent HEAD: `cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681`
- Android-only; minSdk 23. Do not modify main, do not merge automatically, do not alter Windows/PC implementation, do not remove assertions or source originals.

## Evidence inherited from parent gate
- PR64 #688 / run 47594527722 on SHA cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681 completed successfully.
- Job steps: source/resource compilation, unit tests, secondary-display emulator instrumentation, debug APK generation and upload, test report upload all succeeded.
- Test report artifact: 15964282543. Parsed XML: 237 unit tests, 0 failures/errors/skips; 105 instrumentation tests, 0 failures/errors/skips; total 342/342.
- `DesktopShellPolicyTest`: 12 tests, 0 failures/errors/skips.
- APK artifact: 15964556863; compressed artifact size 17,120,429 bytes. GitHub artifact digest (ZIP): `sha256:1e36e8da0839d640c5cfa1ffc3977e2fa3fe21c43567debdc65d80cd383d98b4`. This digest is the artifact ZIP digest, not an independently calculated APK digest.
- Physical-device HDMI/USB-C/mouse/keyboard/audio verification is NOT established by emulator CI.

## Callback issue and verified fix
- Kotlin trailing-lambda compatibility issue was observed: after optional callbacks were appended after `onClick`, a trailing lambda could bind to the final optional callback, leaving `onClick` unset.
- PR61 HEAD commit `b4eab550f531de5de5ae53a3b433636f5e1df488` explicitly names `onClick = { ... }` at the Apps launcher callsite.
- The corresponding PR63 fix is recorded as `665c7cb2f2e56682a766eaeaa0e9dba2b212a3dc`.
- The callback fix is source-level confirmed in the PR61 commit diff; PR61 and PR63 current heads still require fresh CI gates.

## Scope of this validation branch
- This branch is a continuation candidate for the next taskbar validation slice, not a claim that DEX-SHELL-3D is complete.
- Added instrumentation regression test `secondaryMouseClickOpensContextMenuAndInvokesCallback` to `DesktopTaskbarInstrumentedTest.kt`; commit `84829aa9578626871bc3c3b69462f18c81658c98`. It exercises secondary mouse click and verifies the context-menu callback is invoked exactly once. This test is added but has NOT yet run in CI.
- First inspect the actual `ExternalDesktopController.kt` in this ancestry using Git Trees/blob APIs or repository checkout; don't guess paths. Verify every DesktopRailItem callsite supplies named `onClick`, and verify that selection, focus, secondary-click/context-menu and collapse state are all reducer-backed.
- Add/extend tests only for uncovered behaviors: keyboard Tab/Shift+Tab focus traversal, mouse secondary-click callback, focus loss clearing stale focus, focus restoration after collapse/expand and selected/focused state synchronization. Keep existing assertions and add regression tests.
- Avoid changing unrelated PhoneBox networking, Manifest, transport, storage, desktop Windows code, or main branch.

## CI gates required on this branch
1. Android resource + Kotlin compilation.
2. Full unit test suite and XML totals.
3. AndroidTest compilation.
4. Instrumentation on secondary-display emulator.
5. Debug APK generated and uploaded.
6. Parse XML: zero failures/errors/skips; inspect test names.
7. Record artifact IDs and distinguish artifact ZIP SHA from APK SHA-256.
8. Physical devices remain a separate pending acceptance stage.

## Current status
- Branch created from validated PR64 head. One Android instrumentation test was added in `DesktopTaskbarInstrumentedTest.kt`; production source remains unchanged.
- No CI run has been published for the latest branch SHA `fdf83ee6801492e941124be2f9945a2ac94e7b3` at the time of this update. Both pull_request and push workflow-run queries returned no runs. The Android workflow has pull_request path filtering for `android/**`, which this change satisfies; investigate GitHub Actions event delivery/branch policy before claiming validation.
- One new instrumentation test is committed. The three runs above are pending; no passing result or new APK is claimed.
- This branch is safe staging for the next code slice; do not merge automatically.


## CI concluída — 06/12/2026
- Head validado: `66efcfb3de576458af9902849f04e602bd0d76c3`.
- Run `47601202753`: SUCCESS; 237 unit +106 instrumented =343/343; zero failures/errors/skipped.
- `secondaryMouseClickOpensContextMenuAndInvokesCallback`: PASS.
- APK artifact `15966743168`; app-debug.apk 17.814.103 bytes; SHA-256 `91d2272ea46aac405a733cc0b13d9acb26ce2dba86715295190464c39f040d56`.
- Evidência do emulador; QA física continua pendente. PR permanece draft e sem merge automático.


## Stronger context-menu action validated — 2026-12-06
- Latest code SHA b0524a11bc2b9cff55be0af549d78fda1c4f04ed, run 47603894118: SUCCESS.
- XMLs: 237 unit +106 instrumented =343/343, zero failures/errors/skipped.
- The secondary-click test now verifies that the context menu action is displayed, clicks “Abrir seção: Letras”, and asserts the workspace-open callback fires exactly once.
- APK artifact 15968815994; app-debug.apk 17,814,104 bytes; SHA-256 c80e12c10fcbf959ea1e3c972afb7012e71d9925adaff98a09baf8ee9a175a26.
- Emulator only; physical HDMI/USB-C and mouse QA remain pending. PR92 remains draft/unmerged.
