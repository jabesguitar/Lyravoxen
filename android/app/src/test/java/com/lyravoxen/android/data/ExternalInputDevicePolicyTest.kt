package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertFalse
import org.junit.Assert.assertTrue
import org.junit.Test

class ExternalInputDevicePolicyTest {
    @Test
    fun recognizesKeyboardMouseAndTrackpadCapabilitiesIndependently() {
        val keyboard = device(id = 1, keyboard = true)
        val mouse = device(id = 2, mouse = true)
        val trackpad = device(id = 3, mouse = true, trackpad = true)

        assertTrue(ExternalInputDevicePolicy.hasDesktopInput(keyboard))
        assertTrue(ExternalInputDevicePolicy.hasDesktopInput(mouse))
        assertTrue(ExternalInputDevicePolicy.hasDesktopInput(trackpad))
        assertEquals("Teclado", keyboard.shortLabel)
        assertEquals("Mouse", mouse.shortLabel)
        assertEquals("Trackpad", trackpad.shortLabel)
    }

    @Test
    fun keepsExternalityUnknownWhenPlatformCannotReportIt() {
        val api28 = device(id = 4, keyboard = true, external = null)
        val api29 = device(id = 5, mouse = true, external = true)

        assertEquals(null, api28.isExternal)
        assertEquals(true, api29.isExternal)
    }

    @Test
    fun summaryFiltersNonInputDevicesAndDeduplicatesDeviceIds() {
        val keyboard = device(id = 1, keyboard = true)
        val duplicate = device(id = 1, keyboard = true)
        val nonInput = device(id = 2)

        assertEquals("Teclado", ExternalInputDevicePolicy.describe(listOf(keyboard, duplicate, nonInput)))
        assertEquals("Sem periféricos detectados", ExternalInputDevicePolicy.describe(emptyList()))
        assertFalse(ExternalInputDevicePolicy.hasDesktopInput(nonInput))
    }

    private fun device(
        id: Int,
        keyboard: Boolean = false,
        mouse: Boolean = false,
        trackpad: Boolean = false,
        external: Boolean? = null
    ) = ExternalInputDevice(
        id = id,
        name = "Test device $id",
        hasKeyboard = keyboard,
        hasMouse = mouse,
        hasTrackpad = trackpad,
        isVirtual = false,
        isExternal = external
    )
}
