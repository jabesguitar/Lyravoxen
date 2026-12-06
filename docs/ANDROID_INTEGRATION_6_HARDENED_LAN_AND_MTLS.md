# ANDROID-INTEGRATION-6 — hardened legacy LAN mirror + PhoneBox mTLS server

Base: PBOX-6L one-shot mTLS server and DeX/PhoneBox integrated stack.

## Integrated legacy receiver hardening (PBOX-6C-C)
- Binds only to a selected private/site-local IPv4 interface; excludes public, loopback and link-local addresses.
- Bearer secret is carried in URL fragment for user navigation, then sent in Authorization header for /state; token is not placed in HTTP query.
- Bounded request-line/header lengths, header count and aggregate header size.
- Bounded worker threads and queue; overload rejects instead of creating unbounded threads.
- Constant-time token comparison.
- UI warns clearly that the legacy mirror is plaintext HTTP, must be used only on a trusted private LAN and is not PhoneBox mTLS.
- API23-compatible Android Base64 and Collections.list interface enumeration preserve minSdk 23.

## Integrated PhoneBox secure path
- AndroidKeyStore non-exportable client/server identities.
- One-shot opt-in mTLS server binds only to a selected private IPv4 interface and requires a pinned client certificate.
- Versioned PBOX manifest, explicit consent, bounded transfer and non-destructive SAF staging.
- No wildcard bind, no HTTP fallback, no source deletion.

## Security boundary
- Legacy WebDesktopReceiver remains plaintext HTTP even after hardening; it is not the PhoneBox transport and must not be represented as encrypted.
- Manifest usesCleartextTraffic=true remains global because RemoteControlClient and other legacy endpoints still need separate migration/compatibility work.
- No new cleartext endpoint added.
- Listener is explicit, one-shot and user-consented; it is not started automatically.
- No physical TV/Wi-Fi/OEM/USB tether test claimed.

## Gate
- Full compile, unit and secondary-display instrumentation, AndroidKeyStore and mTLS server instrumentation, legacy receiver 401/200 auth test, APK/XML/SHA.
- Inspect minSdk 23, targetSdk 35 and Manifest.
