# PBOX-6J — versioned transfer manifest and authorized receive flow

Base: PBOX-6I bounded mTLS stream-to-SAF receiver.

## Implemented
- Added a compact binary PBOX manifest frame with version 1 and file-transfer message type.
- Fixed header contains bounded UTF-8 field lengths, expected payload bytes and raw SHA-256 digest; variable fields are read only after length validation.
- Decoder rejects wrong magic, unsupported version/type, invalid field lengths, truncated header/body metadata, malformed UTF-8, unsafe filename/transfer ID/MIME, negative size and payloads above local max.
- Payload begins immediately after the manifest and is streamed separately by the fixed-buffer pump; manifest decode leaves payload unread.
- Added PhoneBoxTransferReceiver.receiveFromPeer: decode bounded manifest, construct local SAF request, derive peer evidence from the established mTLS connection, require explicit transfer consent and pinned peer identity, then stream into SAF staging.
- Failed consent/pin/manifest checks create no staging document. Connection is always closed after one transfer attempt.
- Added codec tests and end-to-end manifest → authorization → bounded stream → SHA-256 → SAF promotion tests.

## Protocol limits
- This defines the Android receiver-side version 1 frame; a sender/desktop companion must implement the exact same byte layout before interoperability.
- No server listener or discovery service is added. Current Android connector initiates a client connection to a peer server.
- No transfer UI/QR pairing/certificate enrollment or key rotation UX yet.
- Physical Wi-Fi/Ethernet/USB tether mTLS interoperability remains manual and is not claimed by emulator CI.
- No cleartext fallback, no source deletion, no automatic staging cleanup, no Manifest change.

## Acceptance
- Full compile/unit/secondary-display instrumentation/APK/XML/hash on final head.
- Confirm minSdk 23 and targetSdk 35.
- Test interoperability with an independently implemented sender using a known test vector before enabling production transfers.



## CI evidence — 2026-12-06
- Code head SHA fac86eaa1a49799f0b430a81597ad612f9cc1571; run 47602600876 (workflow run 741): SUCCESS.
- Audited XMLs: 296 unit tests across 52 suites +106 instrumented = **402/402**, zero failures/errors/skipped. The two added negative-path cases (unsupported message type and negative maxBytes) are included in this head.
- APK artifact 15967194762; internal app-debug.apk 17,846,863 bytes; SHA-256 9fc8eaa198f36d49781a0fd62e82cbd4b05ba66cf1ad3888303d0c87f3c0c754.
- This is CI/emulator validation of the receiver-side framing. Independent sender interoperability and physical network transfer remain pending; PR stays draft and unmerged.
