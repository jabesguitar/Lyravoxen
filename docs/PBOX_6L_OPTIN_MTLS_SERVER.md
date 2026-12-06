# PBOX-6L — opt-in one-shot Android mTLS server

Base: ANDROID-INTEGRATION-5 with PBOX-6K AndroidKeyStore identity and DeX Multi-display tests.

## Implemented
- Added server-side SSLServerSocketFactory built from AndroidKeyStore server identity and a pinned client X.509 fingerprint trust manager.
- Added a one-shot server that requires explicit user consent, an explicit private/link-local IPv4 address, a high port, TLS 1.2/1.3, mutual client-certificate authentication, bounded accept/handshake/read timeouts and a single accepted peer.
- Listener binds only to the selected interface address, never 0.0.0.0 or wildcard.
- Listener closes after one accepted session; stop() can close an active listener or pending/accepted peer socket.
- The accepted peer session implements the common authenticated peer interface and feeds the existing manifest → authorization → bounded stream → SAF staging receiver.
- Added an Android instrumentation test that creates separate server/client identities in AndroidKeyStore, pins both certificates, performs a real local mTLS handshake over a private emulator interface, sends a versioned manifest and payload, and verifies SHA-256-gated SAF promotion.
- Added a consent-negative test proving the listener is not created before explicit approval.

## Safety limits
- This is opt-in and one-shot; it does not start on app launch or automatically expose a port.
- It binds only to a user-selected private IPv4 address and requires a confirmed client certificate fingerprint.
- One connection per session, backlog 1, bounded timeouts, no public/DNS/IPv6 endpoint, no cleartext fallback.
- No background foreground-service UI or persistent listener lifecycle yet; caller must run acceptOne off the main thread and provide visible consent/status.
- No QR pairing, peer discovery, key rotation/revocation UI or desktop sender implementation.
- CI emulator handshake is not physical Wi-Fi/Ethernet/USB tether interoperability; physical device QA remains required.
- No source deletion, Manifest change, Windows or main edits.

## Acceptance
- Full compile, unit tests, secondary-display instrumentation, AndroidKeyStore and real mTLS server/client instrumentation, APK and XML.
- Inspect zero failures/errors/skips, APK SHA-256, minSdk 23, targetSdk 35.
- Before production release, add foreground-service/user-visible listener status, interface picker, explicit stop control and rate/abuse monitoring.
