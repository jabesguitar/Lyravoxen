# DEX-INPUT-1B — phone pointer on the canonical workspace

- Adds normalized pointer position and click sequence to DesktopRepository.
- Phone touchpad sends delta/click actions through ExternalDesktopActionBus.
- DesktopWorkspace renders a visible cursor; clicks within the left navigation rail select Lyravoxen-owned sections.
- Pointer deltas are clamped to 1–99% of the external workspace bounds.
- Pointer is limited to the Lyravoxen DesktopWorkspace. It does not inject MotionEvents into Android or third-party apps, and it is not a global system cursor.
- Physical keyboard/mouse remain governed by Android's normal input dispatch. No root, Shizuku, HID gadget or AccessibilityService.
