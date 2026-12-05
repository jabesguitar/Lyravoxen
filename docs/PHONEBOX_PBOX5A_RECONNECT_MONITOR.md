# PBOX-5A — SAF/storage reconnect monitoring

- Adds a foreground-only PhoneBoxLocationMonitor with ContentObserver on the user-selected SAF tree, public StorageManager volume callbacks on API 30+, and media mount/unmount/eject broadcasts.
- No polling, recursive directory scan, background wake lock or storage mutation.
- PhoneBoxLocationStore.probe distinguishes revoked persisted permission from a provider that is temporarily unavailable (e.g. removed SD/USB).
- Temporary unavailability preserves the stored SAF URI/grant; reconnect triggers a fresh read-only probe.
- UI reports reconnection status; it does not silently switch to another volume or copy/delete content.
- Physical SD/USB removal/reinsert validation remains required; provider callbacks vary by OEM and document provider.
