# PBOX-6O — receive into PhoneBox Lite private storage and expose in browser

## Scope
- Generalize the receiver staging contract so the same authenticated receiver can target either a user-selected SAF tree or the exact app-private PhoneBox destination marker.
- Implement a private-file provider rooted only at filesDir/phonebox.
- Keep all writes bounded by expected length, maxBytes, SHA-256, filename validation and a storage reserve/quota.
- Use hidden .partial staging and promote only after the complete payload passes integrity verification.
- Make completed received files visible through the existing PhoneBoxInternalStorageCatalog used by the PhoneBox browser.

## Security boundaries
- Internal destination is the exact marker lyravoxen://phonebox/internal; arbitrary file://, path strings or external paths are rejected.
- Internal provider canonicalizes root and child paths, rejects traversal/symlink escapes, refuses overwrites, and permits a staging URI to be opened only once.
- No external storage permission is introduced. SAF export remains a separate explicit user-selected action.
- Receiver still requires prior authenticated TLS session, TLS 1.2+, mutual client certificate evidence, pinned SHA-256 fingerprint and explicit user consent.
- This PR does not change TLS transport or claim the AndroidKeyStore mTLS handshake is solved.

## Validation
- Unit tests cover private-root writes/promote, traversal and unsafe URI rejection, hash mismatch, no-space quota, exact destination authorization, receiver-to-browser visibility and storage reserve policy.
- Full Android compile/unit/instrumentation/APK gate required.
- Real-network mTLS remains blocked by the separate AndroidKeyStore diagnostic work; the receiver tests use an already-authenticated fake transport to isolate storage/authorization behavior.

Draft stacked on PR #114; no merge, no main/Windows changes.


## Audit correction — 2026-12-06
- Run `47618311457` and report artifact `15974601753` were re-audited from the XML files: **334 unit +114 instrumented =448/448**, zero failures/errors/skipped. The prior text saying “448 unit +114 instrumented =562” mislabeled the combined total as the unit count; the correct category split is 334 +114.
- APK artifact `15973864512`; app-debug.apk 17,945,985 bytes; SHA-256 `f58c7d3d23ef699fe1582c2bc502cf640584ab475966d34acf6af51bde1b8886`.
- Receiver/browser tests use an already-authenticated fake peer; real AndroidKeyStore mTLS E2E remains a separate gate.


## Docs-head revalidation — 2026-12-06
- Run `47652352381` SUCCESS: 334 unit +114 instrumented =448/448, zero failures/errors/skipped.
- APK artifact `15989536141`; app-debug.apk 17,945,984 bytes; SHA-256 `be0f4503f0947827a5f4557875decdccb600a6ae191ddcbb4b56eeb40ee8c560`.
- This revalidates receiver/browser staging on the current docs descendant; authenticated fake peer only, real mTLS E2E is separately green in PR89.
