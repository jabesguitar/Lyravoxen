# DEX-INPUT-1A — phone companion controller foundation

- Adds persisted AUTO / PHYSICAL / PHONE / MIXED source-selection policy.
- Reuses lifecycle-bound ExternalInputDeviceMonitor in MainActivity; no polling.
- Adds phone-side navigation touchpad gestures: horizontal swipes select DesktopWorkspace sections, vertical swipes step lyrics blocks.
- Adds Android IME text entry that sends text only to the Lyravoxen-owned Próxima Música query state.
- Shortcut buttons dispatch typed in-process ExternalDesktopAction events.
- Scope is app-owned DesktopWorkspace only. No HID emulation, arbitrary third-party input injection, AccessibilityService, network transport or unauthenticated LAN control.
- The touchpad is currently a navigation/gesture surface, not a system pointer. Pointer movement/click hit-testing and secure paired remote transport remain DEX-INPUT-1B/2 follow-up work.
- Physical device inventory is lifecycle-bound and uses InputManager facts; USB/Bluetooth transport is not inferred from device names.
