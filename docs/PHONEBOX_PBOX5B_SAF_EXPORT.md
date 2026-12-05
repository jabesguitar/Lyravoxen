# PBOX-5B — verified export to a user-authorized SAF location

- Adds a streaming export from a verified OfflineRequestCopy into the selected SAF tree.
- Source must be a real file under the app-private offline-requests directory; source bytes are never moved or deleted.
- Requires current persisted read/write grant and successful provider probe.
- Creates destination with DocumentsContract, streams through PhoneBoxStreamTransfer.copyAndVerify, enforces size limit and SHA-256, then commits a catalog entry.
- If transfer or catalog commit fails, the newly created destination is deleted best-effort; source remains untouched.
- Duplicate exports are idempotent only when catalog SHA/size match; differing prior copies block overwrite.
- No automatic expiry deletion on external providers. TTL is metadata only until an explicit user-managed cleanup policy is designed.
- Emulator tests cover fail-closed no-SAF and source-path safety. Real SD/USB provider transfer remains physical-hardware validation.
