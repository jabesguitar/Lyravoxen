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
