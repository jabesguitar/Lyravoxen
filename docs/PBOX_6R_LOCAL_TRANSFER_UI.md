# PBOX-6R — PhoneBox Lite local transfer UI

## User flow

1. Connect both Android devices to the same trusted private Wi-Fi/Ethernet network.
2. In the pairing panel, exchange the public PBOX1 bundle and compare the SHA-256 fingerprint out-of-band. Confirm the peer on both devices.
3. On the receiving device, select the confirmed peer, review the detected private IPv4 and port (default 45820), then explicitly confirm **Iniciar recebimento seguro**. The listener accepts one connection only and binds to that private IPv4 literal.
4. Copy the receiver endpoint and enter it on the sending device. Select the same confirmed peer, choose a file through Android SAF OpenDocument, review the file/endpoint/fingerprint, and explicitly confirm sending.
5. The receiver writes into the app-private PhoneBox Lite directory, verifies declared size and SHA-256, promotes the file, and returns a receipt. The sender reports Delivered only after a matching positive receipt.

## Security and storage boundaries

- No DNS, public-IP, loopback, cleartext, trust-all, certificate downgrade, automatic pairing or trust-on-first-use.
- Both sides require a confirmed PBOX1 peer and AndroidKeyStore-backed identity; TLS 1.2/1.3, mutual authentication and SHA-256 certificate pinning remain mandatory.
- Every send and receive listener requires a separate user confirmation. Listener is one-shot and has a 60-second accept timeout.
- Sender reads the user-selected SAF stream into a bounded app-private cache copy, hashes it, sends the copy and deletes that temporary copy. The original SAF document is never moved, renamed or deleted.
- Receiver writes to the app-private `filesDir/phonebox` directory using a staging file, checks byte count/hash, and only then promotes the final managed file. The existing browser lists only promoted final files.
- PhoneBox Lite import cap is 512 MiB and the receiver additionally preserves its configured free-space reserve. Sender preparation is bounded by available cache space with a 64 MiB reserve.
- No broad storage permission, root, Shizuku, paid API or cloud service is required. SD/USB destinations remain a separate user-selected SAF export workflow.

## UI acceptance tests

- With no confirmed peer, Send and Receive actions remain disabled.
- Opening the receive confirmation dialog does not start a listener; only accepting the dialog starts it.
- Pairing UI independently requires explicit fingerprint confirmation before persistence and explicit confirmation before removal.
- Data-path E2E covers paired peer store → paired TLS factory → SAF source staging → sender → real AndroidKeyStore mTLS receiver → internal staging/hash promotion → positive receipt → browser visibility.
- Negative receipt, source preservation, cancellation, integrity mismatch and internal quota rejection remain covered by lower-level tests.

## Remaining acceptance

- Exact-head Android CI must pass main/unit/instrumented tests and produce an auditable APK/XML/hash.
- Emulator CI does not replace physical Wi-Fi/Ethernet, OEM AndroidKeyStore, permission-provider, Moto G7/G9 Play, Xiaomi Note 13 or USB/SD device QA.
- No merge to `main`; this branch remains Android-only and stacked on the PhoneBox mTLS/integration work.
