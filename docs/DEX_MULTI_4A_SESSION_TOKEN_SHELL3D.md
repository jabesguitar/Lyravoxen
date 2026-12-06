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
