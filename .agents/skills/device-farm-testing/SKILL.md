---
name: device-farm-testing
description: Plan and execute automated compatibility tests across real mobile devices, Windows PCs, browsers, and hardware matrices. Use when selecting device farms, Appium, Maestro, Playwright, FlaUI, or cross-device test coverage.
---

# Device Farm Testing

## Required context
Read `AGENTS.md`, the active product architecture, release workflow, device-testing roadmap, and current CI state.

## Select the right target
- WPF `net8.0-windows`: evaluate FlaUI for desktop UI automation.
- Web pages and mobile remote-control pages: use the existing Playwright setup.
- Native Android/iOS: Appium or Maestro only when an installable native package and supported branch exist.
- Detox is only for React Native; do not introduce it into WPF.
- Device farms (AWS Device Farm, BrowserStack, Sauce Labs, Kobiton, TestMu AI) are optional commercial services. Do not create accounts, incur charges, or upload user data without explicit approval.

## Workflow
1. Define target OS/device/build and exact test objective.
2. Prefer local CI and existing Playwright coverage first.
3. For Windows desktop, start with non-destructive smoke tests: process launch, window presence, core navigation visibility, clean exit, crash detection.
4. For mobile, verify package format, signing, installability, supported OS and test framework before adding jobs.
5. Use real-device farm proof of concept only after user approval for provider/cost/data handling.
6. Capture screenshots, logs, device model, OS version, resolution/DPI, CPU/RAM, app build SHA, and test result.
7. Separate emulator/simulator results from physical-device results.
8. Test audio latency and playback physically; remote UI farms alone cannot prove acoustic timing.
9. Keep tests opt-in or separate from release packaging until stable; do not slow or destabilize the release job.
10. Record coverage gaps and exact reproducibility steps.

## Acceptance
- Actual installable build tested on declared devices.
- Evidence includes device/OS/build identity and logs.
- No secret or private media upload without approval.
- Costs are disclosed and approved before use.

## Prohibited
- Claiming universal compatibility from a small device sample.
- Treating mobile web viewport testing as native Android testing.
- Enabling paid services or uploading private content without approval.
