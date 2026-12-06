# PBOX-6I — bounded mTLS stream to non-destructive SAF staging

Base: PBOX-6H client-only mTLS connector and PBOX-5D transfer authorization.

## Implemented
- Added a bounded streaming pump that reads exactly the transfer's authorized expected byte count using a fixed buffer (default 32 KiB, maximum 256 KiB).
- Streams bytes directly into PhoneBoxStagingSession; no whole-file buffering.
- Reports monotonic received/expected byte progress after each chunk.
- Supports cooperative cancellation; cancellation closes only the output stream and retains the app-created partial staging document.
- Early EOF returns Incomplete; I/O failure returns WriteFailed; digest mismatch returns IntegrityRejected; only successful SHA-256 verification promotes through same-provider SAF rename.
- Added PhoneBoxTransferReceiver that requires the mTLS connection fingerprint to match the authorization grant, accepts only TLS 1.2/1.3, creates the SAF staging session only after peer match, and always closes the one-transfer connection.
- The receiver reads exactly the declared byte length and then closes the dedicated connection. It does not block waiting for peer EOF; bytes beyond the declared payload are never written into the staged file.
- Added regression tests for successful stream promotion, progress, early EOF, cancellation, peer mismatch before staging, I/O failure, and declared-length bounds.

## Data-safety rules
- No source/original document is deleted or modified.
- No automatic deletion of incomplete staging documents.
- No rename/promotion before expected byte count and SHA-256 match.
- SAF provider rename is not described as filesystem-atomic; a provider may return RenameUnavailable while retaining the staging document.
- No cleartext fallback or listener.

## Remaining
- Wire-level transfer manifest/control framing and sender implementation.
- Explicit consent UI and user-visible progress/cancel surface.
- Key provisioning/rotation and physical mTLS interoperability on Wi-Fi/Ethernet/USB tether.
- Full CI XML/APK/hash on the final PR head.
