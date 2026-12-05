# DEX-PLATFORM-0 — Secondary HOME spike
**Data:** 05/12/2026  
**Branch:** `draft/android-desktop-platform-secondary-home`  
**PR:** #22 (draft, stacked on PR #21)  
**Status:** implementation committed; awaiting CI and device validation.

## User goal
Make Lyravoxen the desktop home/launcher on an eligible external display, while leaving the phone's primary launcher unchanged.

## Implementation in this spike
- Manifest declares activity-alias `.ExternalDesktopSecondaryHome` targeting `.ExternalDesktopActivity`.
- Alias exposes ACTION_MAIN + CATEGORY_SECONDARY_HOME only.
- Alias does not expose CATEGORY_HOME and therefore is not intended to replace the phone's primary home launcher.
- Target activity remains `singleTop`, not `singleTask` or `singleInstance`, so Android can create instances on separate displays when allowed.
- Instrumented test checks package-manager discovery, exported alias, target Activity, compatible launch mode and absence from primary HOME query.

## Why this path
AOSP Android 10+ supports a dedicated home stack on displays with system decorations. A secondary launcher can be declared with CATEGORY_SECONDARY_HOME. The OEM/system still decides whether a display has system decorations and whether this home entry is selected.

## Boundaries
- This is not a window manager and does not grant privileged rights.
- Does not enable private virtual displays to host third-party app tasks.
- Does not force orientation or resize third-party applications.
- Does not guarantee the OEM will resolve the alias on a given monitor.
- Existing ExternalDesktopActivity/Presentation remains fallback.
- No additional player or MediaSession is created.
- No root, Shizuku or paid service introduced.

## Validation required
1. Compile and run instrumented manifest tests in GitHub Actions.
2. Confirm alias is resolved by PackageManager on API 29+ emulator.
3. Run a secondary-display emulator configured with system decorations and test if Android starts the secondary home.
4. Test no external display, display disconnect/reconnect and default-display rejection.
5. Physical matrix: Moto G32, Xiaomi Note 13, Moto G9 Play, Moto G7 Play, older Samsung model to identify, plus Android 16 QPR3 capable device.
6. If OEM does not provide secondary home, preserve current fallback and record capability reason.

## Next code steps
- DEX-PLATFORM-0b: build a capability report and backend selection policy without relying on hidden APIs.
- DEX-PLATFORM-1: app catalog refresh on package add/remove/update, categories, favorites and recent launch state.
- DEX-PLATFORM-2: native horizontal desktop-windowing path and safe fallbacks.
