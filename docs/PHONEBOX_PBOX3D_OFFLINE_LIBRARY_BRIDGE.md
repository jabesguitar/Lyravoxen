# PBOX-3D — OfflineLibrary metadata bridge

- OfflineLibrary remains the authority for audio bytes, SHA verification, TTL, expiry cleanup and deletion.
- A process-scoped bridge mirrors only verified OfflineRequestCopy snapshots into PhoneBox's AtomicFile catalog.
- Entries use the namespace offline-request:<requestId>, APP_MANAGED_COPY ownership, file URI, display name, MIME, size, SHA-256 and expiry.
- Namespace replacement is a single AtomicFile write; unrelated PhoneBox records remain untouched and existing pin state is preserved.
- Synchronization runs on the service I/O dispatcher after strict OfflineRequestStore.refreshResult().
- Corrupt PhoneBox metadata fails closed and prevents a successful refresh publication; source audio and OfflineLibrary index are not deleted by the bridge.
- The bridge performs metadata-only operations. Expiry/deletion remains OfflineRequestStore's existing transactional cleanup; no second cleanup worker is introduced.
