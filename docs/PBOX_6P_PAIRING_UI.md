# PBOX-6P pairing UI — explicit public identity exchange

## Implemented in this branch

- Exposes the device's own PBOX1 public identity bundle and copies it to the clipboard.
- Accepts a peer's PBOX1 bundle and validates framing, canonical X.509 DER, fingerprint integrity and certificate validity.
- Displays the peer subject and SHA-256 fingerprint before any persistent write.
- Requires a separate confirmation dialog after the fingerprint comparison before saving.
- Lists confirmed peers and requires confirmation before removal.
- Persists only the public certificate and fingerprint via PhoneBoxPeerIdentityStore; AndroidKeyStore private keys are not exported.
- Uses background IO for identity creation and store reads/writes.

## Deliberate limits

- This UI does not start a listener or send files. A transfer still needs explicit destination, consent, peer pinning and the full mTLS transport gate.
- QR camera flow, discovery, automatic pairing and peer trust-on-first-use are not included.
- No broad storage permission, no root/Shizuku, no main/Windows changes.
- Draft until exact-head CI and UI instrumentation pass.


## UI instrumentation follow-up
- Compose instrumentation verifies a peer bundle is not persisted until the fingerprint confirmation dialog is accepted.
- It verifies a paired peer remains stored until the explicit removal confirmation is accepted.
- Test-only AndroidKeyStore alias and peer entry are cleaned after the test.
