# PBOX-6A — secure local-share pairing foundation

- Generates 256-bit random bearer token, returned once and held only as SHA-256 digest in process memory.
- Pairing lifetime is bounded (30 seconds to 10 minutes; default 5 minutes); revoke clears token digest and nonce history.
- Nonces are required, syntax/length checked and replay-protected in a bounded 256-entry window.
- Share policy allows only verified APP_MANAGED_COPY entries, bounded size, unexpired SHA-256 metadata and a safe media/document MIME allowlist.
- USER_ORIGINAL and PROVIDER_REFERENCE are denied by default.
- This is pairing/authorization groundwork only. No LAN listener or file bytes are exposed in this lot. Before transfer is enabled, add TLS with certificate pinning or an equivalent authenticated encrypted channel, explicit user approval, request size/rate limits, and physical two-device tests. Never send bearer tokens over unauthenticated plain HTTP.


CI retry note: this branch also carries the PBOX-5A PhoneBoxLocationMonitor import correction; do not count the earlier failed run until this head SHA passes compilation, instrumentation and APK packaging.
