# PBOX-6P — public peer identity bundle and local paired-peer store

Base: PBOX-6L mTLS issuer-selection path.

## Implemented

- PBOX1 public identity bundle carries a bounded X.509 DER certificate and its SHA-256 fingerprint.
- Compact binary frame is hex encoded with a versioned prefix; parser validates magic, version, exact lengths, canonical DER, certificate parse and fingerprint equality.
- Certificate validity is enforced when the certificate is used by the TLS trust managers; the bundle codec verifies identity integrity without making local clock assumptions.
- PhoneBoxPeerIdentityStore persists only public certificate DER + fingerprint in app-private SharedPreferences.
- Add and remove require explicit user confirmation; list is capped at 32 peers and malformed/corrupt entries are ignored.
- No private key, PIN, token, secret or file payload is exported or persisted by this store.

## Product integration

- This provides the missing pairing data required by the PBOX-6L server factory: both peer fingerprint and peer certificate DER.
- Future QR/manual pairing UI can display the local bundle, import a peer bundle, show the fingerprint for confirmation, and then store it.
- The server can pass the paired peer's certificate DER to createPinnedServerSocketFactory; the TLS trust manager advertises the self-signed issuer DN and still pins the exact fingerprint.

## Acceptance

- Unit tests cover bundle round-trip, malformed prefix/magic/version/length, certificate tampering, invalid hex and size limits.
- Instrumented tests cover persistent save/find/list/remove and explicit confirmation gates.
- Full CI/XML/APK audit required on exact PR head.
- QR camera integration and user-facing pairing UX remain separate.
