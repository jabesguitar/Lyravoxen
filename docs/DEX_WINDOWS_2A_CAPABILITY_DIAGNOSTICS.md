# DEX-WINDOWS-2A — public windowing capability diagnostics

- Reads Activity.isInMultiWindowMode / isInPictureInPictureMode and ActivityInfo.resizeMode.
- Displays truthful status in the external DesktopWorkspace status strip.
- Rechecks on resume and Android multi-window/PiP callbacks.
- Never infers freeform support from an external display or resizable manifest flag.
- Android WindowManager/OEM remains authority for window bounds, focus, minimize/maximize and third-party task behavior.
- No hidden windowing APIs, root, Shizuku or task manipulation.
