# DEX-MULTI-4G — consolidated display session validation

This branch is a clean test-only stack based on PR64. The production session reducer and store are inherited from PR61.

## Regression coverage carried here
- Duplicate pending and active launch idempotency.
- Invalid display ID rejection.
- Pending-to-active transition clears pending ownership.
- Stale close and stale launch failure cannot clear a newer session.
- Active display frame lease is protected from stale callbacks.
- Display removal releases ownership and permits reuse of the same Android display ID.
- Display migration preserves the new active display when the old display sends a late close callback.
- Manual dismissal blocks reconnect until explicitly cleared.
- Late Activity-open callbacks cannot override manual dismissal.
- Store-level repeated close requests and stale-close behavior.

## Validation requirements
- Compile main and androidTest sources.
- Run the complete unit suite and inspect XML.
- Run connected secondary-display emulator instrumentation and inspect XML.
- Generate APK, inspect Manifest and calculate SHA-256.
- Physical HDMI/USB-C/DisplayLink reconnection remains a separate hardware acceptance item.

No main/Windows/Manifest/network listener changes. Draft, no merge.
