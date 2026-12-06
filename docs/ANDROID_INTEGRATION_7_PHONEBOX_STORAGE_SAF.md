# ANDROID-INTEGRATION-7 — PhoneBox Lite storage and optional SAF location

Base: ANDROID-INTEGRATION-6 hardened LAN + opt-in mTLS server.

## Integrated
- PhoneBox Lite internal-storage policy and conservative reserved-free quota recommendation.
- Storage snapshot reader displays total, available, reserved and recommended quota without scanning arbitrary folders or changing files.
- PhoneBox Expanded optional SAF tree picker for SD card, USB storage or another Android document provider.
- Persists only the user-selected tree URI and the persistable read/write permission.
- selectedTreeUri(requireWrite=true) returns only a currently persisted readable/writable tree suitable for the transfer staging exporter; read-only locations remain visible but cannot be used as a write destination.
- Explicit disconnect releases only the persisted URI permission and forgets the app reference; it never deletes files in the selected folder.
- Help screen now shows PhoneBox Lite storage and optional external SAF destination panels.
- UI copy clarifies that originals are never moved/deleted and safe transfer still requires mTLS pairing, consent and SHA-256 verification.

## Limits
- The quota is a recommendation over internal storage; it does not yet account for all provider-managed external bytes.
- SAF selection is persisted, but the transfer UI has not yet wired peer selection, manifest preview, consent dialog, progress and cancellation.
- No automatic file cleanup or source deletion.
- No listener starts automatically; server remains explicit opt-in.
- Physical SD/USB provider behavior varies by OEM and requires device QA.

## Acceptance
- Full compile, unit and secondary-display instrumentation suites, APK/XML/SHA.
- Inspect minSdk 23, targetSdk 35 and Manifest.
