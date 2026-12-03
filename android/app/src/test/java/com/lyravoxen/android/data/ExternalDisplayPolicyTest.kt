package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertNull
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalDisplayPolicyTest {
    @Test
    fun selectsFirstUsableDisplayInAndroidPreferenceOrder() {
        val selected = PresentationDisplayPolicy.selectPreferred(
            listOf(
                PresentationDisplayCandidate(displayId = 4, isValid = false, isOn = true),
                PresentationDisplayCandidate(displayId = 7, isValid = true, isOn = false),
                PresentationDisplayCandidate(displayId = 9, isValid = true, isOn = true),
                PresentationDisplayCandidate(displayId = 2, isValid = true, isOn = true)
            )
        )
        assertEquals(9, selected)
    }

    @Test
    fun neverSelectsTheDisplayAlreadyHostingTheActivity() {
        val selected = PresentationDisplayPolicy.selectPreferred(
            listOf(
                PresentationDisplayCandidate(
                    displayId = 3,
                    isValid = true,
                    isOn = true,
                    isHostDisplay = true
                ),
                PresentationDisplayCandidate(displayId = 5, isValid = true, isOn = true)
            )
        )
        assertEquals(5, selected)
    }

    @Test
    fun returnsNullWhenNoPresentationDisplayIsUsable() {
        assertNull(
            PresentationDisplayPolicy.selectPreferred(
                listOf(
                    PresentationDisplayCandidate(displayId = 1, isValid = false, isOn = true),
                    PresentationDisplayCandidate(displayId = 2, isValid = true, isOn = false)
                )
            )
        )
        assertNull(PresentationDisplayPolicy.selectPreferred(emptyList()))
    }

    @Test
    fun recoversWhenPresentationStopsUnexpectedly() {
        assertTrue(PresentationRecoveryPolicy.shouldReopen(started = true, manuallyHidden = false))
    }

    @Test
    fun doesNotReopenWhenHostActivityIsStopped() {
        assertFalse(
            PresentationRecoveryPolicy.shouldReopen(
                started = true,
                manuallyHidden = false,
                hostIsActive = false
            )
        )
    }

    @Test
    fun doesNotReopenAfterManualCloseOrControllerStop() {
        assertFalse(PresentationRecoveryPolicy.shouldReopen(started = true, manuallyHidden = true))
        assertFalse(PresentationRecoveryPolicy.shouldReopen(started = false, manuallyHidden = false))
    }
}
