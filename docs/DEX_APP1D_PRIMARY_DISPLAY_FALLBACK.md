# DEX-APP-1D — explicit fallback to the phone display

- When secondary-display launch is UNSUPPORTED or BLOCKED, retain the selected app and offer a visible, user-triggered "Abrir no celular" action.
- Uses public ActivityOptions.setLaunchDisplayId(DEFAULT_DISPLAY) on API 26+ and normal startActivity on API 23–25.
- Does not silently reroute: the user explicitly chooses the phone fallback.
- Successful fallback is recorded in local recent-app ordering.
- Package visibility remains limited to apps exposed by the existing MAIN/LAUNCHER catalog.
- No arbitrary third-party embedding, task-stack manipulation or forced termination.
