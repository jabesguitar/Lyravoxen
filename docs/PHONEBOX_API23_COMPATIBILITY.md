# PhoneBox Android 6 / API 23 compatibility gate

This isolated validation workflow checks the non-exportable AndroidKeyStore identity and the full pinned mTLS + SAF receive end-to-end test on Android 6 / API 23, the declared minSdk floor.

It runs the production unit suite, then only these instrumented classes on an API 23 Google APIs x86_64 emulator:
- PhoneBoxAndroidKeyStoreIdentityInstrumentedTest
- PhoneBoxMutualTlsServerInstrumentedTest

The gate verifies key generation/reuse, non-exportability, DIGEST_NONE + SHA-256 authorization, NONEwithECDSA raw-digest signing, pin rejection and the full opt-in mutual TLS + SAF receive path.

This is an emulator compatibility gate, not OEM physical-device certification. Physical Moto G7 Play/G9 Play and other Android 6/7 devices remain required for hardware/provider QA. No TLS downgrade, trust-all, cleartext fallback, exported key, main or Windows change is introduced.


## Emulator profile correction — 2026-12-06
- First API23 run `47652868460` compiled and passed unit tests, but the emulator action could not create the AVD because the runner SDK no longer includes device profile id `nexus_5` (no device found matching nexus_5). This is an infrastructure/profile issue, not a TLS test failure; instrumented tests did not start.
- Changed the AVD hardware profile to `pixel_2` in workflow commit `6f2aebf177ebe7a7401fa375963855827f118cfa`; system image remains Android 6/API23 Google APIs x86_64. Fresh exact-head run required.
