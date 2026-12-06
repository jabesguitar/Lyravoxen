# ANDROID-INTEGRATION-5 — PhoneBox AndroidKeyStore identity + DeX Multi-display

Base: PBOX-6K AndroidKeyStore client identity, stacked over PBOX-6J manifest, PBOX-6I SAF stream receiver, PBOX-6H mTLS connector and PBOX-5D authorization.

## Combined PhoneBox scope
- AndroidKeyStore P-256 client identity; private key is non-exportable.
- SSLContext backed by AndroidKeyStore KeyManagerFactory and peer fingerprint trust manager.
- Client-only mTLS connector with private IPv4 endpoint allow-list, TLS 1.2/1.3 and bounded timeouts.
- Versioned PBOX manifest, explicit consent and pinned peer authorization.
- Fixed-buffer streaming to user-selected SAF tree; progress, cancellation, early EOF and integrity outcomes.
- SHA-256 verification before same-provider rename; no original deletion.

## Combined DeX scope
- Workspace rail callbacks for selection/focus/context menu.
- Multi-display lifecycle reducer/store.
- Regression coverage for stale close, duplicate lifecycle callbacks, display ID reuse, migration, invalid IDs, frame lease and manual dismissal.

## Acceptance and limits
- Full compile, unit XML, secondary-display instrumentation XML, APK, Manifest and SHA-256 on final head.
- Instrumented AndroidKeyStore tests run on CI emulator; OEM hardware-backed keystore and API23 remain manual.
- No server listener, QR pairing, certificate rotation UI or independent sender yet. Client-only mTLS must not be described as complete two-way PhoneBox interoperability.
- Physical HDMI/USB-C/DisplayLink, Wi-Fi/Ethernet/USB tether, mouse/keyboard remain manual hardware acceptance.
- No main/Windows/Manifest/cleartext changes; no source deletion.
