# PBOX-6L diagnostic — empty accepted-issuer hint experiment

The current trace shows that the server advertises its pinned self-signed client leaf certificate as the accepted issuer, but Conscrypt never calls the client key manager. The leaf is an end-entity certificate, not a CA certificate.

This branch adds a test-only configuration flag to return an empty accepted-issuer list from the server trust manager while preserving:
- mandatory client certificate authentication;
- exact SHA-256 pin checks in checkClientTrusted;
- expected certificate DER and fingerprint matching;
- the pinned client alias key manager;
- TLS 1.2/1.3 with no fallback.

Two raw mTLS tests compare TLS 1.2 and TLS 1.3 with the issuer hint suppressed. Existing tests keep the advertised-issuer behavior as a control. If empty hints cause the client alias callback and handshake to proceed, the next production candidate is to omit the leaf-as-CA hint while keeping pin verification mandatory. No trust-all, no cleartext, no downgrade.
