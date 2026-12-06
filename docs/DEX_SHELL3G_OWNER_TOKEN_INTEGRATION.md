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


## Exact integration gate PASS — 2026-12-06
- Run `47652449363` SUCCESS; 246 unit +110 instrumented = **356/356**, zero failures/errors/skipped.
- Taskbar regression suite: 8/8 PASS, including primary pointer click, secondary pointer click without workspace activation, context-menu callback exactly once, keyboard activation, focus gain/loss and trailing-lambda source compatibility.
- APK artifact `15989705219`; app-debug.apk 17,830,480 bytes; SHA-256 `56b2a6a6c8d71b3532a4722df5da7f8b4ad3e7ca59f4a47f67f6d930131ba181`.
- Physical HDMI/USB-C reconnect and OEM display-ID reuse remain separate QA gates.
