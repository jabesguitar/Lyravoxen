# DEX-SHELL-3G — primary versus secondary pointer validation

## Scope
- Verify that primary mouse press/release invokes only the workspace action.
- Verify that secondary mouse press/release invokes only the context-menu callback.
- Preserve the existing keyboard Enter, focus gain/loss, semantics and callback source-compatibility tests.

## Current code
- Branch: feature/android-dex-shell3g-primary-pointer-regression.
- Code commit: e70291dd37b828692eb0019648f763b6faadd35e.
- The primary pointer test source formatting was corrected: literal escaped newline sequences were replaced with real Kotlin line breaks. No assertions were removed or relaxed.

## Acceptance
- Compile Android and AndroidTest Kotlin sources.
- Run the full unit and secondary-display instrumentation suite.
- Verify primary pointer: workspace callback exactly once; context callback zero.
- Verify secondary pointer: context callback exactly once; workspace callback zero.
- Generate APK and preserve test reports for the exact code SHA.
- Physical mouse/touchpad acceptance remains separate from emulator instrumentation.

PR remains draft; do not merge automatically. Do not modify main or Windows/PC.
