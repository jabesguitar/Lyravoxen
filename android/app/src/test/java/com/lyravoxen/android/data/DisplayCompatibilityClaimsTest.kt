package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DisplayCompatibilityClaimsTest {
    @Test
    fun usbHostIsNotTreatedAsVideoOutputProof() {
        val warning = DisplayCompatibilityClaims.usbHostWarning
        assertTrue(warning.contains("DP Alt Mode"))
        assertTrue(warning.contains("DisplayLink"))
    }

    @Test
    fun physicalRoutesRequireIndependentEvidence() {
        assertFalse(DisplayCompatibilityClaims.canClaimNativeVideo(usbHost = true, dpAltModeVerified = false))
        assertFalse(DisplayCompatibilityClaims.canClaimNativeVideo(usbHost = false, dpAltModeVerified = false))
        assertTrue(DisplayCompatibilityClaims.canClaimNativeVideo(usbHost = false, dpAltModeVerified = true))
    }

    @Test
    fun displayLinkNeedsHostAndVerifiedAdapterAndDriverDisplay() {
        assertFalse(DisplayCompatibilityClaims.canClaimDisplayLink(usbHost = true, adapterVerified = true, driverDisplayDetected = false))
        assertFalse(DisplayCompatibilityClaims.canClaimDisplayLink(usbHost = true, adapterVerified = false, driverDisplayDetected = true))
        assertTrue(DisplayCompatibilityClaims.canClaimDisplayLink(usbHost = true, adapterVerified = true, driverDisplayDetected = true))
    }

    @Test
    fun legacyVideoNeedsExactModelConfirmation() {
        assertFalse(DisplayCompatibilityClaims.canClaimLegacyVideo(exactModelVerified = false))
        assertTrue(DisplayCompatibilityClaims.canClaimLegacyVideo(exactModelVerified = true))
    }
}
