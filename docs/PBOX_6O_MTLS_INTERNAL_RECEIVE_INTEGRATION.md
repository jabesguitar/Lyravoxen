# PBOX-6O + PBOX-6L — real mTLS receive into PhoneBox Lite private storage

## Purpose
Integrate the corrected AndroidKeyStore mTLS identity with the existing PhoneBox Lite internal receive destination and browser catalog. The receiving device must complete the real pinned mutual-TLS handshake, validate the manifest and consent, stage inside the app-private PhoneBox root, verify byte count + SHA-256, promote only after verification, and immediately list the final file in the PhoneBox browser.

## Included
- Carries forward PR117 internal staging exporter, exact internal destination marker, quota, canonical-path/no-overwrite/single-open protections and browser catalog.
- Ports PR89 AndroidKeyStore fix: non-exportable EC P-256 identity, DIGEST_NONE + SHA-256 authorization, pinned alias selection, v2 default alias, pinned client/server certificate trust and fail-closed TLS 1.2/1.3.
- New Android instrumented E2E uses a real one-shot mTLS server/client session and receives into PhoneBoxInternalStagingExporter, then asserts the catalog lists the final file and exact bytes.
- Existing SAF receive E2E and consent-negative tests remain.

## Security gates
- Exact internal destination marker only; no arbitrary file/content path accepted.
- Explicit user consent, private IPv4 endpoint, mutual certificate authentication, SHA-256 pin, bounded size/quota, manifest validation and staging hash verification.
- Hidden .partial files remain excluded from browser; no overwrite, traversal or symlink escape.
- Private key stays non-exportable. No trust-all, cleartext, TLS downgrade, root, Shizuku or paid API.
- Default identity alias is v2; peers that pinned the v1 fingerprint require explicit re-pairing. Existing v1 entry is not silently overwritten.

## Validation
Full Android unit + instrumented suites, both real mTLS receive E2Es (SAF and internal), APK and XML/hash audit on exact head. API23 compatibility is tracked separately in PR121; physical OEM/network testing remains required.

Android-only, minSdk 23. Stacked on PR117; draft, no merge, no main/Windows changes.


## Dependency alignment — 2026-12-06
- PR #122 now targets the exact PR #117 browser/internals integration head `feature/android-phonebox-pbox6o-browser-integration`, because the new end-to-end assertion verifies that the received file is visible through `PhoneBoxInternalStorageCatalog`.
- Previous base branch `feature/android-phonebox-pbox6o-internal-receive` did not contain that catalog class; run `47654840698` therefore failed AndroidTest compilation with unresolved `PhoneBoxInternalStorageCatalog` at test lines 310–312. This was a missing stacked dependency, not a production runtime failure.
- No test/assertion was removed. The exact-head rerun must compile the AndroidTest source and execute both SAF mTLS receive and internal PhoneBox browser visibility tests. API23 and physical-device QA remain separate.
