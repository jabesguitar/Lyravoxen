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


## First instrumented evidence — 2026-12-06
- Run 47610792522 compiled successfully and executed 436 tests; 6 failed, 0 errors/skipped. Four inherited AndroidKeyStore controls failed: raw mTLS TLS1.2/TLS1.3 and server-auth-only TLS1.2/TLS1.3. This shows the failure persists without client-auth and is specific to the AndroidKeyStore TLS identity path, not merely the PhoneBox alias wrapper.
- The two additional software-PKCS12 mTLS TLS1.3 failures were caused by checking the server trust callback before awaiting serverFuture; traces showed client certificate alias/key/chain selection and client-side server pin passed. Software-PKCS12 server-auth TLS1.2/1.3 and mTLS TLS1.2 passed.
- Commit 0c33b861793b2bf85247b502a4730b80a2093f2d moves the serverFuture completion assertion before inspecting server trust callback trace. Exact-head CI run 47611513022 is IN_PROGRESS. This is a test-race correction, not a production TLS change.


## Exact-head result — 2026-12-06
- Run 47611513022: compile SUCCESS; reports 436 tests, 4 failures, 0 errors/skipped; APK skipped because four inherited AndroidKeyStore tests failed.
- All four software-PKCS#12 controls passed, including pinned alias wrapper and mutual auth TLS1.2/TLS1.3. This confirms the previous two TLS1.3 failures were only assertion-order race and not handshake failures.
- Four remaining failures are AndroidKeyStore raw mTLS TLS1.2/TLS1.3 and server-auth-only TLS1.2/TLS1.3. Therefore production failure is below the mTLS/client-auth layer and specific to AndroidKeyStore identity presentation/Conscrypt integration or generated certificate profile.
- Do not use exportable PKCS#12 keys in production. Await PR112 direct default-KeyManagerFactory control to determine whether PhoneBoxPinnedAliasKeyManager is involved.
