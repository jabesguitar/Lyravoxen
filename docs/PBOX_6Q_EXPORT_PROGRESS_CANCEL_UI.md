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


## Compile correction — 2026-12-06
- Initial run `47652663934` failed during Kotlin compilation because inserting the new progress composable displaced the existing `@Composable` annotation from `PhoneBoxInternalFilesPanel`.
- Restored the annotation explicitly in commit `b41a6a468bee0bd7a39303083bfdf5fc242fa358`. No runtime logic or assertions were removed. Fresh exact-head CI is required.


## Progress rendering efficiency — 2026-12-06
- Exporter reports bounded 32 KiB chunk progress; UI now throttles Compose state updates to at most one update per integer percentage point using AtomicInteger. This avoids scheduling thousands of UI coroutines for a 512 MiB file while preserving responsive progress and cancellation.
- Code commit: `d1157781158098386525f26b228e1ab672586fec`. Exact-head CI pending.


## Duplicate annotation correction — 2026-12-06
- Run `47652922454` confirmed the first annotation fix had left two consecutive @Composable annotations on the new helper; Kotlin rejected the duplicate (not repeatable) annotation.
- Removed only the duplicate annotation in code commit `29b19464e7adbda5d92029b9130c90e2ddca52a5`. The helper and PhoneBoxInternalFilesPanel each now have exactly one @Composable annotation. Fresh exact-head CI required.


## Lifecycle cancellation preserved — 2026-12-06
- User cancel remains cooperative through AtomicBoolean, and Activity/composition coroutine cancellation is also preserved by checking the owning export Job's isActive state. Navigating away/cancelling the parent scope therefore does not leave an unbounded SAF copy running.
- Code commit `fc5068f37060f9c3fd32a2e667eee5f344287453`; exact-head CI required.


## Final promotion-boundary cancellation — 2026-12-06
- Exporter now checks the cooperative cancellation signal once more after EOF and immediately before SAF staging promotion. This closes the narrow race where the user cancels after the final read but before rename/publish.
- New unit test `cancellationAfterEndOfStreamStillPreventsSafPromotion` asserts Cancelled outcome, no promoted destination, and original source bytes unchanged.
- Code commits `087b73b90caa8a77539b8691524bbb6f9e2a263a` and `5b0eed33bb07598ee0d6213e270ab052268d37f7`; exact-head CI pending.


## Explicit export phases — 2026-12-06
- Progress panel now distinguishes `Verificando integridade` (SHA-256 preflight, before copy progress starts) from `Copiando` (live byte/percent progress). This avoids presenting a large-file preflight as a stalled 0% copy.
- Added Compose instrumented test for the preflight label and initial byte state; existing progress/cancel/clamp tests updated with the explicit phase parameter.
- Code commits `b54d71cff7b4e1207558cbb1ceb4ddfafaeffc6a` and `fd5ce45d842526f42b18bbaea4399dade2e456ef`; exact-head CI pending.


## Test label alignment — 2026-12-06
- Updated the copy-stage assertion to expect `Copiando: louvor.mp3` after the explicit phase label was introduced; preflight test expects `Verificando integridade`.
- Test commit `3720702604589df39ef712f38c86fa65963cdff1`; exact-head CI pending.


## First progress/cancel UI gate PASS — 2026-12-06 (intermediate code slice)
- Run `47653356798` SUCCESS: 328 unit +116 instrumented =**444/444**, zero failures/errors/skipped.
- `PhoneBoxExportProgressInstrumentedTest` 2/2 PASS (progress/bytes/cancel callback and clamping); `PhoneBoxExternalFileExporterTest` 6/6 PASS.
- APK artifact `15989179027`; app-debug.apk 17,945,987 bytes; SHA-256 `db752bedf3bb077e938a4dc1cfe99d212a80aa246ffa6dc5e119cbaa09cad662`.
- This run predates later lifecycle-cancel, final-promotion-boundary, explicit preflight/copy phase, and third UI test commits. It is an incremental green baseline, not acceptance of current PR head.
