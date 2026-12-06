# PBOX-6C-B — legacy remote endpoint and cleartext audit

Date: 2026-12-05 (America/Maceio)
Status: audit-only checkpoint. No listener, socket, network transfer or Manifest change is authorized by this audit.

## Confirmed Android endpoints

### Requests service
Source: android/app/src/main/java/com/lyravoxen/android/data/CloudRequests.kt
- DEFAULT_BASE_URL is an HTTPS Workers URL.
- normalizeBaseUrl rejects any scheme except HTTPS and rejects missing/invalid host.
- Token is sanitized and sent as Authorization: Bearer header; not put in URL query.
- Connect/read timeouts are 6s/12s, useCaches=false, Accept application/json, Cache-Control no-store.
- The Android Requests client therefore enforces HTTPS for this service.

### Legacy desktop remote-control client
Source: android/app/src/main/java/com/lyravoxen/android/data/RemoteControlClient.kt
Blob SHA at audit: 4bda17d044cedc979f12cb8acd83c4998be4fd2b
- Accepts both http:// and https:// in the configured baseAddress.
- Sends PIN, command and argument via GET /api query parameters; the PIN is exposed to URL-level logging/history on the network path.
- Uses 5s connect timeout and 15s read timeout; no explicit redirect rejection is configured.
- The Android caller does not provide a TLS-only guarantee. Manifest cleartext permission enables this route for legacy HTTP servers.
- This is a backward-compatibility concern: do not remove global cleartext or unilaterally block existing deployments without an Android-only migration plan and validation of the Windows service protocol. Windows/PC sources must not be changed under this task's scope.

## Manifest finding
android/app/src/main/AndroidManifest.xml, blob SHA a1fc0addc3d7b510a88272d228dfd01cd9ccb92d
- android:usesCleartextTraffic="true" appears once on <application>.
- INTERNET and ACCESS_NETWORK_STATE permissions exist.
- No PhoneBox listener or new local-network permission was added.
- Since this is a global allowance, it must not be treated as proof that the new PhoneBox transport can safely use cleartext. PBOX-6C remains blocked.

## Required migration gate before PBOX transport
1. Inventory all Android-owned HttpURLConnection/URL/OkHttp/WebView endpoints and distinguish HTTPS external services from legacy LAN control.
2. Add Android-only tests proving Requests service remains HTTPS-only and remote-control migration rejects cleartext once compatibility behavior is decided.
3. Decide a versioned remote-control protocol: HTTPS endpoint/certificate pin or mutually authenticated TLS over LAN; never send PIN in URL. Use authorization header or authenticated request body, nonce/replay prevention and explicit timeouts.
4. Confirm the Windows legacy service supports the selected secure protocol before requiring it. This is an integration dependency, not permission to edit Windows here.
5. Add Network Security Config / cleartext policy change only after all Android endpoints pass tests and compatibility is documented.
6. Only then resume PBOX-6C listener: explicit opt-in, one peer/session, validated interface, mTLS and both-side fingerprint confirmation, AES-256-GCM/HKDF-SHA256 envelope, bounded transfer, staging/hash/fsync/atomic promotion.
7. APP_MANAGED_COPY only. Never remove or mutate USER_ORIGINAL or PROVIDER_REFERENCE.

No claims of LAN security, mTLS runtime, transfer, physical two-device validation or PhoneBox completion are made by this document.


## Confirmação adicional do PR62 — PBOX-6C-B (05/12/2026)

Auditoria de código concluída na branch base PhoneBox:
- Requests Android: `CloudRequestsClient.normalizeBaseUrl` aceita apenas HTTPS; o token é enviado em `Authorization: Bearer`; timeouts 6s/12s e `Cache-Control: no-store`.
- Controle remoto legado: `RemoteControlClient.command` permite HTTP e HTTPS, envia `pin`, `c` e `a` na query `GET /api`, timeout connect 5s/read 15s; não há bloqueio explícito de redirects.
- Manifest mantém `usesCleartextTraffic=true` global.
- Não foi alterada a lógica de nenhum cliente, Manifest ou arquivo Windows. Não foi iniciado listener/socket.
- Gate seguinte: inventário completo de chamadas HTTP no source set Android, decidir protocolo seguro compatível com serviço legado, testes de migração, depois restringir cleartext. mTLS/PhoneBox permanece desabilitado até esse gate.
