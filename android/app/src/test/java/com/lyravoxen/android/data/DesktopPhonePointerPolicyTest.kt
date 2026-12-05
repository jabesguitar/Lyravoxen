package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test

class DesktopPhonePointerPolicyTest {
    @Test fun pointerDeltasClampToNormalizedWorkspaceBounds() {
        DesktopRepository.replace(DesktopUiState())
        DesktopRepository.reduce(ExternalDesktopAction.MovePhonePointer(5f, -5f))
        val state = DesktopRepository.state.value
        assertEquals(0.99f, state.phonePointerX)
        assertEquals(0.01f, state.phonePointerY)
        assertTrue(state.phonePointerVisible)
    }

    @Test fun clickSequenceIncrementsWithoutResettingPointerPosition() {
        DesktopRepository.replace(DesktopUiState(phonePointerX = 0.3f, phonePointerY = 0.7f))
        DesktopRepository.reduce(ExternalDesktopAction.ClickPhonePointer)
        DesktopRepository.reduce(ExternalDesktopAction.ClickPhonePointer)
        val state = DesktopRepository.state.value
        assertEquals(2L, state.phonePointerClickSequence)
        assertEquals(0.3f, state.phonePointerX)
        assertEquals(0.7f, state.phonePointerY)
    }
}
