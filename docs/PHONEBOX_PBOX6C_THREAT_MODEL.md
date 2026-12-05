# PBOX-6C — threat model and acceptance gate

## Assets
Pairing secret, ephemeral transport keys, peer identity, app-managed media bytes, catalog integrity, user originals and provider-backed content.

## Trust boundaries
- User-approved local share action -> ephemeral session.
- Local network -> untrusted transport.
- TLS peer identity/session proof -> authenticated remote endpoint.
- AES-GCM frame codec -> authenticated ordered payload envelope.
- PhoneBox catalog and app-private staging -> local persistence boundary.

## Attacker capabilities
A nearby LAN peer can scan reachable ports, connect before the intended peer, replay or alter frames, lie about names/MIME/size, stall a connection, reconnect after revocation, or race network changes. A malicious provider may disconnect, truncate reads/writes or revoke grants. A device may lose power or process at any transfer point.

## Required controls
- No listener by default; start only after a user action and clear explanation.
- Bind to a selected local interface and validate the socket's local address. Reject wildcard/public interfaces. SSID is not authentication.
- Authenticate both endpoints using reviewed mutual TLS with ephemeral per-session certificate/key material or equivalent; bind peer fingerprint and session ID into the authorization proof.
- Explicit fingerprint confirmation at sender and receiver before any file payload. Reject unknown or changed peers.
- One peer, one transfer, bounded queues, backpressure, socket timeouts, transfer cap and frame cap.
- Reuse AES-GCM sequence checks. Use independent directional keys/nonces or separate sender/receiver codec instances; never share one sequence space in both directions.
- Close/revoke tears down listener/socket, cancels IO, closes codecs and zeroes mutable key material.
- Source policy only allows validated app-managed copies. Originals, provider references and pinned/expired/non-hash-verified entries are rejected.
- Stream into private `.part` staging; incremental SHA-256; verify declared/actual byte count; fsync; atomic finalize; catalog transaction only after final readback.
- Never delete source or destination prior copies on failure. Recovery quarantines orphan `.part` artifacts only after verifying no active operation; never clean external provider files.
- Never use names as filesystem paths. Generate opaque IDs and sanitize display names only for presentation.
- Negative tests: wrong peer, stale token, replay, tamper, malformed TLS handshake, wrong session/direction, invalid sequence, oversized payload/file, invalid MIME, early EOF, slow client, network loss, storage full, revoke during transfer and process death.

## Gate
PBOX-6C is not complete on emulator-only tests. Complete gate requires all CI unit/instrumentation tests, APK+SHA-256, no skipped tests, plus physical two-device transfer on local Wi-Fi and documented failure/revoke behavior. Do not credit DeX points until the denominator/weights are approved and required evidence is complete.
