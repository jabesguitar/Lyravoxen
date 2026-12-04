package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class ExternalDisplayLaunchPolicyTest {
    @Test
    fun api23And25KeepPresentationFallback() {
        listOf(23, 25).forEach { api ->
            assertEquals(
                ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
                ExternalDisplayLaunchPolicy.resolve(
                    ExternalDisplayLaunchCapabilities(api, supportsActivitiesOnSecondaryDisplays = true)
                )
            )
        }
    }

    @Test
    fun missingPlatformFeatureKeepsPresentationFallback() {
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(35, supportsActivitiesOnSecondaryDisplays = false, activityLaunchAllowed = true)
            )
        )
    }

    @Test
    fun api26To28MayAttemptProtectedActivityLaunchWithoutPreflightApi() {
        listOf(26, 27, 28).forEach { api ->
            assertEquals(
                ExternalDisplayLaunchMode.SECONDARY_ACTIVITY,
                ExternalDisplayLaunchPolicy.resolve(
                    ExternalDisplayLaunchCapabilities(api, supportsActivitiesOnSecondaryDisplays = true)
                )
            )
        }
    }

    @Test
    fun api29AndNewerRequirePositivePlatformPreflight() {
        listOf(29, 30, 35).forEach { api ->
            assertEquals(
                ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
                ExternalDisplayLaunchPolicy.resolve(
                    ExternalDisplayLaunchCapabilities(api, supportsActivitiesOnSecondaryDisplays = true)
                )
            )
            assertEquals(
                ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
                ExternalDisplayLaunchPolicy.resolve(
                    ExternalDisplayLaunchCapabilities(api, supportsActivitiesOnSecondaryDisplays = true, activityLaunchAllowed = false)
                )
            )
            assertEquals(
                ExternalDisplayLaunchMode.SECONDARY_ACTIVITY,
                ExternalDisplayLaunchPolicy.resolve(
                    ExternalDisplayLaunchCapabilities(api, supportsActivitiesOnSecondaryDisplays = true, activityLaunchAllowed = true)
                )
            )
        }
    }

    @Test
    fun negativePreflightAlwaysFallsBack() {
        assertEquals(
            ExternalDisplayLaunchMode.PRESENTATION_FALLBACK,
            ExternalDisplayLaunchPolicy.resolve(
                ExternalDisplayLaunchCapabilities(28, supportsActivitiesOnSecondaryDisplays = true, activityLaunchAllowed = false)
            )
        )
    }
}
