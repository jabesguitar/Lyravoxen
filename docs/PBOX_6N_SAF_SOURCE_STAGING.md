# PBOX-6N — bounded SAF source staging into app-private cache

Base: PBOX-6M sender/receipt.

## Behavior

- Consumes an already user-selected SAF InputStream and copies it to a uniquely named temporary file inside the app-private cache directory.
- Enforces a caller-supplied maximum byte count while streaming; does not trust Content-Length, InputStream.available(), or provider metadata.
- Computes SHA-256 and exact byte count during the copy.
- Validates display name and MIME metadata before creating a cache artifact.
- Flushes and syncs the private temporary file, then renames only that app-private .part file to a prepared cache file.
- Returns a closeable PhoneBoxPreparedSource with file, display name, MIME, exact byte count and SHA-256.
- The prepared file is deleted when the caller closes the prepared source.
- Any error, cancellation, over-limit stream, or read failure closes the source and removes partial/final cache artifacts.

## Safety boundaries

- The original SAF document is never renamed, moved, deleted, truncated or written.
- No broad storage permission, recursive scan, root or Shizuku.
- The stager does not connect to the network; sender preflight and mTLS remain separate.
- Caller must close PhoneBoxPreparedSource after sending or abandoning the transfer.
- UI picker, metadata query and progress/consent UX remain follow-up integration work.

## Acceptance

- Unit tests verify exact bytes/SHA, max-size rejection, unsafe metadata rejection, cancellation/read-failure cleanup and zero-byte source handling.
- Full Android CI and APK/XML audit required on exact PR head.
