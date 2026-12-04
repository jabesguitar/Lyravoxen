package com.lyravoxen.android.data

import android.view.Display
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDisplayCapabilitiesTest {
    private fun capabilities(
        displayId: Int = 7,
        valid: Boolean = true,
        on: Boolean = true,
        presentation: Boolean = true,
        privateDisplay: Boolean = false
    ) = ExternalDisplayCapabilities(
        displayId = displayId,
        isValid = valid,
        isOn = on,
        isPresentation = presentation,
        isPrivate = privateDisplay,
        widthPx = 1920,
        heightPx = 1080,
        refreshRateHz = 60f,
        supportedModeCount = 2,
        connectionPath = ExternalDisplayConnectionPath.UNKNOWN,
        productInfoAvailable = false
    )

    @Test
    fun acceptsOnlyValidOnPublicPresentationDisplays() {
        assertTrue(ExternalDisplayCapabilityPolicy.isEligible(capabilities()))
        assertFalse(ExternalDisplayCapabilityPolicy.isEligible(capabilities(valid = false)))
        assertFalse(ExternalDisplayCapabilityPolicy.isEligible(capabilities(on = false)))
        assertFalse(ExternalDisplayCapabilityPolicy.isEligible(capabilities(presentation = false)))
        assertFalse(ExternalDisplayCapabilityPolicy.isEligible(capabilities(privateDisplay = true)))
        assertFalse(
            ExternalDisplayCapabilityPolicy.isEligible(
                capabilities(displayId = Display.DEFAULT_DISPLAY)
            )
        )
    }
}
