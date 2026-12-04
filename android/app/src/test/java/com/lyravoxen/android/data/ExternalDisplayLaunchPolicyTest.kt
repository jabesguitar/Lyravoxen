package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class ExternalDisplayLaunchPolicyTest {
    @Test
    fun api25UsesPresentationFallback() {
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(25, true, null)
            )
        )
    }

    @Test
    fun missingSecondaryDisplayFeatureUsesPresentationFallback() {
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(35, false, true)
            )
        )
    }

    @Test
    fun api26To28CanAttemptLaunchWhenFeatureIsPresent() {
        assertEquals(
            ExternalDisplayLaunchMode.SECONDARY_ACTIVITY,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(26, true, null)
            )
        )
        assertEquals(
            ExternalDisplayLaunchMode.SECONDARY_ACTIVITY,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(28, true, null)
            )
        )
    }

    @Test
    fun api29AndNewerRequirePlatformApprovalForTargetDisplay() {
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(29, true, false)
            )
        )
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(35, true, null)
            )
        )
        assertEquals(
            ExternalDisplayLaunchMode.SECONDARY_ACTIVITY,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(29, true, true)
            )
        )
    }
}
