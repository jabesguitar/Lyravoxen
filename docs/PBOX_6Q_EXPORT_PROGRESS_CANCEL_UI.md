# PBOX-6Q — PhoneBox export progress and user cancellation

## Scope
- Show live copied/total byte progress and percentage while copying a managed PhoneBox Lite file to a user-selected SAF tree.
- Add an explicit cooperative Cancel export action that stops preflight hashing or streaming at the next bounded chunk boundary.
- Keep source file untouched; never promote incomplete/cancelled staging documents; preserve existing SHA-256 and size verification.
- Disable Open, Share, Rename, Delete and Refresh while export is active to prevent races with the source file and list state.

## Implementation
- UI progress state is updated from the exporter's bounded progress callback on the Compose scope.
- Cancellation uses an AtomicBoolean signal rather than cancelling the coroutine, allowing the exporter to return its distinct PreflightCancelled/Cancelled outcome and the UI to show the correct status.
- Progress values are clamped to [0,total] before display.

## Tests
- Instrumented test verifies filename, percent, byte counts, progress bar visibility and one cancel callback.
- Instrumented test verifies out-of-range byte counts are clamped.
- Existing exporter unit tests continue to cover preflight cancellation, streaming cancellation, TOCTOU rejection, SHA-256, no promotion on failure and source preservation.

## Validation gates
Full Kotlin/resources compile, unit tests, secondary-display instrumentation, APK and XML audit on exact PR head. Physical SD/USB provider cancellation and unplug QA remain separate hardware checks.

Android only, minSdk 23; stacked on PR #115. No main/Windows changes, no merge.
