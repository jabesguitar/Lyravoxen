# PBOX-6P pairing UI instrumentation

## Coverage
- Waits for the local AndroidKeyStore public identity to load.
- Pastes a valid PBOX1 peer bundle and validates it.
- Asserts the peer is not persisted before the explicit fingerprint confirmation.
- Confirms pairing and verifies the public certificate/fingerprint are persisted.
- Requests peer removal and asserts the entry remains until the second explicit confirmation.
- Confirms removal and verifies the store no longer returns the peer.
- Cleans only the test peer entry and test AndroidKeyStore alias.

No private key export, no automatic trust-on-first-use, no transfer/listener invocation. This validates UI confirmation boundaries, not mTLS transport.
