# DEX-APP-1B — local recent app ordering

- Records package name only after ExternalDisplayAppLauncher reports LAUNCHED.
- Recent package history is local SharedPreferences, deduplicated, newest-first, capped at 12.
- Installed app grid is ordered with recent packages first; remaining apps are alphabetical.
- No account identifiers, device identifiers, task-stack manipulation or force-stop behavior.
- Favorites/context actions and phone-display fallback remain outstanding; this is not the complete universal launcher.
