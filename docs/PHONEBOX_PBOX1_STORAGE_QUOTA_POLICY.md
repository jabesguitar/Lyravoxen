# PhoneBox PBOX-1 — storage quota policy

Date: 2026-12-05
Branch: feature/android-phonebox-pbox1
Base: PR23 HEAD d23db57577a3ae39cfc844ddd03fe109b23eb169

## Scope in this lot

PBOX-1 starts with a pure Kotlin quota/status policy. It is deliberately not a file manager and does not allocate, scan, move or delete data. The model is designed for an internal-storage-first PhoneBox Lite path and can later consume measured values from StatFs and app-private directory accounting.

## Policy

- Keep app-critical metadata in private internal storage.
- Reserve at least 512 MiB or one eighth of the volume, whichever is larger.
- Recommend no more than 20% of total volume for PhoneBox-managed copies.
- Tier caps: Lite 512 MiB, Balanced 2 GiB, Premium 4 GiB.
- User-selected quota is clamped to the current safe maximum.
- An import is allowed only if it fits both the remaining PhoneBox quota and free bytes above the reserve.
- Status distinguishes INTERNAL, LOW_SPACE and QUOTA_REACHED.
- No background scan, broad storage permission, deletion of originals, cloud upload, root or Shizuku.

These are conservative defaults for managed copies, not guaranteed available storage. Runtime measurements and copy-time rechecks remain required in later lots.

## Tests

PhoneBoxStoragePolicyTest covers tier caps, low-space behavior, volume cap, reserve, user quota clamping, status transitions, quota-vs-free-space import checks, and zero-size rejection. CI evidence must be attached to this exact branch SHA before this lot receives functional credit.

## Not yet implemented

- StatFs/runtime measurement and storage dashboard UI.
- SAF document/tree access and persisted grants (PBOX-2).
- Streaming copy, checksum, catalog and expiry integration (PBOX-3).
- DesktopWorkspace handoff (PBOX-4).
- USB/SD reconnect state (PBOX-5).
- Secure local transfer (PBOX-6).
