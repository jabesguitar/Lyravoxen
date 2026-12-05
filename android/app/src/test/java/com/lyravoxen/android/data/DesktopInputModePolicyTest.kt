package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopInputModePolicyTest {
    @Test fun autoPrefersPhysicalDevicesAndFallsBackToPhone() {
        val physical = DesktopInputModePolicy.resolve(DesktopInputMode.AUTO, true, true, true)
        assertTrue(physical.usePhysicalKeyboard)
        assertTrue(physical.usePhysicalPointer)
        assertFalse(physical.usePhoneKeyboard)
        assertFalse(physical.usePhoneTouchpad)
        val phone = DesktopInputModePolicy.resolve(DesktopInputMode.AUTO, false, false, true)
        assertTrue(phone.usePhoneKeyboard)
        assertTrue(phone.usePhoneTouchpad)
    }

    @Test fun physicalModeNeverSelectsPhoneController() {
        val result = DesktopInputModePolicy.resolve(DesktopInputMode.PHYSICAL, false, false, true)
        assertFalse(result.usePhoneKeyboard)
        assertFalse(result.usePhoneTouchpad)
    }

    @Test fun phoneModeSelectsPhoneOnlyWhenControllerIsActive() {
        val active = DesktopInputModePolicy.resolve(DesktopInputMode.PHONE, true, true, true)
        assertTrue(active.usePhoneKeyboard && active.usePhoneTouchpad)
        val inactive = DesktopInputModePolicy.resolve(DesktopInputMode.PHONE, true, true, false)
        assertFalse(inactive.usePhoneKeyboard || inactive.usePhoneTouchpad)
    }

    @Test fun mixedModeAllowsPhysicalAndPhoneSourcesTogether() {
        val result = DesktopInputModePolicy.resolve(DesktopInputMode.MIXED, true, false, true)
        assertTrue(result.usePhysicalKeyboard)
        assertTrue(result.usePhoneKeyboard)
        assertTrue(result.usePhoneTouchpad)
        assertFalse(result.usePhysicalPointer)
    }

    @Test fun touchpadGestureMapsDominantAxisAndIgnoresSmallMovement() {
        assertEquals(TouchpadGesturePolicy.Action.NEXT_SECTION, TouchpadGesturePolicy.resolve(-90f, 10f))
        assertEquals(TouchpadGesturePolicy.Action.PREVIOUS_SECTION, TouchpadGesturePolicy.resolve(90f, 5f))
        assertEquals(TouchpadGesturePolicy.Action.NEXT_BLOCK, TouchpadGesturePolicy.resolve(10f, -80f))
        assertEquals(TouchpadGesturePolicy.Action.PREVIOUS_BLOCK, TouchpadGesturePolicy.resolve(5f, 80f))
        assertEquals(TouchpadGesturePolicy.Action.NONE, TouchpadGesturePolicy.resolve(12f, 8f))
    }

    @Test fun unknownModeFallsBackToAuto() {
        assertEquals(DesktopInputMode.AUTO, DesktopInputModePolicy.parse("NOT_A_MODE"))
    }
}
