# PBOX-4A — PhoneBox in canonical DesktopWorkspace

- Adds a read-only PhoneBox section to the existing canonical DesktopWorkspace (no second workspace).
- Shows Lite quota recommendation, internal volume/free/reserved space, catalogued managed-copy bytes/count, catalog integrity and SAF location permission status.
- Snapshot reader counts APP_MANAGED_COPY only; USER_ORIGINAL and PROVIDER_REFERENCE do not inflate managed-copy usage.
- Catalog corruption is surfaced explicitly and does not trigger cleanup.
- Copy/import/delete actions remain in the existing OfflineLibrary/phone SAF workflows. This stage is a dashboard/handoff, not an additional file manager.
- Lite uses no background scan and reads on Dispatchers.IO. PhoneBox Expanded remains optional.
