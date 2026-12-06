# PBOX-6Q — Copy managed PhoneBox files to selected SD/USB/SAF destination

## Purpose
Allow the user to copy a file already received into PhoneBox Lite's private storage to a user-selected SAF tree, such as an SD card or USB storage provider.

## Behavior
- Export is copy-only. The internal PhoneBox source is never deleted or renamed.
- Source resolution is restricted to final, direct-child files in the canonical PhoneBox private directory; traversal and symlink aliases are rejected by the catalog.
- Destination must be the persisted user-selected SAF tree with write permission.
- Data is streamed in 32 KiB chunks; no whole-file memory buffering.
- Source SHA-256 and byte count are computed before writing; the SAF staging writer independently verifies byte count and SHA-256 while copying.
- Destination is created under a unique temporary \`.partial\` name and promoted with the SAF provider's rename operation only after verification.
- If provider rename is unavailable, verification fails, writing fails, or the coroutine is cancelled, the internal source remains intact. A partial staging document may remain under its temporary name; it is never reported as a completed export.
- Lite export limit is 512 MiB. MIME is inferred from extension; unknown types use application/octet-stream.
- The service is cancellable and reports copy progress to callers. The UI shows an Exportando state and directs users to select an SD/USB SAF destination first.

## Tests
- Successful streaming copy verifies exact bytes, SHA-256 promotion and source preservation.
- Cancellation leaves a partial staging document and preserves source.
- Traversal and oversize files are rejected before SAF document creation.
- Unavailable destination does not mutate source.

## Validation
PR #114 is draft and stacked on PR #111. Exact-head CI, XML and APK are pending. Physical SD/USB provider tests remain separate.


## Implementation checkpoint — 2026-12-06
- Service and tests are committed. The latest code commit `deb559aea9d8ca748f8fa07b32e0c2d80b0d12de` includes copy-only streaming export, cooperative cancellation, 512 MiB cap, SHA-256/byte-count verification and SAF staging/promotion.
- UI adds Exportar SD/USB and disables refresh/open/share/rename/delete while a copy is active, preventing source mutation races.
- Unit tests cover success/preservation, cancellation, traversal/size rejection, and unavailable SAF destination. Exact-head CI still pending.


## Source mutation / TOCTOU regression — 2026-12-06
- Test-only commit `1ab4a1d1fbfcb05face272619a4ca36a7751063a` adds a regression that mutates the managed source during the streaming copy after the preflight SHA-256 pass.
- Expected behavior: the staging integrity verifier returns IntegrityRejected and the SAF temporary document is never promoted; the internal file remains present.
- Previous exact-head CI #47613358096 validated SHA `622ff7c496b32f46c0db8ac1a37be073cbbbf89b` with 554/554 and APK. It does NOT validate this new test commit. Await exact-head CI for `1ab4a1d1fbfcb05face272619a4ca36a7751063a` before acceptance.


## TOCTOU regression CI result — 2026-12-06
- Code SHA `1ab4a1d1fbfcb05face272619a4ca36a7751063a`, run `47616585759`: SUCCESS.
- XML audit: 441 unit +114 instrumented =555/555, zero failures/errors/skipped. The new sourceMutationDuringStreamingIsRejectedBeforeSafPromotion test passed.
- APK artifact `15973663601`; 17,929,611 bytes; SHA-256 `a5ddccfc7e15ef159b4d7999726b10b82a36ec40d1c7cec90e5bb2fbab520e6c`.
- Current PR head is docs-only descendant `cca19708343c0b2d532d68bda81aceb35b8239c3`; exact-head run `47616662973` is still in progress. Keep it open until final status.


## Cooperative cancellation during preflight hash — 2026-12-06
- Export now checks cancellation before hashing, between every 32 KiB SHA-256 read, and again before creating the SAF staging document.
- Cancellation during this phase returns PreflightCancelled. No .partial document is created, no output stream is opened, and the internal source remains unchanged.
- Cancellation after staging begins retains the existing Cancelled outcome and leaves the hidden partial for safe recovery; no source deletion occurs.
- Tests cover both phases: cancellation during preflight creates no SAF document; cancellation during streaming leaves a partial and preserves the source. The existing source-mutation TOCTOU regression remains in place.
- This avoids forcing users to wait for a full 512 MiB preflight hash after they cancel an export.
