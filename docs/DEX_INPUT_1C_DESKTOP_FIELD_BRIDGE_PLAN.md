# DEX-INPUT-1C — DesktopWorkspace field bridge and interaction coverage

Status: proposal branch, based on PR42 verified HEAD 48982e936dd56081c5770a8f14ec331dd5204611. No interaction behavior is changed in this documentation-only step.

## Existing validated base
- DEX-INPUT-1A provides phone navigation and a Lyravoxen-scoped IME path.
- DEX-INPUT-1B provides a phone pointer model bounded to DesktopWorkspace; it does not inject input into third-party apps.
- DEX-APP-1D provides explicit user-triggered fallback from external display to phone display when Android denies/does not support external launch.
- DEX-WINDOWS-2A reports Android-owned multi-window/PiP state; it does not manufacture freeform window support.

## Remaining field coverage
- Map semantic field identifiers to app-owned destinations only: lyric title, artist, author, URL, lyric body, next-song query, request form fields, Bible reference/search and library search.
- Use a typed command allow-list; never accept arbitrary package/component names, shell commands, raw intents or unrestricted text broadcast.
- Each field must expose an explicit focus action and stable testTag; reject text when destination is not focused or screen is not active.
- Apply bounded input lengths per field and preserve manually entered metadata exactly; do not derive title/artist/author from YouTube metadata.
- Provide phone-side keyboard open/close, Enter/Next/Done behavior and cancellation; handle IME composition safely rather than committing partial composing text.
- Add pointer hit-testing only for Lyravoxen workspace surfaces, with visible focus/pressed state, touch, drag, scroll and context action where meaningful.
- Preserve physical keyboard/mouse/trackpad detection and modes AUTO/PHYSICAL/PHONE/MIXED. AUTO chooses physical input when present; PHONE is explicit; MIXED permits either without duplicating actions.

## Required test matrix
- Unit tests for typed field map, max lengths, mode resolution, focus routing, IME composition and unknown command rejection.
- Compose instrumentation: focus each permitted field; input Unicode/diacritics; submit; assert exact persisted values; cancel mid-composition; screen switch; field removed; background/foreground lifecycle; physical input added/removed.
- Negative tests: unknown field, text over limit, command to non-active workspace, duplicated action, focus lost, stale UI session, third-party package target. Assertions must fail closed.
- Re-run full Android gate, inspect every XML, APK manifest/size/ABI and SHA-256. No test deletions or weakened assertions.

## UX acceptance
The phone remains usable as a companion controller while the monitor shows DesktopWorkspace. Text entry is predictable and accessible; no tiny fonts, unnecessary scrolling or clutter. Visual changes must preserve the approved desktop direction and are subject to user review; this plan is not approval of a new visual treatment.

## Non-goals and boundaries
- No arbitrary input injection into YouTube/Chrome/WhatsApp or other third-party apps.
- No accessibility service or ADB/root/Shizuku dependency.
- No network service required for input within one phone-hosted session. If a second phone is later used, that is a separate authenticated-control protocol and must not reuse a file-transfer permission.
