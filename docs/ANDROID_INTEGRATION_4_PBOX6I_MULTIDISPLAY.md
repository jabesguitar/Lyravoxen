# ANDROID-INTEGRATION-4 — PhoneBox secure receive + DeX Multi-display regression

Base: PBOX-6I stream-to-SAF receiver stack. This branch adds the DEX-MULTI-4G regression suite to the same integration candidate.

## Combined scope inherited
- PBOX-5D: explicit consent, TLS 1.2/1.3 evidence, client certificate presentation, peer fingerprint pin, bounded metadata and SAF destination authorization.
- PBOX-6H: client-only SSLSocket transport, private IPv4 peer endpoint policy, bounded timeouts, no listener and no cleartext fallback.
- PBOX-6I: bounded stream pump, progress callback, cancellation, early EOF and I/O failure outcomes, SHA-256-before-rename, no source deletion.
- DeX shell callback contract, focus and context menu behavior from PR64/65/68/70.
- Multi-display session reducer/store inherited from PR61/64.

## Integrated regression coverage added
- Display-ID reuse after removal.
- Migration to a new display survives late close from old display.
- Invalid IDs rejected for open/close/frame lease.
- Manual dismissal blocks reconnect until explicit clear.
- Close request disables frame lease without releasing active ownership.
- Stale launch failure cannot clear a newer pending session.
- Store-level stale close and duplicate close/open idempotency.

## Acceptance
- Full unit XML + secondary-display instrumentation XML, zero failures/errors/skips.
- APK generated from the exact tested head, inner APK SHA-256 recorded.
- Manifest and minSdk 23/targetSdk 35 inspected.
- No listener, cleartext, source deletion, Windows/main edits.
- Physical mTLS, USB tether, Wi-Fi/Ethernet and HDMI/USB-C OEM behavior remain manual hardware acceptance.

This is a combined integration candidate, not a production-ready release until UI consent/progress and peer-server implementation are complete.
