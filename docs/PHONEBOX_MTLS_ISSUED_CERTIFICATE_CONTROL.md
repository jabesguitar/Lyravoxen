# PBOX-6L diagnostic — CA-issued certificate on AndroidKeyStore identity

## Rationale
The raw AndroidKeyStore identity fails TLS1.2/TLS1.3 even without client-auth and even with the platform KeyManagerFactory. Software PKCS#12 identities pass both protocols. This control isolates whether the AndroidKeyStore-generated self-signed certificate profile is the incompatibility.

Android's official Keystore guide states that a generated key pair can later have its certificate replaced using KeyStore.setKeyEntry with a CA-signed certificate:
https://developer.android.com/privacy-and-security/keystore#generate-new-private-or-secret-key

## Test-only experiment
- Generate/load an EC P-256 private key in AndroidKeyStore.
- Generate a temporary CA key in test memory only.
- Issue an X.509 leaf certificate for the AndroidKeyStore public key with digitalSignature, serverAuth/clientAuth EKUs, SAN localhost/127.0.0.1 and CA=false.
- Replace the certificate chain with KeyStore.setKeyEntry using the same AndroidKeyStore PrivateKey object and alias.
- Reload the store and assert the private key remains non-exportable (getEncoded()==null), public key remains identical and leaf+CA chain is attached.
- Run server-auth TLS1.2/TLS1.3 with platform KeyManagerFactory and exact SHA-256 leaf pinning.

BouncyCastle 1.87 is an androidTestImplementation dependency only; it is excluded from the production APK. The test CA private key is generated in memory and never shipped.

## Interpretation
- Pass: AndroidKeyStore key operation is usable; generated self-signed certificate profile is the likely blocker. Production design can evaluate issuing a proper certificate while retaining the non-exportable key.
- Failure at setKeyEntry: investigate API/provider support and same-alias replacement constraints.
- Failure after replacement: inspect AndroidKeyStore/Conscrypt TLS private-key integration beyond certificate profile.

## Validation
PR #113 is draft. Exact-head CI, XML and APK are pending. No production code or TLS policy is changed in this diagnostic PR.


## First CI attempt — packaging-only failure — 2026-12-06
- Run 47612806123 compiled all Kotlin/resources/unit tests successfully, but instrumentation did not start: `:app:mergeDebugAndroidTestJavaResource` failed because BouncyCastle's bcpkix, bcutil and bcprov jars each contain `META-INF/LICENSE.md`.
- This is a test-APK resource merge conflict, not a TLS test failure. No instrumented result was produced and no APK was generated.
- Follow-up commit bfb5d2af295c6ac96e190994b0c395083b29f72a adds packaging excludes for duplicate LICENSE/NOTICE metadata. BouncyCastle remains androidTestImplementation only; no production runtime dependency is added.
- Await exact-head rerun before interpreting certificate replacement or TLS behavior.


## AndroidKeyStore authorization profile matrix — 2026-12-06
- Test-only file: PhoneBoxAndroidKeyStoreAuthorizationProfileTlsControlInstrumentedTest.kt.
- Six server-auth-only controls compare sign-only vs sign+verify key purposes and SHA-256-only vs SHA-256+SHA-512 digest authorizations across TLS 1.2 and TLS 1.3.
- All variants use the same loopback SSLServerSocket/SSLSocket harness, default AndroidKeyStore KeyManagerFactory, pinned SHA-256 trust manager, and non-exportable P-256 AndroidKeyStore private key. No client certificate request is made, so the experiment isolates server identity presentation/signing.
- No production key generation, TLS policy, pinning, mutual-auth or trust behavior changes. Await exact-head Android CI before interpreting the matrix.


## Authorization matrix refinement — explicit alias pinning — 2026-12-06
- Follow-up commit `0e5387d1caa683cd358adce5cf1ffe15cdc578b2` now wraps the selected X509KeyManager with the same PhoneBoxPinnedAliasKeyManager used by production, pinned to the newly generated test alias.
- This removes default AndroidKeyStore alias selection as a confounder. Diagnostic callbacks record server alias selection and certificate/private-key retrieval for every matrix case.
- Prior matrix run `47617064417` failed all six new authorization-profile cases with connection closed, but because it used default KMF the selected alias was not explicitly pinned. The new exact-head run is required before concluding the authorization matrix.


## Raw-digest and provider probe — 2026-12-06
- Follow-up code commit `010bfb36979166d348787784ae8bfbbea3f644ae` adds four more server-auth-only profiles using DIGEST_NONE + SHA-256 + SHA-384 + SHA-512, for sign-only and sign+verify purposes over TLS1.2/1.3.
- Every matrix case now records private-key implementation class/format, SSLContext provider, alias/key/chain callbacks, and performs direct SHA256withECDSA plus NONEwithECDSA sign/verify probes before the TLS handshake.
- This tests whether Conscrypt is invoking a raw-digest AndroidKeyStore operation that the current key authorization profile does not permit, and records the provider identity. Software PKCS#12 controls in the same test run pass, while all previous AndroidKeyStore variants failed.
- No production code or TLS policy changed. Await exact-head CI.


## Minimal production profile check — 2026-12-06
- Follow-up test commit `ab57730c50b7da2fd99a81932f458b5395b17e0d` adds TLS1.2 and TLS1.3 server-auth tests using exactly `DIGEST_NONE + DIGEST_SHA256`, matching the production KeyGenParameterSpec (PURPOSE_SIGN only).
- Any matrix profile containing DIGEST_NONE now asserts the direct `NONEwithECDSA` sign/verify probe succeeds before attempting TLS. This ensures the test cannot pass merely because TLS selected an unrelated code path.
- Await fresh Android CI before considering the minimal profile validated.
