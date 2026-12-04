# Lyravoxen Android — Desktop Visual Design Specification
Updated: 2026-12-04
Branch: feature/android-foundation

## Product direction (user requirement)
Build a beautiful, modern, elegant, sophisticated, calm, minimal, first-class desktop workspace inside the Android APK. It must feel like a real computer desktop, not like a remote control for the Windows edition and not like an artificial dashboard full of cards, buttons, neon, or decorative effects. It must be easy to learn and comfortable for long work sessions. The user explicitly asks that research, decisions, implementation, tests, and progress remain documented in this repository, and that every conversation handoff include a complete continuation command.

## Visual principles
1. Quiet confidence: generous negative space, disciplined alignment, restrained depth, subtle surfaces, no excessive borders or glowing effects.
2. Clear hierarchy: desktop canvas first; app icons and names concise; dock/taskbar compact; system status secondary; Start/app library searchable but not permanently occupying the workspace.
3. Familiar computer interaction: desktop shortcuts, single clear launcher, taskbar/dock, app switching, keyboard focus, pointer hover/focus states, context actions only where functional.
4. Consistency: one icon family and optical sizing; consistent spacing/radii/type scale; predictable selected/hover/pressed/disabled states.
5. Accessibility: readable text at common monitor distances, sufficient contrast, scalable density, keyboard navigation, TalkBack semantics, touch targets where touch is used.
6. Restraint: avoid emoji and arbitrary Unicode glyphs as final product icons; use coherent vector assets or Material Symbols/Icons already available and license-reviewed. Avoid gratuitous animation.
7. Performance: one APK with automatic LITE/BALANCED/PREMIUM behavior; no large wallpaper/video/blur dependency; lazy icon decoding, bounded caches, reduced motion/effects on low-RAM devices.

## Proposed visual language (assistant proposal; not yet user-approved as immutable)
- Deep graphite / midnight blue foundation with soft neutral surfaces; one controlled cool accent (cyan/blue) used for active state and primary action only.
- Wallpaper: understated abstract gradient or softly textured composition, low contrast behind shortcuts; no fake glass blur that burdens low-end hardware.
- Typography: native Android sans-serif with clear title/body/label hierarchy; avoid tiny all-caps labels as primary navigation.
- Desktop canvas: uncluttered, optional small set of pinned Lyravoxen shortcuts, user can add/remove/reorder later.
- Dock: centered or edge-aligned according to aspect ratio, compact app shortcuts, active indicator, launcher button, currently playing indicator; no duplicate navigation rails plus duplicate bottom buttons.
- Start/app drawer: searchable, categorized or alphabetically organized installed apps; app icons and labels, no excessive cards.
- Workspace content: Lyravoxen modules open in focused, adaptive work areas; preserve the existing single audio engine/session.
- Status area: discreet clock/date, display/connection status, audio state and system controls only when available.

## Desktop structure and interaction
- Desktop home: wallpaper/canvas, few shortcuts, context menu, optional workspace switcher.
- Dock/taskbar: Start, pinned Lyravoxen modules, running/active marker, audio mini-control, clock/status.
- Start: keyboard-first search, installed-app list, Lyravoxen module shortcuts, recently used only if backed by real state.
- App drawer: responsive grid based on available dp width; lazy loading and real package/activity revalidation at launch.
- Windows: only actual supported Android activities/windows or Lyravoxen-owned module windows. Never fake windows for third-party apps or imply OEM capabilities not available.
- Input: mouse hover/click, keyboard navigation and shortcuts, focus restoration, touch fallback.
- Responsive: derive layout from current window/display size and density, not a cached Display object; support 4:3, 16:9, ultrawide and compact fallback.

## Engineering standards
- Preserve minSdk 23 and one APK. Do not add mandatory paid APIs, root, Shizuku, QUERY_ALL_PACKAGES, hidden APIs, or privileged assumptions.
- Do not add Material 3 Adaptive or other dependencies without checking current Gradle catalog, minSdk/API behavior, transitive size, license, maintenance, and tests. Prefer existing Compose primitives until a dependency has a clear measurable benefit.
- Use Android window size classes/adaptive principles where compatible with minSdk 23. Avoid orientation locks, hard-coded monitor pixel dimensions, stretched content and assumptions that Display is constant.
- Use dp/sp, query current display/window configuration, handle configuration and hotplug changes, mouse/keyboard and focus.
- Desktop session must not own a second audio player. Keep one LocalAudioService/MediaSession/ExoPlayer.
- Separate content state and audio state using domain patches/reducers so stale external-activity snapshots cannot overwrite current audio state.
- Keep LITE/BALANCED/PREMIUM in the same APK; LITE limits visual effects, icon decoding/cache and background work, not core usability.
- Preserve the API 23 Presentation fallback; modern desktop windowing is used only when the OS/OEM provides it.

## Acceptance checklist
- [ ] First screen reads as a polished computer desktop, not a control panel.
- [ ] No duplicated navigation surfaces competing for attention.
- [ ] Final icons are coherent vector assets, not placeholder glyphs/emoji.
- [ ] Start search filters actual installed apps and Lyravoxen modules.
- [ ] Dock shortcuts work and active state is truthful.
- [ ] Clock/date and connection state are real, not hardcoded.
- [ ] Desktop shortcuts are actionable; no fake functionality.
- [ ] App drawer handles empty/loading/error/search states.
- [ ] Layout responds to compact, medium, expanded, 4:3, 16:9 and ultrawide windows.
- [ ] Mouse, keyboard, focus and TalkBack semantics are tested.
- [ ] LITE devices remain smooth and readable.
- [ ] Audio continues through navigation/app launch and remains a single session.
- [ ] CI compiles, unit tests and instrumented tests pass; APK artifact and SHA-256 are recorded.
- [ ] Physical tests are separately recorded by model, Android version, cable/connection mode, monitor resolution and observed limitations.
- [ ] Appetize preview is reviewed, but is not treated as physical USB-C/HDMI or OEM desktop validation.

## Research and implementation references
- Android Developers, connected displays and desktop windowing (2026-03-03): https://developer.android.com/blog/posts/android-devices-extend-seamlessly-to-connected-displays
- Android adaptive do's and don'ts: https://developer.android.com/develop/adaptive-apps/guides/adaptive-dos-and-donts
- Android support different display sizes: https://developer.android.com/develop/adaptive-apps/guides/support-different-display-sizes
- Android keyboard/mouse Compose codelab: https://developer.android.com/codelabs/large-screens/add-keyboard-and-mouse-support-with-compose
- AOSP desktop windowing overview: https://source.android.com/docs/core/display/desktop-windowing
- Taskbar open-source project (UX reference only; do not add as dependency without review): https://github.com/farmerbb/Taskbar

## Platform truth / compatibility
Android 16 QPR3 connected-display desktop sessions are available only on supported Pixel/Samsung hardware, not universally. Android 17 per-display desktop windowing and OEM eligibility are not a baseline for minSdk 23. On unsupported devices, keep the Lyravoxen-owned Presentation-based workspace where external presentation is possible; if video output itself is not supported by the hardware, do not promise HDMI/USB-C desktop mode. Investigate wireless display paths separately and clearly disclose OEM/network requirements.

## Current implementation status
- Initial shell and launcher/dock/start menu were introduced in commit 26c0b195c8380cade18f9d574446b8290eb2039b.
- That commit's CI #326 failed at compile due to missing Compose Box import (three unresolved Box references). No APK was generated and tests did not run.
- Fix commit: 3969fa177d84337400d5bd28f8c227c3b41c0fd1 adds the missing import. CI  #327 run 47268265723 is in progress; Kotlin/Compose compile active at the time of this document; not yet validated.
- The shell is a foundation, not the final design. Unicode glyph placeholders, duplicated rail/dock navigation, hardcoded status and static cards require refinement before visual acceptance.
- User's Appetize feedback remains binding: prior Android UI looked like a basic Windows remote-control panel; the real desktop design was missing and must be visibly elevated.

## Next engineering sequence
1. Close CI #327; if green, download APK, verify size/hash and inspect test counts; if red, diagnose logs and fix without deleting tests.
2. Refactor shell visual hierarchy: remove duplicate nav, replace placeholder glyphs with coherent vector icons, add a restrained wallpaper/canvas and desktop shortcuts.
3. Make Start search functional across apps and modules; make dock state real; add actual clock and display/connection state.
4. Add persistence for pinned shortcuts only after a state/data migration and test plan.
5. Implement workspace/module windows only for Lyravoxen-owned modules and actual Android-supported app windows.
6. Fix stale snapshot risk with domain-specific content/audio patches and unit tests.
7. Validate on emulator and physical device separately; no physical pass until tested on real hardware.


## Additional research decision — icons and adaptive Compose (04/12/2026)
- Android Developers now recommends Material Symbols Vector Drawable XML assets instead of adding the full legacy Material Icons library. The extended icon dependency is large and can increase APK size/build time; do not add it wholesale to this low-end-device APK. Select only the required Material Symbols SVG/XML assets, keep one visual style/weight, and preserve attribution/license notes (Apache 2.0).
- Material 3 Adaptive is the official route for canonical adaptive panes and window-size classes. Evaluate it only after inspecting compatible versions/minSdk and actual benefit; do not blindly add dependencies while the shell/CI baseline is unstable. Existing Compose primitives can cover the initial desktop shell.
- References: https://developer.android.com/develop/ui/compose/resources ; https://developer.android.com/jetpack/androidx/releases/compose-material3 ; https://developers.google.com/fonts/docs/material_symbols ; https://github.com/google/material-design-icons
- This supports the user's preference for premium, consistent icons without importing a large icon pack or making the APK heavy.
