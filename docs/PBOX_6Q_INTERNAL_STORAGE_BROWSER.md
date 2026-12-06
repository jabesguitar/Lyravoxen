# PBOX-6Q — PhoneBox Lite internal file browser

## Implemented
- Canonical app-private root: filesDir/phonebox.
- Lists only direct-child regular files in that root.
- Hides dotfiles and .partial staging artifacts.
- Rejects traversal, nested paths, symlink escapes and overwrites.
- Rename/delete apply only to app-private PhoneBox copies and require UI confirmation.
- SAF-selected external folders, SD/USB providers and original source files are never enumerated or mutated by this catalog.
- File list/read/mutations run on Dispatchers.IO.

## Integration boundary
The internal receiver must use PhoneBoxInternalStorageCatalog.appPrivateRoot(context.filesDir) as its destination root. The current receiver integration is still a separate gate; this panel may remain empty until the PBOX-6O receive flow writes to that canonical root.

## Validation
- Unit tests cover hidden/partial filtering, safe rename/delete, overwrite rejection, symlink escape and canonical root.
- Full Android CI/XML/APK required on this branch. Physical storage QA remains separate.


## Compose UI regression
- Tests a real app-private file through the rendered PhoneBox Lite panel.
- Verifies rename occurs only after the rename dialog confirmation.
- Verifies delete occurs only after the explicit delete confirmation.
- Uses stable test tags and removes only its own test file in cleanup.


## CI corrections
- Added the missing Compose/JUnit imports for the instrumented file-browser test.
- Aligned the inherited same-name rename assertion with the catalog's idempotent no-op contract.
