# PBOX-6Q — Open and Share PhoneBox Lite files

## Goal
Allow the user to open or share only files already received and managed by PhoneBox Lite, without exposing arbitrary app files or external storage.

## Security contract
- The catalog resolves a file only when its name is a final managed name and the file is a direct child of the canonical filesDir/phonebox root.
- Existing canonical/lexical equality checks reject symlink aliases, including links to another file inside the root.
- AndroidX FileProvider is not exported and grants read access only.
- FileProvider paths expose only filesDir/phonebox/, not the whole filesDir or cache.
- Open uses ACTION_VIEW and a read-only content URI grant.
- Share uses ACTION_SEND, EXTRA_STREAM, ClipData and a read-only content URI grant.
- No file:// URI, no write grant, no broad storage permission, no external SAF tree exposure, no source-original access.

## UI
The PhoneBox Lite internal file browser provides Abrir, Compartilhar, Renomear and Excluir. Actions are arranged in two compact rows to remain usable on narrow Android screens. Rename/delete retain their explicit confirmation dialogs.

## Tests
PhoneBoxInternalFileAccessInstrumentedTest creates a managed test file and checks:
- content URI scheme and app-specific authority;
- MIME type for .txt;
- ACTION_VIEW and ACTION_SEND intents;
- read permission grant and absence of write permission;
- identical ClipData URI and EXTRA_STREAM URI;
- traversal and .partial names are rejected.

## Validation
PR #111 is draft. Exact-head Android CI, XML report audit and APK/hash are pending. Do not claim acceptance until the full CI gate passes. Physical Android share-sheet/open-with QA remains separate.
