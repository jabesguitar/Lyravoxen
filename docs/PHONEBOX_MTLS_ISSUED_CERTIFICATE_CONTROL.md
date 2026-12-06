# PBOX-6L diagnostic — CA-issued certificate on AndroidKeyStore identity

## Rationale
The raw AndroidKeyStore identity fails TLS1.2/TLS1.3 even without client-auth and even with the platform KeyManagerFactory. Software PKCS#12 identities pass both protocols. This control isolates whether the AndroidKeyStore-generated self-signed certificate profile is the incompatibility.

Android's official Keystore guide states that a generated key pair can later have its certificate replaced using KeyStore.setKeyEntry with a CA-signed certificate:
https://developer.android.com/privacy-and-security/keystore#generate-new-private-or-secret-key

## Test-only experiment
- Generate/load an EC P-256 private key in AndroidKeyStore.
- Generate a temporary CA key in test memory only.
- Issue an X.509 leaf certificate for the AndroidKeyStore public key with digitalSignature, serverAuth/clientAuth EKUs, SAN localhost/127.0.0.1 and CA=false.
- Replace the certificate chain with KeyStore.setKeyEntry using the same AndroidKeyStore PrivateKey object and alias.
- Reload the store and assert the private key remains non-exportable (getEncoded()==null), public key remains identical and leaf+CA chain is attached.
- Run server-auth TLS1.2/TLS1.3 with platform KeyManagerFactory and exact SHA-256 leaf pinning.

BouncyCastle 1.87 is an androidTestImplementation dependency only; it is excluded from the production APK. The test CA private key is generated in memory and never shipped.

## Interpretation
- Pass: AndroidKeyStore key operation is usable; generated self-signed certificate profile is the likely blocker. Production design can evaluate issuing a proper certificate while retaining the non-exportable key.
- Failure at setKeyEntry: investigate API/provider support and same-alias replacement constraints.
- Failure after replacement: inspect AndroidKeyStore/Conscrypt TLS private-key integration beyond certificate profile.

## Validation
PR #113 is draft. Exact-head CI, XML and APK are pending. No production code or TLS policy is changed in this diagnostic PR.
