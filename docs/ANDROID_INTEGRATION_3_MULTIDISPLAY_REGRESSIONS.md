# ANDROID-INTEGRATION-3 — DeX Multi-display regression coverage

Base: PR80 validated DeX/PhoneBox SAF integration branch. This is a test-only integration layer; production session reducer/store are inherited from PR61/PR64.

## Integrated tests
- Display-ID reuse after removal and ownership release.
- Migration from old display to new display while a late close callback arrives from the old display.
- Rejection of invalid IDs across open, close and frame-monitor transitions.
- Manual dismissal blocks reconnect until an explicit user clear.
- Close request disables frame lease without prematurely releasing active ownership.
- Stale launch failure cannot clear a newer pending display.
- Store-level old close cannot clear a newer active session/frame lease.
- Duplicate open/close callbacks and repeated close requests are idempotent.

## Scope and evidence
- These tests are copied as regression coverage from the already validated DEX-MULTI-4G test stack; this PR brings them into the combined DeX + PhoneBox SAF integration branch.
- This PR does not claim new production behavior or hardware certification.
- Full CI must validate the integration head, including unit suite, secondary-display emulator, APK, XML and SHA-256.
- Physical HDMI/USB-C/DisplayLink reconnection remains manual acceptance.

No main/Windows/Manifest/network changes. Draft, no merge.
