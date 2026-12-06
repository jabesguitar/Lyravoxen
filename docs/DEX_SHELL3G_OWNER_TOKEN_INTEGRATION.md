# DEX-SHELL-3G + DEX-MULTI-4A — owner-token integration

## Purpose
Validate the DeX Shell 3D taskbar's primary/secondary pointer behavior and focus callbacks on top of the owner-token multi-display lifecycle implementation.

## Base and preserved work
- Base: PR #118 owner-token integration, commit 8123dc2364b1d1f354ba0f833c2394489695c18d.
- PR #92 taskbar Shell 3D code remains the base implementation.
- PR #116 provides the separately validated pointer/focus regression suite (457/457 on its exact code SHA).
- This branch ports the full instrumented taskbar regression suite without changing production code.

## Required gates
- Full Kotlin/resources compile.
- All unit tests.
- Secondary-display instrumentation, including primary click, secondary click/context menu, keyboard activation, focus gain/loss, trailing-lambda compatibility, and context-menu action callback exactly once.
- APK and XML reports; record exact SHA and hashes.
- Physical HDMI/USB-C, mouse/touchpad, keyboard and display reconnect testing remains a separate hardware gate.

## Constraints
Android only; minSdk 23; preserve the PhoneBox and DeX changes; no main branch, no Windows/PC changes, no automatic merge. Draft pending exact-head CI.
