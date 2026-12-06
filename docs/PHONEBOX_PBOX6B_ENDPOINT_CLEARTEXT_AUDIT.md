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

## Auditoria ampliada — WebDesktopReceiver LAN existente

Arquivo: android/app/src/main/java/com/lyravoxen/android/data/WebDesktopReceiver.kt
Blob SHA no source set revisado: a8fe224077c2c7a17e8c8da65a13bdeec8b33b5a.
- Implementa ServerSocket(port=8765); `start()` executa `ServerSocket(port)` sem especificar InetAddress/interface, portanto não restringe explicitamente bind a loopback nem a uma interface escolhida.
- Gera token aleatório de 24 bytes usando SecureRandom/Base64 URL-safe e publica URL `http://<ip>:8765/?k=<token>`; o segredo vai na query string.
- Serve `/` e `/state`; `/state` retorna section/title/artist/author/lyrics/status e usa `Cache-Control: no-store`, `X-Content-Type-Options: nosniff`.
- Timeout por cliente 4s, mas aceita clientes em cached thread pool sem limite explícito de sessões/filas. A linha HTTP é lida com `readLine()` sem limite de tamanho; não há limite de cabeçalhos, comprimento ou frequência de requisições.
- Não há TLS, proteção contra redirect (servidor em socket direto), CSRF/origin validation, taxa de requisição, duração de sessão, allow-list de interface ou confirmação de fingerprint.
- `stop()` fecha socket e limpa token; precisa verificar onde o `Holder.instance` é iniciado/parado e ciclo de vida para assegurar que pare quando a função encerra.
- O token de 192 bits é útil contra adivinhação, mas trafega em HTTP claro e na URL, podendo vazar em logs/histórico/referrer. Não chamar este servidor de mTLS nem de PBOX-6C.

### Ação corretiva separada recomendada
1. Levantar chamadas `start/update/stop` e o ciclo de vida do receiver antes de mudar o serviço.
2. Separar feature flag opt-in e default OFF; não abrir porta automaticamente. Confirmação explícita mostra rede/interface/URL e risco de HTTP.
3. Restringir bind a interface privada selecionada (ou loopback no modo local); rejeitar redes públicas, VPNs desconhecidas e interfaces sem classificação.
4. Limitar concorrência, tamanho de request/header, tempo total por cliente, rate limit e aceitar só GETs conhecidos; evitar segredo na query, preferir cabeçalho Authorization onde possível.
5. Melhor: desativar receptor HTTP sem TLS por padrão e mover nova sessão para TLS autenticado/one-time token com confirmação de fingerprint. Não enfraquecer mTLS PBOX para compatibilidade.
6. Testar exposição por interfaces Wi-Fi/Ethernet/USB tethering, parada/Activity destruction, reconexão e ausência de listeners em estado OFF.
7. Sem apagar função de originais, sem alterar Windows/PC e sem remover a feature antes de verificar dependências e usuário consentir.

Esta descoberta amplia a superfície de ataque da auditoria; o transporte local PhoneBox continua bloqueado. Não foi aberto nenhum socket nesta conversa.

## PBOX-6C-C validation gate #650 — 05/12/2026 BRT

- Run #650 / run_id 47592243001 / HEAD SHA 6e5ed2a34ac7c502ad0153a08a3ea12eb63e6d90.
- Result SUCCESS: Android compile, unit tests, connected secondary-display emulator instrumentation and APK generation all passed.
- Unit XML: 230 tests, failures=0, errors=0, skipped=0 (45 suite XML files).
- Instrumentation XML: 113 tests, failures=0, errors=0, skipped=0 (API 35 emulator).
- Combined: 343/343 tests, failures=0, errors=0, skipped=0.
- APK artifact id 15963655747, size 17,126,035 bytes (ZIP artifact). Extracted app-debug.apk size 17,830,481 bytes; SHA-256 a7537ef2edb1aeceeafc7fffd00ab752cb74375ee38da7c931768d7cbf6ae6b1.
- APK artifact ZIP SHA-256 ce625f186bf65398e96f9a49574942b69245969be08b5bb361d483703d4be2fa.
- Reports artifact id 15963960700; ZIP SHA-256 961f61ba4093a99f9b573bfba0ef6a56bc2093a56207b14b6781facc71e63526.
- Manifest/build config inspected: minSdk=23, targetSdk=35; usesCleartextTraffic=true remains globally present and unchanged. This gate does not approve mTLS or PhoneBox transport.
- PR69 still draft/open/unmerged. No physical Wi-Fi/TV test claimed. HTTP remains plaintext; only private IPv4 binding + bearer header/fragment token + bounded request handling were validated by CI.


## PBOX-6C-C end-to-end gate #674 — current receiver HEAD

- Run #674 / run_id 47593286021 / HEAD SHA 0705fc47a33bd2e336b81ed23f44fdd43436247a — SUCCESS.
- Unit XML: 230 tests, 0 failures, 0 errors, 0 skipped.
- Connected Android instrumentation XML: 114 tests, 0 failures, 0 errors, 0 skipped. Includes WebDesktopReceiverInstrumentedTest.stateEndpointRequiresBearerTokenAndServesAuthorizedSnapshot: unauthenticated /state returns 401 and exact Bearer token returns 200 with snapshot content.
- Combined: 344/344, failures=0, errors=0, skipped=0.
- APK artifact id 15963454167; extracted app-debug.apk size 17,830,488 bytes; SHA-256 e71768ab7071fab399be804fbe419f937e034baf0ac15023f6bfd3c72e4cf7ed.
- APK ZIP artifact SHA-256 0ea9bfb2c38e248d71a75e1e3f702deb713fdd00233d7b08e27a0831ea16baca.
- Reports artifact id 15963359693; ZIP SHA-256 a341d7d42b9bfd15a8d22a54ecbda3aab7db03bd68bae550a662ff9761ab40f5.
- Manifest/build config remains minSdk 23 / targetSdk 35. usesCleartextTraffic=true remains unchanged globally. HTTP is still plaintext and the receiver is not PhoneBox mTLS.
- PR69 remains draft/open/unmerged. No physical TV/Wi-Fi validation claimed.
