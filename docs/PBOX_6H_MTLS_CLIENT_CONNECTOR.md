# PBOX-6H — client-only mutual TLS transport

Base: PR81 PBOX-5D transfer authorization. Android-only; no listener or cleartext fallback.

## Implemented
- Added a production adapter over Android/JVM SSLSocketFactory and SSLSocket. The caller supplies an SSLContext-backed factory configured with the app's client identity and trusted peer roots.
- Added a client-only connector with bounded connect/read timeouts, explicit user consent, TLS 1.2/1.3 negotiation only, local client-certificate presentation check, peer X.509 certificate extraction and SHA-256 fingerprint pin verification.
- The connector accepts only explicit private/link-local IPv4 literals and high ports; rejects hostnames/DNS, IPv6, public/loopback/reserved IPs and privileged ports in this first version.
- Any failure closes the socket. The connector never starts a ServerSocket, never downgrades to HTTP, and never retries through cleartext.
- A successful connection can export verified TLS session evidence into PBOX-5D transfer authorization; the staging grant still independently checks consent, fingerprint, file metadata, SAF tree and byte limits.
- Added endpoint and connector tests covering consent, private IP boundaries, ports, TLS version, client cert, pin mismatch, empty peer cert, handshake failure, timeouts and idempotent close.

## Limits
- No server/listener, peer discovery or physical device pairing has been added.
- No certificate enrollment/rotation UX yet. SSLContext provisioning and secure key storage remain the caller's responsibility; no trust-all manager or hostname bypass is added.
- The endpoint policy currently supports IPv4 only. IPv6 link-local/ULA requires a separate scoped-address design and interface binding before support.
- No live network/hardware mTLS test is claimed; the CI tests use a fake socket seam. Physical Wi-Fi/Ethernet/USB-tether interoperability remains manual.
- Global usesCleartextTraffic remains unchanged until legacy endpoints are migrated and tested.

## Acceptance
- Full compile + unit + secondary-display instrumentation + APK + XML reports.
- Confirm zero failures/errors/skips and calculate SHA-256 of extracted APK for the same tested head.
- Inspect Manifest and minSdk 23/targetSdk 35.
- Before production use, provide a concrete SSLContext provisioning path with device-held client private key, trusted CA/pin, peer consent, and key rotation/revocation handling.
