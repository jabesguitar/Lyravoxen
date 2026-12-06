# PBOX-6M — bounded sender and receipt-gated transfer completion

Base: PBOX-6L opt-in one-shot mTLS server (feature/android-phonebox-pbox6l-server-e2e).

## Implemented

- Added a bounded PBRX version-1 receipt frame with strict UTF-8, fixed field limits, transfer-ID binding, status validation and bounded rejection reason.
- Added PhoneBoxPeerConnector so the sender can use the production mTLS connector while unit tests inject a deterministic authenticated peer.
- Added PhoneBoxTransferSender: explicit consent, private IPv4 endpoint policy, TLS 1.2/1.3 only, peer fingerprint re-check, local file existence/size/SHA-256 preflight before opening the network connection, bounded streaming and progress callback.
- Sender reports Delivered only after it receives a valid positive receipt for the exact transfer ID. A socket write alone is never considered successful delivery.
- Receiver now writes a positive receipt only after SHA-256 verification and SAF promotion; authorization, integrity, incomplete, cancellation, write and promotion failures return a bounded negative receipt when a manifest transfer ID was safely decoded.
- Connection close remains guaranteed on sender and receiver paths. Source files are caller-owned and never deleted or modified.

## Protocol sequence

1. Client obtains a user-confirmed endpoint and server fingerprint.
2. Client validates local file size and SHA-256 against the manifest before opening the network connection.
3. mTLS connector authenticates TLS 1.2/1.3 and pins the server certificate.
4. Client sends the existing versioned manifest followed by exactly the declared payload bytes.
5. Receiver checks consent, client-certificate evidence, pinned fingerprint, SAF tree and bounded metadata; it streams to non-destructive staging and promotes only after the expected SHA-256 matches.
6. Receiver sends a PBRX receipt bound to the manifest transfer ID; sender returns Delivered only for an accepted matching receipt.

## Safety and limits

- No cleartext fallback, trust-all manager, TLS downgrade, wildcard listener or automatic listener startup.
- No source deletion, move, rename or mutation by sender.
- Manifest and receipt are bounded; payload length and SHA-256 are checked on both sides.
- An invalid manifest that cannot safely yield a transfer ID does not receive a correlated receipt; the client reports a failed/timeout session rather than assuming success.
- Sender accepts an app-private staged File; SAF InputStream to private staging and UI wiring are separate follow-up work.
- This does not yet provide peer discovery, QR pairing, sender/receiver consent UX, foreground listener status or physical Wi-Fi/Ethernet interoperability.

## Acceptance

- Full Android compile, unit tests, secondary-display instrumentation, APK and XML audit on the exact PR head.
- Verify all receipt/sender/receiver unit tests, zero failures/errors/skips and APK SHA-256.
- Follow with an AndroidKeyStore mTLS end-to-end sender→receiver test after PBOX-6L handshake is green.
