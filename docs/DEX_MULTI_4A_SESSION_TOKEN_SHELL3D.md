# DEX-MULTI-4A — session owner tokens on validated DeX Shell 3D

## Scope
- Port the Activity-owner token guard from the original PR #63 branch onto the validated DeX Shell 3D taskbar base from PR #92.
- Generate a unique monotonic token for each ExternalDesktopActivity instance, even when Android reuses the same physical display ID.
- Pass the owner token into activity-opened/activity-closed and frame-monitoring lease updates.
- Ignore stale onDestroy/frame-monitor callbacks unless both display ID and owner token still match the active session.
- Preserve the newer DeX Shell 3D taskbar implementation; this PR does not overwrite ExternalDesktopController.kt.

## Tests
- Expanded ExternalDesktopSessionStore tests cover token-aware open/close, stale owner callbacks, display-ID reuse and frame-lease protection.
- ExternalDisplayPolicy tests cover state transitions and token mismatch behavior.
- Previous PR #63 compile failure was related to an older taskbar callsite/signature; this branch is based on PR #92's already-validated taskbar code.

## Acceptance
- Full Android compile/unit/secondary-display instrumentation/APK.
- Physical HDMI/USB-C monitor disconnect/reconnect and activity recreation still require device QA.

Draft stacked on PR #92. No merge, no main/Windows changes.


## Exact code gate — 2026-12-06
- Run `47619852356` completed SUCCESS after the token-aware policy block-body correction in commit `1111e65fd14aead52d61174c2178aa6fc74d87e4`.
- XML audit: 246 unit +106 instrumented = **352/352**, zero failures/errors/skipped.
- APK artifact `15975142420`; app-debug.apk 17,830,482 bytes; SHA-256 `7ba65164ecf9d15ed11f7d8524d94402589f10fd72aede0725d3d56fde0a409b`.
- Validates owner-token state/lifecycle and regression suites in emulator CI. Physical HDMI/USB-C reconnect and OEM display-ID behavior remain hardware QA items. PR remains draft/unmerged; no main/Windows changes.


## Retry gate after transient AGP resolution — 2026-12-06
- Run `47652345241` SUCCESS: 246 unit +106 instrumented =352/352, zero failures/errors/skipped.
- APK artifact `15988884497`; app-debug.apk 17,830,481 bytes; SHA-256 `b25692867aa8eb4430ba8dce05e391ccbfdd3768497c64b2a29c74808ddbb31b`.
- This revalidates owner-token lifecycle code after the earlier dependency-resolution-only failure; hardware reconnect QA remains pending.
