# DEX-MULTI-4A — display-session reconnect hardening

Base: PR61 current reviewed head a82592f174c52d8e721e9025c0d14b0203e874d5. This branch is independent; it does not modify PR61 or main.

## Existing functionality audited
- ExternalDesktopController registers DisplayManager.DisplayListener, handles add/remove/change, preserves Android system presentation order, and falls back from secondary Activity to Presentation.
- ExternalDesktopActivity registers its own display listener, closes on its active display removal/off state, and cleans frame monitor, input monitor, audio controller and session ownership on lifecycle teardown.
- Existing emulator test creates virtual overlay display, opens Activity or Presentation, backgrounds/resumes host, removes display and verifies close/migration and frame monitor teardown.

## New session policy slice in PR61 base
- ExternalDisplaySessionPolicy models pending/active display, manual-dismiss state and frame-monitor ownership.
- Session store is backed by that immutable reducer under synchronized transitions.
- Unit coverage exists for duplicate launch, invalid IDs, stale callbacks, display-specific frame lease and explicit dismissal.

## Remaining DEX-MULTI-4A acceptance
1. Verify session handoff atomicity on display migration: old display close must not wipe pending/new active display.
2. Verify closeRequests flow cannot deliver stale close to a new display due to conflated StateFlow semantics.
3. Add tests for display ID reuse/replacement, Activity + Presentation race, lifecycle ON_STOP/ON_START duplicate notifications and manual dismissal during pending launch.
4. Test physical HDMI / USB-C DisplayLink only where hardware and device support are available; no claims from virtual overlay alone.
5. Re-run full connectedDebugAndroidTest and APK build after integration.

## Safety / product constraints
- Android only; minSdk 23; no main or Windows edits.
- No new listener, no PhoneBox socket, no Manifest/network change.
- Do not claim native DeX or OS-level app windowing. This is an Android-owned external desktop workspace.
- Keep phone UI fallback and PhoneBox Lite memory footprint unchanged.
- Never delete originals; no automatic file cleanup outside app-managed temp staging.
## Gate #642 failure and source correction — 2026-12-05/06
- Run #642 / 47590922136 attempt 1 failed before Kotlin compile because AGP 9.1.1 could not be resolved; attempt 2 passed Gradle setup but compile failed because `DesktopRailItem` gained optional trailing callbacks in the stacked PR64 base while the PR63 branch still used positional trailing lambdas. No unit or instrumentation tests ran; no APK.
- Corrected the three workspace rail call sites to bind `onClick = { ... }` explicitly. This avoids Kotlin binding the trailing lambda to the final optional callback and preserves Apps behavior.
- Added regression tests for clearing manual dismissal before relaunch and duplicate `activityOpened` callbacks. Assertions retained.
- Follow-up gate must be tied to PR63 latest head after these corrections; the failed #642/#643 runs are not evidence for the corrected head.

## Revalidation checkpoint — 2026-12-06
- Current PR63 code head before this checkpoint: `b6a25f6997eb7e1adc171050244104babd74e9c6`, based on validated PR64 head `cd9187aecfa33cadc1ca8f18215fbdb7a5fd7681`.
- The prior #642/#643 failures were not valid functional test evidence: #642 had dependency resolution trouble; the follow-up exposed the positional trailing-lambda compile issue, which was corrected by naming `onClick` at all affected rail call sites. The new duplicate-open/manual-dismiss tests preserve the original state assertions.
- This documentation checkpoint requests a fresh exact-head Android CI. Do not credit PR63 until Kotlin, unit tests, secondary-display instrumentation and APK all pass on the resulting head.
- Physical HDMI/USB-C, real dock reconnect, OEM display ID reuse and Activity/Presentation race remain hardware/device acceptance items; virtual display tests do not replace them.


## Same-display-ID stale Activity race — 2026-12-06
- Code audit found that the store previously identified an Activity owner only by displayId. If Android reuses the same display ID for a new ExternalDesktopActivity before the old Activity's late onDestroy/onStop callback arrives, the old callback could clear the new active session or frame lease.
- Added a process-local monotonically increasing sessionOwnerToken per Activity instance. ExternalDesktopActivity now passes it to markActivityOpened, markActivityClosed and every frame-monitor update.
- ExternalDisplaySessionState records activeSessionToken. Token-aware close/frame updates require both displayId and exact token; stale callbacks for a previous Activity instance are no-ops. Existing tokenless policy overloads remain for legacy tests/callers.
- Added pure policy test staleActivityCallbacksCannotCloseOrClearFrameLeaseAfterDisplayIdReuse and store test staleActivityCallbacksCannotClearReusedDisplaySession.
- Code commits: policy 0e5b05b221d3522424ba2864fa95a0c5fcd68be4; store 812f511e30f668184e803f5db6d79ff49f288d61; Activity 077abe595a3141365ffd943dec6f21b01af5a91e; tests dff413b48d14b6effff95ebea9ac53f622e86130 and 448638bd0f00da363d52d81592d376db6432bf48.
- Exact-head CI for the final code commit is pending; no validation claim until unit + instrumentation + APK pass. This is a real lifecycle race hardening, not a percent-credit claim.

- Follow-up hardening: tokenless legacy close/frame callbacks are also ignored when the active session has an owner token; this prevents an unconverted caller from mutating a token-owned session. Added assertions to the same-display-reuse policy test. Latest code SHA: 21cd8046b23ef12da72044f54718461cb7c163f7.

- Test compile-safety follow-up: store-test method reference to the overloaded markActivityClosed was replaced with an explicit one-argument lambda. Latest test SHA 0fea4f3d3feda05e1847dc1f22a745a443620eab; no CI run surfaced for this branch yet.


## Test compile-safety follow-up — 2026-12-06
- Commit acf6929c6f6788f4ba000c6c869e5341f21a61b2 replaced overloaded ExternalDesktopSessionStore::markActivityClosed references in cleanup with explicit one-argument lambdas.
- Assertions and token ownership behavior are unchanged. Exact-head Android CI is required before acceptance.
