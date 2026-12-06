# PBOX-6L diagnostic — software PKCS12 key controls

This branch adds a test-only PKCS12 EC P-256 key/certificate fixture with explicit serverAuth and clientAuth EKUs, SAN localhost/127.0.0.1, digitalSignature usage and CA:true issuer capability. The fixture private key is test-only and must never be used by production code.

Four raw socket tests compare:
- server-auth-only TLS 1.2;
- server-auth-only TLS 1.3;
- mutual TLS 1.2;
- mutual TLS 1.3.

Both client and server use ordinary PKCS12 KeyManagerFactory instances and exact SHA-256 pinning trust managers. This isolates AndroidKeyStore-specific key handling and the current custom key-manager wrapper from generic Conscrypt socket behavior.

If PKCS12 controls pass while AndroidKeyStore tests fail, the problem is isolated to AndroidKeyStore key-manager integration or certificate profile. If both fail, investigate SSLContext/socket configuration and provider behavior. Test fixture only; no production trust-all or TLS downgrade.
