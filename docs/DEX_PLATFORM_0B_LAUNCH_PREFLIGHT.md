# DEX-PLATFORM-0b follow-up — launch preflight wiring

AndroidDisplayDiagnostics now enumerates only eligible public presentation displays and calls DesktopCapabilityReportReader.canLaunchActivityOnDisplay(displayId) for each. The reader selects the first eligible display's preflight result for the report's launch status/backend. API 26–28 remains UNKNOWN for preflight; API 29+ reports the public ActivityManager result. Secondary HOME system resolution remains UNKNOWN; the app manifest entry is not treated as proof of OEM selection.
