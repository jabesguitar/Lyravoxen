# PBOX-6B — authenticated encrypted frame codec

- Adds transport-independent AES-256-GCM frame codec using a 256-bit pairing token and HKDF-SHA256 key derivation.
- Frames authenticate protocol version, session ID and strictly increasing sequence number as associated data.
- Random 96-bit GCM nonce per frame; replay/out-of-order frames are rejected by sequence.
- Default payload 64 KiB; hard cap 1 MiB. Codec zeroes derived key bytes on close.
- Tests cover roundtrip, ciphertext distinction, tamper, wrong session, replay, size limits and close.
- No network listener/socket is opened. PBOX-6C must add explicit opt-in, bounded local transport, authenticated peer confirmation and device-to-device tests before any file bytes are exposed.
