# DEX-APP-1C — phone-managed desktop app favorites

- MainActivity Help screen exposes a local favorites manager for apps visible through Android MAIN/LAUNCHER query.
- Favorites are package-scoped and persisted in the existing local DesktopAppUsageStore preferences.
- ExternalDesktopActivity observes the favorites preference only while STARTED and reorders the launcher list live.
- Sorting priority: favorites, recent launches, then alphabetical.
- No QUERY_ALL_PACKAGES, arbitrary third-party embedding, task-stack manipulation, or forced app termination.
- This is app-level launcher organization; OEM windowing, multi-instance and third-party activity behavior remain controlled by Android and the device manufacturer.
