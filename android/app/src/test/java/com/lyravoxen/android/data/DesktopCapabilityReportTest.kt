package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopCapabilityReportTest {
    @Test
    fun safeSummaryContainsOnlyExplicitCapabilityFields() {
        val report = DesktopCapabilityReport(
            apiLevel = 35,
            manufacturer = "Maker",
            model = "Phone",
            secondaryActivities = CapabilityStatus.SUPPORTED,
            secondaryActivityLaunch = CapabilityStatus.UNKNOWN,
            secondaryHomeManifestEntry = CapabilityStatus.SUPPORTED,
            secondaryHomeResolution = CapabilityStatus.UNKNOWN,
            eligibleExternalDisplays = 1,
            physicalKeyboardCount = 1,
            physicalMouseCount = 1,
            physicalTouchpadCount = 0,
            physicalGamepadCount = 0,
            physicalStylusCount = 0,
            externalityUnknownDeviceCount = 0,
            selectedBackend = DesktopBackend.PRESENTATION,
            fallbackReason = "OEM launch preflight unavailable"
        )
        val safe = report.toSafeSummary()
        assertEquals("35", safe["apiLevel"])
        assertEquals("PRESENTATION", safe["selectedBackend"])
        assertTrue(safe.values.none { it.contains("Build.FINGERPRINT") })
        assertTrue(safe.keys.none { it.contains("serial", ignoreCase = true) })
        assertTrue(safe.keys.none { it.contains("MAC", ignoreCase = true) })
    }

    @Test
    fun physicalInputCountsExcludeVirtualAndDuplicateDevices() {
        val devices = listOf(
            ExternalInputDevice(1, "Keyboard", true, false, false, false, true),
            ExternalInputDevice(1, "Keyboard duplicate", true, false, false, false, true),
            ExternalInputDevice(2, "Virtual mouse", false, true, false, true, false),
            ExternalInputDevice(3, "Gamepad", false, false, false, false, true, hasGamepad = true),
            ExternalInputDevice(4, "Stylus", false, false, false, false, null, hasStylus = true)
        ).filterNot { it.isVirtual }.distinctBy { it.id }
        assertEquals(1, devices.count { it.hasKeyboard })
        assertEquals(1, devices.count { it.hasGamepad })
        assertEquals(1, devices.count { it.hasStylus })
        assertEquals(1, devices.count { it.isExternal == null })
    }
}
