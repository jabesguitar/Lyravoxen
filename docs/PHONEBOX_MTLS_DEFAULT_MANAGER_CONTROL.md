# PBOX-6L diagnostic — AndroidKeyStore default KeyManagerFactory control

## Question
Does the AndroidKeyStore TLS server-certificate presentation failure come from PhoneBoxPinnedAliasKeyManager, or does it persist with the platform KeyManagerFactory directly?

## Test design
- Generate/load one non-exportable EC P-256 identity using PhoneBoxAndroidKeyStoreIdentityProvider.
- Initialize the platform KeyManagerFactory directly from AndroidKeyStore, without PhoneBoxPinnedAliasKeyManager.
- Use the selected X.509 certificate's exact SHA-256 fingerprint in PhoneBoxPinnedTrustManager on the client.
- Run server-auth-only raw SSLSocket handshakes with TLS 1.2 and TLS 1.3.
- Capture selected alias/key availability, chain count and exact-pin trust callback.
- No client certificate is requested in these controls, so client identity selection is excluded.

## Interpretation
- Pass here + fail in PR106 points to PhoneBoxPinnedAliasKeyManager or the way it wraps the platform manager.
- Failure here too points below the wrapper: AndroidKeyStore/Conscrypt server certificate presentation, signature operation integration or certificate profile.
- This is diagnostic-only; it does not change production TLS behavior or relax pinning.

## Validation
PR #112 is draft. Exact-head run 47611735843 was IN_PROGRESS at the latest check. Await the two instrumented outcomes and full XML. The inherited raw mTLS tests are known to fail; interpret the two new server-auth-only tests independently and do not claim a full green PR until the whole gate passes.


## First result — 2026-12-06
- Run 47611735843: compile SUCCESS; reports 438 tests, 6 failures, 0 errors/skipped; APK skipped.
- Both new default-KeyManagerFactory AndroidKeyStore server-auth controls failed (TLS1.2 and TLS1.3), without PhoneBoxPinnedAliasKeyManager and without client authentication.
- Four inherited failures remain the same AndroidKeyStore raw mTLS/server-auth tests. Software PKCS#12 controls passed all TLS1.2/1.3 server-auth and mTLS cases in PR109/110.
- This proves PhoneBoxPinnedAliasKeyManager is not the root cause. Failure is below that wrapper: AndroidKeyStore certificate/key presentation to Conscrypt, or the generated AndroidKeyStore certificate profile.
- Next control: test an AndroidKeyStore RSA identity using the default KeyManagerFactory. If RSA passes, investigate EC-specific AndroidKeyStore/Conscrypt behavior; if RSA fails, investigate provider/certificate profile more generally.


## RSA AndroidKeyStore control added — 2026-12-06
- Added TLS1.2/TLS1.3 server-auth tests using a 2048-bit AndroidKeyStore RSA signing key and the platform KeyManagerFactory, with the exact SHA-256 pin retained.
- The tests record selected alias/key availability and the certificate profile (basicConstraints, keyUsage, EKU, SAN, signature algorithm and extension OIDs) without exposing private material.
- Latest code SHA 23329dcb99d1abf5bd4619b5040e96bc9113d662; run 47612422706 IN_PROGRESS. Earlier run 47612373591 validates the preceding version without the full certificate-profile trace.
- Interpretation: RSA pass + EC fail suggests EC-specific AndroidKeyStore/Conscrypt; RSA and EC fail suggests broader AndroidKeyStore certificate/key integration or cert profile. No production TLS changes yet.


## RSA control result — 2026-12-06
- Run 47612422706: 440 tests, 8 failures, 0 errors/skipped; compile SUCCESS, instrumentation FAILURE, APK skipped.
- Both new AndroidKeyStore RSA default-manager server-auth tests failed TLS1.2/TLS1.3. The EC default-manager controls also failed both protocols. This is not EC-specific and not caused by PhoneBoxPinnedAliasKeyManager.
- Certificate profile recorded for both generated AndroidKeyStore identities: basicConstraints=-1, keyUsage=digitalSignature only, extendedKeyUsage=null, SAN=null, critical OIDs only keyUsage; key and certificate chain are available to KeyManagerFactory, but the peer connection closes before pin trust callback.
- Software PKCS#12 EC certificates with explicit CA/leaf profile, EKU and SAN pass TLS1.2/TLS1.3. PR113 tests replacing the AndroidKeyStore certificate chain while retaining the same non-exportable private key; await that result before selecting production remediation.
