# PBOX-6O — PhoneBox Lite internal receive destination

Base: PBOX-6L authenticated receiver, PBOX-6M sender/receipt and PBOX-6N private source staging.

## Implemented

- Adds an exact internal destination marker: phonebox-internal://default. Authorization accepts this exact marker or a user-selected SAF tree; arbitrary file/content URIs are rejected.
- Generalizes the transfer staging exporter contract so the same authenticated receiver can target SAF or app-private storage.
- Adds PhoneBoxInternalDocumentProvider rooted in one canonical app-private directory.
- Provider only creates files with validated names, only opens staging URIs created by that provider, allows a single output stream, rejects traversal/outside URIs and refuses overwrite.
- Internal exporter stages to a hidden .partial file and promotes to the requested filename only after the existing size/SHA-256 verifier succeeds.
- Lite quota policy preserves at least 512 MiB free, caps one internal import at 512 MiB and applies a volume cap.
- Receiver sends a positive PBRX receipt only after the internal file has been promoted; failures remain negative receipts.

## Safety

- No storage permission, root, Shizuku, external path access, recursive scan or source mutation.
- Internal path is app-private; the provider resolves canonical children and rejects any URI whose canonical parent is outside the root.
- Existing SAF exporter remains available and unchanged in semantics.
- No trust-all, cleartext or TLS downgrade.
- Internal files are not yet surfaced in a user-facing PhoneBox file browser; UI browsing, delete/rename controls, and cleanup/retention policy are follow-up work.

## Acceptance

- Unit tests cover authorization marker, path traversal, single-open semantics, staging/promotion, quota rejection and receiver positive receipt.
- Full CI, XML audit and APK SHA-256 required on the exact PR head.
- Real-device low-storage, process-death cleanup and file-browser integration remain outstanding.


## Follow-up corrections — 2026-12-06
- The first compile identified a missing explicit return in the internal provider's block-bodied rename method; corrected in commit cbb8add5f67647aeaed206b020e7ef079e063ccc.
- Follow-up commit 5d9a0a2430b60acfbbc68a923aaee4338bc177d4 constructs and validates the size/SHA verifier before creating any staging artifact, preventing invalid metadata from leaving an empty partial file.
- Full CI on the corrected latest head remains required; the initial run 47605438893 is a compile failure and is not acceptance evidence.
