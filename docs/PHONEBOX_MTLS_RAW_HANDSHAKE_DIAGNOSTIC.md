# PhoneBox raw mTLS handshake diagnostic

This isolated branch is based on the independently green PR #93 head and carries the current AndroidKeyStore identity provider / pinned trust managers from PBOX-6L.

## Diagnostic tests

- Establish raw SSLServerSocket/SSLSocket mutual-TLS handshakes independently of PhoneBox listener/connector wrappers.
- Run TLS 1.2 and TLS 1.3 as separate explicit protocol tests; neither test downgrades or falls back.
- Assert client/server identity presentation, exact SHA-256 pins, client alias selection, and both trust-manager callbacks.
- Use generated AndroidKeyStore test identities; clean aliases after each test.
- Failure trace contains only non-secret callback names and protocol status; no certificate bytes, private keys, PINs, tokens, or payloads.

## Purpose

The PBOX-6L production E2E trace shows server key selection and one advertised accepted issuer, but no client key-manager selection or client-side server-certificate trust callback before EOF. These tests determine whether the TLS provider can complete mTLS with the same identities/trust managers at each protocol version without the PhoneBox transport wrappers.

This is diagnostic evidence only. Passing raw tests would not by itself approve the production sender/receiver flow; the original PBOX-6L end-to-end instrumentation and SAF transfer must still pass. No main/Windows changes and no merge.
