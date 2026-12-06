# PBOX-6L — opt-in one-shot Android mTLS server

Base: ANDROID-INTEGRATION-5 with PBOX-6K AndroidKeyStore identity and DeX Multi-display tests.

## Implemented
- Added server-side SSLServerSocketFactory built from AndroidKeyStore server identity and a pinned client X.509 fingerprint trust manager.
- Added a one-shot server that requires explicit user consent, an explicit private/link-local IPv4 address, a high port, TLS 1.2/1.3, mutual client-certificate authentication, bounded accept/handshake/read timeouts and a single accepted peer.
- Listener binds only to the selected interface address, never 0.0.0.0 or wildcard.
- Listener closes after one accepted session; stop() can close an active listener or pending/accepted peer socket.
- The accepted peer session implements the common authenticated peer interface and feeds the existing manifest → authorization → bounded stream → SAF staging receiver.
- Added an Android instrumentation test that creates separate server/client identities in AndroidKeyStore, pins both certificates, performs a real local mTLS handshake over a private emulator interface, sends a versioned manifest and payload, and verifies SHA-256-gated SAF promotion.
- Added a consent-negative test proving the listener is not created before explicit approval.

## Safety limits
- This is opt-in and one-shot; it does not start on app launch or automatically expose a port.
- It binds only to a user-selected private IPv4 address and requires a confirmed client certificate fingerprint.
- One connection per session, backlog 1, bounded timeouts, no public/DNS/IPv6 endpoint, no cleartext fallback.
- No background foreground-service UI or persistent listener lifecycle yet; caller must run acceptOne off the main thread and provide visible consent/status.
- No QR pairing, peer discovery, key rotation/revocation UI or desktop sender implementation.
- CI emulator handshake is not physical Wi-Fi/Ethernet/USB tether interoperability; physical device QA remains required.
- No source deletion, Manifest change, Windows or main edits.

## Acceptance
- Full compile, unit tests, secondary-display instrumentation, AndroidKeyStore and real mTLS server/client instrumentation, APK and XML.
- Inspect zero failures/errors/skips, APK SHA-256, minSdk 23, targetSdk 35.
- Before production release, add foreground-service/user-visible listener status, interface picker, explicit stop control and rate/abuse monitoring.


## mTLS issuer-selection fix candidate — 2026-12-06
- The expanded trace on run `47604986549` showed server `getAcceptedIssuers()` was returning 0 certificates. The server selected its EC identity and retrieved its private key/one-certificate chain, but the client key manager never enumerated or selected a client alias before EOF.
- This indicates the server's TLS CertificateRequest did not advertise an acceptable issuer for the app's self-signed AndroidKeyStore client certificate. A fingerprint pin alone does not provide the issuer DN hint Conscrypt uses during client-certificate selection.
- Commit `053b58201a5e38cd6a386c923806ed77870ec353` changes server factory setup to require the DER certificate corresponding to the confirmed client fingerprint; it validates the certificate fingerprint/validity and returns that self-signed certificate from `getAcceptedIssuers()`. The trust manager still checks the exact SHA-256 pin after handshake.
- The E2E test now supplies `clientIdentity.certificate.encoded`; a new instrumented identity test checks the advertised issuer and pin mismatch.
- This is a root-cause fix candidate. It is not accepted until the new E2E trace shows client alias selection + client trust + server client-trust callbacks and the full CI/APK gate passes. The future pairing UX must exchange/store both certificate DER and fingerprint; fingerprint-only pairing is insufficient for this Android provider path.


## Diagnostic checkpoint — 2026-12-06
- The client pinned-alias change in commit 3c6f838cd3f1fcb00a4d47b00f2c61096941cc24 did not resolve the handshake; exact run 47602089442 failed instrumented E2E with server Conscrypt Read error/client EOF.
- PR101 raw AndroidKeyStore tests fail in TLS1.2 and TLS1.3 despite ECDSA sign probes, alias selection, private-key retrieval and one-certificate chain. PR106 server-auth-only also fails in both protocols with client-auth disabled. PR107 removing accepted-issuer hints does not resolve.
- These controls move focus to AndroidKeyStore certificate presentation/provider integration rather than client alias selection alone. Root cause remains unproven.
- PR109 and PR110 test-only software PKCS#12 identities, with and without PhoneBoxPinnedAliasKeyManager. Their initial test compile errors were fixed in commits f223cb7b6f7da1be5a022ad81d7f1fa945685bf2 and 37b1e5d997a009e21cf954b08699ccd31cd99056. New exact runs 47610788179 and 47610792522 are in progress.
- Do not change production TLS until these controls establish whether ordinary Conscrypt + PKCS#12 works. Keep pinning, TLS1.2/1.3, mTLS and fail-closed; no trust-all, cleartext or downgrade.


## Root cause isolated — AndroidKeyStore raw ECDSA digest authorization — 2026-12-06
- Same-harness diagnostics show software PKCS#12 TLS controls pass while AndroidKeyStore TLS identities generated with SHA-256-only or SHA-256/SHA-512 authorizations fail before the peer trust callback.
- AndroidOpenSSL's TLS ECDSA signing path uses `NONEwithECDSA` on the precomputed digest. The AndroidKeyStore key did not authorize `KeyProperties.DIGEST_NONE`, so TLS could not use the non-exportable key despite alias, private key and certificate chain being available.
- Production generation now authorizes exactly `DIGEST_NONE` + `DIGEST_SHA256`; key remains EC P-256, PURPOSE_SIGN only, non-exportable, no user-auth bypass changes, no trust-all, no cleartext, no protocol downgrade. A test directly signs/verifies with NONEwithECDSA and asserts KeyInfo authorizations.
- Default alias advanced from `lyravoxen.phonebox.client.v1` to `lyravoxen.phonebox.client.v2` so an existing v1 key is not silently reused with incompatible authorizations. Existing v1 key is retained; peers pinned to v1 will need to re-pair to the new v2 fingerprint.
- Matrix evidence: PR113 run #47618848977 shows all-digest profiles including DIGEST_NONE pass TLS1.2 and TLS1.3 for both sign-only and sign+verify; SHA256/SHA512 profiles without DIGEST_NONE fail. Exact production mTLS E2E CI is now the acceptance gate.


## CI audit and follow-up test correction — 2026-12-06
- Production fix commit `d6f4b6726b82466c56c7a68b4d5a768bd4e9d9bb`, run `47619712001`: SUCCESS. XML audit: 302 unit +112 instrumented =414/414, zero failures/errors/skipped. APK artifact `15975465674`; app-debug.apk 17,863,251 bytes; SHA-256 `f007526af74ccfd67aab06f055ba4966d387bb82fc311c44b56ab8beab579577`. This validates the production key profile and existing tests, but the new explicit KeyInfo/raw-digest test was not yet in this SHA.
- Test commit `ad650dd3931d4f75fc08d5544b9273f67b5f99db`, run `47619721086`: failed at AndroidTest compilation, not TLS handshake. Exact compiler error: `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest.kt:40:26 Argument type mismatch: actual type is 'Key!', but 'PrivateKey!' was expected.`
- Corrected test by casting AndroidKeyStore result to `PrivateKey` and requiring a non-null result before KeyFactory/Signature calls. Follow-up commits: `d8f0020619b55307141e10d420140886a7935b7c` then `7c10032fc13d8892805da987ac16f74142084542` (non-null type refinement).
- New exact-head CI is required for the corrected instrumentation source. Do not treat the earlier 414/414 as validating the new raw-digest test or claim the full production mTLS E2E is solved until the E2E test passes on the current code head.


## Exact corrected-head validation — 2026-12-06
- Run `47652340756` SUCCESS on corrected test head and documentation descendant `7eace5bd23850165f9bfbf2f6d2840dc2d38bac4`.
- XML audit: 302 unit +112 instrumented = **414/414**, zero failures/errors/skipped.
- Both `PhoneBoxAndroidKeyStoreIdentityInstrumentedTest.identityIsGeneratedReusedAndPrivateKeyIsNotExportable` and `PhoneBoxMutualTlsServerInstrumentedTest.optInPrivateInterfaceServerCompletesPinnedMutualTlsAndSafReceive` PASS. This confirms non-exportable AndroidKeyStore key permissions (DIGEST_NONE + SHA256, NONEwithECDSA sign/verify) and the real pinned mTLS + SAF receive E2E in the same Android 15 emulator run.
- APK artifact `15989156306`; app-debug.apk 17,863,255 bytes; SHA-256 `613e22fda0d6d3ab6376ef3f470666077665f07905d88d85a1ae5d89e93d316e`.
- This is the current corrected test-source gate. Android 6/API23 compatibility is a separate PR121 gate and physical OEM validation remains pending.


## Latest docs-head revalidation — 2026-12-06
- Run `47653193202` SUCCESS; 302 unit +112 instrumented =414/414, zero failures/errors/skipped.
- Both AndroidKeyStore identity (non-exportable key, DIGEST_NONE/SHA256, NONEwithECDSA) and pinned mTLS + SAF receive E2E pass again.
- APK artifact `15989871077`; app-debug.apk 17,863,256 bytes; SHA-256 `b41fa8369c7e93a956020533be74f214ab132961c5016b41ca4afbbe85a1dd11`.
- Confirms no source regression in the docs descendant; API23 and physical OEM QA remain separate.


## Additional latest-head revalidation — 2026-12-06
- Run `47654023146` SUCCESS; 302 unit +112 instrumented =414/414, zero failures/errors/skipped.
- APK artifact `15989502641`; app-debug.apk 17,863,255 bytes; SHA-256 `4e0e247a8f3803b965a770d28c64ca074b41a27f9b2b5253ff08be525d17cd28`.
- Confirms AndroidKeyStore DIGEST_NONE/SHA256 identity and pinned mTLS + SAF receive remain green after the documentation checkpoint.
