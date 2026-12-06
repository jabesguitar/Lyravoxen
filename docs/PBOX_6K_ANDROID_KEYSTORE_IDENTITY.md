# PBOX-6K — AndroidKeyStore mTLS client identity

Base: PBOX-6J versioned manifest and authorized SAF receive flow.

## Implemented
- Creates a P-256 EC client keypair in AndroidKeyStore under a validated application alias.
- Uses a self-signed X.509 client certificate with a five-year validity window and SHA-256 fingerprint.
- Private key is non-exportable; the API returns certificate metadata/fingerprint, never private key bytes.
- Builds an SSLContext/SSLSocketFactory using the AndroidKeyStore KeyManagerFactory and a pin-only X509TrustManager for the user-confirmed peer fingerprint.
- Peer trust manager rejects empty chains, expired/not-yet-valid certificates and fingerprint mismatches; it does not trust all certificates or use cleartext.
- Explicit identity alias and peer pin are required to create the TLS socket factory.
- Added Android instrumentation tests for identity generation/reuse, non-exportable private key, exact pin acceptance, wrong pin rejection and invalid alias/missing pin.

## Limits
- This provisions the Android client identity only. The remote peer/server must trust the displayed client certificate fingerprint and request client authentication.
- No server-side listener, QR pairing UI, key rotation/revocation UX or certificate backup/export.
- User consent and pin confirmation still must be presented by the future PhoneBox UI.
- AndroidKeyStore behavior is tested on the CI emulator; OEM-specific hardware-backed key storage and biometric policy require physical-device validation.
- No Manifest/cleartext/Windows/main changes; no private key export.

## Acceptance
- Full compile, unit and secondary-display instrumentation suites, APK and XML reports.
- Instrumented identity tests must pass on API35; API23 compatibility remains a device/manual check.
- Verify APK minSdk 23/targetSdk 35 and unchanged cleartext policy.
