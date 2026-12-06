# PBOX-6L diagnostic — pinned key manager with software key control

This branch reuses the non-production PKCS12 test identity from PR #109 but routes its server/client KeyManagerFactory delegates through the same PhoneBoxPinnedAliasKeyManager implementation used by production.

The added TLS 1.2 and TLS 1.3 mTLS tests isolate the key-manager wrapper:
- If ordinary PKCS12 tests and pinned-wrapper PKCS12 tests pass, the wrapper is not the root cause and AndroidKeyStore/provider-specific behavior remains suspect.
- If ordinary PKCS12 passes but pinned-wrapper tests fail, inspect the PhoneBoxPinnedAliasKeyManager contract and callbacks.
- If both fail, focus on Conscrypt/socket/certificate profile.

Only the class visibility changes from private to internal for test reuse; no production behavior changes.
