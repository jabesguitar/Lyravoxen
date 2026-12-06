# PBOX-5D — explicit transfer authorization before SAF staging

Base: PR80 validated integration head da48c5f3cc592bb6a7ce3f0f8df5d2de642e0ffc. Android-only follow-up; no main or Windows changes.

## Implemented
- Added a fail-closed PhoneBox transfer authorization policy before a SAF staging write.
- Requires explicit user consent, TLS 1.2 or TLS 1.3, evidence that the client certificate was presented, a matching pinned peer certificate SHA-256 fingerprint, a user-selected content:// SAF tree, safe filename/transfer ID/MIME metadata, a valid expected SHA-256, and expected bytes <= configured maximum.
- Returns a typed authorization grant or a typed rejection reason; the grant carries the bounded transfer request and verified peer fingerprint.
- Added PhoneBoxSafStagingExporter.beginAuthorized(grant) as the authorized path into the existing staging writer.
- Existing staging semantics remain copy-only: SHA-256 must match before rename promotion; failed verification leaves the app-created staging document for inspection/recovery; source/original documents are never deleted.
- Added 10 policy tests plus an end-to-end unit path from verified grant into staging and promotion; existing exporter assertions remain intact.

## Explicit limits
- This is the authorization policy and staging integration, not a live TLS socket, listener, peer discovery, or a complete mTLS handshake implementation.
- Peer evidence must be constructed only by a future transport adapter after a completed mTLS handshake. The current policy consumes evidence; it does not prove that the transport layer supplied truthful evidence.
- No cleartext transport is enabled or added. The global Manifest usesCleartextTraffic flag remains a separate migration blocker until every legacy endpoint is reviewed and migrated.
- No Android storage permission bypass, no automatic deletion, no untrusted network listener, no original-file mutation.

## Gate acceptance
- Compile, unit tests, secondary-display instrumentation, APK upload and reports must all pass on the PR head.
- Inspect XML for zero failures/errors/skips; extract app-debug.apk and calculate inner APK SHA-256.
- Confirm minSdk 23, targetSdk 35 and unchanged Manifest/network security.
- Physical mTLS and OEM network interoperability remain hardware/manual acceptance items.

## Next
- Implement a transport adapter that derives peer evidence from a completed SSLSocket/SSLSession handshake and verifies the local client certificate was actually presented.
- Integrate explicit consent UI and transfer progress/cancel state.
- Only then connect the adapter to PhoneBoxStagingExporter; do not open a listener before bind/interface, TLS, rate-limit and session-lifetime controls are complete.
