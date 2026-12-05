# DEX-APP-1A — package lifecycle and launcher catalog policy

This slice hardens the existing installed-app catalog without claiming full universal launching.

- Rebuild the visible launcher catalog on Android package ADDED / REMOVED / CHANGED / REPLACED broadcasts while the external desktop Activity is started.
- Register the receiver only during the Activity started lifecycle and unregister on stop/destroy.
- Debounce bursts from app install/update and cancel stale catalog loads before refreshing.
- Ignore unrelated broadcasts.
- Filter disabled application/activity components and non-exported activities from launchable results.
- Add case-insensitive search matching for visible app label or package name.
- Keep the existing launcher-intent visibility query; no QUERY_ALL_PACKAGES, no arbitrary app embedding, no private task APIs.
- App favorites/recents, phone-display fallback, and physical OEM validation remain outstanding DEX-APP-1/2 scope.
