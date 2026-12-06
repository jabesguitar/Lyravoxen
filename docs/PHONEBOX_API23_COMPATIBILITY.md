# PhoneBox Android 6 / API 23 compatibility gate

This isolated validation workflow checks the non-exportable AndroidKeyStore identity and the full pinned mTLS + SAF receive end-to-end test on Android 6 / API 23, the declared minSdk floor.

It runs the production unit suite, then only these instrumented classes on an API 23 Google APIs x86_64 emulator:
- PhoneBoxAndroidKeyStoreIdentityInstrumentedTest
- PhoneBoxMutualTlsServerInstrumentedTest

The gate verifies key generation/reuse, non-exportability, DIGEST_NONE + SHA-256 authorization, NONEwithECDSA raw-digest signing, pin rejection and the full opt-in mutual TLS + SAF receive path.

This is an emulator compatibility gate, not OEM physical-device certification. Physical Moto G7 Play/G9 Play and other Android 6/7 devices remain required for hardware/provider QA. No TLS downgrade, trust-all, cleartext fallback, exported key, main or Windows change is introduced.
