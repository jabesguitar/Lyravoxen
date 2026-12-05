# PBOX-6C — Local authenticated transport design

Status: design branch based on PR44 HEAD b31996f9c196298f4bbb154b9c3d5cd8cd00c605. This document does not enable sockets or file transfer.

## Security boundary
- Off by default: no listener, discovery broadcast, background server or foreground service until the user explicitly starts a one-time share session.
- Bind only to a validated local Wi-Fi/LAN interface; never bind to 0.0.0.0 or a public interface. Re-check the network/interface before accept and each transfer. SSID is not authentication.
- Use TLS 1.3 with ephemeral session credentials and mutual proof of the existing 256-bit pairing secret. Keep AES-GCM as a second application-layer authenticated envelope; the frame codec alone is not peer authentication.
- Display peer identity/fingerprint on both devices and require explicit confirmation on both sides before bytes are sent. A bearer code alone is insufficient.
- One peer and one transfer per session; explicit revoke/close; short hard timeout and idle timeout.
- Enforce 64 KiB default frames, 1 MiB hard frame maximum, 100 MiB initial total transfer cap, strict MIME allow-list, verified SHA-256, streaming IO, backpressure and connection/read/write timeouts.
- Only APP_MANAGED_COPY entries qualify initially. Never transmit USER_ORIGINAL or PROVIDER_REFERENCE. Never delete or mutate source files. No transport-triggered expiry cleanup.
- Receiver writes to temporary app-private staging, verifies size/hash, fsyncs, atomically promotes into PhoneBox-managed storage and commits catalog metadata. Fail/cancel/process death must not expose partial files as successful entries.
- Reject redirects, malformed headers, oversized declarations, duplicate IDs, path traversal, unsafe names, unsupported MIME, stale authorization, replay, wrong session/sequence and truncated frames.
- Manifest currently declares usesCleartextTraffic=true. PBOX-6C must not inherit cleartext. Removing the global setting requires a separate audit of all remote-control endpoints and HTTPS/migration tests.

## Implementation sequence
1. PBOX-6C-A: pure local transport contract, address/interface policy, bounded frame reader/writer and timeout policy; unit tests only, no socket.
2. PBOX-6C-B: opt-in lifecycle-bound TLS listener on validated local interface, fingerprint confirmation, single-client/session revoke; instrument no listener before consent and after close/stop.
3. PBOX-6C-C: streaming for verified managed copies only; stage/verify/atomic promote; no source deletion; cancellation/process-death recovery.
4. PBOX-6C-D: two-device tests on same trusted Wi-Fi, hostile-peer/network-change/timeout/revoke/replay/tamper/size/storage-full/disconnect tests. No release claim before physical device-to-device validation.

## Threats
LAN peer spoofing, unauthorized peers, wrong token, session fixation, replay, tamper, concurrent close, network change, IPv4/IPv6 confusion, guest Wi-Fi isolation, oversized frames, slowloris, clock rollback, storage exhaustion, malicious MIME/name, provider revocation and failed atomic promotion.

## Non-goals
No automatic discovery of files/phones, cloud upload, broad storage permission, public Internet relay, universal SMB server, Linux coupling, root/Shizuku, paid service or always-on daemon. PhoneBox Lite remains internal-storage-first; Expanded and LAN remain optional.
