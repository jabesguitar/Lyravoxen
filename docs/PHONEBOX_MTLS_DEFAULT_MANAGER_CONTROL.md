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
