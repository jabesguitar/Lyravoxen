package com.lyravoxen.android.data

import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDisplayFallbackPolicyTest {
    @Test fun offersPhoneFallbackOnlyForBlockedOrUnsupportedSecondaryLaunch() {
        assertTrue(ExternalDisplayFallbackPolicy.shouldOfferPhoneFallback(ExternalDisplayLaunchResult.BLOCKED))
        assertTrue(ExternalDisplayFallbackPolicy.shouldOfferPhoneFallback(ExternalDisplayLaunchResult.UNSUPPORTED))
        assertFalse(ExternalDisplayFallbackPolicy.shouldOfferPhoneFallback(ExternalDisplayLaunchResult.LAUNCHED))
        assertFalse(ExternalDisplayFallbackPolicy.shouldOfferPhoneFallback(ExternalDisplayLaunchResult.APP_NOT_FOUND))
    }
}
