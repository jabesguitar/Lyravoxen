# PBOX-6L diagnostic — pinned key manager with software key control

This branch reuses the non-production PKCS12 test identity from PR #109 but routes its server/client KeyManagerFactory delegates through the same PhoneBoxPinnedAliasKeyManager implementation used by production.

The added TLS 1.2 and TLS 1.3 mTLS tests isolate the key-manager wrapper:
- If ordinary PKCS12 tests and pinned-wrapper PKCS12 tests pass, the wrapper is not the root cause and AndroidKeyStore/provider-specific behavior remains suspect.
- If ordinary PKCS12 passes but pinned-wrapper tests fail, inspect the PhoneBoxPinnedAliasKeyManager contract and callbacks.
- If both fail, focus on Conscrypt/socket/certificate profile.

Only the class visibility changes from private to internal for test reuse; no production behavior changes.


## Build repair — 2026-12-06
- Initial run `47610172108` did not reach TLS tests: AndroidTest compilation failed because `KeyManagerFactory` was imported from the wrong package and the PKCS#12 fixture constant contained an unresolved `$fixture` placeholder.
- Commit `37b1e5d997a009e21cf954b08699ccd31cd99056` corrects the import to `javax.net.ssl.KeyManagerFactory` and embeds the same dedicated test-only PKCS#12 EC P-256 fixture. Production alias manager behavior is unchanged; only test visibility was already adjusted in the parent PR.
- Exact-head CI `47610792522` is IN_PROGRESS; wait for compile and all pinned-wrapper TLS controls. No production TLS policy changed.
