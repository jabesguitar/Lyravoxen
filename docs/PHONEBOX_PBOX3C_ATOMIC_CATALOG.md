# PhoneBox PBOX-3C — atomic metadata catalog

- Stores catalog metadata under app-private filesDir/phonebox using Android AtomicFile.
- Records content URI, display name, MIME type, SHA-256, size, expiry, pin state and ownership class.
- Validates schema version, IDs, hash format, sizes, expiry and duplicate IDs before accepting reads.
- Corrupt catalogs fail closed: upsert/remove/expiry query are blocked and original bytes remain untouched.
- AtomicFile backup recovery is covered by instrumentation.
- Expiry query returns eligible app-managed copies only; this class never deletes or moves content.
- PBOX-3C still needs integration with successful PBOX-3A copy transactions and existing OfflineLibrary TTL. Do not enable automatic cleanup before that integration.
