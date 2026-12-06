# PBOX-6L diagnostic — software PKCS12 key controls

This branch adds a test-only PKCS12 EC P-256 key/certificate fixture with explicit serverAuth and clientAuth EKUs, SAN localhost/127.0.0.1, digitalSignature usage and CA:true issuer capability. The fixture private key is test-only and must never be used by production code.

Four raw socket tests compare:
- server-auth-only TLS 1.2;
- server-auth-only TLS 1.3;
- mutual TLS 1.2;
- mutual TLS 1.3.

Both client and server use ordinary PKCS12 KeyManagerFactory instances and exact SHA-256 pinning trust managers. This isolates AndroidKeyStore-specific key handling and the current custom key-manager wrapper from generic Conscrypt socket behavior.

If PKCS12 controls pass while AndroidKeyStore tests fail, the problem is isolated to AndroidKeyStore key-manager integration or certificate profile. If both fail, investigate SSLContext/socket configuration and provider behavior. Test fixture only; no production trust-all or TLS downgrade.


## Build repair — 2026-12-06
- Initial run `47610095801` did not reach TLS tests: AndroidTest compilation failed because `KeyManagerFactory` was imported from the wrong package and the fixture constant contained an unresolved `$fixture` placeholder.
- Commit `f223cb7b6f7da1be5a022ad81d7f1fa945685bf2` corrects the import to `javax.net.ssl.KeyManagerFactory` and embeds a dedicated test-only PKCS#12 EC P-256 fixture (SAN localhost/127.0.0.1, digitalSignature, serverAuth/clientAuth, CA:TRUE). The fixture private key is not used by production.
- Exact-head CI `47610788179` is IN_PROGRESS; wait for AndroidTest compile, four TLS controls and full reports. No production TLS behavior changed.


## First instrumented evidence — 2026-12-06
- Run 47610792522 is PR #110's stacked control and ran the software-key tests along with parent AndroidKeyStore controls. Both software-key server-auth controls passed (TLS 1.2 and TLS 1.3); software-key mTLS TLS 1.2 passed. The software-key mTLS TLS 1.3 assertion checked the server trust callback before awaiting the server handshake future, causing a test race; the trace showed the client alias/key/chain selected and client-side server pin passed.
- The test assertion order was corrected in commit d08ee8401898f5799fc168b73846fe98e1c332cb; await exact PR109 run 47611509126 before interpreting the control as green.
