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


## Validation result — 2026-12-06
- PR111 code SHA 638d58f3814152bbd204669734ad1a4abcfcad20, run 47611372131 SUCCESS.
- Reports artifact 15971438898: 436 tests, failures=0, errors=0, skipped=0.
- APK artifact 15971797606; app-debug.apk 17,929,610 bytes; SHA-256 b9727c45696fc315c961123689a897815782f74adf7d4d02626e50301d0fcb8b.
- This validates emulator build and intent/URI tests only. Actual Android Sharesheet/Open-with behavior remains a physical-device acceptance item. PR remains draft/unmerged.

- Follow-up test commit 83fb987746e84c08322165ef9783404abe2a5fb9 adds a direct FileProvider scope assertion: a sibling file in filesDir outside phonebox/ must be rejected. The previous 436/436 result remains valid for SHA 638d58f; this new assertion requires its own exact-head CI before updated acceptance.


## Expanded FileProvider scope gate — 2026-12-06
- Follow-up code SHA 83fb987746e84c08322165ef9783404abe2a5fb9, run 47612634541 SUCCESS.
- XML reports artifact 15972640495: 436/436 tests, zero failures/errors/skipped.
- New assertion confirms FileProvider rejects a sibling file in filesDir outside filesDir/phonebox; previous assertions continue to verify read-only grants and managed-file content URIs.
- APK artifact 15972386380; app-debug.apk 17,929,610 bytes; SHA-256 e6b6fa5dadb5307bb3da37edca061d33c345c9fa5d7c3d1a701d5f44cf3d7024.
- The earlier PR111 436/436 result on SHA 638d58f remains valid; this newer run additionally validates the provider's out-of-root denial. Physical Sharesheet/Open-with QA still pending.
