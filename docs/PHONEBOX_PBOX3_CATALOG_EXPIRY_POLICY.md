# PhoneBox PBOX-3B — catalog duplicate and expiry policy

Implementation slice: pure metadata rules only; no automatic deletion or persistent catalog yet.

- Content identity compares SHA-256 and byte size.
- Duplicate detection is disabled for invalid/empty hashes and zero-byte candidates.
- Retention supports only existing 7 / 14 / 30 day choices.
- Expiry eligibility includes only APP_MANAGED_COPY entries that are not pinned and whose deadline has passed.
- USER_ORIGINAL and PROVIDER_REFERENCE entries are never eligible for expiry.
- This policy returns eligible records only; deletion remains an explicit, separate operation.
- Existing OfflineLibrary TTL remains authoritative for request copies; do not create a competing cleanup worker.

Remaining PBOX-3 work: persistent catalog, streaming SAF destination transaction, metadata readback, integration with OfflineLibrary refresh/TTL and tests proving originals/pinned files survive cleanup.
