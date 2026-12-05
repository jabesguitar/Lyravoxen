package com.lyravoxen.android.data

import org.junit.Assert.assertEquals
import org.junit.Test

class DesktopPhonePointerInstrumentedTest {
    @Test fun pointerStateIsSharedWithExternalWorkspaceRepository() {
        DesktopRepository.replace(DesktopUiState())
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.MovePhonePointer(0.2f, 0.1f))
        ExternalDesktopActionBus.dispatch(ExternalDesktopAction.ClickPhonePointer)
        val state = DesktopRepository.state.value
        assertEquals(0.7f, state.phonePointerX, 0.0001f)
        assertEquals(0.6f, state.phonePointerY, 0.0001f)
        assertEquals(1L, state.phonePointerClickSequence)
    }
}
