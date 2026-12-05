package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopCapabilityPolicyTest {
    @Test
    fun choosesSecondaryHomeOnlyWhenSystemActuallyResolvesIt() {
        val input = DesktopCapabilityInputs(
            apiLevel = 35,
            supportsSecondaryActivities = true,
            launchAllowed = true,
            hasResolvedSecondaryHome = true,
            hasEligibleExternalDisplay = true,
            canShowPresentation = true
        )
        assertEquals(DesktopBackend.SECONDARY_HOME, DesktopCapabilityPolicy.selectBackend(input).first)
    }

    @Test
    fun fallsBackToSecondaryActivityWhenHomeIsNotResolved() {
        val input = DesktopCapabilityInputs(35, true, true, false, true, true)
        assertEquals(DesktopBackend.SECONDARY_ACTIVITY, DesktopCapabilityPolicy.selectBackend(input).first)
    }

    @Test
    fun fallsBackToPresentationWhenLaunchIsBlockedOrUnknownOnApi29Plus() {
        val blocked = DesktopCapabilityInputs(35, true, false, false, true, true)
        val unknown = DesktopCapabilityInputs(35, true, null, false, true, true)
        assertEquals(DesktopBackend.PRESENTATION, DesktopCapabilityPolicy.selectBackend(blocked).first)
        assertEquals(DesktopBackend.PRESENTATION, DesktopCapabilityPolicy.selectBackend(unknown).first)
    }

    @Test
    fun api23To25UsesPresentationAndNoExternalDisplayUsesPhoneOnly() {
        val old = DesktopCapabilityInputs(23, false, null, false, true, true)
        val none = DesktopCapabilityInputs(35, true, true, false, false, false)
        assertEquals(DesktopBackend.PRESENTATION, DesktopCapabilityPolicy.selectBackend(old).first)
        assertEquals(DesktopBackend.PHONE_ONLY, DesktopCapabilityPolicy.selectBackend(none).first)
    }

    @Test
    fun launchStatusesKeepUnknownDistinctFromBlockedAndUnsupported() {
        assertEquals(
            CapabilityStatus.UNSUPPORTED,
            DesktopCapabilityPolicy.statusForLaunch(25, true, null)
        )
        assertEquals(
            CapabilityStatus.BLOCKED,
            DesktopCapabilityPolicy.statusForLaunch(35, true, false)
        )
        assertEquals(
            CapabilityStatus.UNKNOWN,
            DesktopCapabilityPolicy.statusForLaunch(35, true, null)
        )
        assertEquals(
            CapabilityStatus.SUPPORTED,
            DesktopCapabilityPolicy.statusForLaunch(35, true, true)
        )
    }

    @Test
    fun safeSummaryOmitsBuildFingerprintAndHardwareIdentifiers() {
        val report = DesktopCapabilityReport(
            apiLevel = 35,
            manufacturer = "Example",
            model = "Model X",
            secondaryActivities = CapabilityStatus.SUPPORTED,
            secondaryActivityLaunch = CapabilityStatus.UNKNOWN,
            secondaryHomeManifestEntry = CapabilityStatus.SUPPORTED,
            secondaryHomeResolution = CapabilityStatus.UNKNOWN,
            eligibleExternalDisplays = 1,
            physicalKeyboardCount = 1,
            physicalMouseCount = 0,
            physicalTouchpadCount = 0,
            physicalGamepadCount = 0,
            physicalStylusCount = 0,
            externalityUnknownDeviceCount = 0,
            selectedBackend = DesktopBackend.PRESENTATION,
            fallbackReason = "OEM not confirmed"
        )
        val summary = report.toSafeSummary()
        assertTrue(summary.containsKey("apiLevel"))
        assertFalse(summary.keys.any { it.contains("fingerprint", true) })
        assertFalse(summary.keys.any { it.contains("serial", true) })
        assertFalse(summary.keys.any { it.contains("mac", true) })
        assertFalse(summary.keys.any { it.contains("ip", true) })
    }
}
